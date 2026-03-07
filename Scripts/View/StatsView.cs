using Godot;
using System;

[GlobalClass] public partial class StatsView : HBoxContainer {
	[Export] private Label maxHpLabel;
	[Export] private Label hpLabel;
	[Export] private Label defenseLabel;
	[Export] private Label strengthLabel;
	[Export] private Label diffMaxHpLabel;
	[Export] private Label diffHpLabel;
	[Export] private Label diffDefenseLabel;
	[Export] private Label diffStrengthLabel;

	public void Feed(Stats? stats, Stats? diff) {
		if (stats == null) {
			Hide();
			return;
		}

		Show();
		maxHpLabel.Text    = $"Max hp: {stats?.maxHp}";
		hpLabel.Text       = $"Hp: {stats?.hp}";
		defenseLabel.Text  = $"Defense: {stats?.defense}";
		strengthLabel.Text = $"Force: {stats?.strength}";

		diffMaxHpLabel.Visible    = (diff != null);
		diffHpLabel.Visible       = (diff != null);
		diffDefenseLabel.Visible  = (diff != null);
		diffStrengthLabel.Visible = (diff != null);

		if (diff == null) {
			return;
		}

		String MaxHpSign = (diff.Value.maxHp >= 0) ? "+" : "-";
		String HpSign    = (diff.Value.hp >= 0) ? "+" : "-";
		String DefSign   = (diff.Value.defense >= 0) ? "+" : "-";
		String StrSign   = (diff.Value.strength >= 0) ? "+" : "-";

		diffMaxHpLabel.Modulate    = (diff.Value.maxHp >= 0) ? Colors.Green : Colors.Red;
		diffHpLabel.Modulate       = (diff.Value.hp >= 0) ? Colors.Green : Colors.Red;
		diffDefenseLabel.Modulate  = (diff.Value.defense >= 0) ? Colors.Green : Colors.Red;
		diffStrengthLabel.Modulate = (diff.Value.strength >= 0) ? Colors.Green : Colors.Red;

		diffMaxHpLabel.Text    = $"{MaxHpSign} {Math.Abs(diff.Value.maxHp)}";
		diffHpLabel.Text       = $"{HpSign} {Math.Abs(diff.Value.hp)}";
		diffDefenseLabel.Text  = $"{DefSign} {Math.Abs(diff.Value.defense)}";
		diffStrengthLabel.Text = $"{StrSign} {Math.Abs(diff.Value.strength)}";
	}
}
