namespace Markwardt.ZombieSurvival;

/// <summary>The pure numbers of the player skills: the experience each level needs, what a level gives and the perks at levels 3, 5, 8 and 10.</summary>
public static partial class SkillRules
{
    /// <summary>The highest level of a skill.</summary>
    public static readonly int MaxLevel = 10;

    /// <summary>Experience for a melee blow that lands.</summary>
    public static readonly int HitXp = 2;

    /// <summary>Extra melee experience for a kill.</summary>
    public static readonly int KillXp = 5;

    /// <summary>Scavenging experience for searching a container.</summary>
    public static readonly int SearchXp = 8;

    /// <summary>Stealth experience for each <see cref="SneakInterval"/> spent near an unaware zombie.</summary>
    public static readonly int SneakXp = 1;

    /// <summary>The distance from an unaware zombie at which walking by trains stealth.</summary>
    public static readonly float SneakRange = 200f;

    /// <summary>The seconds of sneaking near unaware zombies for one <see cref="SneakXp"/>.</summary>
    public static readonly float SneakInterval = 2f;

    /// <summary>Crafting experience for one craft.</summary>
    public static readonly int CraftXp = 10;

    /// <summary>Medicine experience for using one healing item.</summary>
    public static readonly int MedicineXp = 6;

    private static readonly int[] thresholds = [0, 40, 100, 180, 290, 430, 610, 840, 1130, 1500, 1950];

    private static readonly SkillPerk[] perks =
    [
        new(SkillKind.Melee, 3, "Sure Grip", "Weapons wear out 20% slower"),
        new(SkillKind.Melee, 5, "Heavy Swing", "Hits one more zombie per swing"),
        new(SkillKind.Melee, 8, "Practiced Form", "Another 8% damage"),
        new(SkillKind.Melee, 10, "Whirlwind", "Also hits zombies behind you"),
        new(SkillKind.Scavenging, 3, "Light Fingers", "Searches take 10% less time"),
        new(SkillKind.Scavenging, 5, "Keen Eye", "Found stacks hold one more"),
        new(SkillKind.Scavenging, 6, "Sharp Nose", "Searches take another 6% less time"),
        new(SkillKind.Scavenging, 8, "Eye for Value", "Another 8% chance of an extra item"),
        new(SkillKind.Scavenging, 10, "Treasure Hunter", "Searches give at least two items"),
        new(SkillKind.Stealth, 3, "Crouch Walk", "Steps 5% quieter"),
        new(SkillKind.Stealth, 5, "Soft Steps", "Footsteps another 10% quieter"),
        new(SkillKind.Stealth, 8, "Shadow", "Hide with zombies 15% closer"),
        new(SkillKind.Stealth, 10, "Ghost", "Another 10% quieter"),
        new(SkillKind.Medicine, 3, "Iron Stomach", "Half the chance of sickness from dirty water"),
        new(SkillKind.Medicine, 5, "Steady Hands", "Medicine restores 15 stamina"),
        new(SkillKind.Medicine, 6, "Herbwise", "Effects of medicines and herb brews last a quarter longer"),
        new(SkillKind.Medicine, 8, "Triage", "Gas, fire and poison hurt 10% less"),
        new(SkillKind.Medicine, 10, "Field Surgeon", "Healing items heal 15% more"),
        new(SkillKind.Crafting, 3, "Tidy Bench", "4% more chance to keep materials"),
        new(SkillKind.Crafting, 5, "Salvager", "5% more chance to keep materials"),
        new(SkillKind.Crafting, 6, "Home Cook", "Hot dishes heal 10% more"),
        new(SkillKind.Crafting, 8, "Careful Cuts", "6% more chance to keep materials"),
        new(SkillKind.Crafting, 10, "Master Crafter", "10% more chance to keep materials"),
        new(SkillKind.Marksmanship, 3, "Steady Draw", "Reloads take 15% less time"),
        new(SkillKind.Marksmanship, 5, "Retriever", "Arrows and thrown blades come back more often"),
        new(SkillKind.Marksmanship, 8, "Long Eye", "Bows and guns reach 10% farther"),
        new(SkillKind.Marksmanship, 10, "Deadeye", "Another 10% damage from bows, guns and throws"),
        new(SkillKind.Mechanics, 3, "Spare Wire", "Set one more trap at a time"),
        new(SkillKind.Mechanics, 5, "Tight Springs", "Traps hold a zombie 25% longer"),
        new(SkillKind.Mechanics, 8, "Salvager's Eye", "A broken trap gives back some scrap"),
        new(SkillKind.Mechanics, 10, "Field Engineer", "Repair kits mend 15% more"),
    ];

