namespace OmenTools.OmenService;

/// <summary>
///     技能工具提示（ActionDetail）中的字符串字段索引。
/// </summary>
public enum TooltipActionField : byte
{
    /// <summary>
    ///     技能名称。
    /// </summary>
    Name = 0,

    /// <summary>
    ///     技能类型。
    /// </summary>
    Category = 1,

    /// <summary>
    ///     技能冷却时间文本。
    /// </summary>
    Cooldown = 2,

    /// <summary>
    ///     “距离”标签。
    /// </summary>
    Distance = 3,

    /// <summary>
    ///     距离数值。
    /// </summary>
    DistanceValue = 4,

    /// <summary>
    ///     “范围”标签。
    /// </summary>
    Range = 5,

    /// <summary>
    ///     范围数值。
    /// </summary>
    RangeValue = 6,

    /// <summary>
    ///     “消耗魔力”标签。
    /// </summary>
    MPCost = 7,

    /// <summary>
    ///     消耗魔力数值。
    /// </summary>
    MPCostValue = 8,

    /// <summary>
    ///     “复唱时间”标签。
    /// </summary>
    RecastTime = 9,

    /// <summary>
    ///     复唱时间数值。
    /// </summary>
    RecastTimeValue = 10,

    /// <summary>
    ///     “咏唱时间”标签。
    /// </summary>
    CastTime = 11,

    /// <summary>
    ///     咏唱时间数值。
    /// </summary>
    CastTimeValue = 12,

    /// <summary>
    ///     技能描述。
    /// </summary>
    Description = 13,

    /// <summary>
    ///     等级要求。
    /// </summary>
    Level = 14,

    /// <summary>
    ///     职业类型。
    /// </summary>
    ClassJobCategory = 15
}
