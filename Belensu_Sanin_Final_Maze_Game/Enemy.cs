namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Represents a monster the wizard can fight in a combat encounter.
/// </summary>
public class Enemy
{
    public string Name { get; }
    public string Description { get; }
    public string Symbol { get; }
    public ConsoleColor Color { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Attack { get; }
    public int GoldReward { get; }
    public string IngredientDrop { get; }
    public string AsciiArt { get; } // Picture shown when the monster appears

    // Convenience property used to check if the combat loop should continue
    public bool IsAlive => Health > 0;

    public Enemy(
        string name,
        string description,
        string symbol,
        ConsoleColor color,
        int maxHealth,
        int attack,
        int goldReward,
        string ingredientDrop,
        string asciiArt)
    {
        Name = name;
        Description = description;
        Symbol = symbol;
        Color = color;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Attack = attack;
        GoldReward = goldReward;
        IngredientDrop = ingredientDrop;
        AsciiArt = asciiArt;
    }

    // Applies incoming spell damage and clamps HP so it never drops below zero
    public int TakeDamage(int damage)
    {
        int actual = Math.Max(0, damage);
        Health = Math.Max(0, Health - actual);
        return actual;
    }

    /// <summary>
    /// Creates one of three distinct monster types at random.
    /// </summary>
    public static Enemy CreateRandomEnemy(Random rng)
    {
        int roll = rng.Next(100); // 0-99 roll determines which monster spawns

        if (roll < 45) // 45% chance: weakest enemy (Goblin)
        {
            return new Enemy(
                name: "Goblin Raider",
                description: "A sneaky tunnel goblin carrying stolen herbs.",
                symbol: "g",
                color: ConsoleColor.Green,
                maxHealth: 32,
                attack: 9,
                goldReward: 2,
                ingredientDrop: Inventory.MoonleafHerb,
                asciiArt: MonsterArt.Goblin
            );
        }
        else if (roll < 80) // 35% chance: medium enemy (Slime)
        {
            return new Enemy(
                name: "Shadow Slime",
                description: "A pulsing blob of dark alchemy oozing across the stone.",
                symbol: "s",
                color: ConsoleColor.Magenta,
                maxHealth: 44,
                attack: 12,
                goldReward: 3,
                ingredientDrop: Inventory.SlimeGel,
                asciiArt: MonsterArt.Slime
            );
        }
        else // 20% chance: strongest enemy (Golem)
        {
            return new Enemy(
                name: "Arcane Golem",
                description: "A towering stone guardian powered by a glowing crystal.",
                symbol: "G",
                color: ConsoleColor.Red,
                maxHealth: 62,
                attack: 16,
                goldReward: 5,
                ingredientDrop: Inventory.CrystalShard,
                asciiArt: MonsterArt.Golem
            );
        }
    }
}
