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
        int selected = 0;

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

            List<MenuOption> options = [];
            for (int i = 0; i < recipes.Count; i++)
            {
                Recipe recipe = recipes[i];
                bool canCraft = recipe.CanCraft(inventory);
                string status = canCraft ? "READY" : "Missing ingredients";
                options.Add(new MenuOption(
                    (char)('1' + i),
                    $"{recipe.ResultItem} ({recipe.EffectDescription})\n    Needs: {recipe.FormatRequirements()}  [{status}]",
                    canCraft ? ConsoleColor.Green : ConsoleColor.DarkGray));
            }
            options.Add(new MenuOption('0', "Leave the cauldron and return to the maze"));

            selected = Menu.Choose(options, selected);
            if (selected == recipes.Count) // The option after the last recipe is "Leave"
            {
                leave = true;
            }
            else if (recipes[selected].Craft(inventory, player))
            {
                message = $"Sparkles burst from the cauldron! You brewed 1x {recipes[selected].ResultItem}!";
            }
            else
            {
                message = $"You don't have enough ingredients for {recipes[selected].ResultItem}.";
            }
        }

        return true;
    }
}