    /// <summary>Returns the experience needed in total to reach a level.</summary>
    public static int XpFor(int level)
        => thresholds[Math.Clamp(level, 0, MaxLevel)];

    /// <summary>Returns the level an amount of experience gives.</summary>
    public static int LevelOf(int xp)
    {
        int level = 0;
        while (level < MaxLevel && xp >= thresholds[level + 1])
        {
            level++;
        }

        return level;
    }

    /// <summary>Returns the experience gained into the current level and what the whole level needs; both are 0 at the highest level.</summary>
    public static (int Into, int Needed) Progress(int xp)
    {
        int level = LevelOf(xp);
        return level >= MaxLevel ? (0, 0) : (xp - thresholds[level], thresholds[level + 1] - thresholds[level]);
    }

    /// <summary>Returns the display name of a skill.</summary>
    public static string Name(SkillKind kind)
        => kind.ToString();

    /// <summary>Returns a short line on what a skill does and how it is trained.</summary>
    public static string Blurb(SkillKind kind)
        => kind switch
        {
            SkillKind.Melee => "Damage and swing speed. Trained by hitting and killing.",
            SkillKind.Scavenging => "Faster searches and more loot. Trained by searching.",
            SkillKind.Stealth => "Quieter steps and easier hiding. Trained by slipping past unaware zombies.",
            SkillKind.Medicine => "Healing items heal more and gas, fire and poison hurt less. Trained by healing.",
            SkillKind.Marksmanship => "Harder bows, guns and throws, and faster reloads. Trained by hitting with them.",
            SkillKind.Mechanics => "Stronger traps and repairs. Trained by setting traps, catching zombies and mending gear.",
            _ => "A chance to keep materials when crafting. Trained by crafting.",
        };

    /// <summary>Returns the perks of a skill, at levels 3, 5, 8 and 10, and for scavenging, medicine and crafting also at 6.</summary>
    public static IReadOnlyList<SkillPerk> Perks(SkillKind kind)
        => perks.Where(p => p.Kind == kind).ToList();

    /// <summary>Returns the perks to list at a level: the ones unlocked and only the next one still ahead.</summary>
    public static IReadOnlyList<SkillPerk> ShownPerks(SkillKind kind, int level)
    {
        List<SkillPerk> all = Perks(kind).OrderBy(p => p.Level).ToList();
        int ahead = all.FindIndex(p => p.Level > level);
        return ahead < 0 ? all : all.Take(ahead + 1).ToList();
    }

    /// <summary>Returns whether a skill is listed: it has experience.</summary>
    public static bool Shown(int xp)
        => xp > 0;

    /// <summary>Returns whether a level has unlocked a perk level.</summary>
    public static bool Unlocked(int level, int perkLevel)
        => level >= perkLevel;

    /// <summary>Returns the perk a skill unlocks exactly at a level, or null.</summary>
    public static SkillPerk? PerkAt(SkillKind kind, int level)
        => perks.FirstOrDefault(p => p.Kind == kind && p.Level == level);

    /// <summary>Returns the multiplier on melee damage.</summary>
    public static float MeleeDamage(int level)
        => 1f + (0.04f * level) + (Unlocked(level, 8) ? 0.08f : 0f);

    /// <summary>Returns the chance that a hit does not wear the weapon.</summary>
    public static float WearSaved(int level)
        => Unlocked(level, 3) ? 0.2f : 0f;

    /// <summary>Returns the multiplier on the chance that dirty water makes the player sick.</summary>
    public static float SicknessFactor(int level)
        => Unlocked(level, 3) ? 0.5f : 1f;

    /// <summary>Returns the multiplier on the time a swing takes.</summary>
    public static float SwingTime(int level)
        => 1f - (0.03f * level);

    /// <summary>Returns how many more zombies than usual one swing can hit.</summary>
    public static int ExtraTargets(int level)
        => Unlocked(level, 5) ? 1 : 0;

    /// <summary>Returns whether swings also hit what is behind the player.</summary>
    public static bool Whirlwind(int level)
        => Unlocked(level, 10);

