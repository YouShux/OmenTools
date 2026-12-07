using FFXIVClientStructs.FFXIV.Client.Enums;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     技能工具提示（ActionDetail）当前展示技能的只读快照。
/// </summary>
/// <param name="ActionKind">技能详情类型。</param>
/// <param name="ActionID">当前展示的技能 ID（可能已由等级或职业调整）。</param>
/// <param name="OriginalID">调整前的原始技能 ID。</param>
/// <param name="AdjustedID">特殊职业或连击替换后的技能 ID。</param>
/// <param name="IsLovmActionDetail">是否为萌宠之王技能详情。</param>
public sealed record ActionTooltipSnapshot
(
    DetailKind ActionKind,
    uint       ActionID,
    uint       OriginalID,
    uint       AdjustedID,
    bool       IsLovmActionDetail
);
