namespace Markwardt.ZombieSurvival;

/// <summary>What the dead show for the health and speed the campaign has given them (<see cref="ZombieRoster.HealthFactor"/> and <see cref="ZombieRoster.SpeedFactor"/>): dark veins that creep up the neck and gnarls of thickened hide that grow out of the back, more of them with every group.</summary>
public static class CampaignHideRules
{
    /// <summary>The most growths a body carries, reached at the last group.</summary>
    public static readonly int MostGrowths = 4;

    // Gnarls and veins in turn: behind the shoulder, at the neck, over the belly and high on the back. The first is a gnarl, which shows in the outline from the start.
    private static readonly (int Variant, float X, float Y)[] places = [(1, 0.06f, 0.68f), (0, 0.55f, 0.74f), (2, 0.55f, 0.5f), (3, 0.1f, 0.8f)];

    /// <summary>Returns how many growths the dead of a group carry: none at the first, one more for each group after.</summary>
    public static int Stage(int group)
        => ZombieRoster.Clamp(group) - 1;

    /// <summary>Returns the growths of a stage for a seed, each as a variant and a place on the body in the shares of <see cref="WoundArt.Marks"/>. A later stage keeps those of the earlier ones.</summary>
    public static IReadOnlyList<(int Variant, float X, float Y)> Marks(int seed, int stage)
        => places.Take(Math.Clamp(stage, 0, MostGrowths)).Select((p, i) => (p.Variant, p.X + (Jitter(seed, i) * 0.03f), p.Y + (Jitter(seed, i + 7) * 0.02f))).ToList();

    /// <summary>Returns whether a variant is a gnarl of hide, which stands out past the outline of the back, and not a vein under the skin.</summary>
    public static bool Protrudes(int variant)
        => variant % 2 == 1;

    private static int Jitter(int seed, int salt)
        => (int)((((uint)seed * 2654435761u) + ((uint)salt * 40503u)) >> 13) % 3 - 1;
}
