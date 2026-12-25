namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// A non-combat discovery encounter where the wizard finds magical herbs or dropped alchemist supplies.
/// </summary>
public class HerbEncounter : Encounter
{
    public HerbEncounter() : base("Glowing Herb Patch")
    {
    }

    public override bool Run(Player player, Inventory inventory, Random rng)
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"=== {Title.ToUpperInvariant()} ===");
        Console.ResetColor();

        Console.WriteLine("\nSoft light shimmers between the cracked maze stones.");
        Console.WriteLine("You notice rare alchemy ingredients growing nearby!\n");
        Console.WriteLine("Which will you gather?");
        MenuOption[] options =
        [
            new('1', "Moonleaf Herb   (used for Health Potion & Arcane Power Brew)"),
            new('2', "Slime Gel       (used for Mana Elixir)"),
            new('3', "Crystal Shard   (used for Shield Ward & Arcane Power Brew)"),
            new('4', "Search carefully for a hidden bonus (risky: small chance of thorns!)")
        ];
        int choice = Menu.Choose(options, canCancel: false);
        Console.WriteLine();

        switch (options[choice].Hotkey)
        {
            case '1':
                inventory.AddItem(Inventory.MoonleafHerb, 1);
                Console.WriteLine("\nYou carefully harvested 1x Moonleaf Herb.");
                break;

            case '2':
                inventory.AddItem(Inventory.SlimeGel, 1);
                Console.WriteLine("\nYou bottled 1x Slime Gel.");
                break;

            case '3':
                inventory.AddItem(Inventory.CrystalShard, 1);
                Console.WriteLine("\nYou pried loose 1x Crystal Shard.");
                break;

            case '4':
                SearchForBonus(player, inventory, rng);
                break;
        }

        WaitAndReturn();
        return player.IsAlive; // Thorns can defeat a badly wounded wizard
    }

    // Risky option: 60% chance for bonus loot, 40% chance for thorn damage
    private static void SearchForBonus(Player player, Inventory inventory, Random rng)
    {
        if (rng.Next(100) < 60)
        {
            inventory.AddItem(Inventory.MoonleafHerb, 1);
            inventory.AddItem(Inventory.CrystalShard, 1);
            player.RestoreMana(10);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\nLucky find! You gathered 1x Moonleaf Herb, 1x Crystal Shard, and recovered 10 MP!");
        }
        else
        {
            int dmg = player.TakeDamage(10);
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\nCursed thorns prick your hands! You lose {dmg} HP and leave empty-handed.");
        }
        Console.ResetColor();
    }

    // Pauses briefly so the player can read the outcome before returning to the map
    private static void WaitAndReturn()
    {
        Console.WriteLine("\nPress any key to return to the maze...");
        Console.ReadKey(true);
    }
}
