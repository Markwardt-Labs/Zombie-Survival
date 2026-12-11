namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns the ground covered by the bodies already down in a zone, the asking one left out.</summary>
    public IReadOnlyList<Rect2> LyingSpots(int zone, Node2D asking)
    {
        List<Rect2> spots = [];
        spots.AddRange(Zombies.Values.Where(z => z != asking && z.Zone == zone && z.LyingSpot != null).Select(z => z.LyingSpot!.Value));
        spots.AddRange(Hostiles.Values.Where(h => h != asking && h.Zone == zone && h.LyingSpot != null).Select(h => h.LyingSpot!.Value));
        return spots;
    }

    // What is set down or left lying, as it goes into the save (host only).
    private LyingData LyingToData()
    {
        List<(DogSpot Spot, double Until)> strays = packDogs.Where(p => !Dogs.HasAdopted(p.Spot.Id)).ToList();
        return new LyingData
        {
            Traps = traps.ToSave(),
            Campfires = [.. campfires],
            Sites = EventSitesToSync(),
            NextSiteId = nextSiteId,
            Caches = [.. eventCaches.Order(StringComparer.Ordinal)],
            Signals = new Dictionary<string, int>(distressSignals),
            Pack = strays.Count == 0 ? string.Empty : EncodePack(strays.Select(p => p.Spot)),
            PackLeft = strays.Count == 0 ? 0f : (float)Math.Max(0d, strays.Max(p => p.Until) - PlayedSeconds),
            Horde = HordeUnderWay(),
            Guards = GuardsToSave(),
            Party = PartyToSave(),
            Holding = HoldingToSave(),
            CrewDown = CrewDownToSave(),
            WaitingDown = WaitingDownToSave(),
        };
    }

    // Puts everything back where it lay. Runs after the rest of the save is in, since the play time and the befriended dogs are read here.
    private void LoadLying(LyingData data)
    {
        foreach (TrapSave trap in data.Traps)
        {
            if (trap.Zone >= 0 && trap.Zone < City.Zones.Count && trap.Kind is >= 0 and <= byte.MaxValue && Enum.IsDefined((TrapKind)(byte)trap.Kind) && (TrapKind)(byte)trap.Kind != TrapKind.Bedroll && TrapRules.CanPlaceIn(City.Zones[trap.Zone].Kind))
            {
                traps.Restore(trap);
            }
        }

        foreach (Campfire fire in data.Campfires.Where(f => f.Left > 0f && f.Zone >= 0 && f.Zone < City.Zones.Count).Take(CampfireRules.MaxFires))
        {
            fire.Food = CookRules.Sanitized(fire.Food);
            campfires.Add(fire);
            nextCampfireId = Math.Max(nextCampfireId, fire.Id + 1);
        }

        OnCampfiresChanged();
        LoadEventSites(data.Sites);
        nextSiteId = Math.Max(nextSiteId, data.NextSiteId);
        eventCaches.UnionWith(data.Caches);
        LoadGuards(data.Guards);
        LoadPartyState(data.Party, data.Holding);
        LoadCrewDown(data.CrewDown);
        LoadWaitingDown(data.WaitingDown);
        foreach (KeyValuePair<string, int> signal in data.Signals)
        {
            distressSignals[signal.Key] = signal.Value;
        }

        if (data.Pack.Length > 0 && data.PackLeft > 0f)
        {
            LoadPack(data.Pack);
            double until = PlayedSeconds + data.PackLeft;
            for (int i = 0; i < packDogs.Count; i++)
            {
                packDogs[i] = (packDogs[i].Spot, until);
            }
        }
    }
}
