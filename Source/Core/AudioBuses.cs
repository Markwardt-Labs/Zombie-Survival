namespace Markwardt.ZombieSurvival;

/// <summary>The audio buses the game adds on top of the default Master bus. The ambience beds are scaled in code by the ambience volume; sound effects play on the Sfx bus, whose volume is the effects setting, and the adaptive score plays on the Music bus, whose volume is the music setting.</summary>
public static class AudioBuses
{
    /// <summary>The name of the sound effects bus.</summary>
    public static readonly string Effects = "Sfx";

    /// <summary>The name of the bus the adaptive score plays on.</summary>
    public static readonly string Music = "Music";

    /// <summary>True when the run is automated (a scripted scenario or the tests): the Master bus then stays muted so nothing reaches a real sound device.</summary>
    public static bool Silenced { get; private set; }

    /// <summary>Silences the game when the command line asks for a scripted scenario or a test run.</summary>
    public static void SilenceForAutomation(string[] args)
    {
        Silenced = args.Any(a => a.StartsWith("--auto", StringComparison.Ordinal) || a.StartsWith("--run-tests", StringComparison.Ordinal));
        ApplySilence();
    }

    private static void ApplySilence()
    {
        if (Silenced)
        {
            AudioServer.SetBusMute(AudioServer.GetBusIndex("Master"), true);
        }
    }

    /// <summary>Adds the effects bus and the music bus, sent to Master, when they do not exist yet.</summary>
    public static void Ensure()
    {
        ApplySilence();
        Add(Effects);
        Add(Music);
    }

    private static AudioEffectReverb? echo;

    /// <summary>Sets the echo of the effects bus from the size of the room and the share of reflected sound; a share of zero switches the filter off, so open air costs nothing.</summary>
    public static void SetEcho(float roomSize, float wet)
    {
        int index = AudioServer.GetBusIndex(Effects);
        if (index < 0)
        {
            return;
        }

        int effect = -1;
        for (int i = 0; i < AudioServer.GetBusEffectCount(index); i++)
        {
            if (AudioServer.GetBusEffect(index, i) is AudioEffectReverb)
            {
                effect = i;
            }
        }

        if (effect < 0)
        {
            if (wet <= 0f)
            {
                return;
            }

            echo = new AudioEffectReverb { Dry = 1f, PredelayMsec = 20f, PredelayFeedback = 0f, Damping = 0.6f, Spread = 0.6f };
            AudioServer.AddBusEffect(index, echo);
            effect = AudioServer.GetBusEffectCount(index) - 1;
        }

        if (echo != null && wet > 0f)
        {
            echo.RoomSize = Math.Clamp(roomSize, 0f, 1f);
            echo.Wet = Math.Clamp(wet, 0f, 1f);
        }

        AudioServer.SetBusEffectEnabled(index, effect, wet > 0f);
    }

    private static void Add(string bus)
    {
        if (AudioServer.GetBusIndex(bus) >= 0)
        {
            return;
        }

        AudioServer.AddBus();
        int index = AudioServer.BusCount - 1;
        AudioServer.SetBusName(index, bus);
        AudioServer.SetBusSend(index, "Master");
    }

    /// <summary>Sets the volume of a bus from a linear 0 to 1 value.</summary>
    public static void SetVolume(string bus, float linear)
    {
        int index = AudioServer.GetBusIndex(bus);
        if (index >= 0)
        {
            AudioServer.SetBusVolumeDb(index, Mathf.LinearToDb(Math.Max(0.0001f, linear)));
        }

        ApplySilence();
    }
}
