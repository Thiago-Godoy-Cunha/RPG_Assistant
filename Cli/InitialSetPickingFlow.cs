using RPG_Assistant.Enums;
using RPG_Assistant.Loading;
using RPG_Assistant.Models;
using RPG_Assistant.Rules;

namespace RPG_Assistant.Cli;

public static class WeaponPickingFlow {
   public static void PickWeapon(Character character) {
      List<ProficiencyType> proficiencyWeapons = new() { ProficiencyType.Simples };
      proficiencyWeapons.AddRange(character.Class.SelectMany(c => c.Proficiency));

      var armasSeparadas = proficiencyWeapons
         .Select( pw => ItemDataLoader.GetRaw("proficiencia", pw)).ToList();

      Console.WriteLine(armasSeparadas.Select(proficiencia => proficiencia.ToString()));
      // Console.WriteLine(armasSeparadas[0][0].GetProperty("nome"));
      }
}