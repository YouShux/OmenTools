namespace OmenTools.OmenService;

/// <summary>
///     物品工具提示（ItemDetail）的分组显隐与布局标志。
/// </summary>
[Flags]
public enum TooltipItemGroupFlags
{
    /// <summary>
    ///     无标志。
    /// </summary>
    None = 0,

    /// <summary>
    ///     工匠名称（StringArray 26）。
    /// </summary>
    CrafterName = 1 << 0,

    /// <summary>
    ///     物品描述（StringArray 13）。
    /// </summary>
    Description = 1 << 1,

    /// <summary>
    ///     市场出售信息（StringArray 25）。
    /// </summary>
    Marketable = 1 << 2,

    /// <summary>
    ///     非标准物品布局模式下的装备主体分组门控（并与 <see cref="CraftingAndRepairs" /> 共同控制修理与精炼度区域显示）。
    /// </summary>
    GearBody = 1 << 3,

    /// <summary>
    ///     特殊属性加成（StringArray 36-41、45-51）。
    /// </summary>
    Bonuses = 1 << 4,

    /// <summary>
    ///     已镶嵌魔晶石信息（StringArray 52-62）。
    /// </summary>
    Materia = 1 << 5,

    /// <summary>
    ///     制作与修理信息（StringArray 28-35）。
    /// </summary>
    CraftingAndRepairs = 1 << 6,

    /// <summary>
    ///     标准物品垂直排版路径标志（决定 UpdateGroupPositions 的分组排列分支）。
    /// </summary>
    StandardItemLayout = 1 << 7,

    /// <summary>
    ///     效果分栏（StringArray 15-16）。
    /// </summary>
    Effects = 1 << 8,

    /// <summary>
    ///     新手 / 雏鸟提示（StringArray 17-21）。
    /// </summary>
    Fledgling = 1 << 9,

    /// <summary>
    ///     装备条件与品级区域（StringArray 22-23、27）。
    /// </summary>
    EquipRestriction = 1 << 15,

    /// <summary>
    ///     商店售价（StringArray 63）。
    /// </summary>
    ShopSellingPrice = 1 << 19,

    /// <summary>
    ///     已收录 / 已解锁标识（图标右下角对号）。
    /// </summary>
    Collected = 1 << 21
}
