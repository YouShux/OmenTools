using FFXIVClientStructs.FFXIV.Client.Enums;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     技能工具提示（ActionDetail）编辑上下文。
/// </summary>
public sealed class ActionTooltipContext
{
    private readonly ReadOnlySeString[]                                 originalTexts;
    private readonly Dictionary<TooltipActionField, TooltipFieldEditor> editors = [];

    internal ActionTooltipContext
    (
        ActionTooltipSnapshot snapshot,
        ReadOnlySeString[]    originalTexts
    )
    {
        Snapshot           = snapshot;
        this.originalTexts = originalTexts;
    }

    /// <summary>
    ///     获取当前技能的只读快照。
    /// </summary>
    public ActionTooltipSnapshot Snapshot { get; }

    /// <summary>
    ///     获取技能详情类型。
    /// </summary>
    public DetailKind ActionKind => Snapshot.ActionKind;

    /// <summary>
    ///     获取当前展示的技能 ID。
    /// </summary>
    public uint ActionID => Snapshot.ActionID;

    /// <summary>
    ///     获取调整前的原始技能 ID。
    /// </summary>
    public uint OriginalID => Snapshot.OriginalID;

    /// <summary>
    ///     获取特殊职业或连击替换后的技能 ID。
    /// </summary>
    public uint AdjustedID => Snapshot.AdjustedID;

    /// <summary>
    ///     获取是否为萌宠之王技能详情。
    /// </summary>
    public bool IsLovmActionDetail => Snapshot.IsLovmActionDetail;

    internal IReadOnlyDictionary<TooltipActionField, TooltipFieldEditor> Editors => editors;

    /// <summary>
    ///     获取指定字段的原始文本。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <returns>游戏生成的原始文本；若该字段未设置则返回空文本。</returns>
    public ReadOnlySeString GetOriginalText
    (
        TooltipActionField target
    )
    {
        var index = (int)target;
        return (uint)index < (uint)originalTexts.Length ?
                   originalTexts[index] :
                   new();
    }

    /// <summary>
    ///     获取或创建指定字段的文本编辑器。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <returns>对应字段的 <see cref="TooltipFieldEditor" /> 实例。</returns>
    public TooltipFieldEditor Field
    (
        TooltipActionField target
    )
    {
        if (editors.TryGetValue(target, out var editor))
            return editor;

        editor          = new(GetOriginalText(target));
        editors[target] = editor;
        return editor;
    }
}
