using FFXIVClientStructs.FFXIV.Component.GUI;
using Lumina.Text.ReadOnly;
using OmenTools.OmenService.Core;

namespace OmenTools.OmenService.Contexts;

/// <summary>
///     纯文本悬浮提示（Tooltip）编辑上下文。
/// </summary>
public sealed unsafe class TextTooltipContext
{
    internal TextTooltipContext
    (
        ushort           parentAddonID,
        string           parentAddonName,
        AtkResNode*      targetNode,
        uint             atkArrayType,
        ReadOnlySeString originalText
    )
    {
        ParentAddonID   = parentAddonID;
        ParentAddonName = parentAddonName;
        TargetNode      = targetNode;
        AtkArrayType    = atkArrayType;
        Text            = new(originalText);
    }

    /// <summary>
    ///     获取触发提示的宿主 Addon ID。
    /// </summary>
    public ushort ParentAddonID { get; }

    /// <summary>
    ///     获取触发提示的宿主 Addon 名称。
    /// </summary>
    public string ParentAddonName { get; }

    /// <summary>
    ///     获取触发提示的目标 UI 节点指针。
    /// </summary>
    public AtkResNode* TargetNode { get; }

    /// <summary>
    ///     获取提示关联的数组订阅类型。
    /// </summary>
    public uint AtkArrayType { get; }

    /// <summary>
    ///     获取悬浮提示文本编辑器。
    /// </summary>
    public TooltipFieldEditor Text { get; }
}
