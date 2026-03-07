using Godot;

[GlobalClass] public partial class EquipmentView : Panel {
	[Signal] public delegate void ClickedEventHandler();

	[Export] private TextureRect textureRect;

	public void Feed(Equipment? equipment, EquipmentViewState state = EquipmentViewState.Normal) {
		EquipmentFixData data = (equipment != null) ? GameLogic.EquipmentGetFixData(equipment.Value) : null;
		Texture2D texture = (data != null) ? data.texture : null;
		textureRect.SetTexture(texture);
		textureRect.Modulate = state switch {
			EquipmentViewState.Normal  => Colors.White,
			EquipmentViewState.Removed => Colors.Red,
			EquipmentViewState.Added   => Colors.Green,
			_ => Colors.White,
		};
	}

	public override void _GuiInput(InputEvent @event) {
		if (@event.IsActionPressed("left_click")) {
			EmitSignal(SignalName.Clicked);
		}
	}
}


public enum EquipmentViewState { Normal, Removed, Added };
