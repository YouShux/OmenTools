using Lumina.Text;
using Lumina.Text.ReadOnly;
using OmenTools.Info.Game.Data;

namespace OmenTools.OmenService.Core;

/// <summary>
///     Tooltip 单字段文本编辑器，提供替换、清空、变换以及前后追加等正交编辑能力。
/// </summary>
public sealed class TooltipFieldEditor
{
    private readonly List<TooltipFieldEntry> prepends = [];
    private readonly List<TooltipFieldEntry> appends  = [];

    internal TooltipFieldEditor
    (
        ReadOnlySeString original
    )
    {
        Original    = original;
        CurrentBody = original;
    }

    /// <summary>
    ///     获取游戏生成的原始文本。
    /// </summary>
    public ReadOnlySeString Original { get; }

    /// <summary>
    ///     获取当前主体文本。
    /// </summary>
    public ReadOnlySeString CurrentBody { get; private set; }

    /// <summary>
    ///     获取当前主体文本是否已被显式清空。
    /// </summary>
    public bool IsCleared { get; private set; }

    /// <summary>
    ///     获取当前字段是否已被任何操作修改。
    /// </summary>
    public bool IsModified { get; private set; }

    /// <summary>
    ///     使用指定文本替换主体内容。
    /// </summary>
    /// <param name="text">要设置的新主体文本。</param>
    public void Set
    (
        ReadOnlySeString text
    )
    {
        CurrentBody = text;
        IsCleared   = text.IsEmpty;
        IsModified  = true;
    }

    /// <summary>
    ///     显式清空主体内容。
    /// </summary>
    public void Clear()
    {
        CurrentBody = new();
        IsCleared   = true;
        IsModified  = true;
    }

    /// <summary>
    ///     基于当前主体文本执行增量变换。
    /// </summary>
    /// <param name="transformer">接收当前主体文本并返回新主体文本的委托。</param>
    public void Transform
    (
        Func<ReadOnlySeString, ReadOnlySeString> transformer
    )
    {
        ArgumentNullException.ThrowIfNull(transformer);

        var next = transformer(CurrentBody);
        CurrentBody = next;
        IsCleared   = next.IsEmpty;
        IsModified  = true;
    }

    /// <summary>
    ///     在主体内容之前追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    /// <param name="separator">与相邻非空内容之间的分隔方式。</param>
    public void Prepend
    (
        ReadOnlySeString text,
        TooltipSeparator separator = TooltipSeparator.Paragraph
    )
    {
        if (text.IsEmpty)
            return;

        prepends.Add(new(text, separator, default));
        IsModified = true;
    }

    /// <summary>
    ///     在主体内容之前使用自定义分隔符追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    /// <param name="customSeparator">与相邻非空内容之间的自定义分隔符。</param>
    public void Prepend
    (
        ReadOnlySeString text,
        ReadOnlySeString customSeparator
    )
    {
        if (text.IsEmpty)
            return;

        prepends.Add(new(text, TooltipSeparator.None, customSeparator));
        IsModified = true;
    }

    /// <summary>
    ///     在主体内容之后追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    /// <param name="separator">与相邻非空内容之间的分隔方式。</param>
    public void Append
    (
        ReadOnlySeString text,
        TooltipSeparator separator = TooltipSeparator.Paragraph
    )
    {
        if (text.IsEmpty)
            return;

        appends.Add(new(text, separator, default));
        IsModified = true;
    }

    /// <summary>
    ///     在主体内容之后使用自定义分隔符追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    /// <param name="customSeparator">与相邻非空内容之间的自定义分隔符。</param>
    public void Append
    (
        ReadOnlySeString text,
        ReadOnlySeString customSeparator
    )
    {
        if (text.IsEmpty)
            return;

        appends.Add(new(text, TooltipSeparator.None, customSeparator));
        IsModified = true;
    }

    /// <summary>
    ///     在主体内容之前使用标准空格分隔追加行内文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    public void PrependInline
    (
        ReadOnlySeString text
    ) =>
        Prepend(text, TooltipSeparator.InlineSpace);

    /// <summary>
    ///     在主体内容之前使用单换行分隔追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    public void PrependLine
    (
        ReadOnlySeString text
    ) =>
        Prepend(text, TooltipSeparator.NewLine);

    /// <summary>
    ///     在主体内容之前使用双换行分隔追加独立段落。
    /// </summary>
    /// <param name="text">要追加的段落文本。</param>
    public void PrependParagraph
    (
        ReadOnlySeString text
    ) =>
        Prepend(text);

    /// <summary>
    ///     在主体内容之后使用标准空格分隔追加行内文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    public void AppendInline
    (
        ReadOnlySeString text
    ) =>
        Append(text, TooltipSeparator.InlineSpace);

    /// <summary>
    ///     在主体内容之后使用单换行分隔追加文本。
    /// </summary>
    /// <param name="text">要追加的文本。</param>
    public void AppendLine
    (
        ReadOnlySeString text
    ) =>
        Append(text, TooltipSeparator.NewLine);

    /// <summary>
    ///     在主体内容之后使用双换行分隔追加独立段落。
    /// </summary>
    /// <param name="text">要追加的段落文本。</param>
    public void AppendParagraph
    (
        ReadOnlySeString text
    ) =>
        Append(text);

    internal void Build
    (
        SeStringBuilder builder
    )
    {
        var hasText = false;

        foreach (var entry in prepends)
        {
            if (hasText)
                AppendSeparator(builder, entry.Separator, entry.CustomSeparator);

            builder.Append(entry.Text);
            hasText = true;
        }

        if (!IsCleared && !CurrentBody.IsEmpty)
        {
            if (hasText)
            {
                var bodySeparator = prepends.Count > 0 ?
                                        prepends[^1].Separator :
                                        TooltipSeparator.None;
                var bodyCustomSeparator = prepends.Count > 0 ?
                                              prepends[^1].CustomSeparator :
                                              default;
                AppendSeparator(builder, bodySeparator, bodyCustomSeparator);
            }

            builder.Append(CurrentBody);
            hasText = true;
        }

        foreach (var entry in appends)
        {
            if (hasText)
                AppendSeparator(builder, entry.Separator, entry.CustomSeparator);

            builder.Append(entry.Text);
            hasText = true;
        }
    }

    internal ReadOnlySeString BuildReadOnlySeString()
    {
        using var _ = SeStringBuilder.Rent(out var builder);
        Build(builder);
        return builder.ToReadOnlySeString();
    }

    private static void AppendSeparator
    (
        SeStringBuilder  builder,
        TooltipSeparator separator,
        ReadOnlySeString customSeparator
    )
    {
        if (!customSeparator.IsEmpty)
        {
            builder.Append(customSeparator);
            return;
        }

        switch (separator)
        {
            case TooltipSeparator.None:
                break;
            case TooltipSeparator.InlineSpace:
                builder.Append(UITexts.Space);
                break;
            case TooltipSeparator.NewLine:
                builder.AppendNewLine();
                break;
            case TooltipSeparator.Paragraph:
                builder.AppendNewLine()
                       .AppendNewLine();
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(separator), separator, null);
        }
    }
}
