namespace Markwardt.ZombieSurvival;

/// <summary>Draws the enemy survivors with the ordinary character figure art in their own gear: a dark jacket, maroon trousers and a maroon beanie, and for a leader a dark red jacket and cap.</summary>
public static class HostileArt
{
    /// <summary>The number of different faces and builds.</summary>
    public static readonly int Variants = 6;

    private static readonly Dictionary<string, FigureFrames> cache = [];

    private static readonly Color[] jackets = [new(0.17f, 0.17f, 0.2f), new(0.23f, 0.19f, 0.16f), new(0.13f, 0.17f, 0.15f)];

    private static readonly Color maroon = new(0.3f, 0.04f, 0.06f);

    /// <summary>Returns the look of a hostile of a rank and variant.</summary>
    public static FigureLook Look(HostileKind kind, int variant)
    {
        SeededRandom random = SeededRandom.From(variant, 61, (int)kind);
        bool leader = kind == HostileKind.Leader;
        return FigureLook.Survivor(
            leader ? new Color(0.36f, 0.08f, 0.08f) : jackets[Math.Abs(variant) % jackets.Length],
            leader ? new Color(0.14f, 0.12f, 0.12f) : maroon,
            random.Pick([0, 1, 4, 6]),
            SurvivorLook.HairColors[random.Int(0, SurvivorLook.HairColors.Length)],
            SurvivorLook.Skins[random.Int(0, SurvivorLook.Skins.Length)],
            kind != HostileKind.Leader && random.Chance(0.3f)) with
        {
            Headwear = leader ? 1 : 2,
            Seed = variant,
        };
    }

    /// <summary>Returns the animation frames of a hostile, with their weapon in hand.</summary>
    public static FigureFrames Frames(HostileKind kind, int variant)
    {
        int wrapped = ((variant % Variants) + Variants) % Variants;
        string key = $"h{kind}:{wrapped}";
        if (!cache.TryGetValue(key, out FigureFrames? frames))
        {
            WeaponStyle style = ItemCatalog.Get(HostileStats.WeaponItem(kind, wrapped)).Style;
            FigureSheet sheet = FigureSheet.Build(Look(kind, wrapped), Enum.Parse<FigureWeapon>(style.ToString()));
            frames = new FigureFrames
            {
                Idle = sheet.Idle,
                Walk = sheet.Walk,
                Attack = sheet.Attack,
                Hurt = sheet.Hurt,
                Die = sheet.Die,
                Sprint = sheet.Sprint,
                Search = sheet.Search,
                HitFrame = FigureSheet.AttackHitFrame,
                Feet = FigureSheet.Feet,
            };
            cache[key] = frames;
        }

        return frames;
    }
}
