namespace OmenTools.OmenService.Contexts;

internal sealed class ItemTooltipLayoutOptions
{
    public HashSet<TooltipItemField> DisabledEllipsisFields { get; } = [];

    public Dictionary<TooltipItemField, ushort?> MultiLineWrapFields { get; } = [];

    public bool HasAny =>
        DisabledEllipsisFields.Count > 0 || MultiLineWrapFields.Count > 0;

    public void Clear()
    {
        DisabledEllipsisFields.Clear();
        MultiLineWrapFields.Clear();
    }

    public void CopyFrom
    (
        ItemTooltipLayoutOptions source
    )
    {
        Clear();

        foreach (var field in source.DisabledEllipsisFields)
            DisabledEllipsisFields.Add(field);

        foreach (var (field, maxWidth) in source.MultiLineWrapFields)
            MultiLineWrapFields[field] = maxWidth;
    }
}
