using RPG_Assistant.Config;
using RPG_Assistant.Enums;
using RPG_Assistant.Extensions;
using RPG_Assistant.Loading;
using System.Text.Json;
namespace RPG_Assistant.Models;
public class Class {
    private ClassType _name;
    private byte _level;
    private byte _initialHp;
    private byte _hpPerLevel;
    private byte _manaPerLevel;
    private List<ProficiencyType> _proficiency;

    //private List<ClassPower> AvailablePowers;
    //private Dictionary<byte, SpellCircle>? SpellCircleProgression;

    public Class(ClassType name) {
        var raw = ClassDataLoader.GetRaw(name);        
        _name = name;
        _level = 1;
        _initialHp = raw.GetProperty("InitialHp").GetByte();
        _hpPerLevel = raw.GetProperty("HpPerLevel").GetByte();
        _manaPerLevel = raw.GetProperty("ManaPerLevel").GetByte();
        _proficiency = raw.GetProperty("Proficiency").EnumerateArray().Select(p => p.GetString()!.ToEnum<ProficiencyType>()).ToList();
    }
    public byte UpgradeClass() {
        return _level += 1;
    }
    public ClassType Name {
        get => _name;
    }
    public byte InitialHp {
        get => _initialHp;
    }
    public byte HpPerLevel {
        get => _hpPerLevel;
    }
    public byte ManaPerLevel {
        get => _manaPerLevel;
    }
    public byte Level { 
        get => _level; 
    }
    public List<ProficiencyType> Proficiency {
        get => _proficiency;
    }
}