using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using OmenTools.Dalamud;
using OmenTools.OmenService.Abstractions;
using OmenTools.OmenService.Adapters;
using OmenTools.OmenService.Contexts;
using OmenTools.OmenService.Core;
using ExpandedAgentActionDetail = FFXIVClientStructs.Expansion.FFXIV.Client.UI.Agent.AgentActionDetail;

namespace OmenTools.OmenService;

/// <summary>
///     统一管理游戏内物品、技能、状态、纯文本及装备对比工具提示的生命周期与内容扩展。
/// </summary>
public unsafe class TooltipManager : OmenServiceBase<TooltipManager>
{
    private readonly TooltipHandlerRegistry<Action<ItemTooltipContext>>        itemRegistry         = new();
    private readonly TooltipHandlerRegistry<Action<ItemTooltipSnapshot>>       itemShownRegistry    = new();
    private readonly TooltipHandlerRegistry<Action>                            itemHiddenRegistry   = new();
    private readonly TooltipHandlerRegistry<Action<ActionTooltipContext>>      actionRegistry       = new();
    private readonly TooltipHandlerRegistry<Action<ActionTooltipSnapshot>>     actionShownRegistry  = new();
    private readonly TooltipHandlerRegistry<Action>                            actionHiddenRegistry = new();
    private readonly TooltipHandlerRegistry<Action<StatusTooltipContext>>      statusRegistry       = new();
    private readonly TooltipHandlerRegistry<Action<TextTooltipContext>>        textRegistry         = new();
    private readonly TooltipHandlerRegistry<Action<ItemCompareTooltipContext>> itemCompareRegistry  = new();

    private ItemTooltipAdapter        itemAdapter        = null!;
    private ActionTooltipAdapter      actionAdapter      = null!;
    private StatusTooltipAdapter      statusAdapter      = null!;
    private TextTooltipAdapter        textAdapter        = null!;
    private ItemCompareTooltipAdapter itemCompareAdapter = null!;

    #region 主动刷新

    /// <summary>
    ///     触发一次物品工具提示界面（ItemDetail）重新生成。
    /// </summary>
    public void TriggerItemDetailUpdate() =>
        IFramework.Instance().RunOnFrameworkThread
        (() =>
            {
                if (!ItemDetail->IsAddonAndNodesReady())
                    return;

                AgentItemDetail.Instance()->IsDirty = true;
                DLog.Verbose($"{nameof(TooltipManager)}: 触发更新物品工具提示界面");
            }
        );

    /// <summary>
    ///     触发一次技能工具提示界面（ActionDetail）重新生成。
    /// </summary>
    public void TriggerActionDetailUpdate() =>
        IFramework.Instance().RunOnFrameworkThread
        (() =>
            {
                if (!ActionDetail->IsAddonAndNodesReady())
                    return;

                var agent = (ExpandedAgentActionDetail*)AgentActionDetail.Instance();
                if (agent == null)
                    return;

                agent->IsDirty = true;
                DLog.Verbose($"{nameof(TooltipManager)}: 触发更新技能工具提示界面");
            }
        );

    #endregion

    #region 内容管道注册

    /// <summary>
    ///     注册物品工具提示（ItemDetail）内容处理器。
    /// </summary>
    /// <param name="handler">处理物品工具提示上下文的回调。</param>
    /// <param name="priority">执行优先级，数值越小越先执行。</param>
    public void RegItem
    (
        Action<ItemTooltipContext> handler,
        int                        priority = TooltipPriority.NORMAL
    ) =>
        itemRegistry.Register(handler, priority);

    /// <summary>
    ///     注销物品工具提示（ItemDetail）内容处理器。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregItem
    (
        Action<ItemTooltipContext> handler
    ) =>
        itemRegistry.Unregister(handler);

    /// <summary>
    ///     注册技能工具提示（ActionDetail）内容处理器。
    /// </summary>
    /// <param name="handler">处理技能工具提示上下文的回调。</param>
    /// <param name="priority">执行优先级，数值越小越先执行。</param>
    public void RegAction
    (
        Action<ActionTooltipContext> handler,
        int                          priority = TooltipPriority.NORMAL
    ) =>
        actionRegistry.Register(handler, priority);

    /// <summary>
    ///     注销技能工具提示（ActionDetail）内容处理器。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregAction
    (
        Action<ActionTooltipContext> handler
    ) =>
        actionRegistry.Unregister(handler);

    /// <summary>
    ///     注册状态效果工具提示内容处理器。
    /// </summary>
    /// <param name="handler">处理状态效果工具提示上下文的回调。</param>
    /// <param name="priority">执行优先级，数值越小越先执行。</param>
    public void RegStatus
    (
        Action<StatusTooltipContext> handler,
        int                          priority = TooltipPriority.NORMAL
    ) =>
        statusRegistry.Register(handler, priority);

