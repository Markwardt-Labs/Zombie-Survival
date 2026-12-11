namespace Markwardt.ZombieSurvival;

/// <summary>A bang heard on this machine, for the animals about.</summary>
/// <param name="Stamp">A number that goes up with each one.</param>
/// <param name="At">Where it was.</param>
/// <param name="Reach">How far to either side it frightens.</param>
public readonly record struct LoudSound(int Stamp, Vector2 At, float Reach)
{
    /// <summary>Returns whether it frightens something at an x.</summary>
    public bool Reaches(float x)
        => Math.Abs(At.X - x) <= Reach;
}

/// <summary>Which sounds are loud enough to frighten animals, and how far. They are only heard by pictures (bats, birds, rats and the animals indoors), so each machine goes by what it plays itself and nothing is sent for it.</summary>
public static class LoudSounds
{
    private static readonly Dictionary<string, float> reaches = new()
    {
        ["shot_pistol"] = 420f,
        ["shot_revolver"] = 420f,
        ["shot_rifle"] = 480f,
        ["shot_shotgun"] = 480f,
        ["shot_sawedoff"] = 480f,
        ["shot_assault"] = 480f,
        ["shot_smg"] = 420f,
        ["shot_nailgun"] = 240f,
        ["explosion"] = 1100f,
        ["flashbang"] = 760f,
        ["bang"] = 560f,
        ["fireburst"] = 420f,
        ["fuelwhoosh"] = 420f,
        ["whoomp"] = 380f,
        ["glassbreak"] = 260f,
        ["glasscrash"] = 420f,
        ["shatter"] = 240f,
        ["clatter"] = 300f,
        ["crash"] = 360f,
        ["wallcrash"] = 600f,
        ["floorcrash"] = 420f,
        ["plasterfall"] = 420f,
        ["flarelaunch"] = 420f,
        ["sledge"] = 300f,
        ["rubble"] = 260f,
        ["unblock"] = 520f,
        ["boom"] = 600f,
        ["siren"] = 1400f,
        ["whistle"] = 520f,
        ["alarm"] = 560f,
        ["alarmbell"] = 600f,
        ["caralarm"] = 700f,
        ["carhorn"] = 700f,
        ["bellring"] = 360f,
        ["thunder"] = 1400f,
        ["thunder_b"] = 1400f,
        ["thunder_c"] = 1400f,
        ["raidhorn"] = 1400f,
        ["wavehorn"] = 1400f,
        ["garrisonhorn"] = 1400f,
        ["sirenwail"] = 1400f,
    };

    /// <summary>Returns how far a sound frightens animals; zero for anything quieter, bows, crossbows and slings among them.</summary>
    public static float Reach(string sound)
        => reaches.GetValueOrDefault(sound);
}
