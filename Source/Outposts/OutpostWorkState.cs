namespace Markwardt.ZombieSurvival;

/// <summary>The works standing at the outposts. The host changes it; other machines load what the host sends.</summary>
public sealed class OutpostWorkState
{
    private readonly SortedDictionary<int, OutpostWork> works = [];

    /// <summary>Gets the works, by outpost.</summary>
    public IEnumerable<OutpostWork> Works => works.Values;

    /// <summary>Returns the work at an outpost, or null.</summary>
    public OutpostWork? At(int outpost)
        => works.GetValueOrDefault(outpost);

    /// <summary>Puts a work up at an outpost. Returns false when one already stands there.</summary>
    public bool Build(int outpost, OutpostWorkKind kind)
        => Enum.IsDefined(kind) && works.TryAdd(outpost, new OutpostWork { Outpost = outpost, Kind = kind });

    /// <summary>Pulls down the work at an outpost.</summary>
    public bool Remove(int outpost)
        => works.Remove(outpost);

    /// <summary>Puts a plank on the watch fire of an outpost. Returns false when there is none or it is stoked high already.</summary>
    public bool Feed(int outpost)
    {
        if (At(outpost) is not { Kind: OutpostWorkKind.WatchFire } fire || fire.Fuel + (OutpostWorkRules.PlankSeconds / 2f) > OutpostWorkRules.FireHolds)
        {
            return false;
        }

        fire.Fuel = Math.Min(OutpostWorkRules.FireHolds, fire.Fuel + OutpostWorkRules.PlankSeconds);
        return true;
    }

    /// <summary>Empties a work, returning how many things it held.</summary>
    public int Empty(int outpost)
    {
        if (At(outpost) is not { Stock: > 0 } work)
        {
            return 0;
        }

        int stock = work.Stock;
        work.Stock = 0;
        work.Takes++;
        return stock;
    }

    /// <summary>Lets time pass. Works at outposts that are no longer held are dropped, and those the enemy took lose what they held. Returns whether anything looks different.</summary>
    /// <param name="seconds">The seconds passed.</param>
    /// <param name="rain">Whether it rains.</param>
    /// <param name="held">Whether the outpost is claimed.</param>
    /// <param name="lost">Whether the enemy took the outpost, which keeps the work standing for when it is retaken.</param>
    /// <param name="kept">Whether a keeper looks after it.</param>
    public bool Tick(float seconds, bool rain, Func<int, bool> held, Func<int, bool> lost, Func<int, bool> kept)
    {
        bool changed = false;
        foreach (OutpostWork work in works.Values.ToList())
        {
            if (lost(work.Outpost))
            {
                changed |= work.Stock > 0 || work.Fuel > 0f;
                work.Stock = 0;
                work.Fuel = 0f;
                work.Progress = 0f;
                continue;
            }

            if (!held(work.Outpost))
            {
                works.Remove(work.Outpost);
                changed = true;
                continue;
            }

            if (work.Kind == OutpostWorkKind.WatchFire && work.Fuel > 0f)
            {
                // The flame is painted by the minute left, so word goes out as each passes and as it dies.
                float before = work.Fuel;
                work.Fuel = Math.Max(0f, work.Fuel - seconds);
                changed |= work.Fuel <= 0f || (int)(before / 60f) != (int)(work.Fuel / 60f);
            }

            int holds = OutpostWorkRules.Holds(work.Kind);
            if (holds == 0 || work.Stock >= holds)
            {
                work.Progress = 0f;
                continue;
            }

            float takes = work.Kind == OutpostWorkKind.Bench ? OutpostWorkRules.SortSeconds : rain ? OutpostWorkRules.RainSeconds : OutpostWorkRules.DripSeconds;
            work.Progress += seconds * (kept(work.Outpost) ? OutpostWorkRules.KeeperFactor : 1f) / takes;
            while (work.Progress >= 1f && work.Stock < holds)
            {
                work.Progress -= 1f;
                work.Stock++;
                changed = true;
            }
        }

        return changed;
    }

    /// <summary>Returns what is saved and sent.</summary>
    public OutpostWorkData ToData()
        => new() { Works = [.. works.Values] };

    /// <summary>Replaces everything with saved or sent works, leaving out any of a kind that does not exist.</summary>
    public void Load(OutpostWorkData? data)
    {
        works.Clear();
        foreach (OutpostWork work in data?.Works ?? [])
        {
            if (work.Outpost >= 0 && Enum.IsDefined(work.Kind))
            {
                work.Stock = Math.Clamp(work.Stock, 0, OutpostWorkRules.Holds(work.Kind));
                work.Fuel = Math.Clamp(work.Fuel, 0f, OutpostWorkRules.FireHolds);
                works[work.Outpost] = work;
            }
        }
    }
}
