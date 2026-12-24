namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Turn-based wizard combat encounter with multiple enemy types, spells, potion use, and fleeing.
/// </summary>
public class CombatEncounter : Encounter
{
    private const int FrostNovaManaCost = 15; // MP required for Frost Nova
    private const int ShieldManaCost = 8;     // MP required for Arcane Shield

    private readonly Enemy _enemy;

    public CombatEncounter(Enemy enemy) : base($"Monster Ambush: {enemy.Name}")
    {
        _enemy = enemy;
    }

    public override bool Run(Player player, Inventory inventory, Random rng)
    {
        string log = $"{_enemy.Description}";
        bool enemyStunned = false;

        // Main turn-based battle loop continues until either side falls or the player flees
        while (player.IsAlive && _enemy.IsAlive)
        {
            Console.Clear();
            DrawHeader(player);

            Console.ForegroundColor = _enemy.Color;
            Console.WriteLine($"  [{_enemy.Symbol}] {_enemy.Name}  |  HP: {_enemy.Health}/{_enemy.MaxHealth}  |  ATK: {_enemy.Attack}");
            Console.ResetColor();

            Console.WriteLine($"\n  > {log}\n");
            Console.WriteLine("Choose your action:");
            Console.WriteLine("  [1] Firebolt       (Free magic attack)");
            Console.WriteLine($"  [2] Frost Nova     (Costs {FrostNovaManaCost} MP, strong hit + stun chance)");
            Console.WriteLine($"  [3] Arcane Shield  (Costs {ShieldManaCost} MP, +15 Shield)");
            Console.WriteLine("  [4] Use Potion     (Open satchel)");
            Console.WriteLine("  [5] Flee           (50% chance to escape)");

            ConsoleKey key = Console.ReadKey(true).Key;
            bool playerActed = false;
            bool fled = false;

            switch (key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                {
                    int dmg = player.TotalAttack + rng.Next(-2, 5); // Free spell with slight random variance
                    _enemy.TakeDamage(dmg);
                    log = $"You cast Firebolt for {dmg} damage!";
                    playerActed = true;
                    break;
                }
                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                {
                    if (!player.SpendMana(FrostNovaManaCost))
                    {
                        log = $"Not enough Mana! Frost Nova requires {FrostNovaManaCost} MP.";
                        break;
                    }
                    int dmg = player.TotalAttack + rng.Next(8, 15);
                    _enemy.TakeDamage(dmg);
                    if (rng.Next(100) < 45) // 45% chance to stun the enemy for one turn
                    {
                        enemyStunned = true;
                        log = $"Frost Nova blasts {_enemy.Name} for {dmg} damage and freezes it solid!";
                    }
                    else
                    {
                        log = $"Frost Nova blasts {_enemy.Name} for {dmg} damage!";
                    }
                    playerActed = true;
                    break;
                }
                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                {
                    if (!player.SpendMana(ShieldManaCost))
                    {
                        log = $"Not enough Mana! Arcane Shield requires {ShieldManaCost} MP.";
                        break;
                    }
                    player.AddShield(15);
                    log = "You summon a shimmering Arcane Shield (+15 Shield)!";
                    playerActed = true;
                    break;
                }
                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                {
                    string? usedMessage = OpenPotionMenu(player, inventory);
                    if (usedMessage != null)
                    {
                        log = usedMessage;
                        playerActed = true;
                    }
                    else
                    {
                        log = "Closed satchel without using a potion.";
                    }
                    break;
                }
                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                {
                    if (rng.Next(100) < 50) // 50% chance to escape combat safely
                    {
                        fled = true;
                    }
                    else
                    {
                        log = "You tried to flee, but the monster blocked your path!";
                        playerActed = true;
                    }
                    break;
                }
                default:
                    log = "Invalid choice. Press 1, 2, 3, 4, or 5.";
                    break;
            }

            if (fled)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"You escaped from the {_enemy.Name} and slipped back into the maze!");
                Console.ResetColor();
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey(true);
                return true;
            }

            // Enemy turn if still alive and player spent their turn
            if (playerActed && _enemy.IsAlive)
            {
                if (enemyStunned)
                {
                    log += $" {_enemy.Name} is frozen and skips its turn!";
                    enemyStunned = false;
                }
                else
                {
                    int incoming = Math.Max(1, _enemy.Attack + rng.Next(-2, 4));
                    int hpLost = player.TakeDamage(incoming);
                    if (hpLost < incoming)
                    {
                        log += $" {_enemy.Name} strikes for {incoming} (Shield absorbed {incoming - hpLost}, you lost {hpLost} HP).";
                    }
                    else
                    {
                        log += $" {_enemy.Name} strikes you for {hpLost} HP!";
                    }
                }
            }
        }

        Console.Clear();
        if (!player.IsAlive)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"=== DEFEATED BY {_enemy.Name.ToUpperInvariant()} ===");
            Console.ResetColor();
            Console.WriteLine("\nYour magic fades in the cold corridors of the maze...");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey(true);
            return false;
        }

        // Victory rewards!
        player.MonstersDefeated++;
        player.Gold += _enemy.GoldReward;
        inventory.AddItem(_enemy.IngredientDrop, 1);
        int manaRecovered = player.RestoreMana(6);

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"=== VICTORY! {_enemy.Name} defeated! ===");
        Console.ResetColor();
        Console.WriteLine($"\n  + {_enemy.GoldReward} bonus gold");
        Console.WriteLine($"  + 1x {_enemy.IngredientDrop} (for brewing potions!)");
        if (manaRecovered > 0)
        {
            Console.WriteLine($"  + {manaRecovered} MP recovered");
        }
        Console.WriteLine("\nPress any key to return to the maze...");
        Console.ReadKey(true);
        return true;
    }

    // Displays the player's current HP, MP, shield, and attack at the top of combat
    private void DrawHeader(Player player)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"=== {Title.ToUpperInvariant()} ===");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine($"  Wizard {player.Name}  |  HP: {player.Health}/{player.MaxHealth}  |  MP: {player.Mana}/{player.MaxMana}  |  Shield: {player.Shield}  |  ATK: {player.TotalAttack}");
        Console.ResetColor();
        Console.WriteLine();
    }

    // Allows drinking a brewed potion during combat without leaving the fight
    private string? OpenPotionMenu(Player player, Inventory inventory)
    {
        List<string> potions = inventory.GetAvailablePotions();
        Console.Clear();
        inventory.Display();

        if (potions.Count == 0)
        {
            Console.WriteLine("\nYou have no potions to use. Brew some at a cauldron!");
            Console.WriteLine("Press any key to return...");
            Console.ReadKey(true);
            return null;
        }

        Console.WriteLine("\nSelect a potion to drink (or press 0 to cancel):");
        for (int i = 0; i < potions.Count; i++)
        {
            Console.WriteLine($"  [{i + 1}] {potions[i]} (x{inventory.GetCount(potions[i])})");
        }

        ConsoleKeyInfo info = Console.ReadKey(true);
        if (info.KeyChar == '0') return null;

        int index = info.KeyChar - '1';
        if (index >= 0 && index < potions.Count)
        {
            return inventory.UsePotion(potions[index], player);
        }

        return null;
    }
}
