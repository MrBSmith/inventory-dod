using Godot;

[GlobalClass] public partial class View : Control {
	[Export] private CharacterView characterView;
	[Export] private InventoryView inventoryView;

	public void Feed(GameData gameData, GameData? preview = null) {
        Character? charaPreview = (preview == null) ? null : preview.Value.character;
		characterView.Feed(gameData.character, charaPreview);
		inventoryView.Feed(gameData.inventory);
	}
}