    /// <summary>Returns the multiplier on the time a search takes.</summary>
    public static float SearchTime(int level)
        => (1f - (0.04f * level)) * (Unlocked(level, 3) ? 0.9f : 1f) * (Unlocked(level, 6) ? 0.94f : 1f);

    /// <summary>Returns the chance that a search turns up one more item.</summary>
    public static float ExtraItemChance(int level)
        => (0.05f * level) + (Unlocked(level, 8) ? 0.08f : 0f);

    /// <summary>Improves what a search found: a chance of one more item, bigger stacks from level 5 and at least two items from level 10. The roll gives the extra item.</summary>
    public static void ImproveLoot(List<(string Id, int Count)> loot, int level, SeededRandom random, Func<(string Id, int Count)?> roll)
    {
        if (level <= 0)
        {
            return;
        }

        bool extra = random.Chance(ExtraItemChance(level)) || (Unlocked(level, 10) && loot.Count < 2);
        if (extra && roll() is { } more)
        {
            loot.Add(more);
        }

        if (!Unlocked(level, 5))
        {
            return;
        }

        for (int i = 0; i < loot.Count; i++)
        {
            ItemDef def = ItemCatalog.Get(loot[i].Id);
            if (def.MaxStack > 1 && loot[i].Count < def.MaxStack)
            {
                loot[i] = (loot[i].Id, loot[i].Count + 1);
            }
        }
    }

    /// <summary>Returns the multiplier on the noise of walking and running.</summary>
    public static float Noise(int level)
        => (1f - (0.03f * level)) * (Unlocked(level, 3) ? 0.95f : 1f) * (Unlocked(level, 5) ? 0.9f : 1f) * (Unlocked(level, 10) ? 0.9f : 1f);

    /// <summary>Returns the multiplier on how close a zombie may be for the player to hide.</summary>
    public static float HideDistance(int level)
        => (1f - (0.04f * level)) * (Unlocked(level, 8) ? 0.85f : 1f);

    /// <summary>Returns the multiplier on the health healing items give.</summary>
    public static float Heal(int level)
        => (1f + (0.05f * level)) * (Unlocked(level, 10) ? 1.15f : 1f);

    /// <summary>Returns the stamina a medicine item restores on top of its own.</summary>
    public static float MedicineStamina(int level)
        => Unlocked(level, 5) ? 15f : 0f;

    /// <summary>Returns the multiplier on damage over time such as gas, fire and poison.</summary>
    public static float DamageOverTime(int level)
        => (1f - (0.03f * level)) * (Unlocked(level, 8) ? 0.9f : 1f);

    /// <summary>Returns the chance a craft keeps one of each material.</summary>
    public static float SaveChance(int level)
        => (0.03f * level) + (Unlocked(level, 3) ? 0.04f : 0f) + (Unlocked(level, 5) ? 0.05f : 0f) + (Unlocked(level, 8) ? 0.06f : 0f) + (Unlocked(level, 10) ? 0.1f : 0f);

    /// <summary>Returns a line on what a level of a skill gives.</summary>
    public static string Summary(SkillKind kind, int level)
        => kind switch
        {
            SkillKind.Melee => $"{Percent(MeleeDamage(level) - 1f)} damage, {Percent(1f - SwingTime(level))} faster swings",
            SkillKind.Scavenging => $"{Percent(1f - SearchTime(level))} faster searches, {Percent(ExtraItemChance(level))} chance of an extra item",
            SkillKind.Stealth => $"{Percent(1f - Noise(level))} less noise, hide with zombies {Percent(1f - HideDistance(level))} closer",
            SkillKind.Medicine => $"{Percent(Heal(level) - 1f)} more healing, {Percent(1f - DamageOverTime(level))} less gas, fire and poison",
            SkillKind.Marksmanship => $"{Percent(RangedDamage(level) - 1f)} ranged damage, {Percent(1f - ReloadTime(level))} faster reloads",
            SkillKind.Mechanics => $"{Percent(TrapDamage(level) - 1f)} trap damage, {Percent(KitBonus(level))} stronger repairs",
            _ => $"{Percent(SaveChance(level))} chance to keep the materials",
        };

    private static string Percent(float value)
        => $"{MathF.Round(value * 100f):0}%";
}
