namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly List<FacadeGlow> facadeGlows = [];

    // Gives a facade its lit windows for the night, planned from its own seed so every peer sees the same ones; nothing is painted until the first night.
    private void AddFacadeGlow(Sprite2D facadeSprite, BuildingInfo building, FacadeInfo facade, StreetChunk chunk)
    {
        IReadOnlyList<LitWindow> lit = WindowLights.Plan(building.Seed, building.Type, building.District ?? Zone.District, building.Ruin, facade.Openings);
        if (lit.Count == 0)
        {
            return;
        }

        FacadeGlow glow = new(lit, new Vector2I(facade.Width, facade.Height));
        facadeSprite.AddChild(glow);
        facadeGlows.Add(glow);
        chunk.Glows.Add(glow);
    }

    private void UpdateWindowLights(LightRig rig)
    {
        if (facadeGlows.Count == 0 && homeFronts.Count == 0)
        {
            return;
        }

        float night = AmbientPlan.Night(rig.Cycle.Daylight);
        Color ambient = rig.Ambient;
        Color counter = new(1f / Math.Max(0.05f, ambient.R), 1f / Math.Max(0.05f, ambient.G), 1f / Math.Max(0.05f, ambient.B));
        bool power = world.ActiveEvent is not (WorldEventKind.Blackout or WorldEventKind.PowerOutage);
        float time = Time.GetTicksMsec() / 1000f;
        foreach (FacadeGlow glow in facadeGlows)
        {
            glow.Apply(night, power, time, counter);
        }

        foreach (HomeFront front in homeFronts)
        {
            front.Apply(night, counter);
        }
    }
}
