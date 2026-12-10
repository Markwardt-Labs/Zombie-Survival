namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<FacadeGlow> facadeGlows = [];

    // Gives a facade its lit windows for the night, planned from its own seed so every peer sees the same ones; nothing is painted until the first night.
    private void AddFacadeGlow(Sprite2D facadeSprite, BuildingInfo building, FacadeInfo facade, StreetChunk chunk)
    {
        District district = building.District ?? Zone.District;
        IReadOnlyList<LitWindow> Planned(bool occupied)
        {
            IReadOnlyList<LitWindow> lit = WindowLights.Plan(building.Seed, building.Type, district, building.Ruin, facade.Openings, occupied);
            return world.IsHomeFront(building.Id) ? WindowLights.Unboarded(lit, WindowLights.Boardable(facade.Openings)) : lit;
        }

        FacadeGlow glow = new(Planned, Occupied(building.Id), new Vector2I(facade.Width, facade.Height), building.Id, facade.Painted.Veils);
        facadeSprite.AddChild(glow);
        facadeGlows.Add(glow);
        chunk.Glows.Add(glow);
    }

    // Somebody lives behind the front: a fortified home or the player's base.
    private bool Occupied(int building)
        => world.IsHomeFront(building) || world.Campaign.Base == building || world.Campaign.Outposts.Contains(building) || world.HasFamily(building);

    private void UpdateWindowLights(LightRig rig)
    {
        if (facadeGlows.Count == 0 && homeFronts.Count == 0 && careLights.Count == 0)
        {
            return;
        }

        float night = AmbientPlan.Night(rig.Cycle.Daylight);
        Color ambient = rig.Ambient;
        Color counter = new(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        bool power = world.ActiveEvent is not (WorldEventKind.Blackout or WorldEventKind.PowerOutage);
        float time = Time.GetTicksMsec() / 1000f;
        bool generator = world.Campaign.HasProject(BaseProjects.Generator);
        foreach (FacadeGlow glow in facadeGlows)
        {
            glow.SetOccupied(Occupied(glow.Building));
            glow.Apply(night, power || (generator && glow.Building == world.Campaign.Base), time, counter);
        }

        foreach (HomeFront front in homeFronts.Concat(careLights.Where(l => IsInstanceValid(l) && !l.IsQueuedForDeletion())))
        {
            front.Apply(night, counter);
        }
    }
}
