using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     装备对比工具提示（ItemDetailCompare）单个对比槽位编辑上下文。
/// </summary>
public sealed class ItemCompareTooltipContext
{
    private readonly Dictionary<TooltipCompareField, ReadOnlySeString>   originalTexts;
    private readonly Dictionary<TooltipCompareField, TooltipFieldEditor> editors = [];

    internal ItemCompareTooltipContext
    (
        TooltipCompareSlot                                slot,
        Dictionary<TooltipCompareField, ReadOnlySeString> originalTexts
    )
    {
        Slot               = slot;
        this.originalTexts = originalTexts;
    }

    /// <summary>
    ///     获取当前正在编辑的对比槽位。
    /// </summary>
    public TooltipCompareSlot Slot { get; }

    internal IReadOnlyDictionary<TooltipCompareField, TooltipFieldEditor> Editors => editors;

    /// <summary>
    ///     获取指定字段的原始文本。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <returns>游戏生成的原始文本；若该字段未设置则返回空文本。</returns>
    public ReadOnlySeString GetOriginalText
    (
        TooltipCompareField target
    ) =>
        originalTexts.TryGetValue(target, out var text) ?
            text :
            new();

    /// <summary>
    ///     获取或创建指定字段的文本编辑器。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <returns>对应字段的 <see cref="TooltipFieldEditor" /> 实例。</returns>
    public TooltipFieldEditor Field
    (
        TooltipCompareField target
    )
    {
        if (editors.TryGetValue(target, out var editor))
            return editor;

        editor          = new(GetOriginalText(target));
        editors[target] = editor;
        return editor;
    }
}
