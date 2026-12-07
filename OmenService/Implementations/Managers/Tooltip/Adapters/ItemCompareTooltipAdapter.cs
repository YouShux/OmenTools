using System.Runtime.InteropServices;
using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using FFXIVClientStructs.FFXIV.Client.System.String;
using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Adapters;

internal sealed unsafe class ItemCompareTooltipAdapter
(
    TooltipHandlerRegistry<Action<ItemCompareTooltipContext>> registry
)
{
    private static readonly TooltipCompareField[] StringFields = Enum.GetValues<TooltipCompareField>();

    private readonly List<nint> allocatedStrings = [];

    public void Init()
    {
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreSetup,    "ItemDetailCompare", OnPreUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostSetup,   "ItemDetailCompare", OnPostUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreRefresh,  "ItemDetailCompare", OnPreUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostRefresh, "ItemDetailCompare", OnPostUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreHide,     "ItemDetailCompare", OnPostUpdate);
    }

    public void Uninit()
    {
        IAddonLifecycle.Instance().UnregisterListener(OnPreUpdate);
        IAddonLifecycle.Instance().UnregisterListener(OnPostUpdate);
        ReleaseAllocatedStrings();
    }

    private void OnPreUpdate
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        ReleaseAllocatedStrings();

        var handlers = registry.Snapshot();
        if (handlers.IsEmpty)
            return;

        uint atkValueCount;
        nint atkValuesAddress;

        switch (args)
        {
            case AddonSetupArgs setupArgs:
                atkValueCount    = setupArgs.AtkValueCount;
                atkValuesAddress = setupArgs.AtkValues;
                break;
            case AddonRefreshArgs refreshArgs:
                atkValueCount    = refreshArgs.AtkValueCount;
                atkValuesAddress = refreshArgs.AtkValues;
                break;
            default:
                return;
        }

        if (atkValuesAddress == nint.Zero || atkValueCount < MIN_COMPARE_ATK_VALUES)
            return;

        var atkValues = (AtkValue*)atkValuesAddress;

        for (var slotIndex = 0; slotIndex < COMPARE_SLOT_COUNT; slotIndex++)
        {
            var slotBase      = slotIndex * COMPARED_ITEM_VALUE_STRIDE;
            var originalTexts = new Dictionary<TooltipCompareField, ReadOnlySeString>();

            foreach (var field in StringFields)
            {
                var value = &atkValues[slotBase + (int)field];
                if (!IsStringValue(value) || !value->String.HasValue)
                    continue;

                originalTexts[field] = new(value->String.AsSpan());
            }

            if (originalTexts.Count == 0)
                continue;

            var context = new ItemCompareTooltipContext((TooltipCompareSlot)slotIndex, originalTexts);
            foreach (var handler in handlers)
                handler(context);

            foreach (var (field, editor) in context.Editors)
            {
                if (!editor.IsModified)
                    continue;

                var modified = editor.BuildReadOnlySeString();
                var buffer   = AllocateNativeString(modified);
                var target   = &atkValues[slotBase + (int)field];
                target->Type   = AtkValueType.String;
                target->String = buffer->StringPtr;
            }
        }
    }

    private void OnPostUpdate
    (
        AddonEvent type,
        AddonArgs  args
    ) =>
        ReleaseAllocatedStrings();

    private Utf8String* AllocateNativeString
    (
        ReadOnlySeString text
    )
    {
        var buffer = (Utf8String*)Marshal.AllocHGlobal(sizeof(Utf8String));
        buffer->Ctor();
        buffer->SetString(text.AsSpan());
        allocatedStrings.Add((nint)buffer);
        return buffer;
    }

    private void ReleaseAllocatedStrings()
    {
        foreach (var address in allocatedStrings)
        {
            var buffer = (Utf8String*)address;
            buffer->Dtor();
            Marshal.FreeHGlobal(address);
        }

        allocatedStrings.Clear();
    }

    private static bool IsStringValue
    (
        AtkValue* value
    ) =>
        value->Type is AtkValueType.String or AtkValueType.ConstString or AtkValueType.ManagedString;

    #region 常量

    private const int COMPARE_SLOT_COUNT         = 4;
    private const int COMPARED_ITEM_VALUE_STRIDE = 86;
    private const int MIN_COMPARE_ATK_VALUES     = COMPARE_SLOT_COUNT * COMPARED_ITEM_VALUE_STRIDE;

    #endregion
}
