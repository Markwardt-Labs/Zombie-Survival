namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>Updates what depends on the time of day: the sky of outdoor views and the glass and light of room windows and fires.</summary>
    public void UpdateLighting(LightRig rig)
    {
        sky?.Apply(rig.Cycle, rig.Ambient);
        skyline?.Apply(rig.Cycle, rig.Ambient);
        foreach (RoomWindow window in roomWindows)
        {
            window.Apply(rig);
        }

        foreach (FireLight fire in fires)
        {
            fire.Apply(rig);
        }

    }

    private FireLight AddFire(Node2D parent, Vector2 position, float radius, float scale, bool bowl, int seed, float energy = 1f)
    {
        FireLight fire = new(radius, scale, bowl, seed, energy) { Position = position };
        fires.Add(fire);
        parent.AddChild(fire);
        return fire;
    }
}
