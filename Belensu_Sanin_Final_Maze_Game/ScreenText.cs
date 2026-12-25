namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Helpers for placing text side by side on the screen (monster art next to the menu, stats next to the map).
/// </summary>
public static class ScreenText
{
    /// <summary>
    /// Writes a block of lines with its top-left corner at (left, top), then puts the cursor back.
    /// Parts that do not fit into the window are cut off instead of breaking the layout.
    /// </summary>
    public static void WriteBlock(int left, int top, IEnumerable<string> lines, ConsoleColor color)
    {
        int availableWidth = Console.WindowWidth - left - 1;
        if (availableWidth <= 0) return;

        (int oldLeft, int oldTop) = Console.GetCursorPosition();
        Console.ForegroundColor = color;

        int row = top;
        foreach (string line in lines)
        {
            if (row >= Console.WindowHeight) break;

            string visible = line.TrimEnd();
            if (visible.Length > availableWidth) visible = visible[..availableWidth];

            Console.SetCursorPosition(left, row);
            Console.Write(visible);
            row++;
        }

        Console.ResetColor();
        Console.SetCursorPosition(oldLeft, oldTop);
    }

    /// <summary>
    /// Splits a long message into rows of at most the given width, breaking only between words.
    /// </summary>
    public static List<string> Wrap(string text, int width)
    {
        List<string> rows = [];
        string current = "";

        foreach (string word in text.Split(' '))
        {
            if (current.Length > 0 && current.Length + 1 + word.Length > width)
            {
                rows.Add(current);
                current = word;
            }
            else
            {
                current = current.Length == 0 ? word : $"{current} {word}";
            }
        }

        rows.Add(current);
        return rows;
    }
}
