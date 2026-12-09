namespace Markwardt.ZombieSurvival;

/// <summary>Where the saves and the settings are kept. Scripted and test runs use a folder of their own, so they never add to the player's saves or change the player's settings.</summary>
public static class UserFiles
{
    /// <summary>The folder of this run, ending in a slash.</summary>
    public static string Folder => AudioBuses.Silenced ? "user://automation/" : "user://";

    /// <summary>The folder of the save files.</summary>
    public static string Saves => Folder + "saves";

    /// <summary>The settings file.</summary>
    public static string Settings => Folder + "settings.json";
}
