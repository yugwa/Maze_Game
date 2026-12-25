namespace Belensu_Sanin_Final_Maze_Game;

public enum MapType
{
    MainDungeon,
    WizardTower,
    SafePlaza
}

/// <summary>
/// Represents a single playable map (Main Dungeon, Wizard Tower, or Safe Plaza).
///
/// Tile legend:
///   S = Start, # = Wall, . = Path, $ = Gold, ~ = Fountain (decorative/solid)
///   N = Alchemist Note (gives hint about finding the cauldron)
///   C = Alchemy Cauldron (brew potions)
///   b/r/y = Blue / Red / Gold Key
///   B/R/Y = Blue / Red / Gold Locked Door
///   W = Wizard Tower Portal (opens Wizard Tower map)
///   T = Treasure Vault Portal (opens Safe Plaza map)
///   P = Potion Stall & Fountain (Safe Plaza)
///   F = Weapon Forge (Safe Plaza)
///   A = Costume & Color Wardrobe (Safe Plaza)
///   D = Return Portal back to Main Dungeon
///   E = Exit (only in the Wizard Tower, bottom row)
/// </summary>
public class Maze
{
    // Position of the plaza fountain on the map; its tiles are stored as '~' in the layout
    private const int FountainLeft = 8;
    private const int FountainTop = 3;

    // Picture drawn over the '~' tiles, one character per tile
    private static readonly string[] FountainArt =
    [
        "  . : .  ",
        " ' .|. ' ",
        " :(___): ",
        " ' | | ' ",
        "(~~~~~~~)",
        " \\_____/ "
    ];

    private readonly string[] _initialLayout;
    private char[][] _grid;

    public MapType Type { get; }
    public string MapTitle { get; }
    public bool AllowEncounters { get; }
    public int EncounterChancePercent { get; }
    public int TotalGold { get; private set; }
    public int Rows => _grid.Length;
    public int StartX { get; private set; }
    public int StartY { get; private set; }

    public Maze(MapType type, string mapTitle, string[] layout, bool allowEncounters, int encounterChancePercent)
    {
        Type = type;
        MapTitle = mapTitle;
        _initialLayout = layout;
        AllowEncounters = allowEncounters;
        EncounterChancePercent = encounterChancePercent;
        _grid = new char[_initialLayout.Length][];
        Reset();
    }

    public static Maze CreateMainDungeon()
    {
        // 20 rows x 32 columns — expanded dungeon with note, cauldron, keys, locked doors & portals (no exit here)
        // Keys (b/r/y), Note (N), and Cauldron (C) are all reachable first; R guards T, while B and Y together
        // guard W, because the tower holds the only exit of the game.
        string[] layout =
        [
            "S..N...#.....$.....#....y......#",
            "###.##.#.###.#####.#.#########.#",
            "#...##...#.#.#...#.#.#.......#.#",
            "#.######.#.#.#.#.#.#.#.#####.#.#",
            "#.#...$#.#...#.#.#...#.#...#.#.#",
            "#.#.##.#.#####.#.#####.#.#.#...#",
            "#...#..#...$...#.....#...#.###B#",
            "######.#####.#######.#####.###Y#",
            "#..b...#...#.#..C..#.#...#.###W#",
            "#.######.#.#.#.###.#.#.#.#.#####",
            "#.#....#.#.#.#...#.#...#.#.#####",
            "#.#.##.#.#.#.###.#.#####.#.....#",
            "#...##.#.#...#...#.....#.#####.#",
            "######.#.#####.#######.#.#...#.#",
            "#..$...#...r...#.....#.#.#.#.#.#",
            "#.######.#######.###.#.#.#.#.#.#",
            "#.#....#.........#...#.###.#T#.#",
            "#.#.##.###########.#.#.###R###.#",
            "#...##....$........#.....$.#...#",
            "######.#############.#######.###"
        ];
        // 12% encounter chance per step (after the safe cooldown steps set in Game)
        return new Maze(MapType.MainDungeon, "GRAND WIZARD DUNGEON", layout, allowEncounters: true, encounterChancePercent: 12);
    }

    public static Maze CreateWizardTower()
    {
        // 13 rows x 25 columns — second dungeon map opened via W portal
        string[] layout =
        [
            "D#...$...#.....$...#...$#",
            ".#.#####.#.#######.#.##.#",
            ".#.#...#...#..C..#...##.#",
            ".....#.#####.###.######.#",
            "####.#.....#.#...#....#.#",
            "#..$...###.#.#.###.##.#.#",
            "#.####.#.#.#.#.....##.#.#",
            "#.#....#.#.#.########.#.#",
            "#.#.##.#.#......$...#...#", 
            "#...##...#.########.###.#",
            "######.###.#......#...#.#",
            "#..$.......#.####.###.#.#",
            "############.######...#E#"
        ];
        // 10% encounter chance per step in the tower, the last area before the exit
        return new Maze(MapType.WizardTower, "ARCANE WIZARD TOWER", layout, allowEncounters: true, encounterChancePercent: 10);
    }

    public static Maze CreateSafePlaza()
    {
        // 13 rows x 25 columns — peaceful town square with NO random encounters
        string[] cleanLayout =
        [
            "#########################",
            "#..#.................#..#",
            "#..#.P.............F.#..#",
            "#.......~~~~~~~~~.......#",
            "#.......~~~~~~~~~.......#",
            "#.......~~~~~~~~~.......#",
            "#.......~~~~~~~~~.......#",
            "#.......~~~~~~~~~.......#",
            "#.......~~~~~~~~~.......#",
            "#.......................#",
            "#..#.C.............A.#..#",
            "#..#........D........#..#",
            "#########################"
        ];
        // Safe zone: random encounters are completely disabled here (0%)
        return new Maze(MapType.SafePlaza, "TREASURE VAULT PLAZA (SAFE)", cleanLayout, allowEncounters: false, encounterChancePercent: 0);
    }

