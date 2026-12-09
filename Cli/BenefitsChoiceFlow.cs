using RPG_Assistant.Enums;
using RPG_Assistant.Loading;
using RPG_Assistant.Models;
using RPG_Assistant.Rules;

namespace RPG_Assistant.Cli;

public static class BenefitsChoiceFlow {
   public static void TrainOriginBenefits(Character character) {
         List<string> originExpertiseList = character.Origin.Expertises;
         List<string> originPowerList = character.Origin.Powers;
         byte qtdOriginBenefits = 2;

         List<ExpertiseType> allExpertiseOptions = ExpertiseRules.GetOptionalExpertiseOptions(originExpertiseList);
         List<ExpertiseType> availableExpertiseOptions = SelectionGuard.ExcludeAlreadyChosen(allExpertiseOptions, character.TrainedExpertises);
         List<string> stringExpertiseOptions = availableExpertiseOptions.Select(e => e.ToString()).ToList();
         
         List<PowerType> allPowerOptions = PowerRules.GetPowerOptions(originPowerList);
         List<PowerType> availablePowerOptions = SelectionGuard.ExcludeAlreadyChosen(allPowerOptions, character.ChosenPowers);
         List<string> stringPowerOptions = availablePowerOptions.Select(p => p.ToString()).ToList();
         
         List<string> allOptions = stringExpertiseOptions.Concat(stringPowerOptions).ToList();

         Console.Clear();
         Console.WriteLine(character.ToString());

         List<string> chosen = MultiSelectPrompt.Choose(
            $"\nEscolha {qtdOriginBenefits} benefícios de origem:", allOptions, qtdOriginBenefits);

         foreach (string benefit in chosen) {
            if (stringPowerOptions.Contains(benefit))
               character.LearnPower(Enum.Parse<PowerType>(benefit));
            if (stringExpertiseOptions.Contains(benefit))
               character.TrainExpertise(Enum.Parse<ExpertiseType>(benefit));
         }
    }
}