using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.Enums;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     物品工具提示（ItemDetail）编辑上下文。
/// </summary>
public sealed class ItemTooltipContext
{
    private readonly ReadOnlySeString[]                               originalTexts;
    private readonly Dictionary<TooltipItemField, TooltipFieldEditor> editors = [];

    internal ItemTooltipContext
    (
        ItemTooltipSnapshot   snapshot,
        TooltipItemGroupFlags originalFlags,
        ReadOnlySeString[]    originalTexts
    )
    {
        Snapshot           = snapshot;
        OriginalFlags      = originalFlags;
        this.originalTexts = originalTexts;
    }

    /// <summary>
    ///     获取当前物品的只读快照。
    /// </summary>
    public ItemTooltipSnapshot Snapshot { get; }

    /// <summary>
    ///     获取处理后的物品基础 ID（除任务道具外已剥离 HQ / 收藏品偏移）。
    /// </summary>
    public uint ItemID => Snapshot.ItemID;

    /// <summary>
    ///     获取客户端原始物品 ID。
    /// </summary>
    public uint RawItemID => Snapshot.RawItemID;

    /// <summary>
    ///     获取物品品质类型。
    /// </summary>
    public ItemKind ItemKind => Snapshot.ItemKind;

    /// <summary>
    ///     获取物品来源的详情类型。
    /// </summary>
    public DetailKind DetailKind => Snapshot.DetailKind;

    /// <summary>
    ///     获取客户端传入的物品 ID 或背包类型标识。
    /// </summary>
    public uint TypeOrID => Snapshot.TypeOrID;

    /// <summary>
    ///     获取物品在容器或商店中的索引。
    /// </summary>
    public uint SlotIndex => Snapshot.SlotIndex;

    /// <summary>
    ///     获取商店购买预览数量（非商店时为 -1）。
    /// </summary>
    public int BuyQuantity => Snapshot.BuyQuantity;

    /// <summary>
    ///     获取当前物品是否可为高品质。
    /// </summary>
    public bool CanBeHQ => Snapshot.CanBeHQ;

    /// <summary>
    ///     获取游戏生成的原始分组标志。
    /// </summary>
    public TooltipItemGroupFlags OriginalFlags { get; }

    /// <summary>
    ///     获取应用当前上下文修改后的分组标志。
    /// </summary>
    public TooltipItemGroupFlags CurrentFlags => (OriginalFlags | SetGroupFlags) & ~ClearGroupFlags;

    internal TooltipItemGroupFlags SetGroupFlags { get; private set; }

    internal TooltipItemGroupFlags ClearGroupFlags { get; private set; }

    internal ItemTooltipLayoutOptions LayoutOptions { get; } = new();

    internal IReadOnlyDictionary<TooltipItemField, TooltipFieldEditor> Editors => editors;

    /// <summary>
    ///     获取指定字段的原始文本。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <returns>游戏生成的原始文本；若该字段未设置则返回空文本。</returns>
    public ReadOnlySeString GetOriginalText
    (
        TooltipItemField target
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
        TooltipItemField target
    )
    {
        if (editors.TryGetValue(target, out var editor))
            return editor;

        editor          = new(GetOriginalText(target));
        editors[target] = editor;
        return editor;
    }

    /// <summary>
    ///     检查当前分组标志是否包含指定标志位。
    /// </summary>
    /// <param name="flag">要检查的标志位。</param>
    /// <returns>若全部指定标志位均已启用则返回 <see langword="true" />。</returns>
    public bool HasFlag
    (
        TooltipItemGroupFlags flag
    ) =>
        (CurrentFlags & flag) == flag;

    /// <summary>
    ///     启用或禁用指定的分组标志位。
    /// </summary>
    /// <param name="flags">要设置的分组标志。</param>
    /// <param name="enabled">是否启用。</param>
    public void SetFlag
    (
        TooltipItemGroupFlags flags,
        bool                  enabled = true
    )
    {
        if (enabled)
        {
            SetGroupFlags   |= flags;
            ClearGroupFlags &= ~flags;
        }
        else
        {
            ClearGroupFlags |= flags;
            SetGroupFlags   &= ~flags;
        }
    }

    /// <summary>
    ///     禁用指定的分组标志位。
    /// </summary>
    /// <param name="flags">要清除的分组标志。</param>
    public void ClearFlag
    (
        TooltipItemGroupFlags flags
    ) =>
        SetFlag(flags, false);

    /// <summary>
    ///     请求在布局阶段移除指定字段对应文本节点的省略号截断标志。
    /// </summary>
    /// <param name="target">目标字段。</param>
    public void DisableEllipsis
    (
        TooltipItemField target
    ) =>
        LayoutOptions.DisabledEllipsisFields.Add(target);

    /// <summary>
    ///     请求在布局阶段为指定字段对应文本节点启用多行自动换行并重算布局高度。
    /// </summary>
    /// <param name="target">目标字段。</param>
    /// <param name="maxWidth">可选的最大文本宽度；为 <see langword="null" /> 时使用默认工具提示宽度。</param>
    public void EnableMultiLineWrap
    (
        TooltipItemField target,
        ushort?          maxWidth = null
    ) =>
        LayoutOptions.MultiLineWrapFields[target] = maxWidth;
}
