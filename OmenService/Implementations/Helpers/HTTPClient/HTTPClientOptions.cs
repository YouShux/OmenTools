namespace OmenTools.OmenService;

/// <summary>
///     创建 <see cref="HttpClient" /> 实例时的配置选项。
/// </summary>
public sealed record HTTPClientOptions
{
    /// <summary>
    ///     请求超时时间；未指定时使用默认超时时间（60 秒）。
    /// </summary>
    public TimeSpan? Timeout { get; init; }

    /// <summary>
    ///     默认请求基地址。
    /// </summary>
    public Uri? BaseAddress { get; init; }

    /// <summary>
    ///     为此客户端显式设置的 User-Agent；设置后将优先于全局默认 User-Agent。
    /// </summary>
    public string? UserAgent { get; init; }

    /// <summary>
    ///     当客户端和单次请求均未显式指定 User-Agent 时，是否自动注入全局默认 User-Agent。
    /// </summary>
    public bool UseDefaultUserAgent { get; init; } = true;

    /// <summary>
    ///     是否启用 Cookie 处理；仅当使用默认 <see cref="SocketsHttpHandler" /> 时生效。
    /// </summary>
    public bool UseCookies { get; init; }

    /// <summary>
    ///     对默认创建的 <see cref="SocketsHttpHandler" /> 进行额外配置；与 <see cref="HandlerFactory" /> 互斥。
    /// </summary>
    public Action<SocketsHttpHandler>? ConfigureHandler { get; init; }

    /// <summary>
    ///     自定义底层 <see cref="HttpMessageHandler" /> 的创建工厂；仅在首次创建客户端时调用一次，与 <see cref="ConfigureHandler" /> 互斥。
    /// </summary>
    public Func<HttpMessageHandler>? HandlerFactory { get; init; }

    /// <summary>
    ///     对创建的 <see cref="HttpClient" /> 实例进行额外配置。
    /// </summary>
    public Action<HttpClient>? ConfigureClient { get; init; }
}
