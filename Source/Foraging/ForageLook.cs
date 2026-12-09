namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of what a foraging site looks like from its state: a picked plant shows bare until it regrows, and a rain barrel shows how much water it holds.</summary>
public static class ForageLook
{
    /// <summary>Returns whether a plant site shows picked bare at a game second, which is exactly while it has nothing to pick.</summary>
    public static bool PlantPicked(ForageState state, int site, double now)
        => !state.PlantReady(site, now);

    /// <summary>The stage of a plant with fruit on it.</summary>
    public static readonly int PlantRipe = 0;

    /// <summary>The stage of a plant stripped bare.</summary>
    public static readonly int PlantBare = 1;

    /// <summary>The stage of a picked plant that is regrowing: the last share of the wait shows new growth.</summary>
    public static readonly int PlantSprouting = 2;

    /// <summary>The share of the regrow time, at the end, in which a picked plant shows new growth.</summary>
    public static readonly double SproutShare = 0.4;

    /// <summary>The farthest from a site, across and up, in pixels, that someone's hands count as at the plant or the barrel.</summary>
    public static readonly Vector2 HandReach = new(34f, 26f);

    /// <summary>Returns the stage of a plant site at a game second: ripe, bare just after the pick, or sprouting when the regrowth is well on.</summary>
    public static int PlantStage(ForageState state, int site, double now)
    {
        double wait = state.PlantWait(site, now);
        if (wait <= 0.0)
        {
            return PlantRipe;
        }

        return wait <= ForageRules.RegrowSeconds * SproutShare ? PlantSprouting : PlantBare;
    }

    /// <summary>Returns whether the hands of someone at a place are on a site: a basket under a plant or a bucket at a barrel, within <see cref="HandReach"/>.</summary>
    public static bool HandsOn(ForageKind kind, CrewTool tool, Vector2 site, Vector2 hands)
        => ((kind == ForageKind.Plant && tool == CrewTool.Basket) || (kind == ForageKind.Barrel && tool == CrewTool.Bucket))
            && Math.Abs(hands.X - site.X) <= HandReach.X && Math.Abs(hands.Y - site.Y) <= HandReach.Y;

    /// <summary>Returns the picture level of a barrel holding some water units, from zero (dry) to the capacity.</summary>
    public static int BarrelLevel(int units)
        => Math.Clamp(units, 0, ForageRules.BarrelCapacity);

    /// <summary>Returns the key of what a site shows now, so a view only repaints when it changes.</summary>
    public static int Key(ForageSite site, ForageState state, double now)
        => site.Kind switch
        {
            ForageKind.Plant => PlantStage(state, site.Id, now),
            ForageKind.Barrel => BarrelLevel(state.Water(site.Id)),
            _ => 0,
        };
}
