using Godot;
using Godot.Collections;

[GlobalClass] public partial class CharacterView : HBoxContainer {
	[Export] private Array<EquipmentView> equipmentViews;
	[Export] private StatsView statsView;
    [Export] private Label requirmentsNotMetLabel;

    public override void _Ready() {
        for (int i = 0; i < equipmentViews.Count; i++) {
            var view = equipmentViews[i];
            int id = i;
            view.Clicked += () => {
                EventBus.Instance.EmitSignal(EventBus.SignalName.ItemUnequipRequest, id);
            };
            EventBus.Instance.ItemEquipPreviewFailed += () => requirmentsNotMetLabel.Show();
            EventBus.Instance.ItemEquipPreviewFinished += () => requirmentsNotMetLabel.Hide();
        }
    }

	public void Feed(Character character, Character? preview = null) {
		Stats stats = GameLogic.GetCharacterTotalStats(character);
        Stats? previewStats = (preview != null) ? GameLogic.GetCharacterTotalStats(preview.Value) : null;
        Stats? diff = (previewStats != null) ? GameLogic.StatsDiff(previewStats.Value, stats) : null;
		statsView.Feed(stats, diff);

		for (int i = 0; i < equipmentViews.Count; i++) {
            Equipment? previewedEquipment = (preview != null) ? preview.Value.equipments[i] : null;
            Equipment? actualEquipment = character.equipments[i];
            Equipment? item = (previewedEquipment != null) ? previewedEquipment : actualEquipment;
            var viewState = EquipmentViewState.Normal;
            if (preview != null) {
                if (previewedEquipment == null && actualEquipment != null) {
                    viewState = EquipmentViewState.Removed;
                } else if (previewedEquipment != null && actualEquipment == null) {
                    viewState = EquipmentViewState.Added;
                }
            }
			equipmentViews[i].Feed(item, viewState);
		}
	}
}
