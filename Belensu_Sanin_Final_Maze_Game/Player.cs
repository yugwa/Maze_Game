namespace Belensu_Sanin_Final_Maze_Game;

/// <summary>
/// Stores all statistics, customization (costume/color/weapon), and state for the player's wizard.
/// </summary>
public class Player
{
    public string Name { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    // Character customization (can be changed in the Safe Plaza!)
    public char AvatarSymbol { get; set; } = 'Æ';
    public ConsoleColor AvatarColor { get; set; } = ConsoleColor.Yellow;
    public string WeaponName { get; set; } = "Apprentice Oak Wand";

    // Core survival and combat stats
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Mana { get; private set; }
    public int MaxMana { get; }
    public int BaseAttack { get; }
    public int WeaponAttackBonus { get; private set; }
    public int BonusAttack { get; private set; }
    public int Shield { get; private set; }

    // Progress and score tracking
    public int Gold { get; set; }
    public int Moves { get; set; }
    public int WallHits { get; set; }
    public int MonstersDefeated { get; set; }
    public int PotionsBrewed { get; set; }
    public int DamageDealt { get; set; }
    public int DamageTaken { get; private set; } // HP actually lost (damage blocked by the shield is not counted)
    public Dictionary<string, int> HerbsUsed { get; } = []; // Ingredient name -> amount used for brewing
    public bool ReadAlchemyNote { get; set; }

    public bool IsAlive => Health > 0; // True while HP stays above zero
    public int TotalAttack => BaseAttack + WeaponAttackBonus + BonusAttack; // Combined attack power

    public Player(string name, int startX = 0, int startY = 0)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Explorer" : name.Trim();
        X = startX;
        Y = startY;

        MaxHealth = 100;
        Health = MaxHealth;
        MaxMana = 50;
        Mana = MaxMana;
        BaseAttack = 14;
        WeaponAttackBonus = 0;
        BonusAttack = 0;
        Shield = 0;
    }

    /// <summary>
    /// Applies incoming damage, absorbing as much as possible with the active Arcane Shield first.
    /// Returns the amount of damage actually dealt to Health.
    /// </summary>
    public int TakeDamage(int damage)
    {
        if (damage <= 0) return 0;

        int absorbed = Math.Min(Shield, damage);
        Shield -= absorbed;
        int remaining = damage - absorbed;

        int healthBefore = Health;
        Health = Math.Max(0, Health - remaining);
        DamageTaken += healthBefore - Health;
        return remaining;
    }

    // Restores HP up to MaxHealth and returns the actual amount healed
    public int Heal(int amount)
    {
        if (amount <= 0) return 0;
        int before = Health;
        Health = Math.Min(MaxHealth, Health + amount);
        return Health - before;
    }

    // Restores MP up to MaxMana and returns the actual amount recovered
    public int RestoreMana(int amount)
    {
        if (amount <= 0) return 0;
        int before = Mana;
        Mana = Math.Min(MaxMana, Mana + amount);
        return Mana - before;
    }

    // Used by the Safe Plaza healing fountain to refill HP and MP completely
    public void FullRestore()
    {
        Health = MaxHealth;
        Mana = MaxMana;
    }

    // Deducts MP if the player has enough; returns false otherwise
    public bool SpendMana(int amount)
    {
        if (amount < 0 || Mana < amount) return false;
        Mana -= amount;
        return true;
    }

    // Deducts gold at Plaza shops if the player can afford the item
    public bool SpendGold(int amount)
    {
        if (amount < 0 || Gold < amount) return false;
        Gold -= amount;
        return true;
    }

    public void AddShield(int amount)
    {
        if (amount > 0)
        {
            Shield += amount;
        }
    }

    public void AddBonusAttack(int amount)
    {
        if (amount > 0)
        {
            BonusAttack += amount;
        }
    }

    // Equips a newly bought weapon and updates its attack bonus
    public void EquipWeapon(string weaponName, int attackBonus)
    {
        WeaponName = weaponName;
        WeaponAttackBonus = attackBonus;
    }
}
