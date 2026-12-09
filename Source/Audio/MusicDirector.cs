namespace Markwardt.ZombieSurvival;

/// <summary>Plays the adaptive score: it keeps the level of every layer, moves them toward what <see cref="MusicPlan"/> asks at the fade speeds of the plan, and plays each layer on the Music bus only while it is audible. A loop that is still being synthesized on a worker simply waits, so nothing costs a frame. In an automated run (a scenario or the tests) the levels still move but no player is made, so no sound is played.</summary>
public sealed class MusicDirector(Node parent)
{
    private readonly float[] levels = new float[MusicPlan.LayerCount];

    private readonly float[] targets = new float[MusicPlan.LayerCount];

    private readonly AudioStreamPlayer?[] players = new AudioStreamPlayer?[MusicPlan.LayerCount];

    private double clock;

    private float trimClock;

    /// <summary>Gets the level every layer has faded to, from zero to one, indexed by <see cref="MusicLayer"/>.</summary>
    public IReadOnlyList<float> Levels => levels;

    /// <summary>Gets the level every layer is heading for.</summary>
    public IReadOnlyList<float> Targets => targets;

    /// <summary>Gets how many layers are audible at this moment.</summary>
    public int Audible => levels.Count(l => l > 0.001f);

    /// <summary>Gets how many players are playing.</summary>
    public int Playing => players.Count(p => p is { Playing: true });

    /// <summary>Moves the layers toward a scene. The seed is the seed of the world, which shapes the notes.</summary>
    public void Update(float dt, in MusicScene scene, int seed)
    {
        clock += dt;
        MusicPlan.Targets(scene, clock, seed, levels, targets);
        for (int i = 0; i < levels.Length; i++)
        {
            MusicLayer layer = (MusicLayer)i;
            float target = targets[i];
            if (!AudioBuses.Silenced && target > 0f && players[i] == null)
            {
                AudioStreamWav? stream = MusicBank.TryGet(layer, scene.District, seed);
                if (stream == null)
                {
                    continue;
                }

                players[i] = new AudioStreamPlayer { Stream = stream, Bus = AudioBuses.Music, VolumeDb = -80f };
                parent.AddChild(players[i]);
            }

            levels[i] = MusicPlan.Step(layer, levels[i], target, dt);
            if (levels[i] <= 0.001f && target <= 0f)
            {
                levels[i] = 0f;
                if (players[i] is { } idle)
                {
                    idle.Stop();
                    idle.QueueFree();
                    players[i] = null;
                }

                continue;
            }

            if (players[i] is { } player)
            {
                if (!player.Playing)
                {
                    player.Play();
                }

                player.VolumeDb = Mathf.LinearToDb(Math.Max(0.0001f, levels[i] * levels[i] * MusicPlan.Gain(layer)));
                player.PitchScale = layer == MusicLayer.Pulse ? 1f + (0.25f * levels[i]) : 1f;
            }
        }

        trimClock += dt;
        if (trimClock > 5f)
        {
            trimClock = 0f;
            MusicBank.Trim(players.OfType<AudioStreamPlayer>().Select(p => p.Stream).OfType<AudioStream>().ToList());
        }
    }
}
