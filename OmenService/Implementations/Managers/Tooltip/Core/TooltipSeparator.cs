namespace OmenTools.OmenService.Core;

/// <summary>
///     Tooltip 文本拼接分隔符类型。
/// </summary>
public enum TooltipSeparator
{
    /// <summary>
    ///     不插入分隔符，直接拼接。
    /// </summary>
    None,

    /// <summary>
    ///     插入一个游戏内标准空格。
    /// </summary>
    InlineSpace,

    /// <summary>
    ///     插入一个换行符。
    /// </summary>
    NewLine,

    /// <summary>
    ///     插入两个换行符以形成独立段落。
    /// </summary>
    Paragraph
}
