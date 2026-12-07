using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;
using InteropGenerator.Runtime;
using Lumina.Text;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Adapters;

internal sealed unsafe class ActionTooltipAdapter
(
    TooltipHandlerRegistry<Action<ActionTooltipContext>>  actionRegistry,
    TooltipHandlerRegistry<Action<ActionTooltipSnapshot>> shownRegistry,
    TooltipHandlerRegistry<Action>                        hiddenRegistry
)
{
    public void Init()
    {
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreRequestedUpdate, "ActionDetail", OnPreRequestedUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreHide,            "ActionDetail", OnPreHide);
    }

    public void Uninit()
    {
        IAddonLifecycle.Instance().UnregisterListener(OnPreRequestedUpdate);
        IAddonLifecycle.Instance().UnregisterListener(OnPreHide);
    }

    private void OnPreRequestedUpdate
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        var numberArrayData = AtkStage.Instance()->GetNumberArrayData(NumberArrayType.ActionDetail);
        var stringArrayData = AtkStage.Instance()->GetStringArrayData(StringArrayType.ActionDetail);
        if (numberArrayData == null || stringArrayData == null)
            return;

        if ((numberArrayData->IntArray[7] & UPDATE_MASK_FULL) == 0)
            return;

        var agent = AgentActionDetail.Instance();
        var snapshot = new ActionTooltipSnapshot
        (
            agent->ActionKind,
            agent->ActionId,
            agent->OriginalId,
            agent->AdjustedId,
            agent->IsLovmActionDetail
        );

        foreach (var shownHandler in shownRegistry.Snapshot())
            shownHandler(snapshot);

        var handlers = actionRegistry.Snapshot();
        if (handlers.IsEmpty)
            return;

        var textArray     = stringArrayData->StringArray;
        var originalTexts = new ReadOnlySeString[STRING_ARRAY_LENGTH];

        for (var i = 0; i < originalTexts.Length; i++)
        {
            originalTexts[i] = textArray[i].HasValue ?
                                   new(new CStringPointer(textArray[i].Value).AsSpan()) :
                                   new();
        }

        var context = new ActionTooltipContext(snapshot, originalTexts);
        foreach (var handler in handlers)
            handler(context);

        foreach (var (field, editor) in context.Editors)
        {
            if (!editor.IsModified)
                continue;

            var index = (int)field;
            if ((uint)index >= (uint)originalTexts.Length)
                continue;

            using var _ = SeStringBuilder.Rent(out var builder);
            editor.Build(builder);
            stringArrayData->SetValue(index, builder.GetViewAsSpan(), suppressUpdates: true);
        }
    }

    private void OnPreHide
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        foreach (var hiddenHandler in hiddenRegistry.Snapshot())
            hiddenHandler();
    }

    #region 常量

    private const int STRING_ARRAY_LENGTH = 16;
    private const int UPDATE_MASK_FULL    = 1 << 0;

    #endregion
}
