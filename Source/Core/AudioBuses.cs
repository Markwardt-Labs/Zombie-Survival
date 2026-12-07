namespace Markwardt.ZombieSurvival;

/// <summary>The audio buses the game adds on top of the default Master bus. Music and ambience are scaled in code by the music volume; sound effects play on the Sfx bus, whose volume is the effects setting.</summary>
public static class AudioBuses
{
    /// <summary>The name of the sound effects bus.</summary>
    public static readonly string Effects = "Sfx";

    /// <summary>Adds the effects bus, sent to Master, when it does not exist yet.</summary>
    public static void Ensure()
    {
        if (AudioServer.GetBusIndex(Effects) >= 0)
        {
            return;
        }

        AudioServer.AddBus();
        int index = AudioServer.BusCount - 1;
        AudioServer.SetBusName(index, Effects);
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
    }
}
