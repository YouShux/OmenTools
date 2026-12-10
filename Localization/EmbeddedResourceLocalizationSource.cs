using System.Reflection;
using Lumina.Data;
using OmenTools.Localization.Abstractions;

namespace OmenTools.Localization;

/// <summary>
/// 从指定程序集的嵌入资源读取本地化资源。
/// </summary>
/// <param name="assembly">包含嵌入本地化资源的程序集。</param>
/// <param name="resourcePrefix">嵌入资源名称前缀。</param>
/// <param name="streamTransform">读取资源时应用的流转换；转换后的流负责释放原始资源流。</param>
public sealed class EmbeddedResourceLocalizationSource
(
    Assembly              assembly,
    string                resourcePrefix  = "",
    Func<Stream, Stream>? streamTransform = null
) : ILocalizationSource
{
    private readonly Assembly assembly       = assembly       ?? throw new ArgumentNullException(nameof(assembly));
    private readonly string   resourcePrefix = resourcePrefix ?? string.Empty;

    /// <summary>
    /// 获取是否支持资源文件变化通知；始终返回 <see langword="false" />。
    /// </summary>
    public bool SupportsChangeNotifications => false;

    /// <summary>
    /// 嵌入资源不支持变化通知，此事件不会被触发。
    /// </summary>
    public event EventHandler<LocalizationSourceChangedEventArgs>? ResourceChanged
    {
        add { }
        remove { }
    }

    /// <summary>
    /// 检查指定名称的嵌入资源是否存在。
    /// </summary>
    /// <param name="language">资源所属的语言；实际资源位置由资源名称确定。</param>
    /// <param name="resourceName">嵌入资源的逻辑名称。</param>
    /// <returns>嵌入资源存在时返回 <see langword="true" />，否则返回 <see langword="false" />。</returns>
    public bool Exists(Language language, string resourceName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);
        return assembly.GetManifestResourceInfo(GetManifestResourceName(resourceName)) != null;
    }

    /// <summary>
    /// 打开嵌入资源流，并应用构造时指定的流转换。
    /// </summary>
    /// <param name="language">资源所属的语言；实际资源位置由资源名称确定。</param>
    /// <param name="resourceName">嵌入资源的逻辑名称。</param>
    /// <returns>由调用方负责释放的资源流；资源不存在时返回 <see langword="null" />。</returns>
    public Stream? OpenRead(Language language, string resourceName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(resourceName);

        var stream = assembly.GetManifestResourceStream(GetManifestResourceName(resourceName));
        if (stream == null)
            return null;

        try
        {
            return streamTransform == null ?
                       stream :
                       streamTransform(stream);
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>
    /// 释放资源；嵌入资源源无需额外释放操作。
    /// </summary>
    public void Dispose() { }

    private string GetManifestResourceName(string resourceName) =>
        string.Concat(resourcePrefix, resourceName);
}
