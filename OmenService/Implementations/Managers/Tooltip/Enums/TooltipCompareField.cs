namespace OmenTools.OmenService;

/// <summary>
///     装备对比工具提示（ItemDetailCompare）中单个对比槽位的字符串字段索引。
/// </summary>
public enum TooltipCompareField
{
    /// <summary>
    ///     物品名称。
    /// </summary>
    ItemName = 22,

    /// <summary>
    ///     投影物品名称。
    /// </summary>
    GlamourName = 23,

    /// <summary>
    ///     装备部位名称。
    /// </summary>
    EquipSlot = 24,

    /// <summary>
    ///     持有数量文本。
    /// </summary>
    InventoryCount = 25,

    /// <summary>
    ///     物品品级文本。
    /// </summary>
    ItemLevel = 26,

    /// <summary>
    ///     可装备职业。
    /// </summary>
    EquippableBy = 27,

    /// <summary>
    ///     装备等级要求。
    /// </summary>
    EquipLevel = 28,

    /// <summary>
    ///     装备系列文本。
    /// </summary>
    ItemSeries = 29,

    /// <summary>
    ///     主属性 0 名称。
    /// </summary>
    PrimaryStat0Name = 30,

    /// <summary>
    ///     主属性 1 名称。
    /// </summary>
    PrimaryStat1Name = 31,

    /// <summary>
    ///     主属性 2 名称。
    /// </summary>
    PrimaryStat2Name = 32,

    /// <summary>
    ///     主属性 0 数值。
    /// </summary>
    PrimaryStat0Value = 33,

    /// <summary>
    ///     主属性 1 数值。
    /// </summary>
    PrimaryStat1Value = 34,

    /// <summary>
    ///     主属性 2 数值。
    /// </summary>
    PrimaryStat2Value = 35,

    /// <summary>
    ///     主属性 0 差值。
    /// </summary>
    PrimaryStat0Delta = 36,

    /// <summary>
    ///     主属性 1 差值。
    /// </summary>
    PrimaryStat1Delta = 37,

    /// <summary>
    ///     主属性 2 差值。
    /// </summary>
    PrimaryStat2Delta = 38,

    /// <summary>
    ///     “特殊”属性标题。
    /// </summary>
    BonusesLabel = 39,

    /// <summary>
    ///     属性加成 0。
    /// </summary>
    BonusStat0 = 40,

    /// <summary>
    ///     属性加成 1。
    /// </summary>
    BonusStat1 = 41,

    /// <summary>
    ///     属性加成 2。
    /// </summary>
    BonusStat2 = 42,

    /// <summary>
    ///     属性加成 3。
    /// </summary>
    BonusStat3 = 43,

    /// <summary>
    ///     属性加成 4。
    /// </summary>
    BonusStat4 = 44,

    /// <summary>
    ///     属性加成 5。
    /// </summary>
    BonusStat5 = 45,

    /// <summary>
    ///     属性加成 6。
    /// </summary>
    BonusStat6 = 46,

    /// <summary>
    ///     属性加成 7。
    /// </summary>
    BonusStat7 = 47,

    /// <summary>
    ///     绿字属性加成 0。
    /// </summary>
    GreenBonusItem0 = 48,

    /// <summary>
    ///     绿字属性加成 1。
    /// </summary>
    GreenBonusItem1 = 49,

    /// <summary>
    ///     绿字属性加成 2。
    /// </summary>
    GreenBonusItem2 = 50,

    /// <summary>
    ///     绿字属性加成 3。
    /// </summary>
    GreenBonusItem3 = 51,

    /// <summary>
    ///     绿字属性加成 4。
    /// </summary>
    GreenBonusItem4 = 52,

    /// <summary>
    ///     绿字属性加成 5。
    /// </summary>
    GreenBonusItem5 = 53,

    /// <summary>
    ///     绿字属性加成 6。
    /// </summary>
    GreenBonusItem6 = 54,

    /// <summary>
    ///     绿字属性加成 7。
    /// </summary>
    GreenBonusItem7 = 55,

    /// <summary>
    ///     魔晶石 0 名称。
    /// </summary>
    Materia0Name = 57,

    /// <summary>
    ///     魔晶石 1 名称。
    /// </summary>
    Materia1Name = 58,

    /// <summary>
    ///     魔晶石 2 名称。
    /// </summary>
    Materia2Name = 59,

    /// <summary>
    ///     魔晶石 3 名称。
    /// </summary>
    Materia3Name = 60,

    /// <summary>
    ///     魔晶石 4 名称。
    /// </summary>
    Materia4Name = 61,

    /// <summary>
    ///     魔晶石 0 属性值。
    /// </summary>
    Materia0Value = 62,

    /// <summary>
    ///     魔晶石 1 属性值。
    /// </summary>
    Materia1Value = 63,

    /// <summary>
    ///     魔晶石 2 属性值。
    /// </summary>
    Materia2Value = 64,

    /// <summary>
    ///     魔晶石 3 属性值。
    /// </summary>
    Materia3Value = 65,

    /// <summary>
    ///     魔晶石 4 属性值。
    /// </summary>
    Materia4Value = 66,

    /// <summary>
    ///     制作与修理标题。
    /// </summary>
    RequirementsHeader = 67,

    /// <summary>
    ///     制作与修理行 0。
    /// </summary>
    Requirement0 = 68,

    /// <summary>
    ///     制作与修理行 1。
    /// </summary>
    Requirement1 = 69,

    /// <summary>
    ///     制作与修理行 2。
    /// </summary>
    Requirement2 = 70,

    /// <summary>
    ///     制作与修理行 3。
    /// </summary>
    Requirement3 = 71,

    /// <summary>
    ///     耐久度文本。
    /// </summary>
    ConditionString = 72,

    /// <summary>
    ///     精炼度或收藏价值标题。
    /// </summary>
    SpiritbondOrCollectabilityHeader = 73,

    /// <summary>
    ///     精炼度或收藏价值数值文本。
    /// </summary>
    SpiritbondOrCollectabilityValue = 74,

    /// <summary>
    ///     精制魔晶石、武具投影与道具分解文本。
    /// </summary>
    ExtractProjectDesynth = 79,

    /// <summary>
    ///     染色信息文本。
    /// </summary>
    DyeColors = 80,

    /// <summary>
    ///     市场出售信息文本。
    /// </summary>
    Marketability = 81,

    /// <summary>
    ///     工匠名称文本。
    /// </summary>
    CrafterName = 82,

    /// <summary>
    ///     商店收购价格文本。
    /// </summary>
    SellPrice = 83,

    /// <summary>
    ///     所需职业标题。
    /// </summary>
    RequiredJobLabel = 84,

    /// <summary>
    ///     所需职业文本。
    /// </summary>
    RequiredJob = 85
}