    /// <summary>
    /// Restores the map to its original state so all gold, keys, and doors reset on restart.
    /// </summary>
    public void Reset()
    {
        TotalGold = 0;
        StartX = 0;
        StartY = 0;

        for (int i = 0; i < _initialLayout.Length; i++)
        {
            _grid[i] = _initialLayout[i].ToCharArray();
        }

        for (int row = 0; row < _grid.Length; row++)
        {
            for (int col = 0; col < _grid[row].Length; col++)
            {
                char tile = _grid[row][col];
                if (tile == '$') TotalGold++;
                if (tile == 'S' || tile == 'D')
                {
                    StartX = col;
                    StartY = row;
                }
            }
        }
    }

    public bool IsInside(int x, int y)
    {
        return y >= 0 && y < _grid.Length && x >= 0 && x < _grid[y].Length;
    }

    public char GetTile(int x, int y)
    {
        if (!IsInside(x, y))
        {
            throw new ArgumentOutOfRangeException($"Coordinates ({x}, {y}) are outside the map.");
        }
        return _grid[y][x];
    }

    public void SetTile(int x, int y, char value)
    {
        if (IsInside(x, y))
        {
            _grid[y][x] = value;
        }
    }

    // Walls (#) and fountain water (~, *) block player movement
    public static bool IsSolidTile(char tile)
    {
        return tile is '#' or '~' or '*';
    }

    public static bool IsExitTile(char tile) => tile == 'E';
    public static bool IsLockedDoor(char tile) => tile is 'B' or 'R' or 'Y';
    public static bool IsKeyTile(char tile) => tile is 'b' or 'r' or 'y';
    public static bool IsNoteTile(char tile) => tile == 'N';
    public static bool IsCauldronTile(char tile) => tile == 'C';
    public static bool IsWizardTowerPortal(char tile) => tile == 'W';
    public static bool IsSafePlazaPortal(char tile) => tile == 'T';
    public static bool IsReturnPortal(char tile) => tile == 'D';
    public static bool IsPotionStall(char tile) => tile == 'P';
    public static bool IsForgeTile(char tile) => tile == 'F';
    public static bool IsWardrobeTile(char tile) => tile == 'A';

    public static string GetKeyNameForDoor(char doorTile) => doorTile switch
    {
        'B' => Inventory.BlueKey,
        'R' => Inventory.RedKey,
        'Y' => Inventory.GoldKey,
        _ => ""
    };

    public static string GetKeyNameForTile(char keyTile) => keyTile switch
    {
        'b' => Inventory.BlueKey,
        'r' => Inventory.RedKey,
        'y' => Inventory.GoldKey,
        _ => ""
    };

    /// <summary>
    /// Every walkable tile can trigger an encounter except the start (S, or D in the tower) and exit (E).
    /// </summary>
    public bool CanTriggerEncounter(int x, int y)
    {
        if (!AllowEncounters) return false; // Never trigger encounters in the Safe Plaza
        char tile = GetTile(x, y);
        return !IsSolidTile(tile) && !IsExitTile(tile) && !IsReturnPortal(tile) && tile != 'S';
    }

    /// <summary>
    /// Draws the current map with color coding and the player's custom avatar symbol & color.
    /// </summary>
    public void Draw(Player player)
    {
        Console.ForegroundColor = Type == MapType.SafePlaza ? ConsoleColor.Green : ConsoleColor.Cyan;
        Console.WriteLine($"=== {MapTitle} ===");
        Console.ResetColor();

        for (int row = 0; row < _grid.Length; row++)
        {
            for (int col = 0; col < _grid[row].Length; col++)
            {
                if (row == player.Y && col == player.X)
                {
                    Console.ForegroundColor = player.AvatarColor;
                    Console.Write(player.AvatarSymbol);
                }
                else
                {
                    char tile = _grid[row][col];
                    Console.ForegroundColor = tile switch
                    {
                        '#' => ConsoleColor.DarkGray,
                        '.' => ConsoleColor.Gray,
                        'S' or 'D' => ConsoleColor.Cyan,
                        'E' => ConsoleColor.Green,
                        '$' => ConsoleColor.DarkYellow,
                        'N' => ConsoleColor.White,
                        'C' => ConsoleColor.Magenta,
                        'W' => ConsoleColor.DarkCyan,
                        'T' => ConsoleColor.Yellow,
                        'P' => ConsoleColor.Green,
                        'F' => ConsoleColor.DarkRed,
                        'A' => ConsoleColor.Magenta,
                        '~' or '*' => ConsoleColor.Blue,
                        'b' or 'B' => ConsoleColor.Blue,
                        'r' or 'R' => ConsoleColor.Red,
                        'y' or 'Y' => ConsoleColor.Yellow,
                        _ => ConsoleColor.White
                    };
                    // Walls and the fountain stay simple in the map data but are drawn as pictures
                    char displayTile = tile switch
                    {
                        '#' => '█',
                        '~' => FountainArt[row - FountainTop][col - FountainLeft],
                        _ => tile
                    };
                    Console.Write(displayTile);
                }
            }
            Console.WriteLine();
        }
        Console.ResetColor();
    }
}
