namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the adaptive score: how hunted the player is, which layers a scene wants and how loud, which of them are let in so that no more than three ever play, how long each takes to fade, and the long silences. The score is restrained: it is mostly quiet and never loud.</summary>
public static class MusicPlan
{
    /// <summary>The number of layers.</summary>
    public static readonly int LayerCount = Enum.GetValues<MusicLayer>().Length;

    /// <summary>The most layers that play at the same moment, fading ones included.</summary>
    public static readonly int MostPlaying = 3;

    /// <summary>The distance in pixels within which a hunting zombie adds the most tension.</summary>
    public static readonly float NearDistance = 140f;

    /// <summary>The distance in pixels beyond which a hunting zombie adds none.</summary>
    public static readonly float FarDistance = 620f;

    private static readonly MusicLayer[] priority = [MusicLayer.Ending, MusicLayer.Dread, MusicLayer.Pulse, MusicLayer.Heart, MusicLayer.Warm, MusicLayer.Drone, MusicLayer.Pluck];

    /// <summary>Returns how hunted the local player is, from 0 to 1, from the zombies awake and after them: each adds more the closer it is, and the sum saturates so a crowd is not much louder than a few.</summary>
    public static float Tension(IEnumerable<float> hunterDistances)
    {
        float sum = 0f;
        foreach (float distance in hunterDistances)
        {
            float near = 1f - Math.Clamp((distance - NearDistance) / (FarDistance - NearDistance), 0f, 1f);
            sum += near * near * 0.5f;
        }

        return 1f - MathF.Exp(-sum * 1.2f);
    }

    /// <summary>Returns the highest level a layer reaches before the music volume, kept low so the score sits under the effects.</summary>
    public static float Gain(MusicLayer layer)
        => layer switch
        {
            MusicLayer.Drone => 0.5f,
            MusicLayer.Pluck => 0.55f,
            MusicLayer.Pulse => 0.5f,
            MusicLayer.Heart => 0.42f,
            MusicLayer.Warm => 0.5f,
            MusicLayer.Dread => 0.5f,
            _ => 0.6f,
        };

    /// <summary>Returns how many seconds a layer takes to fade fully in or out, between three and six so a change of state is never abrupt.</summary>
    public static float FadeSeconds(MusicLayer layer, bool rising)
        => layer switch
        {
            MusicLayer.Drone => rising ? 5f : 4f,
            MusicLayer.Pluck => rising ? 6f : 5f,
            MusicLayer.Pulse => rising ? 3f : 4f,
            MusicLayer.Heart => rising ? 3f : 3.5f,
            MusicLayer.Warm => rising ? 6f : 5f,
            MusicLayer.Dread => rising ? 3.5f : 6f,
            _ => rising ? 6f : 5f,
        };

    /// <summary>Moves a level toward a target at the fade speed of its layer.</summary>
    public static float Step(MusicLayer layer, float level, float target, float dt)
        => Mathf.MoveToward(level, target, dt / FadeSeconds(layer, target > level));

    /// <summary>Fills the level every layer wants for a scene, before the long silences and before the limit of three. The array must hold <see cref="LayerCount"/> values.</summary>
    public static void Want(in MusicScene scene, float[] levels)
    {
        Array.Clear(levels);
        if (scene.Ending)
        {
            levels[(int)MusicLayer.Ending] = 1f;
            levels[(int)MusicLayer.Drone] = 0.3f;
            return;
        }

        bool night = scene.Hour is >= 20f or < 5.5f;
        bool horde = scene.Phase == DirectorPhase.Horde || scene.Raid == RaidStage.Raid;
        bool warned = scene.Phase == DirectorPhase.Warning || scene.Raid == RaidStage.Warning;
        float tension = Math.Clamp(scene.Tension, 0f, 1f);
        float hunted = scene.Hiding ? tension * 0.6f : tension;
        float quiet = scene.ThinOutStage switch { 1 => 0.55f, >= 2 => 0.3f, _ => 1f };
        float place = scene.Kind switch
        {
            ZoneKind.Room => 0.45f,
            ZoneKind.Tunnel => 0.6f,
            _ => 0.5f,
        };

        levels[(int)MusicLayer.Drone] = (place + (night ? 0.12f : 0f)) * (scene.Hiding ? 0.7f : 1f);
        if (hunted < 0.2f && !horde && !warned && !scene.Hiding && scene.Health > 0.35f)
        {
            levels[(int)MusicLayer.Pluck] = scene.Kind == ZoneKind.Room ? 0.5f : night ? 0.6f : 0.75f;
        }

        levels[(int)MusicLayer.Pulse] = hunted > 0.15f ? 0.3f + (hunted * 0.7f) : 0f;
        levels[(int)MusicLayer.Dread] = horde ? 0.9f : warned ? 0.45f : 0f;
        if (horde)
        {
            levels[(int)MusicLayer.Pulse] = Math.Max(levels[(int)MusicLayer.Pulse], 0.7f);
        }

        float hurt = scene.Health < 0.35f ? Math.Clamp((0.35f - Math.Max(0f, scene.Health)) / 0.35f, 0f, 1f) : 0f;
        levels[(int)MusicLayer.Heart] = hurt > 0f ? 0.4f + (hurt * 0.6f) : scene.Hiding && tension > 0.3f ? 0.5f : 0f;
        if (scene.AtBase && hunted < 0.1f && !horde && !warned && scene.Raid != RaidStage.Overrun)
        {
            levels[(int)MusicLayer.Warm] = night ? 0.85f : scene.Kind == ZoneKind.Room ? 0.5f : 0.3f;
            levels[(int)MusicLayer.Pluck] *= 0.5f;
        }

        if (scene.Raid == RaidStage.Held && !horde)
        {
            levels[(int)MusicLayer.Warm] = Math.Max(levels[(int)MusicLayer.Warm], 0.5f);
        }

        levels[(int)MusicLayer.Drone] *= quiet;
        levels[(int)MusicLayer.Pluck] *= quiet;
        levels[(int)MusicLayer.Warm] *= quiet;
    }

