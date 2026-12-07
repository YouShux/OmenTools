using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.System.String;
using InteropGenerator.Runtime;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;
using ExpandedAgentHUD = FFXIVClientStructs.Expansion.FFXIV.Client.UI.Agent.AgentHUD;

namespace OmenTools.OmenService.Adapters;

internal sealed unsafe class StatusTooltipAdapter
(
    TooltipHandlerRegistry<Action<StatusTooltipContext>> registry
)
{
    private Hook<ExpandedAgentHUD.Delegates.GetStatusTooltipText>? GetStatusTooltipTextHook;

    public void Init()
    {
        GetStatusTooltipTextHook ??= IGameInteropProvider.Instance().HookFromMemberFunction
        (
            typeof(ExpandedAgentHUD.MemberFunctionPointers),
            nameof(ExpandedAgentHUD.GetStatusTooltipText),
            (ExpandedAgentHUD.Delegates.GetStatusTooltipText)GetStatusTooltipTextDetour
        );
        GetStatusTooltipTextHook.Enable();
    }

    public void Uninit()
    {
        GetStatusTooltipTextHook?.Dispose();
        GetStatusTooltipTextHook = null;
    }

    private CStringPointer GetStatusTooltipTextDetour
    (
        ExpandedAgentHUD* agent,
        Utf8String*       output,
        uint              statusID,
        uint              param
    )
    {
        var originalPointer = GetStatusTooltipTextHook!.Original(agent, output, statusID, param);

        var handlers = registry.Snapshot();
        if (handlers.IsEmpty || statusID == 0 || statusID == uint.MaxValue || !originalPointer.HasValue)
            return originalPointer;

        ReadOnlySeString originalText = new(originalPointer.AsSpan());
        if (originalText.IsEmpty)
            return originalPointer;

        var context = new StatusTooltipContext(statusID, param, originalText);
        foreach (var handler in handlers)
            handler(context);

        if (!context.Text.IsModified)
            return originalPointer;

        var       modified = context.Text.BuildReadOnlySeString();
        using var utf8     = new Utf8String(modified.AsSpan());
        output->Copy(&utf8);
        return output->StringPtr;
    }
}