    /// <summary>
    ///     注销状态效果工具提示内容处理器。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregStatus
    (
        Action<StatusTooltipContext> handler
    ) =>
        statusRegistry.Unregister(handler);

    /// <summary>
    ///     注册纯文本悬浮提示（Tooltip）内容处理器。
    /// </summary>
    /// <param name="handler">处理纯文本悬浮提示上下文的回调。</param>
    /// <param name="priority">执行优先级，数值越小越先执行。</param>
    public void RegText
    (
        Action<TextTooltipContext> handler,
        int                        priority = TooltipPriority.NORMAL
    ) =>
        textRegistry.Register(handler, priority);

    /// <summary>
    ///     注销纯文本悬浮提示（Tooltip）内容处理器。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregText
    (
        Action<TextTooltipContext> handler
    ) =>
        textRegistry.Unregister(handler);

    /// <summary>
    ///     注册装备对比工具提示（ItemDetailCompare）内容处理器。
    /// </summary>
    /// <param name="handler">处理装备对比工具提示上下文的回调。</param>
    /// <param name="priority">执行优先级，数值越小越先执行。</param>
    public void RegItemCompare
    (
        Action<ItemCompareTooltipContext> handler,
        int                               priority = TooltipPriority.NORMAL
    ) =>
        itemCompareRegistry.Register(handler, priority);

    /// <summary>
    ///     注销装备对比工具提示（ItemDetailCompare）内容处理器。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregItemCompare
    (
        Action<ItemCompareTooltipContext> handler
    ) =>
        itemCompareRegistry.Unregister(handler);

    #endregion

    #region 生命周期事件注册

    /// <summary>
    ///     注册物品工具提示显示或切换物品时的观测回调。
    /// </summary>
    /// <param name="handler">接收当前物品快照的回调。</param>
    public void RegItemShown
    (
        Action<ItemTooltipSnapshot> handler
    ) =>
        itemShownRegistry.Register(handler);

    /// <summary>
    ///     注销物品工具提示显示观测回调。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregItemShown
    (
        Action<ItemTooltipSnapshot> handler
    ) =>
        itemShownRegistry.Unregister(handler);

    /// <summary>
    ///     注册物品工具提示隐藏时的观测回调。
    /// </summary>
    /// <param name="handler">隐藏时触发的回调。</param>
    public void RegItemHidden
    (
        Action handler
    ) =>
        itemHiddenRegistry.Register(handler);

    /// <summary>
    ///     注销物品工具提示隐藏观测回调。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregItemHidden
    (
        Action handler
    ) =>
        itemHiddenRegistry.Unregister(handler);

    /// <summary>
    ///     注册技能工具提示显示或切换技能时的观测回调。
    /// </summary>
    /// <param name="handler">接收当前技能快照的回调。</param>
    public void RegActionShown
    (
        Action<ActionTooltipSnapshot> handler
    ) =>
        actionShownRegistry.Register(handler);

    /// <summary>
    ///     注销技能工具提示显示观测回调。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregActionShown
    (
        Action<ActionTooltipSnapshot> handler
    ) =>
        actionShownRegistry.Unregister(handler);

    /// <summary>
    ///     注册技能工具提示隐藏时的观测回调。
    /// </summary>
    /// <param name="handler">隐藏时触发的回调。</param>
    public void RegActionHidden
    (
        Action handler
    ) =>
        actionHiddenRegistry.Register(handler);

    /// <summary>
    ///     注销技能工具提示隐藏观测回调。
    /// </summary>
    /// <param name="handler">先前注册的回调。</param>
    public void UnregActionHidden
    (
        Action handler
    ) =>
        actionHiddenRegistry.Unregister(handler);

    #endregion

    protected override void Init()
    {
        itemAdapter        = new(itemRegistry, itemShownRegistry, itemHiddenRegistry);
        actionAdapter      = new(actionRegistry, actionShownRegistry, actionHiddenRegistry);
        statusAdapter      = new(statusRegistry);
        textAdapter        = new(textRegistry);
        itemCompareAdapter = new(itemCompareRegistry);

        itemAdapter.Init();
        actionAdapter.Init();
        statusAdapter.Init();
        textAdapter.Init();
        itemCompareAdapter.Init();
    }

    protected override void Uninit()
    {
        itemAdapter.Uninit();
        actionAdapter.Uninit();
        statusAdapter.Uninit();
        textAdapter.Uninit();
        itemCompareAdapter.Uninit();

        itemRegistry.Clear();
        itemShownRegistry.Clear();
        itemHiddenRegistry.Clear();
        actionRegistry.Clear();
        actionShownRegistry.Clear();
        actionHiddenRegistry.Clear();
        statusRegistry.Clear();
        textRegistry.Clear();
        itemCompareRegistry.Clear();
    }
}
