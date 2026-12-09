using RPG_Assistant.Enums;
using RPG_Assistant.Extensions;
using RPG_Assistant.Models;
using System.Xml.Linq;

namespace RPG_Assistant.Rules;

public static class PowerRules {
   public static List<PowerType> GetPowerOptions(List<string> raw) => 
      raw.Select(StringExtensions.ToEnum<PowerType>).ToList();
}