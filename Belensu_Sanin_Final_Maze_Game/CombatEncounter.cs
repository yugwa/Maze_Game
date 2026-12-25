namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Turn-based wizard combat encounter with multiple enemy types, spells, potion use, and fleeing.
/// </summary>
public class CombatEncounter : Encounter
{
    private const int FrostNovaManaCost = 15; // MP required for Frost Nova
    private const int ShieldManaCost = 8;     // MP required for Arcane Shield

    // Combat screen layout: menu on the left, monster picture on the right
    private const int ArtLeft = 58;
    private const int ArtTop = 3;
    private const int LogWidth = 52;

    private readonly Enemy _enemy;

    public CombatEncounter(Enemy enemy) : base($"Monster Ambush: {enemy.Name}")
    {
        _enemy = enemy;
    }

    public override bool Run(Player player, Inventory inventory, Random rng)
    {
        string log = $"{_enemy.Description}";
        bool enemyStunned = false;
        int selected = 0; // Remembers the last action so repeating a spell only needs Enter
        MenuOption[] actions =
        [
            new('1', "Firebolt       (Free magic attack)"),
            new('2', $"Frost Nova     ({FrostNovaManaCost} MP, strong hit + stun chance)"),
            new('3', $"Arcane Shield  ({ShieldManaCost} MP, +15 Shield)"),
            new('4', "Use Potion     (Open satchel)"),
            new('5', "Flee           (50% chance to escape)")
        ];

        ShowMonsterIntro();

        // Main turn-based battle loop continues until either side falls or the player flees
        while (player.IsAlive && _enemy.IsAlive)
        {
            Console.Clear();
            DrawHeader(player);

            Console.ForegroundColor = _enemy.Color;
            Console.WriteLine($"  [{_enemy.Symbol}] {_enemy.Name}  |  HP: {_enemy.Health}/{_enemy.MaxHealth}  |  ATK: {_enemy.Attack}");
            Console.ResetColor();

            ScreenText.WriteBlock(ArtLeft, ArtTop, _enemy.AsciiArt.Split('\n'), _enemy.Color);

            // Wrap the battle log so it never runs into the monster picture
            Console.WriteLine();
            string prefix = "  > ";
            foreach (string logRow in ScreenText.Wrap(log, LogWidth))
            {
                Console.WriteLine(prefix + logRow);
                prefix = "    "; // Only the first row gets the arrow
            }
            Console.WriteLine();
            Console.WriteLine("Choose your action:");
            selected = Menu.Choose(actions, selected, canCancel: false);
            bool playerActed = false;
            bool fled = false;

            switch (actions[selected].Hotkey)
            {
                case '1':
                {
                    int dmg = player.TotalAttack + rng.Next(-2, 5); // Free spell with slight random variance
                    player.DamageDealt += _enemy.TakeDamage(dmg);
                    log = $"You cast Firebolt for {dmg} damage!";
                    playerActed = true;
                    break;
                }
                case '2':
                {
                    if (!player.SpendMana(FrostNovaManaCost))
                    {
                        log = $"Not enough Mana! Frost Nova requires {FrostNovaManaCost} MP.";
                        break;
                    }
                    int dmg = player.TotalAttack + rng.Next(8, 15);
                    player.DamageDealt += _enemy.TakeDamage(dmg);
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
                case '3':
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
                case '4':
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
                case '5':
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

    // Shows the monster's picture before the fight so the player sees what they are facing
    private void ShowMonsterIntro()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"=== {Title.ToUpperInvariant()} ===");
        Console.ResetColor();
        Console.WriteLine($"  {_enemy.Description}");

        Console.ForegroundColor = _enemy.Color;
        Console.WriteLine(_enemy.AsciiArt);
        Console.ResetColor();

        // Drop movement keys still held down from the maze, otherwise the picture is skipped
        while (Console.KeyAvailable)
        {
            Console.ReadKey(true);
        }

        Console.Write("\nPress any key to fight...");
        Console.ReadKey(true);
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

        Console.WriteLine("\nSelect a potion to drink:");
        List<MenuOption> options = [];
        for (int i = 0; i < potions.Count; i++)
        {
            options.Add(new MenuOption((char)('1' + i), $"{potions[i]} (x{inventory.GetCount(potions[i])})"));
        }
        options.Add(new MenuOption('0', "Cancel"));

        int index = Menu.Choose(options);
        return index < potions.Count ? inventory.UsePotion(potions[index], player) : null;
    }
}
