using RPG_Assistant.Enums;
using RPG_Assistant.Extensions;
using RPG_Assistant.Models;

namespace RPG_Assistant.Cli;

public static class CharacterCreationFlow {
    public static void Run() {
        // string name = NamePrompt.GetName();

        // ClassType selectedClass = EnumPrompt.Choose<ClassType>("Qual é a sua classe?");
        // RaceType selectedRace = EnumPrompt.Choose<RaceType>("Qual sua raça?");
        // OriginType selectedOrigin = EnumPrompt.Choose<OriginType>("Qual é a sua origem?", StringExtensions.SplitPascalCase);

        // var attributes = AttributePrompt.GetAttributes();

        // Character character = new Character(name, selectedClass, selectedOrigin, selectedRace, attributes);

        // ExpertiseTrainingFlow.TrainObrigatoryExpertises(character);
        // ExpertiseTrainingFlow.TrainOptionalExpertises(character);
        // BenefitsChoiceFlow.TrainOriginBenefits(character);
        
        // Teste inputado
        Character character = new Character("Robson", ClassType.Cavaleiro, OriginType.Acolito, RaceType.Anao, new() {[AttributeType.Forca] = 3, [AttributeType.Destreza] = 2, [AttributeType.Constituicao] = 3, [AttributeType.Inteligencia] = 0, [AttributeType.Sabedoria] = 0, [AttributeType.Carisma] = 0});
        
        WeaponPickingFlow.PickWeapon(character);

        // ShowSummary(character);
    }

    private static void ShowSummary(Character character) {
        Console.Clear();
        Console.WriteLine(character.ToString());

        Console.WriteLine("\nAtributos definidos:");
        foreach (var attr in character.Attributes)
            Console.WriteLine($"{attr.Key}: {attr.Value}");

        Console.WriteLine("\nPerícias treinadas:");
        foreach (var exp in character.TrainedExpertises)
            Console.WriteLine($"{exp}");

        Console.WriteLine("\nPoderes aprendidos:");
        foreach (var exp in character.ChosenPowers)
            Console.WriteLine($"{exp}");
    }

    private static void ShowInventory(Character character) {
        Console.Clear();
        Console.WriteLine("Itens:");
        foreach(Item item in character.Inventory) {
            Console.WriteLine(item.Name);
        }
    }
}