using System.Globalization;
using System.Text.Json;
using RPG_Assistant.Config;
using RPG_Assistant.Enums;
using RPG_Assistant.Extensions;

namespace RPG_Assistant.Loading;

public static class ItemDataLoader {
    private static List<JsonElement> ReadItems() {
        string json = File.ReadAllText(DataPaths.Items);
        using JsonDocument doc = JsonDocument.Parse(json);
        return doc.RootElement.EnumerateArray().Select(item => item.Clone()).ToList();
    }

    public static List<JsonElement> GetRaw(string property, object value) {
        return ReadItems()
            .Where(item => item.TryGetProperty(property, out JsonElement prop) && Matches(prop, value))
            .ToList();
    }
    private static bool Matches(JsonElement prop, object value) {
        string text = Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        return prop.ValueKind switch {
            JsonValueKind.String => prop.GetString()!.ToEnumKey() == text.ToEnumKey(),
            JsonValueKind.Number => decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal n)
                                    && prop.GetDecimal() == n,
            JsonValueKind.True or JsonValueKind.False => bool.TryParse(text, out bool b) && prop.GetBoolean() == b,
            JsonValueKind.Array => prop.EnumerateArray().Any(element => Matches(element, value)),
            _ => false
        };
    }
}