namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private float stepRingTimer;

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

    /// <summary>Shows the ground ring of a sound the dead can hear, when it has one and happens in the zone of the local player.</summary>
    private void ShowSoundRing(string name, int zone, Vector2 position)
    {
        if (FigureTellRules.SoundRing(name) is { } ring)
        {
            SpawnFxLocal(zone, position, ring);
        }

        if (name is "shot_pistol" or "shot_rifle" && Local != null && zone == Local.Zone && Math.Abs(position.X - Local.Position.X) > 330f)
        {
            Hud.EdgeFlicker(position.X > Local.Position.X, 0.4f);
        }
    }

    /// <summary>Rings the ground round the local player while they walk, sprint or swing loud enough to be heard: a faint spreading ellipse as far as the dead notice them, so a crouch that stays silent can be seen.</summary>
    private void UpdateNoiseRings(float dt)
    {
        if (Local == null || Local.Dead || Local.IsHiding)
        {
            stepRingTimer = 0f;
            return;
        }

        float noise = Local.Noise;
        if (!FigureTellRules.RingWorthy(noise) || (!Local.Moving && Local.Clip != AnimClip.Attack))
        {
            stepRingTimer = Math.Min(stepRingTimer, 0.2f);
            return;
        }

        stepRingTimer -= dt;
        if (stepRingTimer > 0f)
        {
            return;
        }

        stepRingTimer = FigureTellRules.RingInterval(noise);
        EntityParent(Local.Zone).AddChild(new NoiseRing(Local.Position, FigureTellRules.RingRadius(noise), new Color(0.92f, 0.9f, 0.8f, FigureTellRules.RingAlpha(noise))));
    }
}
