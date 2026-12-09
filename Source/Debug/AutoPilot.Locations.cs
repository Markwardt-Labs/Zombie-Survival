namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int locationFails;

    /// <summary>Walks the Locations tab through a new game: nothing shown at first, a find by searching papers, by a map fragment and by entering a building, the tier gate on every route, tracking and untracking of several kinds with the compass needle, the page text with no totals and no names of what is not found. Prints LOCATIONS ok or LOCATIONS FAIL lines and shoots every state.</summary>
    private async Task LocationsTour(GameWorld world)
    {
        if (arguments.GetValueOrDefault("part", "tour") == "archive")
        {
            await LocationsArchive(world);
            return;
        }

        MenuMemory.Reset();
        locationFails = 0;
        CityMap city = world.City;
        world.Lighting.Cycle.Set(15.5f);
        await Wait(0.8);
        LocationReport("starts with nothing known", world.Locations.Known.Count == 0 && !world.IsUnlocked(MenuTab.Locations), ShownTabs(world));
        LocationReport("compass hidden at the start", world.Hud.CompassAngle == null, $"{world.Hud.CompassAngle}");

        // Searching papers: first group sources and places only.
        int searches = world.DebugSearchUntilFound(80);
        await Wait(0.6);
        LocationReport("a search of papers names a location", world.Locations.Known.Count == 1, $"known {world.Locations.Known.Count} after {searches} searches, pity {world.DebugPity:0.0}");
        LocationReport("the tab shows once something is found", world.IsUnlocked(MenuTab.Locations), ShownTabs(world));
        LocationReport("the tab is marked new", world.Discoveries.IsFresh(MenuTab.Locations), "fresh");
        LocationInfo firstFound = world.LocationIndex.Find(world.Locations.Known[0])!;
        LocationReport("the find shows one note with its name", world.Hud.LocationNoticeShowing && world.Hud.LocationNoticeCaption == LocationNotice.One && world.Hud.LocationNoticeTitle == firstFound.Name && world.Hud.LocationNoticesPending == 0, $"{world.Hud.LocationNoticeCaption} / {world.Hud.LocationNoticeTitle} / pending {world.Hud.LocationNoticesPending}");
        Shot("locations_0_notice");
        await Wait(HudNoteTiming.Total);
        LocationReport("the note goes away by itself", !world.Hud.LocationNoticeShowing, $"{world.Hud.LocationNoticeShowing}");
        world.Hud.OpenMenu(MenuTab.Character);
        await Wait(0.4);
        Shot("locations_1_first_find_dot");
        world.Hud.OpenMenu(MenuTab.Locations);
        await Wait(0.5);
        Shot("locations_2_first_find");
        LocationReport("opening the tab clears the mark", !world.Discoveries.IsFresh(MenuTab.Locations), "visited");
        world.Hud.CloseMenu();

        // A map fragment and a parchment map name more, never past the tier.
        world.DebugGive("mapfragment", 3);
        world.DebugGive("parchmentmap", 2);
        for (int i = 0; i < 4; i++)
        {
            int slot = world.Local.Bag.Slots.ToList().FindIndex(s => s is { Id: "mapfragment" or "parchmentmap" });
            if (slot >= 0)
            {
                world.UseSlot(slot);
            }
        }

        await Wait(0.4);
        bool tier = world.Locations.Known.All(id => world.LocationIndex.Find(id) is { } info && LocationDiscoveryRules.IsEligible(info, world.LocationTier));
        LocationReport("maps name only what the tier allows", tier && world.Locations.Known.Count > 1, $"known {world.Locations.Known.Count}: {string.Join(", ", world.Locations.Known.Select(k => k.Key))}");
        LocationReport("no source past group 1 is known", world.Locations.Known.All(id => id.Kind != LocationKind.Source || SourceCatalog.Of((SourceKind)id.Value).Group == 1), string.Join(",", world.Locations.Known.Select(k => k.Key)));

        // Entering a building shows its source, but never one past the tier.
        LocationInfo late = world.LocationIndex.All.First(l => l.Id.Kind == LocationKind.Source && l.Group == 3);
        ZoneInfo lateRoom = city.Zones[city.Buildings[late.Building].Rooms[0]];
        world.DebugTeleport(lateRoom.Id, lateRoom.Floor.GetCenter());
        await Wait(1.2);
        LocationReport("entering a source of a later group shows nothing", !world.Locations.Has(late.Id), late.Name);
        LocationReport("the later source cannot be learned by any route", !world.DebugLearn(late.Id) && !world.DebugLearn(LocationId.Of(SourceKind.BeaconPower)), "gate");
        LocationInfo food = world.LocationIndex.Find(LocationId.Of(SourceKind.Food))!;
        world.Locations.Load(new LocationData());
        ZoneInfo foodRoom = city.Zones[city.Buildings[food.Building].Rooms[0]];
        world.DebugTeleport(foodRoom.Id, foodRoom.Floor.GetCenter());
        await Wait(1.2);
        LocationReport("entering the Food source shows it", world.Locations.Has(food.Id), food.Name);
        world.Hud.OpenMenu(MenuTab.Locations);
        await Wait(0.5);
        Shot("locations_3_entered_source_building");
        world.Hud.CloseMenu();

        // Tracking: sources, places, specialists, the base, an outpost and a station each point the needle.
        world.DebugLearnAll();
        world.CampaignAction("base");
        await Wait(0.4);
        List<LocationId> trackable = [LocationId.Of(SourceKind.Food), LocationId.BaseId];
        if (world.LocationIndex.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Place && world.Locations.Has(l.Id)) is { } place)
        {
            trackable.Add(place.Id);
        }

        if (world.City.Nodes.Count > 0 && world.KnownInfo(new LocationId(LocationKind.Node, world.City.Nodes[0].Id)) is { } node)
        {
            trackable.Add(node.Id);
        }

        int shot = 4;
        world.DebugTeleport(city.StartZone, city.Start);
        await Wait(0.6);
        foreach (LocationId id in trackable)
        {
            world.Track(id);
            await Wait(0.4);
            LocationInfo info = world.KnownInfo(id)!;
            LocationReport($"tracking {id.Key} points the needle", world.Tracked == id && world.Hud.CompassAngle is { } angle && float.IsFinite(angle) && world.Hud.CompassText == info.Name, $"{info.Name} angle {world.Hud.CompassAngle}");
            world.Hud.OpenMenu(MenuTab.Locations);
            await Wait(0.4);
            Shot($"locations_{shot++}_tracking_{id.Kind.ToString().ToLowerInvariant()}");
            world.Hud.CloseMenu();
            await Wait(0.2);
            Shot($"locations_{shot++}_compass_{id.Kind.ToString().ToLowerInvariant()}");
        }

        world.Track(null);
        await Wait(0.3);
        LocationReport("untracking removes the needle", world.Tracked == null && world.Hud.CompassAngle == null && world.Hud.CompassText.Length == 0, $"{world.Hud.CompassAngle}");
        world.Track(LocationId.Of(SourceKind.Power));
        LocationReport("an unknown location cannot be tracked", world.Tracked == null, $"{world.Tracked}");

        // The page text: no totals, and nothing of what is not found.
        world.Locations.Load(new LocationData { Known = [LocationId.Of(SourceKind.Food).Key] });
        world.Hud.OpenMenu(MenuTab.Locations);
        await Wait(0.5);
        List<string> text = LocationPageText(world);
        string all = string.Join(" | ", text);
        LocationReport("the page names what is found", all.Contains(world.LocationIndex.Find(LocationId.Of(SourceKind.Food))!.Name, StringComparison.Ordinal), all);
        List<string> leaks = world.LocationIndex.All.Where(l => l.Id.Kind != LocationKind.Source || l.Id.Value != (int)SourceKind.Food).Where(l => l.Id.Kind != LocationKind.Survivor && all.Contains(l.Name, StringComparison.Ordinal)).Select(l => l.Name).ToList();
        LocationReport("the page names nothing that is not found", leaks.Count == 0, string.Join(", ", leaks));
        LocationReport("the page has no totals", !Regex.IsMatch(all, @"\b\d+\s*(of|/)\s*\d+\b|\btotal\b|\bremaining\b|\bundiscovered\b|\bunknown\b", RegexOptions.IgnoreCase), all);
        Shot("locations_9_page_alone");
        world.Hud.CloseMenu();
        GD.Print($"LOCATIONS done fails={locationFails}");
    }

    private void LocationReport(string label, bool ok, string detail)
    {
        if (!ok)
        {
            locationFails++;
        }

        GD.Print($"{(ok ? "LOCATIONS ok" : "LOCATIONS FAIL")}: {label} ({detail})");
    }

    private static List<string> LocationPageText(GameWorld world)
    {
        List<string> lines = [];
        void Walk(Node node)
        {
            if (node is Label label && label.Text.Length > 0)
            {
                lines.Add(label.Text);
            }
            else if (node is Button button && button.Text.Length > 0)
            {
                lines.Add(button.Text);
            }

            foreach (Node child in node.GetChildren())
            {
                Walk(child);
            }
        }

        Control page = world.Hud.Menu!.PageOf(MenuTab.Locations).Build();
        Walk(page);
        page.QueueFree();
        return lines;
    }
}
