namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Manages magical ingredients, brewed potions, and dungeon keys carried by the wizard.
/// </summary>
public class Inventory
{
    // Well-known ingredient names
    public const string MoonleafHerb = "Moonleaf Herb";
    public const string SlimeGel = "Slime Gel";
    public const string CrystalShard = "Crystal Shard";

    // Well-known potion names
    public const string HealthPotion = "Health Potion";
    public const string ManaElixir = "Mana Elixir";
    public const string ShieldWardPotion = "Shield Ward Potion";
    public const string ArcanePowerBrew = "Arcane Power Brew";

    // Dungeon keys used to unlock matching colored doors
    public const string BlueKey = "Blue Key";
    public const string RedKey = "Red Key";
    public const string GoldKey = "Gold Key";

    // Stores item names and quantities using case-insensitive lookup
    private readonly Dictionary<string, int> _items = new(StringComparer.OrdinalIgnoreCase);

    public Inventory()
    {
        // Starting supplies so the wizard can experiment early
        AddItem(HealthPotion, 1);
        AddItem(MoonleafHerb, 1);
    }

    // Adds quantity to an existing item stack or creates a new entry
    public void AddItem(string itemName, int quantity = 1)
    {
        if (string.IsNullOrWhiteSpace(itemName) || quantity <= 0) return;

        if (_items.ContainsKey(itemName))
        {
            _items[itemName] += quantity;
        }
        else
        {
            _items[itemName] = quantity;
        }
    }

    // Returns the owned count for an item (0 if not present)
    public int GetCount(string itemName)
    {
        return _items.TryGetValue(itemName, out int count) ? count : 0;
    }

    // Returns true if the player has at least the requested quantity
    public bool HasItem(string itemName, int quantity = 1)
    {
        return GetCount(itemName) >= quantity;
    }

    // Removes items from the satchel and cleans up the key when count reaches zero
    public bool RemoveItem(string itemName, int quantity = 1)
    {
        if (!HasItem(itemName, quantity)) return false;

        int remaining = _items[itemName] - quantity;
        if (remaining <= 0)
        {
            _items.Remove(itemName);
        }
        else
        {
            _items[itemName] = remaining;
        }
        return true;
    }

    /// <summary>
    /// Returns all currently owned items that match the given list of potion names.
    /// </summary>
    public List<string> GetAvailablePotions()
    {
        string[] allPotions =
        [
            HealthPotion,
            ManaElixir,
            ShieldWardPotion,
            ArcanePowerBrew
        ];

        return allPotions.Where(p => GetCount(p) > 0).ToList();
    }

    /// <summary>
    /// Uses a potion on the player if available. Returns a feedback message describing the effect.
    /// </summary>
    public string UsePotion(string potionName, Player player)
    {
        if (!RemoveItem(potionName, 1))
        {
            return $"You don't have any {potionName}.";
        }

        switch (potionName)
        {
            case HealthPotion:
                int healed = player.Heal(40);
                return $"You drank a Health Potion and recovered {healed} HP!";

            case ManaElixir:
                int manaGained = player.RestoreMana(30);
                return $"You drank a Mana Elixir and restored {manaGained} MP!";

            case ShieldWardPotion:
                player.AddShield(25);
                return "You drank a Shield Ward Potion! (+25 Arcane Shield)";

            case ArcanePowerBrew:
                player.AddBonusAttack(6);
                return "You drank an Arcane Power Brew! (+6 Attack Power)";

            default:
                return $"You used {potionName}.";
        }
    }

    /// <summary>
    /// Prints a tidy, color-coded view of the wizard's satchel.
    /// </summary>
    public void Display()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== WIZARD SATCHEL ===");
        Console.ResetColor();

        Console.WriteLine("\nKeys:");
        string[] keys = [BlueKey, RedKey, GoldKey];
        bool anyKey = false;
        foreach (string key in keys)
        {
            int count = GetCount(key);
            if (count > 0)
            {
                anyKey = true;
                Console.ForegroundColor = key switch
                {
                    BlueKey => ConsoleColor.Blue,
                    RedKey => ConsoleColor.Red,
                    GoldKey => ConsoleColor.Yellow,
                    _ => ConsoleColor.White
                };
                Console.WriteLine($"  - {key} x{count}");
                Console.ResetColor();
            }
        }
        if (!anyKey) Console.WriteLine("  (none)");

        Console.WriteLine("\nPotions:");
        string[] potions = [HealthPotion, ManaElixir, ShieldWardPotion, ArcanePowerBrew];
        bool anyPotion = false;
        foreach (string potion in potions)
        {
            int count = GetCount(potion);
            if (count > 0)
            {
                anyPotion = true;
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.WriteLine($"  - {potion} x{count}");
                Console.ResetColor();
            }
        }
        if (!anyPotion) Console.WriteLine("  (none)");

        Console.WriteLine("\nIngredients:");
        string[] ingredients = [MoonleafHerb, SlimeGel, CrystalShard];
        bool anyIngredient = false;
        foreach (string ingredient in ingredients)
        {
            int count = GetCount(ingredient);
            if (count > 0)
            {
                anyIngredient = true;
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"  - {ingredient} x{count}");
                Console.ResetColor();
            }
        }
        if (!anyIngredient) Console.WriteLine("  (none)");
    }

    // Returns a single-line count summary shown in the HUD below the maze
    public string GetCompactSummary()
    {
        int totalKeys = GetCount(BlueKey) + GetCount(RedKey) + GetCount(GoldKey);
        int totalPotions = GetCount(HealthPotion) + GetCount(ManaElixir) +
                           GetCount(ShieldWardPotion) + GetCount(ArcanePowerBrew);
        int totalIngredients = GetCount(MoonleafHerb) + GetCount(SlimeGel) + GetCount(CrystalShard);
        return $"Keys: {totalKeys} | Potions: {totalPotions} | Herbs/Drops: {totalIngredients}";
    }
}
