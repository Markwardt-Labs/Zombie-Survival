namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>Updates what depends on the time of day: the sky of outdoor views and the glass and light of room windows, including rooms glimpsed through doorways.</summary>
    public void UpdateLighting(LightRig rig)
    {
        sky?.Apply(rig.Cycle, rig.Ambient);
        foreach (RoomWindow window in roomWindows)
        {
            window.Apply(rig);
        }

        foreach (FireLight fire in fires)
        {
            fire.Apply(rig);
        }

        foreach (PeekWindow peek in peeks.Values)
        {
            peek.Attached?.UpdateLighting(rig);
        }
    }

    private FireLight AddFire(Node2D parent, Vector2 position, float radius, float scale, bool bowl, int seed, float energy = 1f)
    {
        FireLight fire = new(radius, scale, bowl, seed, energy) { Position = position };
        fires.Add(fire);
        parent.AddChild(fire);
        return fire;
    }

    /// <summary>Switches the lights of this zone on or off; a room seen only through a doorway must not light the room in front of it.</summary>
    public void SetLightsEnabled(bool enabled)
    {
        foreach (RoomWindow window in roomWindows)
        {
            window.SetLightEnabled(enabled);
        }

        foreach (FireLight fire in fires)
        {
            fire.SetEnabled(enabled);
        }
    }
}
