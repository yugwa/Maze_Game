namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Abstract base class for all random encounters in the maze.
/// Demonstrates polymorphism so the Game class can run any encounter type cleanly.
/// </summary>
public abstract class Encounter
{
    public string Title { get; }

    protected Encounter(string title)
    {
        Title = title;
    }

    /// <summary>
    /// Runs the encounter gameplay mode.
    /// Returns true if the player survives and returns to the maze; false if defeated (Game Over).
    /// </summary>
    public abstract bool Run(Player player, Inventory inventory, Random rng);
}
