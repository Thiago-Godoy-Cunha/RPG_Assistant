using RPG_Assistant.Config;
using RPG_Assistant.Enums;
using RPG_Assistant.Loading;
using System.Text.Json;
namespace RPG_Assistant.Models;

public class Origin {
    private OriginType _name;
    private string _description;
    private string[] _items;
    private Dictionary<string, List<string>> _benefits;

    public Origin(OriginType name) {
        var raw = OriginDataLoader.GetRaw(name);
        _name = name;
        _description = raw.GetProperty("descricao").GetString() ?? string.Empty;

        var itemsList = new List<string>();
        if (raw.GetProperty("nome").GetString() == "Amnesico") {
            itemsList.Add(raw.GetProperty("itens").GetString() ?? string.Empty);
        }
        else {
            foreach (string item in (raw.GetProperty("itens").GetString() ?? string.Empty).Split(',')) {
                itemsList.Add(item.Trim());
            }
        }
        _items = itemsList.ToArray();

        var benefitsList = raw.GetProperty("beneficios").EnumerateArray()
            .Where(b => b.GetProperty("tipo").GetString() == "lista")
            .ToList();
        _benefits = new() {
            ["pericias"] = benefitsList.SelectMany(b => b.GetProperty("pericias").Deserialize<List<string>>()!).ToList(),
            ["poderes"] = benefitsList.SelectMany(b => b.GetProperty("poderes").Deserialize<List<string>>()!).ToList()
        };
    }

    public OriginType Name {
        get => _name;
    }
    public string Description {
        get => _description;
    }
    public string[] Items {
        get => _items;
    }
    public Dictionary<string, List<string>> Benefits {
        get => _benefits;
    }
    public List<string> Expertises {
        get => _benefits["pericias"];
    }
    public List<string> Powers {
        get => _benefits["poderes"];
    }
}