using System.Data.Common;

namespace RPG_Assistant.Cli;

public static class MultiSelectPrompt {
    public static List<T> Choose<T>(
        string question,
        IReadOnlyList<T> options,
        int maxSelections,
        Func<T, string>? display = null) {
        display ??= item => item?.ToString() ?? "";
        var selected = new HashSet<int>();
        int cursor = 0;

        Console.Clear();
        Console.WriteLine(question);
        int originY = Console.CursorTop;

        while (true) {
            RenderCheckboxes(options, display, selected, cursor, originY);
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Spacebar)
                ToggleSelection(selected, cursor, maxSelections, options.Count, originY);
            else if (key.Key is ConsoleKey.UpArrow or ConsoleKey.LeftArrow)
                cursor = (cursor - 1 + options.Count) % options.Count;
            else if (key.Key is ConsoleKey.DownArrow or ConsoleKey.RightArrow)
                cursor = (cursor + 1) % options.Count;
            else if (key.Key == ConsoleKey.Enter && selected.Count == maxSelections)
                break;
            else if (key.Key == ConsoleKey.Enter)
                ShowTemporaryMessage($"Escolha {maxSelections} opções para confirmar", originY + options.Count);
        }

        return selected.OrderBy(i => i).Select(i => options[i]).ToList();
    }

    public static List<string> ChooseColumns(
        string question,
        Dictionary<string, List<string>> options,
        int maxSelections) {
        Console.Clear();
        Console.WriteLine(question);
        int originY = Console.CursorTop;
        var selected = new HashSet<(int, int)>();
        (int Col, int Row) cursor = (0, 0);
        List<int> count = options.Select(opt => opt.Value.Count()).ToList();
        int height = options.Max(opt => opt.Value.Count());

        while (true) {
            Console.WriteLine(cursor.Col);
            Console.WriteLine(cursor.Row);
            Console.WriteLine('\n');
            RenderColumns(options, selected, cursor, originY);
            ConsoleKeyInfo key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.Spacebar)
                ToggleMultiSelection(selected, cursor, maxSelections, height, originY);
            else if (key.Key == ConsoleKey.UpArrow)
                cursor.Row = (count[cursor.Col] + cursor.Row - 1) % count[cursor.Col];
            else if (key.Key == ConsoleKey.DownArrow)
                cursor.Row = (cursor.Row + 1) % count[cursor.Col];
            else if (key.Key == ConsoleKey.LeftArrow)
                cursor.Col = (count.Count() + cursor.Col - 1) % count.Count();
            else if (key.Key == ConsoleKey.RightArrow)
                cursor.Col = (cursor.Col + 1) % count.Count();
            else if (key.Key == ConsoleKey.Enter && selected.Count == maxSelections)
                break;
            else if (key.Key == ConsoleKey.Enter)
                ShowTemporaryMessage($"Escolha {maxSelections} opções para confirmar", originY + height);
        
        // return selected.OrderBy(i => i).Select(i => options[i]).ToList();
        }
        return new List<string>();
    }

    private static void RenderColumns(
        Dictionary<string, List<string>> options,
        HashSet<(int Col, int Row)> selected,
        (int Col, int Row) cursor, int originY) {
        int width = Console.WindowWidth / options.Count;   // largura de cada coluna
        int col = 0;
        foreach (var (title, items) in options) {           // cada chave = uma coluna
            Console.SetCursorPosition(col * width, originY);
            Console.Write(Fit($"{title}:", width));
            for (int row = 0; row < items.Count; row++) {   // cada item = uma linha da coluna
                string mark = selected.Contains((col, row)) ? "X" : " ";
                string prefix = cursor == (col, row) ? "> " : "  ";
                Console.SetCursorPosition(col * width, originY + 1 + row);
                Console.Write(Fit($"{prefix}{items[row]} [{mark}]", width));
            }
            col++;
        }
        Console.SetCursorPosition(0, originY + 1 + options.Max(o => o.Value.Count));
    }

    private static string Fit(string text, int width) =>
        text.Length >= width ? text[..(width - 1)] : text;

    private static void RenderCheckboxes<T>(
        IReadOnlyList<T> options, Func<T, string> display,
        HashSet<int> selected, int cursorY, int originY) {
        Console.SetCursorPosition(0, originY);
        for (int i = 0; i < options.Count; i++) {
            string mark = selected.Contains(i) ? "X" : " ";
            string prefix = i == cursorY ? "> " : "  ";
            Console.WriteLine($"{prefix}{display(options[i])} [{mark}]");
        }
    }

    private static void ToggleSelection(
        HashSet<int> selected, int cursor, int maxSelections, int optionCount, int originY) {
        if (selected.Contains(cursor)) {
            selected.Remove(cursor);
            return;
        }
        if (selected.Count >= maxSelections) {
            ShowTemporaryMessage($"Você não pode escolher mais de {maxSelections} opções", originY + optionCount);
            return;
        }
        selected.Add(cursor);
    }
    private static void ToggleMultiSelection(
        HashSet<(int, int)> selected, (int, int) cursor, int maxSelections, int optionCount, int originY) {
        if (selected.Contains(cursor)) {
            selected.Remove(cursor);
            return;
        }
        if (selected.Count >= maxSelections) {
            ShowTemporaryMessage($"Você não pode escolher mais de {maxSelections} opções", originY + optionCount);
            return;
        }
        selected.Add(cursor);
    }
    private static void ShowTemporaryMessage(string message, int line) {
        Console.SetCursorPosition(0, line);
        Console.Write(message);
        Thread.Sleep(1500);
        Console.SetCursorPosition(0, line);
        Console.Write(new string(' ', message.Length));
    }
}