    /// <summary>Returns 1 while a layer may sound and 0 in its long silence. The drone, the plucks and the warm pad rest on a slow cycle so the music is mostly absent; the layers that carry danger, the body and the ending never rest. A seed shifts the cycle.</summary>
    public static float Rest(MusicLayer layer, double seconds, int seed)
    {
        (float on, float off) = layer switch
        {
            MusicLayer.Drone => (90f, 50f),
            MusicLayer.Pluck => (55f, 75f),
            MusicLayer.Warm => (80f, 40f),
            _ => (1f, 0f),
        };

        if (off <= 0f)
        {
            return 1f;
        }

        float cycle = on + off;
        float shift = ((seed * 7919) & 0xFFFF) / 65535f * cycle;
        float t = (float)((seconds + shift) % cycle);
        return t < on ? 1f : 0f;
    }

    /// <summary>Returns the levels every layer is now allowed to head for: what the scene wants after the silences, cut to the three layers that matter most, and a layer that is not yet playing is held back while three are already audible, so a fourth never joins a crossfade.</summary>
    public static void Targets(in MusicScene scene, double seconds, int seed, float[] current, float[] targets)
    {
        Want(scene, targets);
        for (int i = 0; i < LayerCount; i++)
        {
            targets[i] *= Rest((MusicLayer)i, seconds, seed);
        }

        int kept = 0;
        foreach (MusicLayer layer in priority)
        {
            int i = (int)layer;
            if (targets[i] <= 0f)
            {
                continue;
            }

            if (kept >= MostPlaying)
            {
                targets[i] = 0f;
            }
            else
            {
                kept++;
            }
        }

        int audible = 0;
        for (int i = 0; i < LayerCount; i++)
        {
            if (current[i] > 0.001f)
            {
                audible++;
            }
        }

        foreach (MusicLayer layer in priority)
        {
            int i = (int)layer;
            if (targets[i] > 0f && current[i] <= 0.001f)
            {
                if (audible >= MostPlaying)
                {
                    targets[i] = 0f;
                }
                else
                {
                    audible++;
                }
            }
        }
    }

    /// <summary>Returns the key of the score in a district: the root note in semitones above A at 55 Hz and the mode. The districts differ so a walk across the city changes the colour of the music without a break.</summary>
    public static (int Root, int Mode) Key(District district)
        => district switch
        {
            District.Suburbs => (0, 0),
            District.Midtown => (2, 1),
            District.Downtown => (5, 0),
            District.Medical => (7, 2),
            District.Military => (3, 3),
            District.Industrial => (10, 2),
            District.Waterfront => (-2, 1),
            _ => (-5, 0),
        };

    /// <summary>Returns the scale steps of a mode in semitones: natural minor, dorian, phrygian and a minor pentatonic.</summary>
    public static IReadOnlyList<int> Scale(int mode)
        => mode switch
        {
            1 => [0, 2, 3, 5, 7, 9, 10],
            2 => [0, 1, 3, 5, 7, 8, 10],
            3 => [0, 3, 5, 7, 10],
            _ => [0, 2, 3, 5, 7, 8, 10],
        };

    /// <summary>Returns the pitch of a note in hertz, from the A at 55 Hz.</summary>
    public static float Pitch(int semitones)
        => 55f * MathF.Pow(2f, semitones / 12f);

    /// <summary>Returns a name for the state of a scene for the printed table of the scenario.</summary>
    public static string Describe(float[] targets)
    {
        List<string> names = [];
        for (int i = 0; i < LayerCount; i++)
        {
            if (targets[i] > 0f)
            {
                names.Add($"{(MusicLayer)i}:{targets[i]:0.00}");
            }
        }

        return names.Count == 0 ? "silence" : string.Join(' ', names);
    }
}
