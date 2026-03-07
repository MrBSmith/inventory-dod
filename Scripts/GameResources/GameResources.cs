using Godot;
using Godot.Collections;

[GlobalClass] public partial class GameResources : Node {
	public static GameResources Instance;
	[Export] public Array<EquipmentFixData> equipmentFixDatas;

	public override void _Ready() {
		Instance = this;
	}
}
