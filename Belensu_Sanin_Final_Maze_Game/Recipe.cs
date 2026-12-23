namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Defines a potion brewing recipe used at alchemy cauldrons.
/// </summary>
public class Recipe
{
    public string ResultItem { get; }
    public string EffectDescription { get; }
    public Dictionary<string, int> Ingredients { get; }

    public Recipe(string resultItem, string effectDescription, Dictionary<string, int> ingredients)
    {
        ResultItem = resultItem;
        EffectDescription = effectDescription;
        Ingredients = ingredients;
    }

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

    public bool Craft(Inventory inventory, Player player)
    {
        if (!CanCraft(inventory)) return false;

        foreach (var pair in Ingredients)
        {
            inventory.RemoveItem(pair.Key, pair.Value);
        }

        inventory.AddItem(ResultItem, 1);
        player.PotionsBrewed++;
        return true;
    }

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
