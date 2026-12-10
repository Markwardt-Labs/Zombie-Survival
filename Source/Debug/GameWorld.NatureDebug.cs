namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Counts a shot fired at a point of the zone of the local player, which makes the street birds break cover, for automated runs.</summary>
    public void DebugFireShot(Vector2 at)
    {
        ShotStamp++;
        LastShotAt = at;
    }

    /// <summary>Lays a catch on the bank of a pond, for automated runs.</summary>
    public void DebugShowCatch(int site, CatchLook look, float x)
        => ShowCatch(site, look, x);

    /// <summary>Starts a storm, for automated runs.</summary>
    public void DebugStorm()
    {
        eventKind = WorldEventKind.Storm;
        eventLeft = WorldEventPlan.Duration(WorldEventKind.Storm);
        BroadcastEvent();
    }

    /// <summary>Fills every rain barrel, for automated runs.</summary>
    public void DebugFillBarrels()
    {
        Forage.Rain(ForageSites.Where(s => s.Kind == ForageKind.Barrel).Select(s => s.Id), ForageRules.BarrelCapacity);
        BroadcastForage();
    }

    /// <summary>Makes every snare older by some seconds, for automated runs.</summary>
    public void DebugAgeSnares(double seconds)
    {
        foreach (Snare snare in Forage.Snares)
        {
            snare.SetAt -= seconds;
        }

        forageDirty = true;
    }

    /// <summary>Sends every dog that walks with a player to guard the gate, for automated runs. Returns how many went.</summary>
    public int DebugDogsGuard()
    {
        int sent = Dogs.Members.Where(m => !m.AtBase).Select(m => m.Id).ToList().Count(id => Dogs.SendToBase(id, Campaign.Base >= 0));
        SyncDogActors();
        BroadcastDogs();
        return sent;
    }

    /// <summary>Befriends a stray at once, for automated runs. Returns whether it joined.</summary>
    public bool DebugAdopt(int id)
    {
        DogSpot? spot = DogSpots.FirstOrDefault(s => s.Id == id);
        if (spot == null || Dogs.Adopt(id, spot.Breed, spot.Name, Local.DisplayName, Campaign.Base >= 0) == null)
        {
            return false;
        }

        SyncDogActors();
        BroadcastDogs();
        return true;
    }

    /// <summary>Befriends every stray of the first districts, for automated runs.</summary>
    public void DebugDogAdoptAll()
    {
        foreach (DogSpot spot in DogSpots.Take(3))
        {
            DebugAdopt(spot.Id);
        }

        DebugDogsGuard();
    }

    /// <summary>Describes the dogs, for automated runs.</summary>
    public string DebugDogSummary()
        => string.Join("; ", Dogs.Members.Select(m => $"{m.Id} {m.Name} {m.Breed} owner='{m.Owner}' base={m.AtBase} fed={m.FedLeft:0} hp={m.Health:0} figure={(dogActors.TryGetValue(m.Id, out DogActor? a) ? $"zone {a.Zone} at {a.Position} clip {a.Clip} sniffing={a.Sniffing} alert={a.AlertDirection}" : "none")}")) + $" defense={DogDefense}";
}
