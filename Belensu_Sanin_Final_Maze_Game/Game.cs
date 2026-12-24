namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Controls the main game loop across three maps (Grand Wizard Dungeon, Wizard Tower, and Safe Plaza),
/// including the alchemist note clue, keys/locked doors, random encounters, and plaza shops/wardrobe.
/// </summary>
public class Game
{
    // Minimum number of safe steps between encounters so gameplay isn't constantly interrupted
    private const int EncounterCooldownSteps = 6;

    private readonly Random _rng = new();
    private Maze _mainDungeon = Maze.CreateMainDungeon();
    private Maze _wizardTower = Maze.CreateWizardTower();
    private Maze _safePlaza = Maze.CreateSafePlaza();
    private Maze _currentMaze = Maze.CreateMainDungeon();

    private Player _player = new("Explorer");
    private Inventory _inventory = new();
    private int _stepsSinceEncounter = EncounterCooldownSteps;
    private int _returnX;
    private int _returnY;
    private string _exitReachedName = "";

    // Outer loop allows replaying a brand-new run after winning or losing
    public void Start()
    {
        bool keepPlaying = true;

        while (keepPlaying)
        {
            SetupNewGame();
            bool won = RunMainLoop();
            keepPlaying = ShowEndScreen(won);
        }

        Console.Clear();
        Console.WriteLine("Thank you for playing the Wizard Maze Game! Goodbye.");
    }

    // Resets all three maps, player stats, inventory, and encounter cooldown for a new run
    private void SetupNewGame()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== WIZARD MAZE & ALCHEMY ===");
        Console.ResetColor();
        Console.WriteLine("Explore the Grand Dungeon, read notes for clues, find colored keys (b/r/y),");
        Console.WriteLine("battle monsters for alchemy ingredients, and unlock:");
        Console.WriteLine("  [W] Wizard Tower (new dungeon map) | [T] Treasure Vault Plaza (safe square!) | [E] Exit\n");

        Console.Write("Enter your wizard's name: ");
        Console.CursorVisible = true;
        string? nameInput = Console.ReadLine();
        Console.CursorVisible = false;

        _mainDungeon = Maze.CreateMainDungeon();
        _wizardTower = Maze.CreateWizardTower();
        _safePlaza = Maze.CreateSafePlaza();
        _currentMaze = _mainDungeon;

        _player = new Player(nameInput ?? "Explorer", _mainDungeon.StartX, _mainDungeon.StartY);
        _inventory = new Inventory();
        _stepsSinceEncounter = EncounterCooldownSteps;
        _returnX = _mainDungeon.StartX;
        _returnY = _mainDungeon.StartY;
        _exitReachedName = "";

