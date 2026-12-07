namespace OmenTools.OmenService.Core;

/// <summary>
///     Tooltip 处理器执行优先级常量，数值越小越先执行。
/// </summary>
public static class TooltipPriority
{
    #region 常量

    /// <summary>
    ///     早期执行优先级。
    /// </summary>
    public const int EARLY = -100;

    /// <summary>
    ///     默认执行优先级。
    /// </summary>
    public const int NORMAL = 0;

    /// <summary>
    ///     晚期执行优先级。
    /// </summary>
    public const int LATE = 100;

    #endregion
}
