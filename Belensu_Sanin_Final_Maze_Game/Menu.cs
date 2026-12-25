namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// One line of a menu. Heading (optional) is printed above the option and cannot be selected.
/// </summary>
public record MenuOption(char Hotkey, string Label, ConsoleColor Color = ConsoleColor.Gray, string? Heading = null);

/// <summary>
/// Shared menu used by every screen: move with the arrow keys, confirm with Enter,
/// or press the key shown in brackets. The selected option changes color.
/// </summary>
public static class Menu
{
    private const ConsoleColor SelectedText = ConsoleColor.Black;
    private const ConsoleColor SelectedBackground = ConsoleColor.Yellow;

    /// <summary>
    /// Shows the options at the current cursor position and returns the index of the chosen one.
    /// When canCancel is true, Escape (and the optional closeKey) picks the last option.
    /// </summary>
    public static int Choose(
        IReadOnlyList<MenuOption> options,
        int selected = 0,
        bool canCancel = true,
        ConsoleKey? closeKey = null)
    {
        int last = options.Count - 1;
        selected = Math.Clamp(selected, 0, last); // The list may be shorter than last time

        int lineCount = Draw(options, selected);
        int top = Math.Max(0, Console.CursorTop - lineCount); // First menu row, needed to redraw in place

        while (true)
        {
            ConsoleKeyInfo input = Console.ReadKey(true);

            if (input.Key is ConsoleKey.UpArrow or ConsoleKey.W)
            {
                selected = selected == 0 ? last : selected - 1; // Wrap from first to last
            }
            else if (input.Key is ConsoleKey.DownArrow or ConsoleKey.S)
            {
                selected = selected == last ? 0 : selected + 1; // Wrap from last to first
            }
            else if (input.Key is ConsoleKey.Enter or ConsoleKey.Spacebar)
            {
                return selected;
            }
            else if (canCancel && (input.Key == ConsoleKey.Escape || input.Key == closeKey))
            {
                return last;
            }
            else
            {
                char pressed = char.ToUpperInvariant(input.KeyChar);
                for (int i = 0; i < options.Count; i++)
                {
                    if (options[i].Hotkey == pressed) return i;
                }
                continue; // Unknown key: nothing to redraw
            }

            Console.SetCursorPosition(0, top);
            Draw(options, selected);
        }
    }

    // Draws all options and returns how many rows they used (the hint row is not counted)
    private static int Draw(IReadOnlyList<MenuOption> options, int selected)
    {
        int lineCount = 0;

        for (int i = 0; i < options.Count; i++)
        {
            MenuOption option = options[i];
            if (option.Heading != null)
            {
                Console.WriteLine(option.Heading);
                lineCount += option.Heading.Split('\n').Length;
            }

            // A label can have a second row (e.g. recipe ingredients); both rows are highlighted
            foreach (string line in $"[{option.Hotkey}] {option.Label}".Split('\n'))
            {
                Console.Write("  ");
                if (i == selected)
                {
                    Console.ForegroundColor = SelectedText;
                    Console.BackgroundColor = SelectedBackground;
                }
                else
                {
                    Console.ForegroundColor = option.Color;
                }
                Console.Write(line);
                Console.ResetColor(); // Reset before the line break so the color does not spill over
                Console.WriteLine();
                lineCount++;
            }
        }

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write("  Up/Down: move | Enter: select | or press the key in [ ]");
        Console.ResetColor();
        return lineCount;
    }
}