        Console.WriteLine($"\nWelcome, Wizard {_player.Name}! Press any key to enter the dungeon...");
        Console.ReadKey(true);
        Console.Clear();
    }

    // Handles keyboard input, map movement, interactions, portals, and random encounters
    private bool RunMainLoop()
    {
        bool gameOver = false;
        bool reachedExit = false;
        string message = "Look for the glowing note (N) nearby for a clue about brewing potions!";

        while (!gameOver)
        {
            Console.SetCursorPosition(0, 0);
            _currentMaze.Draw(_player);

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Wizard: {_player.Name} ({_player.AvatarSymbol}) | Weapon: {_player.WeaponName} (ATK {_player.TotalAttack})      ");
            Console.WriteLine($"HP: {_player.Health}/{_player.MaxHealth} | MP: {_player.Mana}/{_player.MaxMana} | Shield: {_player.Shield} | Gold: {_player.Gold}   ");
            Console.ResetColor();
            Console.WriteLine($"Pos: ({_player.X}, {_player.Y}) | Moves: {_player.Moves} | {_inventory.GetCompactSummary()}      ");
            DrawLegendLine();
            Console.WriteLine("Move: W/A/S/D or Arrows | [I] Satchel & Potions | [Q] Quit              ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            // Pad to the window width so leftovers of a longer previous message are erased
            Console.WriteLine(message.PadRight(Math.Max(78, Console.WindowWidth - 1)));
            Console.ResetColor();
            message = "";

            ConsoleKey key = Console.ReadKey(true).Key;
            int newX = _player.X;
            int newY = _player.Y;
            bool isMoveKey = true;

            switch (key)
            {
                case ConsoleKey.W:
                case ConsoleKey.UpArrow:
                    newY--;
                    break;
                case ConsoleKey.S:
                case ConsoleKey.DownArrow:
                    newY++;
                    break;
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    newX--;
                    break;
                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    newX++;
                    break;
                case ConsoleKey.I:
                    isMoveKey = false;
                    OpenMazeSatchelMenu();
                    Console.Clear();
                    break;
                case ConsoleKey.Q:
                case ConsoleKey.Escape:
                    return false;
                default:
                    isMoveKey = false;
                    message = "Invalid key. Use W/A/S/D, Arrow keys, I (Satchel), or Q (Quit).";
                    break;
            }

            if (!isMoveKey) continue;

            if (!_currentMaze.IsInside(newX, newY))
            {
                _player.WallHits++;
                message = "You can't move outside the map!";
                continue;
            }

            char targetTile = _currentMaze.GetTile(newX, newY);
            if (Maze.IsSolidTile(targetTile))
            {
                _player.WallHits++;
                message = targetTile is '~' or '*' ? "The plaza fountain sparkles—walk around it!" : "You hit a wall! Try a different direction.";
                continue;
            }

            // Locked doors (B, R, Y)
            if (Maze.IsLockedDoor(targetTile))
            {
                string requiredKey = Maze.GetKeyNameForDoor(targetTile);
                if (_inventory.HasItem(requiredKey))
                {
                    _inventory.RemoveItem(requiredKey, 1);
                    _currentMaze.SetTile(newX, newY, '.');
                    message = $"You unlocked the {requiredKey.Replace(" Key", " Door")} using the {requiredKey}!";
                    targetTile = '.';
                }
                else
                {
                    _player.WallHits++;
                    message = $"Locked door! You need the {requiredKey} to open it.";
                    continue;
                }
            }

            // Move player
            _player.X = newX;
            _player.Y = newY;
            _player.Moves++;
            _stepsSinceEncounter++;

            // Gold coin pickup: award gold and clear the tile before any encounter can start
            if (targetTile == '$')
            {
                _player.Gold++;
                _currentMaze.SetTile(newX, newY, '.');
                message = $"You collected a gold coin! Total gold: {_player.Gold}";
            }

            // Colored key pickup: store the key and clear the tile before any encounter can start
            if (Maze.IsKeyTile(targetTile))
            {
                string keyName = Maze.GetKeyNameForTile(targetTile);
                _inventory.AddItem(keyName, 1);
                _currentMaze.SetTile(newX, newY, '.');
                message = $"You found the {keyName}! It unlocks the matching door.";
            }

            // Random encounter roll: runs after pickups (so a monster never overlaps gold or keys)
            // and before special tiles (so notes, cauldrons and portals can be ambushed too)
            if (_currentMaze.CanTriggerEncounter(newX, newY) && ShouldTriggerEncounter())
            {
                _stepsSinceEncounter = 0;
                Encounter encounter = CreateRandomEncounter();
                bool survived = encounter.Run(_player, _inventory, _rng);
                Console.Clear();

                if (!survived)
                {
                    return false;
                }

                // Keep the pickup/door message visible together with the encounter result
                message = $"{message} Returned after: {encounter.Title}.".TrimStart();
            }

            // Alchemist Note clue (N)
            if (Maze.IsNoteTile(targetTile))
            {
                _player.ReadAlchemyNote = true;
                ShowAlchemyNoteScreen();
                Console.Clear();
                message = "Clue read! Find the hidden Alchemy Cauldron (C) to brew potions.";
                continue;
            }

            // Alchemy Cauldron (C)
            if (Maze.IsCauldronTile(targetTile))
            {
                new AlchemyEncounter().Run(_player, _inventory, _rng);
                Console.Clear();
                message = "You step away from the warm glow of the cauldron.";
                continue;
            }

            // Plaza: Potion Shop & Healing Fountain (P)
            if (Maze.IsPotionStall(targetTile))
            {
                OpenPotionShopMenu();
                Console.Clear();
                message = "Refreshed at the Plaza Fountain & Potion Stall!";
                continue;
            }

            // Plaza: Weapon Forge (F)
            if (Maze.IsForgeTile(targetTile))
            {
                OpenWeaponForgeMenu();
                Console.Clear();
                message = $"Current weapon: {_player.WeaponName} (ATK {_player.TotalAttack}).";
                continue;
            }

            // Plaza: Costume & Color Wardrobe (A)
            if (Maze.IsWardrobeTile(targetTile))
            {
                OpenWardrobeMenu();
                Console.Clear();
                message = $"New look equipped: {_player.AvatarSymbol} ({_player.AvatarColor})!";
                continue;
            }

            // Portal to Wizard Tower map (W)
            if (Maze.IsWizardTowerPortal(targetTile))
            {
                _returnX = _player.X;
                _returnY = _player.Y;
                _currentMaze = _wizardTower;
                _player.X = _wizardTower.StartX;
                _player.Y = _wizardTower.StartY;
                _stepsSinceEncounter = 0;
                Console.Clear();
                message = "You entered the Arcane Wizard Tower! Find the cauldron (C) or exit (E) below.";
                continue;
            }

            // Portal to Safe Plaza / Treasure Vault (T)
            if (Maze.IsSafePlazaPortal(targetTile))
            {
                _returnX = _player.X;
                _returnY = _player.Y;
                _currentMaze = _safePlaza;
                _player.X = _safePlaza.StartX;
                _player.Y = _safePlaza.StartY;
                Console.Clear();
                message = "Welcome to the Safe Plaza! No monsters here—shop (P), forge (F), brew (C), dress (A).";
                continue;
            }

            // Return Portal back to Main Dungeon (D)
            if (Maze.IsReturnPortal(targetTile))
            {
                _currentMaze = _mainDungeon;
                _player.X = _returnX;
                _player.Y = _returnY;
                _stepsSinceEncounter = 0;
                Console.Clear();
                message = "Returned to the Grand Wizard Dungeon.";
                continue;
            }

            // Exit (E) — finishes the run from either Main Dungeon or Wizard Tower!
            if (Maze.IsExitTile(targetTile))
            {
                _exitReachedName = _currentMaze.Type == MapType.WizardTower
                    ? "Arcane Wizard Tower Summit (E)"
                    : "Grand Dungeon Main Exit (E)";
                reachedExit = true;
                gameOver = true;
            }
        }

        return reachedExit;
    }

    // Prints the symbol legend tailored to whichever map the player is currently on
    private void DrawLegendLine()
    {
        if (_currentMaze.Type == MapType.SafePlaza)
        {
            Console.WriteLine("Plaza: P=Potion/Heal | F=Weapons | A=Costume/Color | C=Cauldron | D=Return");
        }
        else if (_currentMaze.Type == MapType.WizardTower)
        {
            Console.WriteLine("Tower: C=Cauldron | $=Gold | D=Back to Dungeon | E=Tower Exit (bottom)   ");
        }
        else
        {
            Console.WriteLine("Map: N=Note | C=Cauldron | b/r/y=Keys | B/R/Y=Doors | W=Tower | T=Plaza | E=Exit");
        }
    }

    // Displays the early torn note hinting to find the Alchemy Cauldron (C) and Safe Plaza (T)
    private static void ShowAlchemyNoteScreen()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
        Console.WriteLine("║               TORN NOTE ON THE DUNGEON FLOOR             ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine("  \"Young wizard,");
        Console.WriteLine();
        Console.WriteLine("   If you wish to survive the monsters ahead, do NOT forget");
        Console.WriteLine("   the art of potion-making!");
        Console.WriteLine();
        Console.WriteLine("   Somewhere deeper in these corridors lies a hidden");
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("   Alchemy Cauldron (C).");
        Console.ResetColor();
        Console.WriteLine("   Collect ingredients from defeated monsters and glowing");
        Console.WriteLine("   herb patches, then step onto the cauldron (C) to brew");
        Console.WriteLine("   Health, Mana, Shield, and Power potions!");
        Console.WriteLine();
        Console.WriteLine("   Rumour also speaks of a secret Safe Plaza behind the");
        Console.WriteLine("   Red Door (T), where wizards rest, buy weapons, and");
        Console.WriteLine("   change their robes and colours.\"");
        Console.WriteLine();
        Console.WriteLine("Press any key to fold the note and continue...");
        Console.ReadKey(true);
    }

    // Safe Plaza potion stall & healing fountain menu (free full restore or buy potions)
    private void OpenPotionShopMenu()
    {
        string feedback = "Warm fountain magic flows around you. Rest or buy potions!";
        bool leave = false;

        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== PLAZA FOUNTAIN & POTION STALL ===");
            Console.ResetColor();
            Console.WriteLine($"  Gold: {_player.Gold} | HP: {_player.Health}/{_player.MaxHealth} | MP: {_player.Mana}/{_player.MaxMana}");
            Console.WriteLine($"  > {feedback}\n");

            Console.WriteLine("  [1] Drink from Fountain  (FREE — Restores full HP & MP)");
            Console.WriteLine("  [2] Buy Health Potion    (2 Gold — Restores 40 HP)");
            Console.WriteLine("  [3] Buy Mana Elixir      (2 Gold — Restores 30 MP)");
            Console.WriteLine("  [4] Buy Shield Ward      (3 Gold — +25 Arcane Shield)");
            Console.WriteLine("  [5] Buy Arcane Power     (4 Gold — +6 Attack Power)");
            Console.WriteLine("  [0] Leave stall");

            ConsoleKeyInfo key = Console.ReadKey(true);
            switch (key.KeyChar)
            {
                case '1':
                    _player.FullRestore();
                    feedback = "You feel completely refreshed! HP and MP fully restored.";
                    break;
                case '2':
                    feedback = TryBuyPotion(Inventory.HealthPotion, 2);
                    break;
                case '3':
                    feedback = TryBuyPotion(Inventory.ManaElixir, 2);
                    break;
                case '4':
                    feedback = TryBuyPotion(Inventory.ShieldWardPotion, 3);
                    break;
                case '5':
                    feedback = TryBuyPotion(Inventory.ArcanePowerBrew, 4);
                    break;
                case '0':
                    leave = true;
                    break;
                default:
                    if (key.Key == ConsoleKey.Escape) leave = true;
                    break;
            }
        }
    }

    private string TryBuyPotion(string potionName, int cost)
    {
        if (!_player.SpendGold(cost))
        {
            return $"Not enough Gold! {potionName} costs {cost} Gold.";
        }
        _inventory.AddItem(potionName, 1);
        return $"Purchased 1x {potionName}! Check your satchel with [I].";
    }

    // Safe Plaza weapon forge menu where gold can buy stronger wands/staves
    private void OpenWeaponForgeMenu()
    {
        string feedback = $"Equipped: {_player.WeaponName} (ATK {_player.TotalAttack})";
        bool leave = false;

        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== ARCANE WEAPON FORGE ===");
            Console.ResetColor();
            Console.WriteLine($"  Gold: {_player.Gold} | Current Weapon: {_player.WeaponName} (ATK {_player.TotalAttack})");
            Console.WriteLine($"  > {feedback}\n");

            Console.WriteLine("  [1] Crystal Staff       (+8 ATK  | 3 Gold)");
            Console.WriteLine("  [2] Dragonbone Rod      (+14 ATK | 5 Gold)");
            Console.WriteLine("  [3] Archmage Scepter    (+22 ATK | 8 Gold)");
            Console.WriteLine("  [0] Leave forge");

            ConsoleKeyInfo key = Console.ReadKey(true);
            switch (key.KeyChar)
            {
                case '1':
                    feedback = TryBuyWeapon("Crystal Staff", 8, 3);
                    break;
                case '2':
                    feedback = TryBuyWeapon("Dragonbone Rod", 14, 5);
                    break;
                case '3':
                    feedback = TryBuyWeapon("Archmage Scepter", 22, 8);
                    break;
                case '0':
                    leave = true;
                    break;
                default:
                    if (key.Key == ConsoleKey.Escape) leave = true;
                    break;
            }
        }
    }

    private string TryBuyWeapon(string name, int bonusAtk, int cost)
    {
        if (!_player.SpendGold(cost))
        {
            return $"Not enough Gold! {name} costs {cost} Gold.";
        }
        _player.EquipWeapon(name, bonusAtk);
        return $"Equipped {name}! Your attack power is now {_player.TotalAttack}.";
    }

    // Safe Plaza wardrobe menu to customize the wizard's map symbol and robe color
    private void OpenWardrobeMenu()
    {
        (char Symbol, string Label)[] shapes =
        [
            ('Æ', "Classic Wizard (Æ)"),
            ('Ω', "Archmage Crown (Ω)"),
            ('Ψ', "Trident Sage (Ψ)"),
            ('§', "Rune Keeper (§)"),
            ('♦', "Crystal Form (♦)"),
            ('★', "Star Mage (★)")
        ];

        (ConsoleColor Color, string Label)[] colors =
        [
            (ConsoleColor.Yellow, "Sun Gold"),
            (ConsoleColor.Cyan, "Arcane Cyan"),
            (ConsoleColor.Magenta, "Mystic Violet"),
            (ConsoleColor.Green, "Emerald Robe"),
            (ConsoleColor.Red, "Phoenix Crimson"),
            (ConsoleColor.White, "Snow White")
        ];

        bool leave = false;
        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("=== WIZARD COSTUME & COLOR WARDROBE ===");
            Console.ResetColor();
            Console.Write("  Preview: ");
            Console.ForegroundColor = _player.AvatarColor;
            Console.WriteLine($"  {_player.AvatarSymbol}  ");
            Console.ResetColor();
            Console.WriteLine();

            Console.WriteLine("Choose Character Shape:");
            for (int i = 0; i < shapes.Length; i++)
            {
                Console.WriteLine($"  [{i + 1}] {shapes[i].Label}");
            }

            Console.WriteLine("\nChoose Robe Color:");
            for (int i = 0; i < colors.Length; i++)
            {
                Console.ForegroundColor = colors[i].Color;
                Console.WriteLine($"  [{(char)('A' + i)}] {colors[i].Label}");
            }
            Console.ResetColor();
            Console.WriteLine("\n  [0] Done & Return to Plaza");

            ConsoleKeyInfo input = Console.ReadKey(true);
            char c = char.ToUpperInvariant(input.KeyChar);

            if (c == '0' || input.Key == ConsoleKey.Escape)
            {
                leave = true;
            }
            else if (c >= '1' && c <= '6')
            {
                _player.AvatarSymbol = shapes[c - '1'].Symbol;
            }
            else if (c >= 'A' && c <= 'F')
            {
                _player.AvatarColor = colors[c - 'A'].Color;
            }
        }
    }

    // Only rolls for a random encounter after the safe cooldown steps have passed
    private bool ShouldTriggerEncounter()
    {
        if (_stepsSinceEncounter < EncounterCooldownSteps)
        {
            return false;
        }
        return _rng.Next(100) < _currentMaze.EncounterChancePercent;
    }

    /// <summary>
    /// Selects randomly between three distinct encounter types:
    /// Combat (45%), Alchemy Cauldron (30%), and Wild Herb Patch (25%).
    /// </summary>
    private Encounter CreateRandomEncounter()
    {
        int roll = _rng.Next(100);
        if (roll < 45) // 45% chance: monster battle (reduced from 60%)
        {
            Enemy enemy = Enemy.CreateRandomEnemy(_rng);
            return new CombatEncounter(enemy);
        }
        else if (roll < 75) // 30% chance: hidden cauldron to brew potions
        {
            return new AlchemyEncounter();
        }
        else // 25% chance: glowing herb patch discovery
        {
            return new HerbEncounter();
        }
    }

    // Allows viewing inventory and drinking potions directly while exploring the maze
    private void OpenMazeSatchelMenu()
    {
        bool closed = false;
        string feedback = "";

        while (!closed)
        {
            Console.Clear();
            _inventory.Display();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\nHP: {_player.Health}/{_player.MaxHealth} | MP: {_player.Mana}/{_player.MaxMana} | Shield: {_player.Shield} | ATK: {_player.TotalAttack}");
            Console.ResetColor();

            if (!string.IsNullOrEmpty(feedback))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\n> {feedback}");
                Console.ResetColor();
            }

            List<string> potions = _inventory.GetAvailablePotions();
            Console.WriteLine("\nActions:");
            for (int i = 0; i < potions.Count; i++)
            {
                Console.WriteLine($"  [{i + 1}] Drink {potions[i]} (x{_inventory.GetCount(potions[i])})");
            }
            Console.WriteLine("  [0] Return to maze");

            ConsoleKeyInfo input = Console.ReadKey(true);
            if (input.KeyChar == '0' || input.Key == ConsoleKey.Escape || input.Key == ConsoleKey.I)
            {
                closed = true;
            }
            else
            {
                int idx = input.KeyChar - '1';
                if (idx >= 0 && idx < potions.Count)
                {
                    feedback = _inventory.UsePotion(potions[idx], _player);
                }
                else
                {
                    feedback = "Choose a potion number to drink, or press 0 to return.";
                }
            }
        }
    }

    // Shows final run summary (victory or defeat) and asks whether to play again
    private bool ShowEndScreen(bool won)
    {
        Console.Clear();
        _currentMaze.Draw(_player);
        Console.WriteLine();

        if (won)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Congratulations, Wizard {_player.Name}! You escaped via: {_exitReachedName}");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Game Over, Wizard {_player.Name}.");
            Console.ResetColor();
        }

        Console.WriteLine($"  Weapon: {_player.WeaponName} (ATK {_player.TotalAttack}) | Look: {_player.AvatarSymbol}");
        Console.WriteLine($"  Moves: {_player.Moves} | Wall Hits: {_player.WallHits} | Gold: {_player.Gold}");
        Console.WriteLine($"  Monsters Defeated: {_player.MonstersDefeated} | Potions Brewed: {_player.PotionsBrewed}");

        Console.WriteLine("\nPress [R] to play again or any other key to exit.");
        ConsoleKey key = Console.ReadKey(true).Key;
        return key == ConsoleKey.R;
    }
}
