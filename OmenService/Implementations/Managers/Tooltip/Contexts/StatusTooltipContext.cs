using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     状态效果工具提示编辑上下文。
/// </summary>
public sealed class StatusTooltipContext
{
    internal StatusTooltipContext
    (
        uint             statusID,
        uint             param,
        ReadOnlySeString originalText
    )
    {
        StatusID = statusID;
        Param    = param;
        Text     = new(originalText);
    }

    /// <summary>
    ///     获取状态效果 ID。
    /// </summary>
    public uint StatusID { get; }

    /// <summary>
    ///     获取状态效果参数。
    /// </summary>
    public uint Param { get; }

    /// <summary>
    ///     获取状态效果文本编辑器。
    /// </summary>
    public TooltipFieldEditor Text { get; }
}
