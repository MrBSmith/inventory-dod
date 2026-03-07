using Godot;
using Godot.Collections;
using System.Linq;

[GlobalClass] public partial class InventoryView : HBoxContainer {
	Array<EquipmentView> slots;

	public override void _Ready() {
		slots = new Array<EquipmentView>(GetChildren().OfType<EquipmentView>());

		for (int i = 0; i < slots.Count(); i++) {
			EquipmentView slot = slots[i];
            int index = i;
            slot.Clicked += () => {
                EventBus.Instance.EmitSignal(EventBus.SignalName.ItemEquipRequest, index);
            };
			slot.MouseEntered += () => {
				EventBus.Instance.EmitSignal(EventBus.SignalName.ItemEquipPreviewRequest, index);
			};
			slot.MouseExited += () => {
				EventBus.Instance.EmitSignal(EventBus.SignalName.ItemEquipPreviewFinished);
			};
		}
	}

	public void Feed(Inventory inventory) {
		for (int i = 0; i < slots.Count; i++) {
			EquipmentView slot = slots[i];
			Equipment? item = i < Constants.MaxInventorySize ? inventory.items[i] : null;
			slot.Feed(item);
		}
	}
}
