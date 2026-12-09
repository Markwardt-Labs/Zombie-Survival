namespace Markwardt.ZombieSurvival;

/// <summary>The multipliers of one difficulty. Normal is all ones, so it leaves every number of the game as it was.</summary>
public sealed record DifficultyRules
{
    /// <summary>Gets the rules of the normal difficulty, which change nothing.</summary>
    public static DifficultyRules Normal { get; } = new() { Level = DifficultyLevel.Normal, Name = "Normal", Description = "The game as designed." };

    /// <summary>Gets the rules of every difficulty in order.</summary>
    public static IReadOnlyList<DifficultyRules> All { get; } =
    [
        new()
        {
            Level = DifficultyLevel.Easy,
            Name = "Easy",
            Description = "Weaker zombies in fewer numbers, more loot, gentler dangers.",
            ZombieHealth = 0.8f,
            ZombieDensity = 0.8f,
            DetectRange = 0.85f,
            DamageTaken = 0.75f,
            LootAmount = 1.3f,
            RaidSize = 0.7f,
            RaidFrequency = 0.8f,
            HordeFrequency = 0.8f,
            EventFrequency = 0.9f,
            HostileFrequency = 0.7f,
        },
        Normal,
        new()
        {
            Level = DifficultyLevel.Hard,
            Name = "Hard",
            Description = "Tougher zombies in greater numbers who notice you sooner, less loot, harsher dangers.",
            ZombieHealth = 1.25f,
            ZombieDensity = 1.2f,
            DetectRange = 1.15f,
            DamageTaken = 1.3f,
            LootAmount = 0.8f,
            RaidSize = 1.3f,
            RaidFrequency = 1.25f,
            HordeFrequency = 1.25f,
            EventFrequency = 1.15f,
            HostileFrequency = 1.3f,
            ZombieTint = new Color(0.93f, 0.9f, 0.9f),
        },
        new()
        {
            Level = DifficultyLevel.Nightmare,
            Name = "Nightmare",
            Description = "Brutal zombies in swarms, scarce loot, relentless dangers.",
            ZombieHealth = 1.6f,
            ZombieDensity = 1.4f,
            DetectRange = 1.3f,
            DamageTaken = 1.7f,
            LootAmount = 0.6f,
            RaidSize = 1.7f,
            RaidFrequency = 1.6f,
            HordeFrequency = 1.6f,
            EventFrequency = 1.3f,
            HostileFrequency = 1.7f,
            ZombieTint = new Color(0.8f, 0.72f, 0.72f),
        },
    ];

    public required DifficultyLevel Level { get; init; }

    public required string Name { get; init; }

    /// <summary>Gets the line shown as a tooltip when starting a game.</summary>
    public required string Description { get; init; }

    /// <summary>Gets the factor on the health of zombies.</summary>
    public float ZombieHealth { get; init; } = 1f;

    /// <summary>Gets the factor on how many zombies fill buildings, skirmishes and hordes.</summary>
    public float ZombieDensity { get; init; } = 1f;

    /// <summary>Gets the factor on how far zombies notice players.</summary>
    public float DetectRange { get; init; } = 1f;

    /// <summary>Gets the factor on the damage players take from hits.</summary>
    public float DamageTaken { get; init; } = 1f;

    /// <summary>Gets the factor on how much a search turns up.</summary>
    public float LootAmount { get; init; } = 1f;

    /// <summary>Gets the factor on how many zombies a raid has.</summary>
    public float RaidSize { get; init; } = 1f;

    /// <summary>Gets the factor on how often raids come: above one they come sooner.</summary>
    public float RaidFrequency { get; init; } = 1f;

    /// <summary>Gets the factor on how often hordes come: above one they come sooner and more often (<see cref="HordeProfile.Frequent(float)"/>).</summary>
    public float HordeFrequency { get; init; } = 1f;

    /// <summary>Gets the factor on how often world events happen.</summary>
    public float EventFrequency { get; init; } = 1f;

    /// <summary>Gets the color the figures of the dead are multiplied by: white on easy and normal, and a greyer, redder and more rotten look the harder it gets, so the tougher dead look the part.</summary>
    public Color ZombieTint { get; init; } = Colors.White;

    /// <summary>Gets the factor on how often enemy survivors turn up.</summary>
    public float HostileFrequency { get; init; } = 1f;

    /// <summary>Returns the rules of a difficulty.</summary>
    public static DifficultyRules For(DifficultyLevel level)
        => All.FirstOrDefault(d => d.Level == level) ?? Normal;

    /// <summary>Returns the rules for a saved or sent number, normal when it is unknown.</summary>
    public static DifficultyRules For(int level)
        => Enum.IsDefined((DifficultyLevel)level) ? For((DifficultyLevel)level) : Normal;

    /// <summary>Returns a count of zombies scaled for the density, at least one when there was any.</summary>
    public int Zombies(int count)
        => Scaled(count, ZombieDensity);

    /// <summary>Returns the number of raiders scaled for the raid size, at least one when there was any.</summary>
    public int Raiders(int count)
        => Scaled(count, RaidSize);

    /// <summary>Returns the seconds between raids scaled for how often they come.</summary>
    public float RaidInterval(float seconds)
        => seconds / RaidFrequency;

    /// <summary>Returns the seconds between world events scaled for how often they happen.</summary>
    public float EventCooldown(float seconds)
        => seconds / EventFrequency;

    /// <summary>Returns the seconds between scouts scaled for how often enemy survivors come.</summary>
    public float ScoutInterval(float seconds)
        => seconds / HostileFrequency;

    /// <summary>Returns the damage a player takes from a hit.</summary>
    public float Damage(float damage)
        => damage * DamageTaken;

    /// <summary>Scales a search result for the loot amount: each stack grows or shrinks by the factor, rounding at random by the fraction, and a search always keeps at least one item. Normal returns the list as it is and uses no random numbers.</summary>
    public List<(string Id, int Count)> Loot(List<(string Id, int Count)> loot, SeededRandom random)
    {
        if (Math.Abs(LootAmount - 1f) < 0.0001f)
        {
            return loot;
        }

        List<(string Id, int Count)> scaled = [];
        foreach ((string id, int count) in loot)
        {
            float exact = count * LootAmount;
            int whole = (int)exact;
            int next = whole + (random.Chance(exact - whole) ? 1 : 0);
            if (next > 0)
            {
                scaled.Add((id, next));
            }
        }

        if (scaled.Count == 0 && loot.Count > 0)
        {
            scaled.Add((loot[0].Id, 1));
        }

        return scaled;
    }

    private static int Scaled(int count, float factor)
        => Math.Abs(factor - 1f) < 0.0001f || count <= 0 ? count : Math.Max(1, (int)MathF.Round(count * factor));
}
