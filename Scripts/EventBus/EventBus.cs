using Godot;

public partial class EventBus : Node {
	public static EventBus Instance;

    [Signal] public delegate void ItemEquipRequestEventHandler(int charaSlotId);
    [Signal] public delegate void ItemEquipPreviewFailedEventHandler();
    [Signal] public delegate void ItemUnequipRequestEventHandler(int charaSlotId);
    [Signal] public delegate void ItemEquipPreviewRequestEventHandler(int itemId);
    [Signal] public delegate void ItemEquipPreviewFinishedEventHandler();

	public override void _EnterTree() {
		Instance = this;
	}
}
