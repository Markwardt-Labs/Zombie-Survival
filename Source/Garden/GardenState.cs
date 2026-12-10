namespace Markwardt.ZombieSurvival;

/// <summary>The planter boxes of the city. The host changes them and tells everyone; they are saved with the game.</summary>
public sealed class GardenState
{
    private readonly List<Planter> planters = [];

    private int nextId = 1;

    /// <summary>Gets the boxes that stand.</summary>
    public IReadOnlyList<Planter> Planters => planters;

    /// <summary>Returns how many boxes a player has out.</summary>
    public int CountOf(string owner)
        => planters.Count(p => p.Owner == owner);

    /// <summary>Returns the box with a number, or null.</summary>
    public Planter? Find(int id)
        => planters.FirstOrDefault(p => p.Id == id);

    /// <summary>Returns whether a new box at a point would stand clear of the others in its zone.</summary>
    public bool Apart(int zone, Vector2 point)
        => planters.All(p => p.Zone != zone || p.Position.DistanceTo(point) >= GardenRules.Spacing);

    /// <summary>Sets a box down, or returns null when the player has all out already or another box is too close.</summary>
    public Planter? Place(int zone, Vector2 point, string owner)
    {
        if (CountOf(owner) >= GardenRules.MaxPerPlayer || !Apart(zone, point))
        {
            return null;
        }

        Planter planter = new() { Id = nextId++, Zone = zone, Position = point, Owner = owner };
        planters.Add(planter);
        return planter;
    }

    /// <summary>Takes a box away; returns whether it was there.</summary>
    public bool Remove(int id)
        => planters.RemoveAll(p => p.Id == id) > 0;

    /// <summary>Sows an empty box; returns whether it took the seed.</summary>
    public bool Sow(int id, GardenCrop crop)
    {
        if (Find(id) is not { Crop: GardenCrop.None, Knocked: false } planter || !GardenRules.Crops.Contains(crop))
        {
            return false;
        }

        planter.Crop = crop;
        planter.Grown = 0f;
        return true;
    }

    /// <summary>Waters a box; returns whether the soil took it.</summary>
    public bool Water(int id)
    {
        if (Find(id) is not { Thirsty: true } planter)
        {
            return false;
        }

        planter.Water = GardenRules.WaterSeconds;
        return true;
    }

    /// <summary>Kicks a box over: the soil spills and dries and the crop is set back a stage; returns whether it was standing.</summary>
    public bool Knock(int id)
    {
        if (Find(id) is not { Knocked: false } planter)
        {
            return false;
        }

        planter.Knocked = true;
        planter.Water = 0f;
        planter.Grown = GardenRules.TrampledGrowth(planter.Crop, planter.Grown);
        return true;
    }

    /// <summary>Stands a kicked over box upright again; returns whether it lay.</summary>
    public bool Right(int id)
    {
        if (Find(id) is not { Knocked: true } planter)
        {
            return false;
        }

        planter.Knocked = false;
        return true;
    }

    /// <summary>Takes the crop of a ripe box and leaves the soil bare; returns what grew, or none when it was not ripe.</summary>
    public GardenCrop Reap(int id)
    {
        if (Find(id) is not { Ripe: true } planter)
        {
            return GardenCrop.None;
        }

        GardenCrop crop = planter.Crop;
        planter.Crop = GardenCrop.None;
        planter.Grown = 0f;
        planter.Harvests++;
        return crop;
    }

    /// <summary>Lets time pass: damp soil dries and a crop in it grows, and rain soaks every box under it. Returns whether any box looks or reads differently.</summary>
    public bool Tick(float dt, bool raining)
    {
        bool changed = false;
        foreach (Planter planter in planters)
        {
            // A box on its side holds no soil to dry, soak or grow anything in.
            if (planter.Knocked)
            {
                continue;
            }

            int before = planter.Look;
            if (planter.Crop != GardenCrop.None && planter.Water > 0f)
            {
                planter.Grown = Math.Min(GardenRules.GrowSeconds(planter.Crop), planter.Grown + Math.Min(dt, planter.Water));
            }

            planter.Water = raining ? GardenRules.WaterSeconds : Math.Max(0f, planter.Water - dt);
            changed |= planter.Look != before;
        }

        return changed;
    }

    /// <summary>Returns the saved form.</summary>
    public GardenData ToData()
        => new()
        {
            Planters = planters.Select(p => new PlanterSave { Id = p.Id, Zone = p.Zone, X = p.Position.X, Y = p.Position.Y, Owner = p.Owner, Crop = (int)p.Crop, Grown = p.Grown, Water = p.Water, Harvests = p.Harvests, Knocked = p.Knocked }).ToList(),
            NextId = nextId,
        };

    /// <summary>Takes over saved or synced state, leaving out boxes of zones the city does not have.</summary>
    public void Load(GardenData data, int zones)
    {
        planters.Clear();
        foreach (PlanterSave save in data.Planters.Where(p => p.Zone >= 0 && p.Zone < zones))
        {
            GardenCrop crop = Enum.IsDefined((GardenCrop)save.Crop) ? (GardenCrop)save.Crop : GardenCrop.None;
            planters.Add(new Planter { Id = save.Id, Zone = save.Zone, Position = new Vector2(save.X, save.Y), Owner = save.Owner, Crop = crop, Grown = Math.Max(0f, save.Grown), Water = Math.Clamp(save.Water, 0f, GardenRules.WaterSeconds), Harvests = save.Harvests, Knocked = save.Knocked });
        }

        nextId = Math.Max(data.NextId, (planters.Count == 0 ? 0 : planters.Max(p => p.Id)) + 1);
    }
}
