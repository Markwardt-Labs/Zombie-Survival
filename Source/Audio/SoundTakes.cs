namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of takes: the sounds heard over and over (steps, swings, blows, voices, doors, searching, picking up, shots, reloads and clicks) have several recordings each, and the same one is never heard twice in a row.</summary>
public static class SoundTakes
{
    private static readonly char mark = '~';

    private static readonly Dictionary<string, int> counts = Build();

    /// <summary>Gets the names of the sounds with more than one take.</summary>
    public static IReadOnlyCollection<string> Names => counts.Keys;

    /// <summary>Returns how many takes a sound has, one for a sound that always sounds the same.</summary>
    public static int Count(string name)
        => counts.GetValueOrDefault(name, 1);

    /// <summary>Returns the name of one take of a sound; the first take is the sound itself.</summary>
    public static string Name(string sound, int take)
        => take <= 0 ? sound : $"{sound}{mark}{take}";

    /// <summary>Returns every take of a sound by name.</summary>
    public static IEnumerable<string> All(string sound)
        => Enumerable.Range(0, Count(sound)).Select(take => Name(sound, take));

    /// <summary>Splits the name of a later take into its sound and number, and returns false for a plain sound.</summary>
    public static bool Split(string name, out string sound, out int take)
    {
        int at = name.IndexOf(mark);
        if (at > 0 && int.TryParse(name.AsSpan(at + 1), out take))
        {
            sound = name[..at];
            return true;
        }

        sound = name;
        take = 0;
        return false;
    }

    /// <summary>Picks the next take of a sound from a roll of 0 to 1, never the one heard last.</summary>
    /// <param name="sound">The sound.</param>
    /// <param name="last">The take heard last, or a negative number before the first.</param>
    /// <param name="roll">A number from 0 to 1.</param>
    public static int Next(string sound, int last, float roll)
    {
        int count = Count(sound);
        if (count <= 1)
        {
            return 0;
        }

        bool avoid = last >= 0 && last < count;
        int choices = avoid ? count - 1 : count;
        int take = Math.Clamp((int)(roll * choices), 0, choices - 1);
        return avoid && take >= last ? take + 1 : take;
    }

    private static Dictionary<string, int> Build()
    {
        Dictionary<string, int> made = [];
        void Each(int count, params string[] names)
        {
            foreach (string name in names)
            {
                made[name] = count;
            }
        }

        Each(4, "step_concrete", "step_grass", "step_wood", "step_metal", "step_water", "step_gravel", "step_carpet", "step_tile", "step_sand", "step_snow", "step_wet");
        Each(4, "groan", "groan_deep", "groan_high", "groan_wet", "groan_wheeze", "hurt");
        Each(3, "swing", "swing_fist", "swing_blade", "swing_heavy", "swing_long", "hit", "slice", "clank", "thud", "bash");
        Each(3, "die", "die_deep", "die_high", "die_wet");
        Each(3, "pickup", "pickup_ammo", "pickup_food", "pickup_med", "pickup_steel", "pickup_junk", "pickup_tool", "click");
        Each(3, "shot_pistol", "shot_revolver", "shot_rifle", "shot_shotgun", "shot_assault", "shot_crossbow", "shot_sawedoff", "shot_smg", "shot_bow", "shot_sling");
        Each(3, "reload_out", "reload_in", "reload_done", "dryfire", "hencluck");
        Each(3, "door", "door_glass", "door_metal", "door_plank", "open_wood", "open_metal", "open_crate", "open_cloth", "open_cold", "open_shelf", "search");
        return made;
    }
}
