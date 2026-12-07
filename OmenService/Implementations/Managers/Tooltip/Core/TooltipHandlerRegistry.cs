using System.Collections.Immutable;

namespace OmenTools.OmenService.Core;

internal sealed class TooltipHandlerRegistry<THandler> where THandler : Delegate
{
    private readonly Lock                     gate    = new();
    private          List<Entry>              entries = [];
    private          long                     nextSequence;
    private          ImmutableArray<THandler> cachedHandlers = [];

    public bool IsEmpty
    {
        get
        {
            lock (gate)
                return entries.Count == 0;
        }
    }

    public void Register
    (
        THandler handler,
        int      priority = TooltipPriority.NORMAL
    )
    {
        ArgumentNullException.ThrowIfNull(handler);

        lock (gate)
        {
            var existingIndex = -1;

            for (var i = 0; i < entries.Count; i++)
            {
                if (!entries[i].Handler.Equals(handler))
                    continue;

                existingIndex = i;
                break;
            }

            if (existingIndex >= 0)
            {
                if (entries[existingIndex].Priority == priority)
                    return;

                entries[existingIndex] = entries[existingIndex] with
                {
                    Priority = priority
                };
            }
            else
            {
                entries.Add(new(handler, priority, nextSequence++));
            }

            RebuildSnapshot();
        }
    }

    public void Unregister
    (
        THandler handler
    )
    {
        ArgumentNullException.ThrowIfNull(handler);

        lock (gate)
        {
            var removed = false;

            for (var i = entries.Count - 1; i >= 0; i--)
            {
                if (!entries[i].Handler.Equals(handler))
                    continue;

                entries.RemoveAt(i);
                removed = true;
            }

            if (!removed)
                return;

            RebuildSnapshot();
        }
    }

    public ImmutableArray<THandler> Snapshot()
    {
        lock (gate)
            return cachedHandlers;
    }

    public void Clear()
    {
        lock (gate)
        {
            entries.Clear();
            cachedHandlers = [];
        }
    }

    private void RebuildSnapshot()
    {
        entries.Sort
        (static (left, right) =>
            {
                var priorityCompare = left.Priority.CompareTo(right.Priority);
                return priorityCompare != 0 ?
                           priorityCompare :
                           left.Sequence.CompareTo(right.Sequence);
            }
        );

        var builder = ImmutableArray.CreateBuilder<THandler>(entries.Count);
        foreach (var entry in entries)
            builder.Add(entry.Handler);

        cachedHandlers = builder.MoveToImmutable();
    }

    private readonly record struct Entry
    (
        THandler Handler,
        int      Priority,
        long     Sequence
    );
}
