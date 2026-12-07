using Dalamud.Game.Addon.Lifecycle;
using Dalamud.Game.Addon.Lifecycle.AddonArgTypes;
using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;
using InteropGenerator.Runtime;
using Lumina.Text;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Adapters;

internal sealed unsafe class ItemTooltipAdapter
(
    TooltipHandlerRegistry<Action<ItemTooltipContext>>  itemRegistry,
    TooltipHandlerRegistry<Action<ItemTooltipSnapshot>> shownRegistry,
    TooltipHandlerRegistry<Action>                      hiddenRegistry
)
{
    private readonly ItemTooltipLayoutOptions pendingLayoutOptions = new();

    private ItemTooltipSnapshot?  lastSnapshot;
    private TooltipItemGroupFlags lastOriginalFlags;
    private ReadOnlySeString[]?   lastOriginalTexts;

    public void Init()
    {
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreRequestedUpdate,  "ItemDetail", OnPreRequestedUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PostRequestedUpdate, "ItemDetail", OnPostRequestedUpdate);
        IAddonLifecycle.Instance().RegisterListener(AddonEvent.PreHide,             "ItemDetail", OnPreHide);
    }

    public void Uninit()
    {
        IAddonLifecycle.Instance().UnregisterListener(OnPreRequestedUpdate);
        IAddonLifecycle.Instance().UnregisterListener(OnPostRequestedUpdate);
        IAddonLifecycle.Instance().UnregisterListener(OnPreHide);

        pendingLayoutOptions.Clear();
        lastSnapshot      = null;
        lastOriginalTexts = null;
        lastOriginalFlags = TooltipItemGroupFlags.None;
    }

    private void OnPreRequestedUpdate
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        var stringArrayData = AtkStage.Instance()->GetStringArrayData(StringArrayType.ItemDetail);
        var numberArrayData = AtkStage.Instance()->GetNumberArrayData(NumberArrayType.ItemDetail);
        if (stringArrayData == null || numberArrayData == null)
            return;

        var updateMask = numberArrayData->IntArray[3];

        if ((updateMask & UPDATE_MASK_FULL) != 0)
        {
            HandleFullUpdate(numberArrayData, stringArrayData);
            return;
        }

        if ((updateMask & UPDATE_MASK_QUANTITY) != 0)
            HandleQuantityUpdate(stringArrayData);
    }

    private void HandleFullUpdate
    (
        NumberArrayData* numberArrayData,
        StringArrayData* stringArrayData
    )
    {
        var agent    = AgentItemDetail.Instance();
        var snapshot = CreateSnapshot(agent);

        pendingLayoutOptions.Clear();

        foreach (var shownHandler in shownRegistry.Snapshot())
            shownHandler(snapshot);

        var handlers = itemRegistry.Snapshot();

        if (handlers.IsEmpty)
        {
            lastSnapshot      = snapshot;
            lastOriginalTexts = null;
            return;
        }

        var originalFlags = (TooltipItemGroupFlags)numberArrayData->IntArray[5];
        var textArray     = stringArrayData->StringArray;
        var originalTexts = new ReadOnlySeString[STRING_ARRAY_LENGTH];

        for (var i = 0; i < originalTexts.Length; i++)
        {
            if (!IsItemTooltipTextSet(originalFlags, (TooltipItemField)i) || !textArray[i].HasValue)
            {
                originalTexts[i] = new();
                continue;
            }

            originalTexts[i] = new(new CStringPointer(textArray[i].Value).AsSpan());
        }

        lastSnapshot      = snapshot;
        lastOriginalFlags = originalFlags;
        lastOriginalTexts = originalTexts;

        var context = new ItemTooltipContext(snapshot, originalFlags, originalTexts);
        foreach (var handler in handlers)
            handler(context);

        ApplyFullModifications(context, numberArrayData, stringArrayData, originalFlags, originalTexts);

        if (context.LayoutOptions.HasAny)
            pendingLayoutOptions.CopyFrom(context.LayoutOptions);
    }

    private void HandleQuantityUpdate
    (
        StringArrayData* stringArrayData
    )
    {
        if (lastSnapshot == null || lastOriginalTexts == null)
            return;

        var handlers = itemRegistry.Snapshot();
        if (handlers.IsEmpty)
            return;

        var       textArray     = stringArrayData->StringArray;
        const int quantityIndex = (int)TooltipItemField.OwnedCount;
        lastOriginalTexts[quantityIndex] = textArray[quantityIndex].HasValue ?
                                               new(new CStringPointer(textArray[quantityIndex].Value).AsSpan()) :
                                               new();

        var context = new ItemTooltipContext(lastSnapshot, lastOriginalFlags, lastOriginalTexts);
        foreach (var handler in handlers)
            handler(context);

        if (!context.Editors.TryGetValue(TooltipItemField.OwnedCount, out var editor) || !editor.IsModified)
            return;

        using var _ = SeStringBuilder.Rent(out var builder);
        editor.Build(builder);
        stringArrayData->SetValue(quantityIndex, builder.GetViewAsSpan(), suppressUpdates: true);
    }

    private static void ApplyFullModifications
    (
        ItemTooltipContext    context,
        NumberArrayData*      numberArrayData,
        StringArrayData*      stringArrayData,
        TooltipItemGroupFlags originalFlags,
        ReadOnlySeString[]    originalTexts
    )
    {
        var nonEmptyFlags = TooltipItemGroupFlags.None;
        var emptiedFlags  = TooltipItemGroupFlags.None;

        foreach (var (field, editor) in context.Editors)
        {
            if (!editor.IsModified)
                continue;

            var index = (int)field;
            if ((uint)index >= (uint)originalTexts.Length)
                continue;

            using var _ = SeStringBuilder.Rent(out var builder);
            editor.Build(builder);
            var span = builder.GetViewAsSpan();

            stringArrayData->SetValue(index, span, suppressUpdates: true);

            var groupFlag = ResolveItemTooltipGroupFlag(field);
            if (groupFlag == TooltipItemGroupFlags.None)
                continue;

            if (span.Length > 0)
                nonEmptyFlags |= groupFlag;
            else if (!originalTexts[index].IsEmpty)
                emptiedFlags |= groupFlag;
        }

        var finalFlags = originalFlags | nonEmptyFlags;
        finalFlags &= ~(emptiedFlags & ~nonEmptyFlags);

        if ((nonEmptyFlags & LAYOUT_DEPENDENT_GROUPS) != 0 &&
            (finalFlags    & LAYOUT_BRANCH_FLAGS)     == 0)
            finalFlags |= TooltipItemGroupFlags.StandardItemLayout;

        finalFlags |= context.SetGroupFlags;
        finalFlags &= ~context.ClearGroupFlags;

        numberArrayData->IntArray[5] = (int)finalFlags;
    }

    private void OnPostRequestedUpdate
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        if (!pendingLayoutOptions.HasAny || !ItemDetail->IsAddonAndNodesReady())
            return;

        var addon = (AddonItemDetail*)ItemDetail;

        foreach (var field in pendingLayoutOptions.DisabledEllipsisFields)
        {
            var textNode = ResolveTextNode(addon, field);
            if (textNode == null)
                continue;

            textNode->TextFlags &= ~TextFlags.Ellipsis;
        }

        var needsRelayout = false;

        foreach (var (field, maxWidth) in pendingLayoutOptions.MultiLineWrapFields)
        {
            if (ApplyMultiLineWrap(addon, field, maxWidth ?? DEFAULT_TOOLTIP_TEXT_WIDTH))
                needsRelayout = true;
        }

        pendingLayoutOptions.Clear();

        if (!needsRelayout)
            return;

        addon->UpdateGroupPositions
        (
            AtkStage.Instance()->GetNumberArrayData(NumberArrayType.ItemDetail),
            AtkStage.Instance()->GetStringArrayData(StringArrayType.ItemDetail)
        );
    }

    private void OnPreHide
    (
        AddonEvent type,
        AddonArgs  args
    )
    {
        pendingLayoutOptions.Clear();
        lastSnapshot      = null;
        lastOriginalTexts = null;

        foreach (var hiddenHandler in hiddenRegistry.Snapshot())
            hiddenHandler();
    }

    private static bool ApplyMultiLineWrap
    (
        AddonItemDetail* addon,
        TooltipItemField field,
        ushort           maxWidth
    )
    {
        switch (field)
        {
            case TooltipItemField.GearAbilityInfo:
            {
                if (!addon->CraftingAndRepairsGroup->IsVisible())
                    return false;

                var node           = addon->MaterializeText;
                var previousHeight = node->Height;

                ConfigureWrapNode(node, maxWidth);

                ushort width;
                ushort height;
                node->GetTextDrawSize(&width, &height);

                node->SetHeight(height);
                addon->CraftingAndRepairsGroup->SetHeight((ushort)(node->Y + node->Height));
                return height != previousHeight;
            }

            case TooltipItemField.Description:
            {
                if (!addon->DescriptionGroup->IsVisible())
                    return false;

                var node           = addon->DescriptionText;
                var previousHeight = node->Height;

                ConfigureWrapNode(node, maxWidth);

                ushort width;
                ushort height;
                node->GetTextDrawSize(&width, &height);

                node->SetHeight(height);
                addon->DescriptionGroup->SetHeight((ushort)(node->Y + node->Height));
                return height != previousHeight;
            }

            default:
                return false;
        }
    }

    private static void ConfigureWrapNode
    (
        AtkTextNode* node,
        ushort       maxWidth
    )
    {
        node->Width = maxWidth;

        node->TextFlags   |= TextFlags.MultiLine | TextFlags.WordWrap;
        node->LineSpacing =  Math.Max(node->FontSize, MIN_LINE_SPACING);
        node->ApplyTextFlow();
    }

    private static AtkTextNode* ResolveTextNode
    (
        AddonItemDetail* addon,
        TooltipItemField field
    ) =>
        field switch
        {
            TooltipItemField.Name            => addon->ItemNameText,
            TooltipItemField.UICategory      => addon->CategoryText,
            TooltipItemField.Cooldown        => addon->CooldownText,
            TooltipItemField.Description     => addon->DescriptionText,
            TooltipItemField.OwnedCount      => addon->QuantityText,
            TooltipItemField.EffectTitle     => addon->EffectsTitle,
            TooltipItemField.Effect          => addon->EffectsDescription,
            TooltipItemField.SellInfo        => addon->MarketableText,
            TooltipItemField.CrafterName     => addon->CrafterNameText,
            TooltipItemField.ItemLevel       => addon->ItemLevelText,
            TooltipItemField.GearAbilityInfo => addon->MaterializeText,
            TooltipItemField.ShopInfo        => addon->ShopSellingPriceText,
            _                                => null
        };

    private static ItemTooltipSnapshot CreateSnapshot
    (
        AgentItemDetail* agent
    )
    {
        var rawItemID = agent->ItemId;
        var (itemID, itemKind) = ResolveItemInfo(rawItemID);

        return new
        (
            itemID,
            rawItemID,
            itemKind,
            agent->DetailKind,
            agent->TypeOrId,
            agent->Index,
            agent->BuyQuantity,
            agent->ItemCanBeHq
        );
    }

    private static (uint ID, ItemKind Kind) ResolveItemInfo
    (
        uint rawItemID
    ) =>
        rawItemID switch
        {
            > 200_0000 => (rawItemID, ItemKind.EventItem),
            > 100_0000 => (rawItemID % 100_0000, ItemKind.Hq),
            > 50_0000  => (rawItemID % 50_0000, ItemKind.Collectible),
            _          => (rawItemID, ItemKind.Normal)
        };

    private static bool IsItemTooltipTextSet
    (
        TooltipItemGroupFlags flags,
        TooltipItemField      target
    )
    {
        var isStandardLayout = (flags & TooltipItemGroupFlags.StandardItemLayout) != 0;

        return target switch
        {
            TooltipItemField.Name
                or TooltipItemField.GlamourName
                or TooltipItemField.UICategory
                or TooltipItemField.Cooldown
                or TooltipItemField.OwnedCount
                or TooltipItemField.ControlHelp => true,

            TooltipItemField.MainParam0Name
                or TooltipItemField.MainParam1Name
                or TooltipItemField.MainParam2Name
                or TooltipItemField.MainParam0Value
                or TooltipItemField.MainParam1Value
                or TooltipItemField.MainParam2Value
                or TooltipItemField.MainParam0OffsetValue
                or TooltipItemField.MainParam1OffsetValue
                or TooltipItemField.MainParam2OffsetValue => isStandardLayout,

            TooltipItemField.CrafterName => (flags & TooltipItemGroupFlags.CrafterName)      != 0,
            TooltipItemField.Description => (flags & TooltipItemGroupFlags.Description)      != 0,
            TooltipItemField.SellInfo    => (flags & TooltipItemGroupFlags.Marketable)       != 0,
            TooltipItemField.ShopInfo    => (flags & TooltipItemGroupFlags.ShopSellingPrice) != 0,

            TooltipItemField.ClassJobCategory
                or TooltipItemField.ClassJobLevel
                or TooltipItemField.ItemLevel => (flags & TooltipItemGroupFlags.EquipRestriction) != 0,

            TooltipItemField.EffectTitle
                or TooltipItemField.Effect => (flags & TooltipItemGroupFlags.Effects) != 0,

            TooltipItemField.AttachMateriaTitle
                or TooltipItemField.AttachableGearCategory
                or TooltipItemField.AttachableGearContent => (flags & TooltipItemGroupFlags.Fledgling) != 0,

            TooltipItemField.SpecialTitle
                or TooltipItemField.SpecialParam0
                or TooltipItemField.SpecialParam1
                or TooltipItemField.SpecialParam2
                or TooltipItemField.SpecialParam3
                or TooltipItemField.SpecialParam4 => (flags & TooltipItemGroupFlags.Bonuses) != 0,

            TooltipItemField.MateriaTitle
                or TooltipItemField.AttachedMateria0
                or TooltipItemField.AttachedMateria1
                or TooltipItemField.AttachedMateria2
                or TooltipItemField.AttachedMateria3
                or TooltipItemField.AttachedMateria4
                or TooltipItemField.AttachedMateria0Param
                or TooltipItemField.AttachedMateria1Param
                or TooltipItemField.AttachedMateria2Param
                or TooltipItemField.AttachedMateria3Param
                or TooltipItemField.AttachedMateria4Param => (flags & TooltipItemGroupFlags.Materia) != 0,

            TooltipItemField.DurabilityValue
                or TooltipItemField.SpiritbondCategory
                or TooltipItemField.SpiritbondValue
                or TooltipItemField.RepairInfo
                or TooltipItemField.RepairMaterial
                or TooltipItemField.QuickRepairCost
                or TooltipItemField.AttachMateriaInfo
                or TooltipItemField.GearAbilityInfo => (flags &
                                                        (TooltipItemGroupFlags.CraftingAndRepairs |
                                                         TooltipItemGroupFlags.GearBody)) !=
                                                       0,

            _ => false
        };
    }

    private static TooltipItemGroupFlags ResolveItemTooltipGroupFlag
    (
        TooltipItemField target
    ) =>
        target switch
        {
            TooltipItemField.CrafterName => TooltipItemGroupFlags.CrafterName,
            TooltipItemField.Description => TooltipItemGroupFlags.Description,
            TooltipItemField.SellInfo    => TooltipItemGroupFlags.Marketable,
            TooltipItemField.ShopInfo    => TooltipItemGroupFlags.ShopSellingPrice,

            TooltipItemField.ClassJobCategory
                or TooltipItemField.ClassJobLevel
                or TooltipItemField.ItemLevel => TooltipItemGroupFlags.EquipRestriction,

            TooltipItemField.EffectTitle
                or TooltipItemField.Effect => TooltipItemGroupFlags.Effects,

            TooltipItemField.AttachMateriaTitle
                or TooltipItemField.AttachableGearCategory
                or TooltipItemField.AttachableGearContent => TooltipItemGroupFlags.Fledgling,

            TooltipItemField.SpecialTitle
                or TooltipItemField.SpecialParam0
                or TooltipItemField.SpecialParam1
                or TooltipItemField.SpecialParam2
                or TooltipItemField.SpecialParam3
                or TooltipItemField.SpecialParam4 => TooltipItemGroupFlags.Bonuses,

            TooltipItemField.MateriaTitle
                or TooltipItemField.AttachedMateria0
                or TooltipItemField.AttachedMateria1
                or TooltipItemField.AttachedMateria2
                or TooltipItemField.AttachedMateria3
                or TooltipItemField.AttachedMateria4
                or TooltipItemField.AttachedMateria0Param
                or TooltipItemField.AttachedMateria1Param
                or TooltipItemField.AttachedMateria2Param
                or TooltipItemField.AttachedMateria3Param
                or TooltipItemField.AttachedMateria4Param => TooltipItemGroupFlags.Materia,

            TooltipItemField.DurabilityValue
                or TooltipItemField.SpiritbondCategory
                or TooltipItemField.SpiritbondValue
                or TooltipItemField.RepairInfo
                or TooltipItemField.RepairMaterial
                or TooltipItemField.QuickRepairCost
                or TooltipItemField.AttachMateriaInfo
                or TooltipItemField.GearAbilityInfo => TooltipItemGroupFlags.CraftingAndRepairs,

            _ => TooltipItemGroupFlags.None
        };

    #region 常量

    private const int    STRING_ARRAY_LENGTH        = 65;
    private const int    UPDATE_MASK_FULL           = 1 << 0;
    private const int    UPDATE_MASK_QUANTITY       = 1 << 1;
    private const ushort DEFAULT_TOOLTIP_TEXT_WIDTH = 350;
    private const byte   MIN_LINE_SPACING           = 14;

    private const TooltipItemGroupFlags LAYOUT_BRANCH_FLAGS =
        TooltipItemGroupFlags.StandardItemLayout | TooltipItemGroupFlags.GearBody;

    private const TooltipItemGroupFlags LAYOUT_DEPENDENT_GROUPS =
        TooltipItemGroupFlags.Description        |
        TooltipItemGroupFlags.Bonuses            |
        TooltipItemGroupFlags.Effects            |
        TooltipItemGroupFlags.Materia            |
        TooltipItemGroupFlags.Fledgling          |
        TooltipItemGroupFlags.CraftingAndRepairs |
        TooltipItemGroupFlags.EquipRestriction;

    #endregion
}
