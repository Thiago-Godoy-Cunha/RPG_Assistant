using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
namespace RPG_Assistant.Extensions;

public static class StringExtensions {
    public static string SplitPascalCase(string input) {
        if (string.IsNullOrEmpty(input))
            return input;
        var sb = new StringBuilder();
        sb.Append(input[0]);
        for (int i = 1; i < input.Length; i++) {
            char c = input[i];
            char prev = input[i - 1];
            if (char.IsUpper(c) && !char.IsWhiteSpace(prev)) {
                sb.Append(' ');
            }
            sb.Append(c);
        }
        return sb.ToString();
    }

    public static string ToEnumKey(this string input) {
        string noNotes = Regex.Replace(input, @"\s*\(.*?\)", "");
        var sb = new StringBuilder();
        foreach (char c in noNotes.Normalize(NormalizationForm.FormD)) {
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark && char.IsLetterOrDigit(c))
                sb.Append(char.ToLowerInvariant(c));
        }
        return sb.ToString();
    }

    public static T ToEnum<T>(this string input) where T : struct, Enum {
        string key = input.ToEnumKey();
        foreach (T value in Enum.GetValues<T>()) {
            if (value.ToString().ToEnumKey() == key)
                return value;
        }
        throw new ArgumentException($"'{input}' não corresponde a nenhum valor de {typeof(T).Name}.");
    }
}