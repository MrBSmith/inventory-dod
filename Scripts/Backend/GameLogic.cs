using System.Linq;
using System.Numerics;

public static class GameLogic {
	static public Stats AddStats(Stats a, Stats b) {
		return new Stats {
			maxHp    = a.maxHp + b.maxHp,
			hp       = a.hp + b.hp,
			defense  = a.defense + b.defense,
			strength = a.strength + b.strength,
		};
	}

	static public Stats StatsDiff(Stats a, Stats b) {
		return new Stats {
			maxHp    = a.maxHp - b.maxHp,
			hp       = a.hp - b.hp,
			defense  = a.defense - b.defense,
			strength = a.strength - b.strength,
		};
	}

	static public bool AreRequirementsMet(Stats stats, Stats requirments) {
		return (
			stats.hp >= requirments.hp &&
			stats.maxHp >= requirments.maxHp &&
			stats.defense >= requirments.defense &&
			stats.strength >= requirments.strength
		);
	}

	static public ref Equipment? CharacterGetEquipmentSlot(ref Character chara, EquipmentType type) {
		return ref chara.equipments[(int)type];
	}

	static public EquipmentFixData EquipmentGetFixData(Equipment equipment) {
		int id = (int)equipment.fixDataId;
		return GameResources.Instance.equipmentFixDatas.ElementAtOrDefault(id);
	}

	public enum EquipmentResult { Success, RequirmentsNotMet, InventoryTooFull, NoEquipment };

	// Try to equip the given item on the actor. Returns wether or not the operation was possible
	static public EquipmentResult CharacterEquip(ref Character chara, ref Inventory inv, int invSlotId) {
		var currentStats = GetCharacterTotalStats(chara);
		Equipment? invSlot = inv.items[invSlotId];
		if (invSlot == null) return EquipmentResult.NoEquipment;
		Equipment equipment = invSlot.Value;

		if (!AreRequirementsMet(currentStats, equipment.requirements)) {
			return EquipmentResult.RequirmentsNotMet;
		}

		Character charaCopy = chara;
		Inventory invCopy = inv;
		InventoryRemoveItem(ref invCopy, invSlotId);

		ref Equipment? slot = ref CharacterGetEquipmentSlot(ref charaCopy, equipment.type);
		Equipment? previousEquipment = slot;

		if (previousEquipment == null || InventoryAddItem(ref invCopy, slot.Value)) {
			slot = equipment;
		} else {
			return EquipmentResult.InventoryTooFull;
		}

		// Check all the equipments until every requirements is met
		while (true) {
			bool removedEquipment = false;
			for (int i = 0; i < (int)EquipmentType.Count; i++) {
				Stats stats = GetCharacterTotalStats(charaCopy);
				ref Equipment? currentSlot = ref charaCopy.equipments[i];
				if (currentSlot == null) continue;
				Equipment item = currentSlot.Value;

				if (!AreRequirementsMet(stats, item.requirements)) {
					var result = CharacterUnequip(ref charaCopy, ref invCopy, (EquipmentType)i);
					if (result != EquipmentResult.Success) return result;
					removedEquipment = true;
				}
			}
			if (!removedEquipment) break;
		}

		chara = charaCopy;
		inv = invCopy;
		return EquipmentResult.Success;
	}

	static public EquipmentResult CharacterUnequip(ref Character chara, ref Inventory inv, EquipmentType type) {
		ref Equipment? slot = ref CharacterGetEquipmentSlot(ref chara, type);
		if (slot == null) return EquipmentResult.NoEquipment;
		if (InventoryAddItem(ref inv, slot.Value)) {
			slot = null;
			return EquipmentResult.Success;
		} else {
			return EquipmentResult.InventoryTooFull;
		}
	}

	static public Stats GetCharacterTotalStats(Character character) {
		Stats result = character.stats;
		for (int i = 0; i < (int)EquipmentType.Count; i++) {
			Equipment? e = character.equipments[i];
			if (e == null) continue;
			result = AddStats(result, e.Value.stats);
		}
		return result;
	}

	// NOTE: I used a bitflag here to handle the access to the inventory to show you a nice optimization trick
	// It might not be worth it in your case to do that, a simple loop over the slot and a null check works just fine
	// This is just to show you the kind of stuff you can do when you start thinking in terms of data rather than objects
	// This little trick transform our O(N) operation in a tiny constant time operation (1~5 CPU cycles)

	// Return true in case of success, false if the inventory is too full
	static public bool InventoryAddItem(ref Inventory inv, Equipment item) {
		int? slotId = InventoryGetFirstEmptySlotId(inv);
		if (slotId == null) return false;
		int id = (int)slotId.Value;
		ref Equipment? slot = ref inv.items[id];
		slot = item;
		inv.filledSlotsFlag |= 1 << id;
		return true;
	}

	static public Equipment? InventoryRemoveItem(ref Inventory inv, int slotId) {
		if (slotId >= Constants.MaxInventorySize) return null;
		inv.filledSlotsFlag &= ~(1 << slotId); // Set the bit corresponding to my slot back to 0
		ref Equipment? slot = ref inv.items[slotId];
		Equipment? item = slot;
		slot = null;
		return item;
	}

	static private int? InventoryGetFirstEmptySlotId(Inventory inv) {
		int freeSlots = ~inv.filledSlotsFlag; // Invert the bits, now free = 1, used = 0
		if (freeSlots == Constants.FullInventoryFlag) return null; // If the inventory is full, return null
		return BitOperations.TrailingZeroCount(freeSlots); // Get the first 1 bit by counting the number of 0 before
	}

	// Deduce the value of the flag from the items in the inventory
	static public void InventoryInitFlag(ref Inventory inv) {
		inv.filledSlotsFlag = 0;
		for (int i = 0; i < Constants.MaxInventorySize; i++) {
			Equipment? item = inv.items[i];
			if (item != null) {
				inv.filledSlotsFlag |= 1 << i;
			}
		}
	}
}
