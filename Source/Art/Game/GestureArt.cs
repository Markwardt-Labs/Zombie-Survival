namespace Markwardt.ZombieSurvival;

/// <summary>The frames of a gesture of a survivor: the pictures, where the near hand is from the feet in each (facing right), which are drawn facing the other way, and the frame the blow lands.</summary>
public sealed record GestureFrames(Texture2D[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame);

/// <summary>The movements of survivor looks that their sheets do not hold (the swings of <see cref="FigureSwing"/>, the searches of <see cref="SearchStance"/> and the held out hand), painted on a worker the first time they are asked for and kept for the last few.</summary>
public static class GestureArt
{
    /// <summary>How many painted gestures are kept.</summary>
    public static readonly int MaxSets = 96;

    private static readonly object gate = new();
    private static readonly Dictionary<string, GestureFrames> done = [];
    private static readonly Queue<string> order = new();
    private static readonly Dictionary<string, Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)>> jobs = [];
    private static readonly Dictionary<string, string> latest = [];

    /// <summary>Returns the frames of a gesture, or null while they are still being painted (the painting starts at the first ask). A weapon whose wear or blood just changed borrows the frames painted before. <see cref="FigureSwing.None"/> is the held out hand. Call it on the main thread.</summary>
    public static GestureFrames? Frames(SurvivorLook look, WeaponStyle weapon, int weaponCode, FigureSwing swing)
    {
        (string family, string key, WeaponLook? held) = Keys(look, weapon, weaponCode, swing.ToString());
        return Fetch(family, key, () => Start(look, weapon, held, swing));
    }

    /// <summary>Returns the frames of a search on the feet, or null while they are still being painted, like <see cref="Frames"/>.</summary>
    public static GestureFrames? Search(SurvivorLook look, WeaponStyle weapon, int weaponCode, SearchStance stance)
    {
        (string family, string key, WeaponLook? held) = Keys(look, weapon, weaponCode, $"search{stance}");
        return Fetch(family, key, () => StartSearch(look, weapon, held, stance));
    }

    /// <summary>Starts painting a search on the feet in the background if it is not painted yet.</summary>
    public static void PrepareSearch(SurvivorLook look, WeaponStyle weapon, int weaponCode, SearchStance stance)
    {
        (_, string key, WeaponLook? held) = Keys(look, weapon, weaponCode, $"search{stance}");
        lock (gate)
        {
            if (!done.ContainsKey(key) && !jobs.ContainsKey(key))
            {
                jobs[key] = StartSearch(look, weapon, held, stance);
            }
        }
    }

    private static Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)> StartSearch(SurvivorLook look, WeaponStyle weapon, WeaponLook? held, SearchStance stance)
    {
        FigureLook figure = ArtLibrary.FigureOf(look);
        FigureWeapon style = Enum.Parse<FigureWeapon>(weapon.ToString());
        return ArtLibrary.Workers.Run(() => FigureSheet.PaintStance(figure, style, held, stance));
    }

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
    {
        (_, string key, WeaponLook? held) = Keys(look, weapon, weaponCode, swing.ToString());
        lock (gate)
        {
            if (!done.ContainsKey(key) && !jobs.ContainsKey(key))
            {
                jobs[key] = Start(look, weapon, held, swing);
            }
        }
    }

    private static Task<(Image[] Frames, Vector2[] Hands, bool[] Turned, int HitFrame)> Start(SurvivorLook look, WeaponStyle weapon, WeaponLook? held, FigureSwing swing)
    {
        FigureLook figure = ArtLibrary.FigureOf(look);
        FigureWeapon style = Enum.Parse<FigureWeapon>(weapon.ToString());
        return ArtLibrary.Workers.Run(() => FigureSheet.PaintSwing(figure, style, held, swing));
    }

    private static (string Family, string Key, WeaponLook? Held) Keys(SurvivorLook look, WeaponStyle weapon, int weaponCode, string movement)
    {
        WeaponLook? held = weapon == WeaponStyle.None ? null : WeaponLooks.Get(weaponCode);
        if (held is not null && held.Style != weapon)
        {
            held = null;
        }

        string family = $"{look.Encode()}:{(uint)look.Kit:x}:{weapon}:{movement}";
        return (family, $"{family}:{held?.Code ?? 0}", held);
    }
}
