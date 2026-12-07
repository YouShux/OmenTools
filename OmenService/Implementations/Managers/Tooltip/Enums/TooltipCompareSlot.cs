namespace OmenTools.OmenService;

/// <summary>
///     装备对比工具提示（ItemDetailCompare）中的对比槽位。
/// </summary>
public enum TooltipCompareSlot
{
    /// <summary>
    ///     当前选中的目标装备。
    /// </summary>
    Selected = 0,

    /// <summary>
    ///     当前选中装备的另一品质（NQ / HQ）。
    /// </summary>
    SelectedOtherQuality = 1,

    /// <summary>
    ///     当前已装备的物品。
    /// </summary>
    Equipped = 2,

    /// <summary>
    ///     左手戒指槽位的已装备物品。
    /// </summary>
    LeftRing = 3
}
