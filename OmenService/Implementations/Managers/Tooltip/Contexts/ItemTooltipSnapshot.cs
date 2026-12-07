using Dalamud.Utility;
using FFXIVClientStructs.FFXIV.Client.Enums;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     物品工具提示（ItemDetail）当前展示物品的只读快照。
/// </summary>
/// <param name="ItemID">处理后的物品基础 ID（除任务道具外已剥离 HQ / 收藏品偏移）。</param>
/// <param name="RawItemID">客户端原始物品 ID。</param>
/// <param name="ItemKind">物品品质类型。</param>
/// <param name="DetailKind">物品来源的详情类型。</param>
/// <param name="TypeOrID">客户端传入的物品 ID 或背包类型标识。</param>
/// <param name="SlotIndex">物品在容器或商店中的索引。</param>
/// <param name="BuyQuantity">商店购买预览数量（非商店时为 -1）。</param>
/// <param name="CanBeHQ">当前物品是否可为高品质。</param>
public sealed record ItemTooltipSnapshot
(
    uint       ItemID,
    uint       RawItemID,
    ItemKind   ItemKind,
    DetailKind DetailKind,
    uint       TypeOrID,
    uint       SlotIndex,
    int        BuyQuantity,
    bool       CanBeHQ
);
