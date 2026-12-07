namespace Markwardt.ZombieSurvival;

/// <summary>One looping ambience bed that fades toward a target level. Its player and its sound are only made the first time the bed is needed, and the player stops once the bed is silent.</summary>
public sealed class AmbienceChannel(AmbienceLayer layer, Node parent)
{
    private AudioStreamPlayer? player;

    private float pitch = 1f;

    /// <summary>Gets the layer of this channel.</summary>
    public AmbienceLayer Layer { get; } = layer;

    /// <summary>Gets the level the bed has faded to, from zero to one.</summary>
    public float Level { get; private set; }

    /// <summary>Gets whether the bed is playing.</summary>
    public bool Playing => player is { Playing: true };

    /// <summary>Moves the bed toward a level and pitch and sets its volume from the master level of the ambience.</summary>
    public void Update(float dt, float target, float targetPitch, float master)
    {
        Level = Mathf.MoveToward(Level, target, dt / AmbiencePlan.FadeSeconds(Layer));
        pitch = Mathf.MoveToward(pitch, targetPitch, dt * 0.8f);
        if (Level <= 0.001f && target <= 0f)
        {
            Level = 0f;
            if (player is { Playing: true })
            {
                player.Stop();
            }

            return;
        }

        if (player == null)
        {
            player = new AudioStreamPlayer { Stream = SoundBank.Get(AmbiencePlan.Bed(Layer)), VolumeDb = -80f };
            parent.AddChild(player);
            pitch = targetPitch;
        }

        if (!player.Playing)
        {
            player.Play();
        }

        player.PitchScale = Math.Max(0.1f, pitch);
        player.VolumeDb = Mathf.LinearToDb(Math.Max(0.0001f, Level * Level * AmbiencePlan.Gain(Layer) * master));
    }
}
