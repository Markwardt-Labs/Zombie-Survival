namespace Markwardt.ZombieSurvival;

/// <summary>What the gestures of one person are painted from: a key that tells looks apart, the look (built only when something is painted) and the weapon in hand.</summary>
public sealed record GestureSource(string Key, Func<FigureLook> Figure, FigureWeapon Weapon, WeaponLook? Held)
{
    /// <summary>Gets whether the weapon in hand shoots, so it has no swings.</summary>
    public bool Ranged => Weapon is FigureWeapon.Pistol or FigureWeapon.Rifle or FigureWeapon.Shotgun or FigureWeapon.Crossbow;

    /// <summary>Returns the source of a survivor look with a weapon in hand.</summary>
    public static GestureSource Of(SurvivorLook look, WeaponStyle weapon, int weaponCode)
    {
        WeaponLook? held = weapon == WeaponStyle.None ? null : WeaponLooks.Get(weaponCode);
        if (held is not null && held.Style != weapon)
        {
            held = null;
        }

        return new GestureSource($"{look.Encode()}:{(uint)look.Kit:x}", () => ArtLibrary.FigureOf(look), Enum.Parse<FigureWeapon>(weapon.ToString()), held);
    }
}

/// <summary>The frames of a gesture of a survivor: the pictures, where the near hand is from the feet in each (facing right), which are drawn facing the other way, and the frame the blow lands.</summary>
public sealed record GestureFrames(Texture2D[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame);

/// <summary>The movements of people that their sheets do not hold (the swings of <see cref="FigureSwing"/>, the searches of <see cref="SearchStance"/>, the work of a <see cref="CrewPose"/> and the held out hand), painted on a worker the first time they are asked for and kept for the last few.</summary>
public static class GestureArt
{
    /// <summary>How many painted gestures are kept.</summary>
    public static readonly int MaxSets = 192;

    private static readonly object gate = new();
    private static readonly Dictionary<string, GestureFrames> done = [];
    private static readonly Queue<string> order = new();
    private static readonly Dictionary<string, Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)>> jobs = [];
    private static readonly Dictionary<string, string> latest = [];

    /// <summary>Returns the frames of a gesture, or null while they are still being painted (the painting starts at the first ask). A weapon whose wear or blood just changed borrows the frames painted before. <see cref="FigureSwing.None"/> is the held out hand. Call it on the main thread.</summary>
    public static GestureFrames? Frames(SurvivorLook look, WeaponStyle weapon, int weaponCode, FigureSwing swing)
        => Frames(GestureSource.Of(look, weapon, weaponCode), swing);

    /// <summary>Returns the frames of a gesture of any person, like <see cref="Frames(SurvivorLook, WeaponStyle, int, FigureSwing)"/>.</summary>
    public static GestureFrames? Frames(GestureSource source, FigureSwing swing)
    {
        (string family, string key) = Keys(source, swing.ToString());
        return Fetch(family, key, () => Start(source, swing));
    }

    /// <summary>Returns the frames of a search on the feet, or null while they are still being painted, like <see cref="Frames(SurvivorLook, WeaponStyle, int, FigureSwing)"/>.</summary>
    public static GestureFrames? Search(SurvivorLook look, WeaponStyle weapon, int weaponCode, SearchStance stance)
        => Search(GestureSource.Of(look, weapon, weaponCode), stance);

    /// <summary>Returns the frames of a search on the feet of any person.</summary>
    public static GestureFrames? Search(GestureSource source, SearchStance stance)
    {
        (string family, string key) = Keys(source, $"search{stance}");
        return Fetch(family, key, () => StartSearch(source, stance));
    }

    /// <summary>Returns the frames of a piece of work with empty hands, or null while they are still being painted. The hit frame is the one the blow of the work lands on.</summary>
    public static GestureFrames? Work(GestureSource source, CrewPose pose)
    {
        GestureSource empty = source with { Weapon = FigureWeapon.None, Held = null };
        (string family, string key) = Keys(empty, $"work{pose}");
        return Fetch(family, key, () => ArtLibrary.Workers.Run(() => FigureSheet.PaintWork(empty.Figure(), pose)));
    }

    /// <summary>Returns the frames of the standing pose of someone who ails, or null while they are still being painted.</summary>
    public static GestureFrames? Ailment(GestureSource source, AilmentStance stance)
    {
        GestureSource empty = source with { Weapon = FigureWeapon.None, Held = null };
        (string family, string key) = Keys(empty, $"ail{stance}");
        return Fetch(family, key, () => ArtLibrary.Workers.Run(() => FigureSheet.PaintAilment(empty.Figure(), stance)));
    }

    /// <summary>Starts painting a search on the feet in the background if it is not painted yet.</summary>
    public static void PrepareSearch(SurvivorLook look, WeaponStyle weapon, int weaponCode, SearchStance stance)
    {
        GestureSource source = GestureSource.Of(look, weapon, weaponCode);
        Queue(Keys(source, $"search{stance}").Key, () => StartSearch(source, stance));
    }

    private static Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)> StartSearch(GestureSource source, SearchStance stance)
        => ArtLibrary.Workers.Run(() => FigureSheet.PaintStance(source.Figure(), source.Weapon, source.Held, stance));

    private static GestureFrames? Fetch(string family, string key, Func<Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)>> start)
    {
        lock (gate)
        {
            if (done.TryGetValue(key, out GestureFrames? set))
            {
                return set;
            }

            if (!jobs.TryGetValue(key, out Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)>? job))
            {
                jobs[key] = start();
            }
            else if (job.IsCompleted)
            {
                jobs.Remove(key);
                (Image[] images, Vector2[] hands, bool[] turned, int hit) = job.Result;
                GestureFrames made = new([.. images.Select(i => (Texture2D)ImageTexture.CreateFromImage(i))], hands, turned, hit);
                done[key] = made;
                latest[family] = key;
                order.Enqueue(key);
                while (order.Count > MaxSets)
                {
                    done.Remove(order.Dequeue());
                }

                return made;
            }

            return latest.TryGetValue(family, out string? other) ? done.GetValueOrDefault(other) : null;
        }
    }

    /// <summary>Starts painting a gesture in the background if it is not painted yet.</summary>
    public static void Prepare(SurvivorLook look, WeaponStyle weapon, int weaponCode, FigureSwing swing)
        => Prepare(GestureSource.Of(look, weapon, weaponCode), swing);

    /// <summary>Starts painting a gesture of any person in the background if it is not painted yet.</summary>
    public static void Prepare(GestureSource source, FigureSwing swing)
        => Queue(Keys(source, swing.ToString()).Key, () => Start(source, swing));

    private static void Queue(string key, Func<Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)>> start)
    {
        lock (gate)
        {
            if (!done.ContainsKey(key) && !jobs.ContainsKey(key))
            {
                jobs[key] = start();
            }
        }
    }

    private static Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)> Start(GestureSource source, FigureSwing swing)
        => ArtLibrary.Workers.Run(() => FigureSheet.PaintSwing(source.Figure(), source.Weapon, source.Held, swing));

    private static (string Family, string Key) Keys(GestureSource source, string movement)
    {
        string family = $"{source.Key}:{source.Weapon}:{movement}";
        return (family, $"{family}:{source.Held?.Code ?? 0}");
    }
}
