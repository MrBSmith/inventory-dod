using Godot;

[GlobalClass] public partial class Game : Node2D {
	[Export] private View view;
	[Export] private Backend backend;

	public override void _Ready() {
		view.Feed(backend.gameData);

		EventBus.Instance.ItemEquipRequest += (int itemId) => {
			ref GameData data = ref backend.gameData;
			var result = GameLogic.CharacterEquip(ref data.character, ref data.inventory, itemId);
			if (result == GameLogic.EquipmentResult.Success) {
				view.Feed(data);
			}
        };

		EventBus.Instance.ItemUnequipRequest += (int charaSlotId) => {
			ref GameData data = ref backend.gameData;
			GameLogic.CharacterUnequip(ref data.character, ref data.inventory, (EquipmentType)charaSlotId);
			view.Feed(backend.gameData);
		};

		EventBus.Instance.ItemEquipPreviewRequest += (int itemId) => {
            if (backend.gameData.inventory.items[itemId] == null) return;
			GameData preview = backend.gameData;
			var result = GameLogic.CharacterEquip(ref preview.character, ref preview.inventory, itemId);
			if (result == GameLogic.EquipmentResult.Success) {
				view.Feed(backend.gameData, preview);
			} else {
                EventBus.Instance.EmitSignal(EventBus.SignalName.ItemEquipPreviewFailed);
            }
		};

		EventBus.Instance.ItemEquipPreviewFinished += () => view.Feed(backend.gameData);
	}
}
