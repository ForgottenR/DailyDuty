using DailyDuty.Classes;
using DailyDuty.Enums;
using DailyDuty.Features.TodoOverlay;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Component.GUI;
using KamiToolKit.Nodes;

namespace DailyDuty.CustomNodes;

public unsafe class TodoListEntryNode : TextNode {
    public required LoadedModule LoadedModule { get; init; }
    public required ModuleBase Module { get; init; }
    public required TodoPanelConfig Config { get; init; }

    public override bool IsVisible {
        get => base.IsVisible;
        set {
            if (base.IsVisible == value) return;

            base.IsVisible = value;

            if (value) AddNodeFlags(NodeFlags.HasCollision);
            else RemoveNodeFlags(NodeFlags.HasCollision);

            var parentAddon = RaptureAtkUnitManager.Instance()->GetAddonByNode((AtkResNode*)Node);
            if (parentAddon is not null) parentAddon->UpdateCollisionNodeList(false);
        }
    }

    public TodoListEntryNode()
        => AddEvent(AtkEventType.MouseClick, OnMouseClick);

    private void OnMouseClick()
        => PayloadController.InvokePayload(Module.Tooltip?.ClickAction ?? PayloadId.Unset);
}
