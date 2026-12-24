using System.Text;

namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Application entry point for Belensu Sanin's DGD203 Final Maze Game.
/// </summary>
internal class Program
{
    private static void Main()
    {
        // UTF-8 encoding enables special characters such as Æ and arrow symbols.
        Console.OutputEncoding = Encoding.UTF8;
        Console.CursorVisible = false; // Hide blinking cursor for a cleaner maze display

        try
        {
            // Create the game controller and start the main game loop
            Game game = new();
            game.Start();
        }
        // Catch unexpected runtime errors so the console exits gracefully
        catch (Exception ex)
        {
            Console.ResetColor();
            Console.WriteLine($"\nAn unexpected error occurred: {ex.Message}");
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey(true);
        }
        finally
        {
            // Always restore cursor visibility when the program exits.
            Console.CursorVisible = true;
            Console.ResetColor();
        }
    }
}
