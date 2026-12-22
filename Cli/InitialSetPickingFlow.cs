using RPG_Assistant.Enums;
using RPG_Assistant.Loading;
using RPG_Assistant.Models;
using RPG_Assistant.Rules;
using System.Text.Json;

namespace RPG_Assistant.Cli;

public static class WeaponPickingFlow {
   public static void PickWeapon(Character character) {
      List<ProficiencyType> proficiencyWeapons = new() { ProficiencyType.Simples };
      proficiencyWeapons.AddRange(character.Class.SelectMany(c => c.Proficiency));

      List<List<JsonElement>> armasSeparadas = proficiencyWeapons.Select(pw => ItemDataLoader.GetRaw("proficiencia", pw)).ToList();

      Dictionary<string, List<string>> opcoes = armasSeparadas
         .SelectMany(lista => lista)
         .GroupBy(a => $"{a.GetProperty("tipo")} {a.GetProperty("proficiencia")}")
         .ToDictionary(g => g.Key, g => g.Select(a => a.GetProperty("nome").GetString()!).Distinct().ToList());

      // foreach (var (chave, nomes) in opcoes)
      //    Console.WriteLine($"{chave}:\n  {string.Join("\n  ", nomes)}");
      MultiSelectPrompt.ChooseColumns("Teste", opcoes, 5);
   }

   private static void PrintColumns(Dictionary<string, List<JsonElement>> columns) {
      List<List<string>> table = columns
         .Select(column => column.Value
            .Select(weapon => weapon.GetProperty("nome").GetString()!)
            .Prepend($"{column.Key}:")
            .ToList())
         .ToList();
      if (table.Count == 0) return;

      int height = table.Max(column => column.Count);
      int width = Console.WindowWidth / table.Count;

      Console.Write(new string('\n', height));      // reserva as linhas (o terminal rola se precisar)
      int top = Console.CursorTop - height;          // volta ao início do bloco reservado

      for (int c = 0; c < table.Count; c++) {
         for (int r = 0; r < table[c].Count; r++) {
            string text = table[c][r];
            if (text.Length >= width) text = text[..(width - 1)];   // não invade a coluna ao lado
            Console.SetCursorPosition(c * width, top + r);
            Console.Write(text);
         }
      }

      Console.SetCursorPosition(0, top + height);    // cursor abaixo do bloco
   }
}