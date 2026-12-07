using Lumina.Text.ReadOnly;

namespace OmenTools.OmenService.Core;

internal readonly record struct TooltipFieldEntry
(
    ReadOnlySeString Text,
    TooltipSeparator Separator,
    ReadOnlySeString CustomSeparator
);
