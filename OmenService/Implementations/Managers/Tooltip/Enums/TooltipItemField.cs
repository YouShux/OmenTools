namespace OmenTools.OmenService;

/// <summary>
///     物品工具提示（ItemDetail）中的字符串字段索引。
/// </summary>
public enum TooltipItemField : byte
{
    /// <summary>
    ///     物品名称。
    /// </summary>
    Name = 0,

    /// <summary>
    ///     投影物品名称。
    /// </summary>
    GlamourName = 1,

    /// <summary>
    ///     物品界面分类。
    /// </summary>
    UICategory = 2,

    /// <summary>
    ///     物品冷却时间文本。
    /// </summary>
    Cooldown = 3,

    /// <summary>
    ///     物品主属性名称（右侧第一）。
    /// </summary>
    MainParam0Name = 4,

    /// <summary>
    ///     物品主属性名称（右侧第二）。
    /// </summary>
    MainParam1Name = 5,

    /// <summary>
    ///     物品主属性名称（左侧第一）。
    /// </summary>
    MainParam2Name = 6,

    /// <summary>
    ///     物品主属性值（右侧第一）。
    /// </summary>
    MainParam0Value = 7,

    /// <summary>
    ///     物品主属性值（右侧第二）。
    /// </summary>
    MainParam1Value = 8,

    /// <summary>
    ///     物品主属性值（左侧第一）。
    /// </summary>
    MainParam2Value = 9,

    /// <summary>
    ///     物品主属性额外偏移值（右侧第一）。
    /// </summary>
    MainParam0OffsetValue = 10,

    /// <summary>
    ///     物品主属性额外偏移值（右侧第二）。
    /// </summary>
    MainParam1OffsetValue = 11,

    /// <summary>
    ///     物品主属性额外偏移值（左侧第一）。
    /// </summary>
    MainParam2OffsetValue = 12,

    /// <summary>
    ///     物品描述。
    /// </summary>
    Description = 13,

    /// <summary>
    ///     持有数量。
    /// </summary>
    OwnedCount = 14,

    /// <summary>
    ///     “效果”分栏标题。
    /// </summary>
    EffectTitle = 15,

    /// <summary>
    ///     效果内容。
    /// </summary>
    Effect = 16,

    /// <summary>
    ///     “镶嵌魔晶石”分栏标题。
    /// </summary>
    AttachMateriaTitle = 17,

    /// <summary>
    ///     “可镶嵌的装备”标签。
    /// </summary>
    AttachableGearCategory = 18,

    /// <summary>
    ///     “可镶嵌的装备”内容（如品级要求）。
    /// </summary>
    AttachableGearContent = 19,

    /// <summary>
    ///     所需职业类别。
    /// </summary>
    ClassJobCategory = 22,

    /// <summary>
    ///     所需职业等级。
    /// </summary>
    ClassJobLevel = 23,

    /// <summary>
    ///     市场出售信息。
    /// </summary>
    SellInfo = 25,

    /// <summary>
    ///     物品工匠名称。
    /// </summary>
    CrafterName = 26,

    /// <summary>
    ///     物品品级。
    /// </summary>
    ItemLevel = 27,

    /// <summary>
    ///     耐久度。
    /// </summary>
    DurabilityValue = 28,

    /// <summary>
    ///     “精炼度”标签。
    /// </summary>
    SpiritbondCategory = 29,

    /// <summary>
    ///     精炼度数值。
    /// </summary>
    SpiritbondValue = 30,

    /// <summary>
    ///     可修理职业与等级信息。
    /// </summary>
    RepairInfo = 31,

    /// <summary>
    ///     修理材料信息。
    /// </summary>
    RepairMaterial = 32,

    /// <summary>
    ///     简易修理花费。
    /// </summary>
    QuickRepairCost = 33,

    /// <summary>
    ///     可镶嵌魔晶石的职业与等级信息。
    /// </summary>
    AttachMateriaInfo = 34,

    /// <summary>
    ///     精制魔晶石、武具投影与道具分解信息。
    /// </summary>
    GearAbilityInfo = 35,

    /// <summary>
    ///     “特殊”属性分栏标题。
    /// </summary>
    SpecialTitle = 36,

    /// <summary>
    ///     装备特殊属性 0。
    /// </summary>
    SpecialParam0 = 37,

    /// <summary>
    ///     装备特殊属性 1。
    /// </summary>
    SpecialParam1 = 38,

    /// <summary>
    ///     装备特殊属性 2。
    /// </summary>
    SpecialParam2 = 39,

    /// <summary>
    ///     装备特殊属性 3。
    /// </summary>
    SpecialParam3 = 40,

    /// <summary>
    ///     装备特殊属性 4。
    /// </summary>
    SpecialParam4 = 41,

    /// <summary>
    ///     “魔晶石工艺”分栏标题。
    /// </summary>
    MateriaTitle = 52,

    /// <summary>
    ///     已镶嵌魔晶石 0 名称。
    /// </summary>
    AttachedMateria0 = 53,

    /// <summary>
    ///     已镶嵌魔晶石 1 名称。
    /// </summary>
    AttachedMateria1 = 54,

    /// <summary>
    ///     已镶嵌魔晶石 2 名称。
    /// </summary>
    AttachedMateria2 = 55,

    /// <summary>
    ///     已镶嵌魔晶石 3 名称。
    /// </summary>
    AttachedMateria3 = 56,

    /// <summary>
    ///     已镶嵌魔晶石 4 名称。
    /// </summary>
    AttachedMateria4 = 57,

    /// <summary>
    ///     已镶嵌魔晶石 0 属性。
    /// </summary>
    AttachedMateria0Param = 58,

    /// <summary>
    ///     已镶嵌魔晶石 1 属性。
    /// </summary>
    AttachedMateria1Param = 59,

    /// <summary>
    ///     已镶嵌魔晶石 2 属性。
    /// </summary>
    AttachedMateria2Param = 60,

    /// <summary>
    ///     已镶嵌魔晶石 3 属性。
    /// </summary>
    AttachedMateria3Param = 61,

    /// <summary>
    ///     已镶嵌魔晶石 4 属性。
    /// </summary>
    AttachedMateria4Param = 62,

    /// <summary>
    ///     商店贩售信息。
    /// </summary>
    ShopInfo = 63,

    /// <summary>
    ///     控制指引信息。
    /// </summary>
    ControlHelp = 64
}
