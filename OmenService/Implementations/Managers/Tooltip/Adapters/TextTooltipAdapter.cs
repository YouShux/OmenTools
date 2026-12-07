using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Adapters;

internal sealed unsafe class TextTooltipAdapter
(
    TooltipHandlerRegistry<Action<TextTooltipContext>> registry
)
{
    private delegate void ShowTooltipDelegate
    (
        AtkTooltipManager*                manager,
        AtkTooltipType                    type,
        ushort                            parentID,
        AtkResNode*                       targetNode,
        AtkTooltipManager.AtkTooltipArgs* tooltipArgs,
        nint                              unkDelegate,
        byte                              unk7,
        byte                              unk8
    );
    private Hook<ShowTooltipDelegate>? ShowTooltipHook;

    public void Init()
    {
        ShowTooltipHook ??= IGameInteropProvider.Instance().HookFromAddress<ShowTooltipDelegate>
        (
            AtkTooltipManager.Addresses.ShowTooltip.Value,
            ShowTooltipDetour
        );
        ShowTooltipHook.Enable();
    }

    public void Uninit()
    {
        ShowTooltipHook?.Dispose();
        ShowTooltipHook = null;
    }

    private void ShowTooltipDetour
    (
        AtkTooltipManager*                manager,
        AtkTooltipType                    type,
        ushort                            parentID,
        AtkResNode*                       targetNode,
        AtkTooltipManager.AtkTooltipArgs* tooltipArgs,
        nint                              unkDelegate,
        byte                              unk7,
        byte                              unk8
    )
    {
        var handlers = registry.Snapshot();

        if (handlers.IsEmpty                   ||
            type        != AtkTooltipType.Text ||
            tooltipArgs == null                ||
            !tooltipArgs->TextArgs.Text.HasValue)
        {
            ShowTooltipHook!.Original(manager, type, parentID, targetNode, tooltipArgs, unkDelegate, unk7, unk8);
            return;
        }

        var parentAddon = AtkStage.Instance()->RaptureAtkUnitManager->GetAddonById(parentID);
        var parentAddonName = parentAddon != null ?
                                  parentAddon->NameString :
                                  string.Empty;

        ReadOnlySeString originalText = new(tooltipArgs->TextArgs.Text.AsSpan());
        var context = new TextTooltipContext
        (
            parentID,
            parentAddonName,
            targetNode,
            tooltipArgs->TextArgs.AtkArrayType,
            originalText
        );

        foreach (var handler in handlers)
            handler(context);

        if (!context.Text.IsModified)
        {
            ShowTooltipHook!.Original(manager, type, parentID, targetNode, tooltipArgs, unkDelegate, unk7, unk8);
            return;
        }

        var       modified = context.Text.BuildReadOnlySeString();
        using var utf8     = new Utf8String(modified.AsSpan());

        var copiedArgs = *tooltipArgs;
        copiedArgs.TextArgs.Text = utf8.StringPtr;

        ShowTooltipHook!.Original(manager, type, parentID, targetNode, &copiedArgs, unkDelegate, unk7, unk8);
    }
}
