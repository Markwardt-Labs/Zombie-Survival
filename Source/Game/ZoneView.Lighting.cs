namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private FireflyView? fireflies;

    /// <summary>Updates what depends on the time of day: the sky of outdoor views and the glass and light of room windows and fires.</summary>
    public void UpdateLighting(LightRig rig)
    {
        UpdateAccess();
        if (Zone.Kind == ZoneKind.Street)
        {
            UpdateWeatherLook(rig.Cycle.Daylight);
        }

        FigureLift.SetWet(Zone.Kind == ZoneKind.Street ? ambient?.Wetness ?? 0f : 0f, rig.Cycle.Daylight);
        sky?.Apply(rig.Cycle, rig.Ambient, rig.SkyWeather);
        sky?.ApplyHappening(world.Seed, world.DayNumber, rig.Cycle.Hour);
        searchlight?.Show(sky?.Searchlight);
        fireflies?.Show(sky?.Fireflies);
        sky?.ApplyEffects(rig.Bolt, rig.BoltVariant, rig.BoltPlace, rig.Rainbow, GameSettings.Current.ReduceFlashing);
        sky?.ApplyMoon(rig.Moon, rig.Cycle, rig.MoonPhase);
        skyline?.Apply(rig.Cycle, rig.Ambient, rig.SkyWeather);
        foreach (RoomWindow window in roomWindows)
        {
            window.Apply(rig);
        }

        foreach (FireLight fire in fires)
        {
            fire.Apply(rig);
        }

        foreach (TunnelLampNode lamp in chunks.Values.SelectMany(c => c.Lamps))
        {
            lamp.Apply(rig);
        }

        foreach (MarkerGlow glow in glows)
        {
            glow.Apply(rig);
        }

        UpdateWindowLights(rig);
        UpdateRoomLights(rig);
        UpdateRoofSnow();
    }

    /// <summary>Scrolls the sky and skyline layers for the camera's centre x, so the farther layers move slower than the street.</summary>
    public void UpdateParallax(float cameraX)
    {
        sky?.Follow(cameraX);
        skyline?.Follow(cameraX);
        horizonSmoke?.Follow(cameraX);
        raidHorizon?.Follow(cameraX);
        fireflies?.Follow(cameraX);
    }

    /// <summary>Returns where a fire of this view that warms burns within reach of a point of the screen world, or null.</summary>
    public Vector2? FlameNear(Vector2 point, float reach)
        => fires.FirstOrDefault(f => IsInstanceValid(f) && f.Warms && f.IsVisibleInTree() && Math.Abs(f.GlobalPosition.X - point.X) <= reach && Math.Abs(f.GlobalPosition.Y - point.Y) <= reach)?.GlobalPosition;

    // The fire of a prop that is painted burning, so no flame in the city is a flame without light.
    private FireLight? AddPropFire(Node2D parent, StreetProp prop)
    {
        if (PropFires.Of(prop.Id) is not { } fire)
        {
            return null;
        }

        // An animated flame starts FlameRise above its node; a light alone hangs 14 above it.
        float rise = fire.Flame ? FireLight.FlameRise * fire.Scale : 14f * fire.Scale;
        return AddFire(parent, prop.Position + new Vector2(0f, rise - fire.Height), fire.Radius, fire.Scale, false, prop.Seed, fire.Energy, fire.Flame, fire.Warms);
    }

    private FireLight AddFire(Node2D parent, Vector2 position, float radius, float scale, bool bowl, int seed, float energy = 1f, bool flameShown = true, bool warms = true)
    {
        FireLight fire = new(radius, scale, bowl, seed, energy, flameShown) { Position = position, Warms = warms };
        fires.Add(fire);
        parent.AddChild(fire);
        return fire;
    }
}
