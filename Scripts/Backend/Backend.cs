using Godot;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

[GlobalClass] public partial class Backend : Node {
	public GameData gameData;

	private const string DataJsonFilePath = "res://Data/Data.json";

	public override void _Ready() {
		gameData = LoadGameData(DataJsonFilePath);
	}

	private GameData LoadGameData(string path) {
		if (!FileAccess.FileExists(path)){
			GD.PushError($"File not found at {path}");
			return new GameData();
		}
		using var file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
		string jsonString = file.GetAsText();
		var options = new JsonSerializerOptions {
			IncludeFields = true,
			Converters = {
				new JsonStringEnumConverter(),
				new InlineArrayConverter<EquipmentBuffer, Equipment?>(Constants.MaxInventorySize),
				new InlineArrayConverter<CharaEquipmentBuffer, Equipment?>((int)EquipmentType.Count),
			},
			PropertyNameCaseInsensitive = true,
			AllowTrailingCommas = true,
		};
		GameData data = JsonSerializer.Deserialize<GameData>(jsonString, options);
        GameLogic.InventoryInitFlag(ref data.inventory);
        return data;
	}
}


// NOTE: We need to add this to be able to parse the JSON, to parse InlineArray structs
// because C# proper fixed arrays that are not on the heap...
public class InlineArrayConverter<TBuffer, TElement> : JsonConverter<TBuffer> {
	private readonly int _size;

	public InlineArrayConverter(int size) => _size = size;

	public override TBuffer Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) {
		TBuffer buffer = default!;
		Span<TElement> span = MemoryMarshal.CreateSpan(ref Unsafe.As<TBuffer, TElement>(ref buffer), _size);
		
		int i = 0;
		if (reader.TokenType != JsonTokenType.StartArray) throw new JsonException();
		while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
		{
			if (i < _size) span[i] = JsonSerializer.Deserialize<TElement>(ref reader, options)!;
			i++;
		}
		return buffer;
	}

	public override void Write(Utf8JsonWriter writer, TBuffer value, JsonSerializerOptions options) {
		writer.WriteStartArray();
		ReadOnlySpan<TElement> span = MemoryMarshal.CreateReadOnlySpan(ref Unsafe.As<TBuffer, TElement>(ref Unsafe.AsRef(ref value)), _size);
		foreach (var element in span)
		{
			JsonSerializer.Serialize(writer, element, options);
		}
		writer.WriteEndArray();
	}
}
