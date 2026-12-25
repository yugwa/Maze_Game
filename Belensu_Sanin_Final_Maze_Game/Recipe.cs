namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Defines a potion brewing recipe used at alchemy cauldrons.
/// </summary>
public class Recipe
{
    public string ResultItem { get; }                     // Name of the potion created
    public string EffectDescription { get; }              // Short effect text shown in the menu
    public Dictionary<string, int> Ingredients { get; }   // Required ingredient -> quantity pairs

    public Recipe(string resultItem, string effectDescription, Dictionary<string, int> ingredients)
    {
        ResultItem = resultItem;
        EffectDescription = effectDescription;
        Ingredients = ingredients;
    }

    // Checks whether the player currently owns all required ingredients
    public bool CanCraft(Inventory inventory)
    {
        foreach (var pair in Ingredients)
        {
            if (!inventory.HasItem(pair.Key, pair.Value))
            {
                return false;
            }
        }
        return true;
    }

    // Consumes required ingredients, adds the brewed potion, and updates stats
    public bool Craft(Inventory inventory, Player player)
    {
        if (!CanCraft(inventory)) return false;

        foreach (var pair in Ingredients)
        {
            inventory.RemoveItem(pair.Key, pair.Value);
            player.HerbsUsed[pair.Key] = player.HerbsUsed.GetValueOrDefault(pair.Key) + pair.Value;
        }

        inventory.AddItem(ResultItem, 1);
        player.PotionsBrewed++;
        return true;
    }

    // Formats required ingredients as readable text, e.g. "1x Moonleaf Herb + 1x Crystal Shard"
    public string FormatRequirements()
    {
        return string.Join(" + ", Ingredients.Select(p => $"{p.Value}x {p.Key}"));
    }

    /// <summary>
    /// All potions the wizard can brew in the maze.
    /// </summary>
    public static List<Recipe> GetAllRecipes()
    {
        return
        [
            new Recipe(
                Inventory.HealthPotion,
                "Restores 40 HP",
                new Dictionary<string, int> { { Inventory.MoonleafHerb, 1 } }
            ),
            new Recipe(
                Inventory.ManaElixir,
                "Restores 30 MP",
                new Dictionary<string, int> { { Inventory.SlimeGel, 1 } }
            ),
            new Recipe(
                Inventory.ShieldWardPotion,
                "Grants +25 Arcane Shield",
                new Dictionary<string, int> { { Inventory.CrystalShard, 1 } }
            ),
            new Recipe(
                Inventory.ArcanePowerBrew,
                "Permanently adds +6 Attack Power",
                new Dictionary<string, int>
                {
                    { Inventory.MoonleafHerb, 1 },
                    { Inventory.CrystalShard, 1 }
                }
            )
        ];
    }
}
