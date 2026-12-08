namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float edgeFlashLeft;

    private readonly Dictionary<(int Zone, int X, int Y), AlarmLamp> alarmLamps = [];

    /// <summary>Shows the lamps of a ringing alarm at a point, or keeps the ones already there ringing a little longer.</summary>
    private void ShowAlarmLamp(int zone, Vector2 position, bool car)
    {
        (int, int, int) key = (zone, (int)(position.X / 8f), (int)(position.Y / 8f));
        float seconds = (car ? WorldEventPlan.AlarmPulse : TrapRules.NoisePulse) + 0.6f;
        if (alarmLamps.Count > 16)
        {
            foreach ((int Zone, int X, int Y) old in alarmLamps.Where(l => !IsInstanceValid(l.Value) || !l.Value.Ringing).Select(l => l.Key).ToList())
            {
                alarmLamps.Remove(old);
            }
        }

        if (alarmLamps.TryGetValue(key, out AlarmLamp? lamp) && IsInstanceValid(lamp) && lamp.Ringing)
        {
            lamp.Refresh(seconds);
            return;
        }

        lamp = new AlarmLamp(position, car, seconds);
        alarmLamps[key] = lamp;
        EntityParent(zone).AddChild(lamp);
    }

    /// <summary>Flickers the screen edge toward a gunshot fired far off in the zone of the local player, like a muzzle flash seen from afar.</summary>
    private void ShowFarGunfire(string name, int zone, Vector2 position)
    {
        if (name is "shot_pistol" or "shot_rifle" && Local != null && zone == Local.Zone && Math.Abs(position.X - Local.Position.X) > 330f)
        {
            Hud.EdgeFlicker(position.X > Local.Position.X, 0.4f);
        }
    }
}
