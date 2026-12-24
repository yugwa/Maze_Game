namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// A mystical cauldron encounter where the wizard can brew potions from monster drops and herbs.
/// </summary>
public class AlchemyEncounter : Encounter
{
    public AlchemyEncounter() : base("Hidden Alchemy Cauldron")
    {
    }

    public override bool Run(Player player, Inventory inventory, Random rng)
    {
        List<Recipe> recipes = Recipe.GetAllRecipes();
        string message = "A warm green fire glows beneath a bubbling cauldron. Brew potions if you have ingredients!";
        bool leave = false;

        // Keep showing the brewing menu until the player chooses 0 or Escape
        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"=== {Title.ToUpperInvariant()} ===");
            Console.ResetColor();
            Console.WriteLine($"  > {message}\n");

            inventory.Display();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n=== AVAILABLE RECIPES ===");
            Console.ResetColor();

            for (int i = 0; i < recipes.Count; i++)
            {
                Recipe recipe = recipes[i];
                bool canCraft = recipe.CanCraft(inventory);
                Console.ForegroundColor = canCraft ? ConsoleColor.Green : ConsoleColor.DarkGray;
                string status = canCraft ? "READY" : "Missing ingredients";
                Console.WriteLine($"  [{i + 1}] {recipe.ResultItem} ({recipe.EffectDescription})");
                Console.WriteLine($"      Needs: {recipe.FormatRequirements()}  [{status}]");
            }
            Console.ResetColor();
            Console.WriteLine("\n  [0] Leave the cauldron and return to the maze");

            ConsoleKeyInfo input = Console.ReadKey(true);
            if (input.KeyChar == '0' || input.Key == ConsoleKey.Escape)
            {
                leave = true;
            }
            else
            {
                int idx = input.KeyChar - '1'; // Convert key '1'-'4' to 0-based list index
                if (idx >= 0 && idx < recipes.Count)
                {
                    Recipe chosen = recipes[idx];
                    if (chosen.Craft(inventory, player))
                    {
                        message = $"Sparkles burst from the cauldron! You brewed 1x {chosen.ResultItem}!";
                    }
                    else
                    {
                        message = $"You don't have enough ingredients for {chosen.ResultItem}.";
                    }
                }
                else
                {
                    message = "Press a recipe number (1-4) to brew, or 0 to leave.";
                }
            }
        }

        return true;
    }
}
