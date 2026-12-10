using System.Text.Json;
using RPG_Assistant.Enums;

namespace RPG_Assistant.Models;

public class Weapon : Item {
    private readonly byte[] _damage;
    private readonly List<DamageType> _damageTypes;
    private readonly byte _marginOfThreat;
    private readonly byte _criticalMultiplier;
    private readonly string _range;

    public Weapon(
        string name, byte space, string description, short price,
        byte[] damage, List<DamageType> damageTypes, byte marginOfThreat, byte criticalMultiplier, string range)
        : base(name, ItemType.Arma, space, description, price) {
        _damage = damage;
        _damageTypes = damageTypes;
        _marginOfThreat = marginOfThreat;
        _criticalMultiplier = criticalMultiplier;
        _range = range;
    }

    public static Weapon CreateFromRaw(string name, JsonElement raw, byte space, string description, short price) {
        byte[] damage = raw.GetProperty("dano").EnumerateArray().Select(d => d.GetByte()).ToArray();
        List<DamageType> damageTypes = raw.GetProperty("tipo de dano").ValueKind == JsonValueKind.Array
            ? raw.GetProperty("tipo de dano").EnumerateArray().Select(d => Enum.Parse<DamageType>(d.GetString()!)).ToList()
            : new List<DamageType>();
        byte marginOfThreat = raw.GetProperty("margem de ameaca").GetByte();
        byte criticalMultiplier = raw.GetProperty("multiplicador de critico").GetByte();
        string range = raw.GetProperty("alcance").GetString()!;

        return new Weapon(name, space, description, price, damage, damageTypes, marginOfThreat, criticalMultiplier, range);
    }

    public byte[] Damage => _damage;
    public List<DamageType> DamageTypes => _damageTypes;
    public byte MarginOfThreat => _marginOfThreat;
    public byte CriticalMultiplier => _criticalMultiplier;
    public string Range => _range;
}