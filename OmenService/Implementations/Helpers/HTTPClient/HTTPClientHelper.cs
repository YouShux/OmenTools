using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using OmenTools.OmenService.Abstractions;

namespace OmenTools.OmenService;

/// <summary>
///     统一管理具名 <see cref="HttpClient" /> 实例与共享生命周期的辅助服务。
/// </summary>
public class HTTPClientHelper : OmenServiceBase<HTTPClientHelper>
{
    private readonly ConcurrentDictionary<string, Lazy<HttpClient>> clients        = [];
    private readonly Lock                                           clientsLock    = new();
    private readonly CancellationTokenSource                        shutdownSource = new();

    private ProductInfoHeaderValue[] defaultUserAgentValues = [];
    private bool                     isDisposed;

    /// <summary>
    ///     全局默认 User-Agent；当客户端与请求均未显式设置 User-Agent 时自动注入。
    ///     支持格式例如 <c>DailyRoutines/1.0.0.0</c>。设为 <c>null</c> 或空白字符串可清除默认 User-Agent。
    /// </summary>
    public string? DefaultUserAgent
    {
        get => Volatile.Read(ref field);
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Volatile.Write(ref defaultUserAgentValues, []);
                Volatile.Write(ref field,                  null);
                return;
            }

            var parsedValues = ParseUserAgent(value);
            Volatile.Write(ref defaultUserAgentValues, parsedValues);
            Volatile.Write(ref field,                  value);
        }
    }

    /// <summary>
    ///     获取默认的共享 <see cref="HttpClient" /> 实例。
    /// </summary>
    public HttpClient Default => Get();

    /// <summary>
    ///     与 <see cref="HTTPClientHelper" /> 生命周期绑定的取消令牌，在服务卸载时触发取消。
    /// </summary>
    public CancellationToken ShutdownToken => shutdownSource.Token;

    protected override void Uninit()
    {
        Lazy<HttpClient>[] existedClients;

        lock (clientsLock)
        {
            if (isDisposed)
                return;

            Volatile.Write(ref isDisposed, true);
            existedClients = [.. clients.Values];
            clients.Clear();
        }

        try
        {
            shutdownSource.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // ignored
        }

        foreach (var lazyClient in existedClients)
        {
            if (!lazyClient.IsValueCreated)
                continue;

            try
            {
                lazyClient.Value.Dispose();
            }
            catch
            {
                // ignored
            }
        }
    }

    /// <summary>
    ///     创建一个与 <see cref="ShutdownToken" /> 及外部取消令牌联动的 <see cref="CancellationTokenSource" />。
    /// </summary>
    /// <param name="cancellationToken">可选的外部取消令牌。</param>
    /// <returns>调用方需负责释放的联动取消令牌源。</returns>
    public CancellationTokenSource CreateLinkedCancellation
    (
        CancellationToken cancellationToken
    ) =>
        cancellationToken.CanBeCanceled ?
            CancellationTokenSource.CreateLinkedTokenSource(shutdownSource.Token, cancellationToken) :
            CancellationTokenSource.CreateLinkedTokenSource(shutdownSource.Token);

    /// <summary>
    ///     获取指定名称的 <see cref="HttpClient" /> 实例；如无特殊需求，尽量使用默认实例。
    /// </summary>
    /// <param name="name">实例名称，建议带上前缀与用途。</param>
    public HttpClient Get
    (
        string name = DEFAULT_CLIENT_NAME
    ) =>
        Get(name, (HTTPClientOptions?)null);

    /// <summary>
    ///     获取指定名称的 <see cref="HttpClient" /> 实例，并在首次创建时执行额外配置。
    /// </summary>
    /// <param name="name">实例名称。</param>
    /// <param name="configureClient">首次创建实例时的配置逻辑。</param>
    public HttpClient Get
    (
        string             name,
        Action<HttpClient> configureClient
    )
    {
        ArgumentNullException.ThrowIfNull(configureClient);
        return Get
        (
            name,
            new HTTPClientOptions
            {
                ConfigureClient = configureClient
            }
        );
    }

    /// <summary>
    ///     获取指定名称的 <see cref="HttpClient" /> 实例，并在首次创建时应用指定选项。
    /// </summary>
    /// <param name="name">实例名称。</param>
    /// <param name="options">客户端创建选项。</param>
    public HttpClient Get
    (
        string             name,
        HTTPClientOptions? options
    )
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ObjectDisposedException.ThrowIf(Volatile.Read(ref isDisposed), this);

        if (clients.TryGetValue(name, out var existing))
            return existing.Value;

        Lazy<HttpClient> lazyClient;

        lock (clientsLock)
        {
            ObjectDisposedException.ThrowIf(isDisposed, this);

            if (!clients.TryGetValue(name, out existing))
            {
                lazyClient    = new(() => CreateClient(options), LazyThreadSafetyMode.ExecutionAndPublication);
                clients[name] = lazyClient;
            }
            else
            {
                lazyClient = existing;
            }
        }

        try
        {
            return lazyClient.Value;
        }
        catch
        {
            clients.TryRemove(new KeyValuePair<string, Lazy<HttpClient>>(name, lazyClient));
            throw;
        }
    }

    /// <summary>
    ///     尝试获取已创建的具名 <see cref="HttpClient" /> 实例，不会触发新实例的创建。
    /// </summary>
    /// <param name="name">实例名称。</param>
    /// <param name="client">若实例存在且已初始化，则返回该实例；否则为 <c>null</c>。</param>
    /// <returns>是否成功获取到已创建的实例。</returns>
    public bool TryGet
    (
        string                              name,
        [NotNullWhen(true)] out HttpClient? client
    )
    {
        if (!string.IsNullOrWhiteSpace(name)              &&
            clients.TryGetValue(name, out var lazyClient) &&
            lazyClient.IsValueCreated)
        {
            client = lazyClient.Value;
            return true;
        }

        client = null;
        return false;
    }

    /// <summary>
    ///     移除指定名称的 <see cref="HttpClient" /> 实例。
    /// </summary>
    /// <param name="name">实例名称。</param>
    /// <param name="dispose">是否在移除后立即释放该实例。</param>
    /// <returns>是否存在并成功移除了对应实例。</returns>
    public bool Remove
    (
        string name,
        bool   dispose = true
    )
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        Lazy<HttpClient>? removed;

        lock (clientsLock)
        {
            if (!clients.TryRemove(name, out removed))
                return false;
        }

        if (dispose &&
            removed.IsValueCreated)
        {
            try
            {
                removed.Value.Dispose();
            }
            catch
            {
                // ignored
            }
        }

        return true;
    }

    #region 辅助方法

    private HttpClient CreateClient
    (
        HTTPClientOptions? options
    )
    {
        if (options is { HandlerFactory: not null, ConfigureHandler: not null })
            throw new InvalidOperationException("不能同时指定 HandlerFactory 与 ConfigureHandler。");

        HttpMessageHandler baseHandler;

        if (options?.HandlerFactory != null)
        {
            baseHandler = options.HandlerFactory();
        }
        else
        {
            var socketsHandler = new SocketsHttpHandler
            {
                AutomaticDecompression         = DecompressionMethods.All,
                UseCookies                     = options?.UseCookies ?? false,
                AllowAutoRedirect              = true,
                MaxAutomaticRedirections       = 20,
                PooledConnectionLifetime       = TimeSpan.FromMinutes(10),
                PooledConnectionIdleTimeout    = TimeSpan.FromMinutes(2),
                ConnectTimeout                 = TimeSpan.FromSeconds(20),
                EnableMultipleHttp2Connections = true
            };

            options?.ConfigureHandler?.Invoke(socketsHandler);
            baseHandler = socketsHandler;
        }

        var finalHandler = options?.UseDefaultUserAgent ?? true ?
                               new DefaultUserAgentHandler(baseHandler, GetDefaultUserAgentValues) :
                               baseHandler;

        var client = new HttpClient(finalHandler, disposeHandler: true)
        {
            DefaultRequestVersion = HttpVersion.Version11,
            DefaultVersionPolicy  = HttpVersionPolicy.RequestVersionOrHigher,
            Timeout               = options?.Timeout ?? DefaultTimeout,
            BaseAddress           = options?.BaseAddress
        };

        try
        {
            if (!string.IsNullOrWhiteSpace(options?.UserAgent))
                client.DefaultRequestHeaders.UserAgent.ParseAdd(options.UserAgent);

            options?.ConfigureClient?.Invoke(client);
            return client;
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    private static ProductInfoHeaderValue[] ParseUserAgent
    (
        string userAgent
    )
    {
        using var probe = new HttpRequestMessage();
        probe.Headers.UserAgent.ParseAdd(userAgent);
        return [.. probe.Headers.UserAgent];
    }

    private ProductInfoHeaderValue[] GetDefaultUserAgentValues() =>
        Volatile.Read(ref defaultUserAgentValues);

    #endregion

    #region 常量

    private const string DEFAULT_CLIENT_NAME = "default";

    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(60);

    #endregion
}
