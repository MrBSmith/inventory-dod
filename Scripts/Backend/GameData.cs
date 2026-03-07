using System;
using System.Runtime.CompilerServices;

static class Constants {
	public const int MaxInventorySize = 10;
    public const int FullInventoryFlag = (1 << MaxInventorySize) - 1;
}

public record struct GameData {
	public Character character;
	public Inventory inventory;
}

[InlineArray((int)EquipmentType.Count)]
public struct CharaEquipmentBuffer {
    public Equipment? _elem0;
}

public record struct Character {
	public Stats stats;
    public CharaEquipmentBuffer equipments;
}

[InlineArray(Constants.MaxInventorySize)]
public struct EquipmentBuffer {
    public Equipment? _elem0;
}

public record struct Inventory {
	public EquipmentBuffer items;
    public int filledSlotsFlag;
}

[Flags] public enum DamageType {
	None      = 0,
	Fire      = 1 << 0,
	Poison    = 1 << 1,
	Lightning = 1 << 2,
}

public enum EquipmentType { Armor, Weapon, Helmet, Count };

public record struct Equipment {
	public EquipmentType type;
	public DamageType damageType;
	public Stats stats;
	public Stats requirements;
    // NOTE: This is an id to a piece of data that cannot change at runtime
    // (Here a Godot's resource stored in a singleton GameResources, but you could have your own data structures)
    // You could put any of the data above in it depending on your game rules
    // You could even have every piece of data outside this struct, and then the equipment just becomes an id
    // You have to make a choice of code design everytime you layout some data.
    // Here I just put the data that is supposed to be on the heap outside of my struct
    // so that I can keep my struct being "plain old data",
    // that way I can copy equipments by value, and I can compare them by value
    // We don't want a pointer because it cannot be serialized correctly
    public uint fixDataId;
}

public record struct Stats {
	public int maxHp    = 0;
	public int hp       = 0;
	public int defense  = 0;
	public int strength = 0;

	public Stats() {}
}
