namespace Markwardt.ZombieSurvival;

/// <summary>What the containers of a few sample cities hold, district by district, worked out by rolling the real loot table for every container kind, building kind and district that occurs.</summary>
public sealed class LootSurvey
{
    private LootSurvey(IReadOnlyDictionary<District, DistrictSupply> districts, int cities)
    {
        Districts = districts;
        Cities = cities;
    }

    /// <summary>Gets the supply of every district, by district.</summary>
    public IReadOnlyDictionary<District, DistrictSupply> Districts { get; }

    /// <summary>Gets how many sample cities the survey averages.</summary>
    public int Cities { get; }

    /// <summary>Gets every item that appears in the loot of any container or event, whatever its rate.</summary>
    public IEnumerable<string> LootedItems
        => Districts.Values.SelectMany(d => d.PerSearch.Keys).Distinct();

    /// <summary>Returns the expected number of an item in the whole city, summed over every district.</summary>
    public float CityTotal(string item)
        => Districts.Values.Sum(d => d.Total.GetValueOrDefault(item));

    /// <summary>Surveys the cities of some seeds, rolling about the given number of searches spread over the kinds of container that occur.</summary>
    public static LootSurvey Build(IReadOnlyList<int> seeds, int rolls)
    {
        Dictionary<(District District, BuildingType Building, ContainerKind Kind), int> groups = [];
        Dictionary<District, (int Buildings, int Streets)> shape = [];
        Dictionary<District, float> streetWidth = [];
        Dictionary<District, float> walk = [];
        Dictionary<District, int> walked = [];
        Dictionary<District, float> zombies = [];
        Dictionary<District, int> outdoors = [];
        foreach (int seed in seeds)
        {
            CityMap city = CityMap.Generate(seed);
            foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor))
            {
                District district = city.DistrictOf(building.Street);
                (int Buildings, int Streets) current = shape.GetValueOrDefault(district);
                shape[district] = (current.Buildings + 1, current.Streets);
                float crowd = InfestationRules.Crowd(building.Rooms.Select(id => city.Zones[id]));
                zombies[district] = zombies.GetValueOrDefault(district) + building.Infestation switch { Infestation.Few => 3f * crowd, Infestation.Hidden => 5f * crowd, Infestation.Horde => 10f, _ => 0f };
            }

            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                (int Buildings, int Streets) current = shape.GetValueOrDefault(street.District);
                shape[street.District] = (current.Buildings, current.Streets + 1);
                streetWidth[street.District] = streetWidth.GetValueOrDefault(street.District) + street.Width;
            }

            foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom && z.BuildingId >= 0))
            {
                BuildingInfo building = city.Buildings[room.BuildingId];
                float lastX = float.NaN;
                foreach (ContainerInfo container in room.Containers.OrderBy(c => c.UsePoint.X))
                {
                    walk[room.District] = walk.GetValueOrDefault(room.District) + (float.IsNaN(lastX) ? 160f : Math.Abs(container.UsePoint.X - lastX));
                    walked[room.District] = walked.GetValueOrDefault(room.District) + 1;
                    lastX = container.UsePoint.X;
                    (District, BuildingType, ContainerKind) key = (room.District, building.Type, container.Kind);
                    groups[key] = groups.GetValueOrDefault(key) + 1;
                }
            }

            foreach (ZoneInfo outdoor in city.Zones.Where(z => !z.IsRoom && z.BuildingId < 0 && z.Containers.Count > 0))
            {
                foreach (ContainerInfo container in outdoor.Containers)
                {
                    (District, BuildingType, ContainerKind) key = (outdoor.District, BuildingType.Manor, container.Kind);
                    groups[key] = groups.GetValueOrDefault(key) + 1;
                    outdoors[outdoor.District] = outdoors.GetValueOrDefault(outdoor.District) + 1;
                }
            }
        }

        int total = groups.Values.Sum();
        Dictionary<District, DistrictSupply> result = [];
        int index = 0;
        foreach (IGrouping<District, KeyValuePair<(District District, BuildingType Building, ContainerKind Kind), int>> district in groups.OrderBy(g => g.Key.District).ThenBy(g => g.Key.Building).ThenBy(g => g.Key.Kind).GroupBy(g => g.Key.District))
        {
            Dictionary<string, float> perSearchSum = [];
            float searches = 0f;
            float notes = 0f;
            float items = 0f;
            foreach (KeyValuePair<(District District, BuildingType Building, ContainerKind Kind), int> group in district)
            {
                int samples = Math.Max(6, (int)((long)rolls * group.Value / Math.Max(1, total)));
                float weight = group.Value / (float)samples;
                for (int i = 0; i < samples; i++)
                {
                    SeededRandom random = SeededRandom.From(seeds[0], 4100, index, i);
                    foreach ((string id, int count) in LootTable.Roll(random, group.Key.Kind, group.Key.Building, group.Key.District))
                    {
                        if (NoteCatalog.IsNote(id))
                        {
                            notes += weight;
                            continue;
                        }

                        perSearchSum[id] = perSearchSum.GetValueOrDefault(id) + (count * weight);
                        items += count * weight;
                    }

                    searches += weight;
                }

                index++;
            }

            (int Buildings, int Streets) layout = shape.GetValueOrDefault(district.Key);
            Dictionary<string, float> crate = EventRolls(seeds[0], district.Key);
            result[district.Key] = new DistrictSupply
            {
                District = district.Key,
                Containers = searches / seeds.Count,
                Buildings = layout.Buildings / (float)seeds.Count,
                Streets = layout.Streets / (float)seeds.Count,
                StreetPixels = streetWidth.GetValueOrDefault(district.Key) / Math.Max(1, layout.Streets),
                InteriorPixelsPerContainer = walk.GetValueOrDefault(district.Key) / Math.Max(1, walked.GetValueOrDefault(district.Key)),
                ZombiesPerBuilding = zombies.GetValueOrDefault(district.Key) / Math.Max(1, layout.Buildings),
                StreetContainers = outdoors.GetValueOrDefault(district.Key) / (float)seeds.Count,
                EventPerRoll = crate,
                ItemsPerSearch = items / Math.Max(1f, searches),
                NotesPerSearch = notes / Math.Max(1f, searches),
                PerSearch = perSearchSum.ToDictionary(p => p.Key, p => p.Value / searches),
            };
        }

        return new LootSurvey(result, seeds.Count);
    }

    private static Dictionary<string, float> EventRolls(int seed, District district)
    {
        Dictionary<string, float> sum = [];
        int events = 240;
        int rolls = 9;
        for (int i = 0; i < events; i++)
        {
            SeededRandom random = SeededRandom.From(seed, 4200, (int)district, i);
            foreach ((string id, int count) in LootTable.Event(random, district, rolls))
            {
                sum[id] = sum.GetValueOrDefault(id) + count;
            }
        }

        return sum.ToDictionary(p => p.Key, p => p.Value / (events * rolls));
    }
}
