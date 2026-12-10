namespace Markwardt.ZombieSurvival;

/// <summary>The numbers and pure rules of the planter boxes: what can be sown, how long it takes, how long a watering lasts and what comes up.</summary>
public static class GardenRules
{
    /// <summary>The most planter boxes one player has out.</summary>
    public static readonly int MaxPerPlayer = 4;

    /// <summary>How far apart the middles of two boxes must be.</summary>
    public static readonly float Spacing = 36f;

    /// <summary>The seconds of damp soil one watering or a shower leaves.</summary>
    public static readonly float WaterSeconds = 300f;

    /// <summary>The share of <see cref="WaterSeconds"/> under which damp soil takes another watering.</summary>
    public static readonly float TopUpShare = 0.5f;

    /// <summary>The seconds it takes to harvest a box, before skills.</summary>
    public static readonly float HarvestSeconds = 2.2f;

    /// <summary>The seconds it takes to pour a can over a box.</summary>
    public static readonly float WaterPourSeconds = 1.4f;

    /// <summary>The seconds it takes to press seed into a box.</summary>
    public static readonly float SowSeconds = 1.2f;

    /// <summary>The stage of a ripe crop.</summary>
    public static readonly int RipeStage = 4;

    /// <summary>How far ahead of the player a box is set down.</summary>
    public static readonly float SetAhead = 24f;

    /// <summary>How far along the ground a player reaches a box from.</summary>
    public static readonly float ReachX = 30f;

    /// <summary>How far across the ground a player reaches a box from.</summary>
    public static readonly float ReachY = 18f;

    /// <summary>The seconds it takes to stand a kicked over box upright.</summary>
    public static readonly float UprightSeconds = 1.8f;

    /// <summary>The seconds a box stood upright again stays up whatever walks into it, so it can be stood up in a crowd.</summary>
    public static readonly float SteadySeconds = 6f;

    /// <summary>How far along the ground from its middle one of the dead runs into a box.</summary>
    public static readonly float TrampleX = 14f;

    /// <summary>How far across the ground from its foot one of the dead runs into a box.</summary>
    public static readonly float TrampleY = 7f;

    /// <summary>Returns whether one of the dead kicks a box over: only one after somebody, or marching with a horde, goes through it; one shuffling about walks past.</summary>
    public static bool Tramples(Vector2 box, Vector2 zombie, ZombieState state, bool horde)
        => (state is ZombieState.Chase or ZombieState.Attack || (horde && state == ZombieState.Wander))
            && Math.Abs(zombie.X - box.X) <= TrampleX
            && Math.Abs(zombie.Y - box.Y) <= TrampleY;

    /// <summary>Returns the growth a crop is left with after its box was kicked over: the start of the stage before the one it had.</summary>
    public static float TrampledGrowth(GardenCrop crop, float grown)
    {
        int stage = Stage(crop, grown) - 1;
        float share = stage >= 3 ? 0.62f : stage == 2 ? 0.34f : stage == 1 ? 0.1f : 0f;
        // A hair over the line, so the stage does not round down once more.
        return crop == GardenCrop.None || share <= 0f ? 0f : (share * GrowSeconds(crop)) + 0.01f;
    }

    /// <summary>Gets every crop that can be sown.</summary>
    public static IReadOnlyList<GardenCrop> Crops { get; } = [GardenCrop.Tomato, GardenCrop.Sweetcorn, GardenCrop.Pumpkin, GardenCrop.Onion, GardenCrop.Herbs];

    /// <summary>Returns the seed item of a crop.</summary>
    public static string SeedOf(GardenCrop crop)
        => crop switch
        {
            GardenCrop.Tomato => "seed_tomato",
            GardenCrop.Sweetcorn => "seed_corn",
            GardenCrop.Pumpkin => "seed_pumpkin",
            GardenCrop.Onion => "seed_onion",
            GardenCrop.Herbs => "seed_herbs",
            _ => string.Empty,
        };

    /// <summary>Returns the crop a seed item grows, or <see cref="GardenCrop.None"/> for anything else.</summary>
    public static GardenCrop CropOf(string itemId)
        => Crops.FirstOrDefault(c => SeedOf(c) == itemId);

    /// <summary>Returns the item a ripe crop is harvested as.</summary>
    public static string ProduceOf(GardenCrop crop)
        => crop switch
        {
            GardenCrop.Tomato => "tomato",
            GardenCrop.Sweetcorn => "sweetcorn",
            GardenCrop.Pumpkin => "pumpkin",
            GardenCrop.Onion => "onion",
            GardenCrop.Herbs => "herbs",
            _ => string.Empty,
        };

    /// <summary>Returns the plain name of a crop, lower case.</summary>
    public static string Name(GardenCrop crop)
        => crop switch
        {
            GardenCrop.Tomato => "tomatoes",
            GardenCrop.Sweetcorn => "sweetcorn",
            GardenCrop.Pumpkin => "pumpkins",
            GardenCrop.Onion => "onions",
            GardenCrop.Herbs => "herbs",
            _ => "nothing",
        };

    /// <summary>Returns what a gardener says looking over a crop at a stage.</summary>
    public static string Remark(GardenCrop crop, int stage)
        => stage switch
        {
            0 => $"Only dirt so far. The {Name(crop)} are in there.",
            1 => $"Shoots! The {Name(crop)} are up.",
            2 => $"Leafing out nicely, these {Name(crop)}.",
            3 => $"In flower. Not long now for the {Name(crop)}.",
            _ => $"The {Name(crop)} are ready to pick.",
        };

    /// <summary>Returns the seconds of damp soil a crop needs to ripen.</summary>
    public static float GrowSeconds(GardenCrop crop)
        => crop switch
        {
            GardenCrop.Tomato => 600f,
            GardenCrop.Sweetcorn => 660f,
            GardenCrop.Pumpkin => 780f,
            GardenCrop.Onion => 480f,
            GardenCrop.Herbs => 420f,
            _ => 1f,
        };

    /// <summary>Returns how far along a crop is, from 0 (just sown) to <see cref="RipeStage"/> (ready).</summary>
    public static int Stage(GardenCrop crop, float grown)
    {
        if (crop == GardenCrop.None)
        {
            return 0;
        }

        float share = grown / GrowSeconds(crop);
        return share >= 1f ? RipeStage : share >= 0.62f ? 3 : share >= 0.34f ? 2 : share >= 0.1f ? 1 : 0;
    }

    /// <summary>Returns whether boxes stand in a kind of zone: they need open sky.</summary>
    public static bool CanSetIn(ZoneKind zone)
        => zone is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof;

    /// <summary>Returns the water items a box can be watered with, the cheapest first so good water is kept.</summary>
    public static IReadOnlyList<string> Waters { get; } = ["water", "cleanwater", "springwater", "treatedwater", "purified"];

    /// <summary>Rolls what a ripe box gives: the produce, with a little more for a practised scavenger, and seed to sow again.</summary>
    public static List<(string Id, int Count)> Harvest(SeededRandom random, GardenCrop crop, int scavenging)
    {
        if (crop == GardenCrop.None)
        {
            return [];
        }

        int count = crop == GardenCrop.Pumpkin ? random.Int(2, 4) : random.Int(3, 6);
        if (scavenging >= 5)
        {
            count++;
        }

        return [(ProduceOf(crop), count), (SeedOf(crop), random.Chance(0.45f) ? 2 : 1)];
    }
}
