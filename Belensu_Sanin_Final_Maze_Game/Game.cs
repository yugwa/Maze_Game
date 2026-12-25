namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Controls the main game loop across three maps (Grand Wizard Dungeon, Wizard Tower, and Safe Plaza),
/// including the alchemist note clue, keys/locked doors, random encounters, and plaza shops/wardrobe.
/// </summary>
public class Game
{
    // Minimum number of safe steps between encounters so gameplay isn't constantly interrupted
    private const int EncounterCooldownSteps = 5;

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
        Console.WriteLine();

        // Goals and places are listed one per line so they are easy to read
        Console.WriteLine("  - Explore the Grand Dungeon");
        Console.WriteLine("  - Read notes for clues");
        Console.WriteLine("  - Find colored keys (b/r/y)");
        Console.WriteLine("  - Battle monsters for alchemy ingredients");
        Console.WriteLine();
        Console.WriteLine("Places to unlock:");
        Console.WriteLine("  [W] Wizard Tower (the only exit is inside!)");
        Console.WriteLine("  [T] Treasure Vault Plaza (safe square!)");
        Console.WriteLine();

        Console.Write("Tell me your name, wizard! ");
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

        Console.WriteLine($"\nWell, let's move on, {_player.Name}! The dungeon has already started...");
        Console.WriteLine("\nPress any key to start");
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

            // Exit (E) — finishes the run; only the Wizard Tower has one
            if (Maze.IsExitTile(targetTile))
            {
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
            Console.WriteLine("Map: N=Note | C=Cauldron | b/r/y=Keys | B/R/Y=Doors | W=Tower (exit) | T=Plaza ");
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
        MenuOption[] options =
        [
            new('1', "Drink from Fountain  (FREE — Restores full HP & MP)"),
            new('2', "Buy Health Potion    (2 Gold — Restores 40 HP)"),
            new('3', "Buy Mana Elixir      (2 Gold — Restores 30 MP)"),
            new('4', "Buy Shield Ward      (3 Gold — +25 Arcane Shield)"),
            new('5', "Buy Arcane Power     (4 Gold — +6 Attack Power)"),
            new('0', "Leave stall")
        ];
        int selected = 0;
        bool leave = false;

        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== PLAZA FOUNTAIN & POTION STALL ===");
            Console.ResetColor();
            Console.WriteLine($"  Gold: {_player.Gold} | HP: {_player.Health}/{_player.MaxHealth} | MP: {_player.Mana}/{_player.MaxMana}");
            Console.WriteLine($"  > {feedback}\n");

            selected = Menu.Choose(options, selected);
            switch (options[selected].Hotkey)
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
        MenuOption[] options =
        [
            new('1', "Crystal Staff       (+8 ATK  | 3 Gold)"),
            new('2', "Dragonbone Rod      (+14 ATK | 5 Gold)"),
            new('3', "Archmage Scepter    (+22 ATK | 8 Gold)"),
            new('0', "Leave forge")
        ];
        int selected = 0;
        bool leave = false;

        while (!leave)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== ARCANE WEAPON FORGE ===");
            Console.ResetColor();
            Console.WriteLine($"  Gold: {_player.Gold} | Current Weapon: {_player.WeaponName} (ATK {_player.TotalAttack})");
            Console.WriteLine($"  > {feedback}\n");

            selected = Menu.Choose(options, selected);
            switch (options[selected].Hotkey)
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

        // Shapes use the keys 1-6, robe colors use A-F and are shown in their own color
        List<MenuOption> options = [];
        for (int i = 0; i < shapes.Length; i++)
        {
            string? heading = i == 0 ? "Choose Character Shape:" : null;
            options.Add(new MenuOption((char)('1' + i), shapes[i].Label, Heading: heading));
        }
        for (int i = 0; i < colors.Length; i++)
        {
            string? heading = i == 0 ? "\nChoose Robe Color:" : null;
            options.Add(new MenuOption((char)('A' + i), colors[i].Label, colors[i].Color, heading));
        }
        options.Add(new MenuOption('0', "Done & Return to Plaza", Heading: ""));

        int selected = 0;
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

            selected = Menu.Choose(options, selected);
            char c = options[selected].Hotkey;

            if (c == '0')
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
    /// Combat (60%), Alchemy Cauldron (20%), and Wild Herb Patch (20%).
    /// </summary>
    private Encounter CreateRandomEncounter()
    {
        int roll = _rng.Next(100);
        if (roll < 60) // 60% chance: monster battle
        {
            Enemy enemy = Enemy.CreateRandomEnemy(_rng);
            return new CombatEncounter(enemy);
        }
        else if (roll < 80) // 20% chance: hidden cauldron to brew potions
        {
            return new AlchemyEncounter();
        }
        else // 20% chance: glowing herb patch discovery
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
            List<MenuOption> options = [];
            for (int i = 0; i < potions.Count; i++)
            {
                options.Add(new MenuOption((char)('1' + i), $"Drink {potions[i]} (x{_inventory.GetCount(potions[i])})"));
            }
            options.Add(new MenuOption('0', "Return to maze"));

            int selected = Menu.Choose(options, closeKey: ConsoleKey.I); // [I] also closes the satchel
            if (selected == potions.Count)
            {
                closed = true;
            }
            else
            {
                feedback = _inventory.UsePotion(potions[selected], _player);
            }
        }
    }

    // Shows final run summary (victory or defeat) and asks whether to play again
    private bool ShowEndScreen(bool won)
    {
        const int SummaryLeft = 36; // First column to the right of the widest map

        Console.Clear();
        _currentMaze.Draw(_player);
        ScreenText.WriteBlock(SummaryLeft, 0, BuildRunSummary(), ConsoleColor.Cyan);
        Console.WriteLine();

        if (won)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Congratulations, Wizard {_player.Name}! You escaped through the Wizard Tower!");
            Console.ResetColor();
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Game Over, Wizard {_player.Name}.");
            Console.ResetColor();
        }

        Console.WriteLine();
        MenuOption[] options = [new('R', "Play again"), new('Q', "Exit")];
        return options[Menu.Choose(options)].Hotkey == 'R';
    }

    // Collects all statistics of the finished run, one row per line
    private List<string> BuildRunSummary()
    {
        List<string> rows =
        [
            "=== RUN SUMMARY ===",
            $"Weapon            : {_player.WeaponName} (ATK {_player.TotalAttack})",
            $"Moves / Wall hits : {_player.Moves} / {_player.WallHits}",
            $"Gold              : {_player.Gold}",
            $"Monsters defeated : {_player.MonstersDefeated}",
            $"Damage dealt      : {_player.DamageDealt}",
            $"Damage taken      : {_player.DamageTaken}",
            $"Potions brewed    : {_player.PotionsBrewed}",
            $"Herbs used        : {_player.HerbsUsed.Values.Sum()}"
        ];

        foreach (string herb in new[] { Inventory.MoonleafHerb, Inventory.SlimeGel, Inventory.CrystalShard })
        {
            rows.Add($"  - {herb,-14}: {_player.HerbsUsed.GetValueOrDefault(herb)}");
        }
        return rows;
    }
}
