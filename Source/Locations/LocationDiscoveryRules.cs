namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of finding locations. Every route (a search, a map, a rumour, a note, a visit, an outpost) goes through <see cref="IsEligible"/>, so nothing past the tier the players have reached can be found by any of them.</summary>
public static class LocationDiscoveryRules
{
    /// <summary>The chance, from zero to one, that a second location comes with a map fragment.</summary>
    public static readonly float FragmentSecondChance = 0.3f;

    /// <summary>The chance that a parchment map names a second location.</summary>
    public static readonly float ParchmentSecondChance = 0.6f;

    /// <summary>Returns whether a location may be found now. A source needs its group revealed, a specialist needs the group of Communications revealed and the source connected, a special place needs its district to be at most one past the farthest district entered, and survivors, the base, outposts and nodes have no gate.</summary>
    public static bool IsEligible(LocationInfo location, LocationGate gate)
        => location.Id.Kind switch
        {
            LocationKind.Source => location.Group <= gate.RevealedGroups,
            LocationKind.Specialist => gate.SpecialistsKnown && location.Group <= gate.RevealedGroups,
            LocationKind.Place => (int)location.District <= gate.DistrictsReached + 1,
            _ => true,
        };

    /// <summary>Returns the locations a search or a map can name: the sources, specialists and special places that are unknown and eligible. Survivors in hiding are told of by notes, rumours and sight, not drawn from the pool.</summary>
    public static List<LocationInfo> Pool(LocationDirectory directory, Func<LocationId, bool> isKnown, LocationGate gate)
        => directory.All.Where(l => l.Id.Kind is LocationKind.Source or LocationKind.Specialist or LocationKind.Place && !isKnown(l.Id) && IsEligible(l, gate)).ToList();

    /// <summary>Returns the unknown eligible locations of a building that entering it shows: its source, its specialist or the survivor in hiding. A special place is found by seeing its keeper.</summary>
    public static IEnumerable<LocationInfo> OnEntering(LocationDirectory directory, int building, Func<LocationId, bool> isKnown, LocationGate gate)
        => directory.InBuilding(building).Where(l => l.Id.Kind is LocationKind.Source or LocationKind.Specialist or LocationKind.Survivor && !isKnown(l.Id) && IsEligible(l, gate));

    /// <summary>Returns the unknown eligible sources, specialists and places within the reach of a manned outpost, which its keeper reports.</summary>
    public static IEnumerable<LocationInfo> Neighbours(LocationDirectory directory, Vector2 outpost, float reach, Func<LocationId, bool> isKnown, LocationGate gate)
        => directory.All.Where(l => l.Id.Kind is LocationKind.Source or LocationKind.Specialist or LocationKind.Place && !isKnown(l.Id) && IsEligible(l, gate) && l.Point.DistanceTo(outpost) <= reach);

    /// <summary>Returns the locations a map fragment or a parchment map names: one, and now and then a second, drawn from the pool with the same weights as a search. The same seed and the same state give the same answer.</summary>
    public static List<LocationInfo> FragmentPicks(SeededRandom random, IReadOnlyList<LocationInfo> pool, District here, bool parchment)
    {
        List<LocationInfo> left = [.. pool];
        List<LocationInfo> picks = [];
        int count = random.Chance(parchment ? ParchmentSecondChance : FragmentSecondChance) ? 2 : 1;
        while (picks.Count < count && left.Count > 0)
        {
            LocationInfo pick = InformationRules.Pick(random, left, here);
            picks.Add(pick);
            left.Remove(pick);
        }

        return picks;
    }

    /// <summary>Returns the locations an old save implies, so a save from before locations had to be found loses nothing: every source of a revealed group, the specialists once Communications is connected and anyone recruited, the special places and sources it was told of, and the survivors a map note or a rumour named.</summary>
    public static LocationData FromOldSave(LocationDirectory directory, IEnumerable<SourceKind> revealed, bool specialistsKnown, IEnumerable<Specialist> recruited, IEnumerable<HeardRumor> heard, IEnumerable<int> noteBuildings, string? tracking)
    {
        List<LocationId> ids = [];
        ids.AddRange(revealed.Select(LocationId.Of));
        if (specialistsKnown)
        {
            ids.AddRange(Enum.GetValues<Specialist>().Select(LocationId.Of));
        }

        ids.AddRange(recruited.Select(LocationId.Of));
        foreach (HeardRumor rumor in heard)
        {
            if (RumorCatalog.IsPlace(rumor.Key) && SpecialCatalog.Find(rumor.Key[RumorCatalog.PlacePrefix.Length..]) is { } place)
            {
                ids.Add(LocationId.OfPlace(place.Id));
            }
            else if (rumor.Key == "source" && directory.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Source && l.Building == rumor.Place) is { } source)
            {
                ids.Add(source.Id);
            }
            else if (rumor.Key == "survivor" && directory.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Survivor && l.Building == rumor.Place) is { } survivor)
            {
                ids.Add(survivor.Id);
            }
        }

        foreach (int building in noteBuildings)
        {
            if (directory.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Survivor && l.Building == building) is { } survivor)
            {
                ids.Add(survivor.Id);
            }
        }

        LocationId? tracked = Enum.TryParse(tracking, out SourceKind kind) ? LocationId.Of(kind) : null;
        if (tracked is { } follow)
        {
            ids.Add(follow);
        }

        return new LocationData { Known = ids.Where(i => directory.Find(i) != null).Select(i => i.Key).Distinct().ToList(), Tracked = tracked?.Key ?? string.Empty };
    }
}
