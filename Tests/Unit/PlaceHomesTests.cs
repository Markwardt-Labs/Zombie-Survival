namespace Markwardt.ZombieSurvival;

public class PlaceHomesTests(Node testScene) : TestClass(testScene)
{
    // The only places a prop that belongs to a planned district may stand in, by district.
    private static readonly Dictionary<string, District[]> districtProps = new()
    {
        ["radio_rack"] = [District.Downtown],
        ["antenna_mast"] = [District.Downtown],
        ["lab_bench"] = [District.Medical],
        ["weapon_rack"] = [District.Military],
        ["footlocker"] = [District.Military],
        ["ammo_crates"] = [District.Military],
        ["life_ring_rack"] = [District.Waterfront],
    };

    private sealed record Snapshot(int Props, int Blockers, int Containers, List<(string Id, float X, float Y, int Seed)> Existing, List<Rect2> Walls);

    private sealed record Dressed(CityMap City, List<SpecialPlan> Plans, Dictionary<int, Snapshot> Before, Dictionary<int, Snapshot> OtherZones);

    private static readonly Dictionary<int, Dressed> cache = [];

    private static Dressed Dress(int seed)
    {
        if (cache.TryGetValue(seed, out Dressed? found))
        {
            return found;
        }

        CityMap city = CityMap.Generate(seed);
        List<SurvivorEncounter> encounters = SurvivorPlanner.Plan(city.Buildings, city.Zones, seed);
        List<SurvivorEncounter> specialists = SpecialistPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, encounters.Select(e => e.Id).ToHashSet());
        HashSet<int> excluded = [.. encounters.Select(e => e.Id), .. specialists.Select(e => e.Id), .. city.Sources.Values];
        List<SafehousePlan> safehouses = SafehousePlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded);
        excluded.UnionWith(safehouses.Select(p => p.Building));
        List<SecretPlan> secrets = SecretRooms.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, excluded);
        HashSet<int> taken = [.. excluded, .. secrets.Select(s => s.Building)];
        List<SpecialPlan> plans = SpecialPlanner.Plan(city.Buildings, city.Zones, seed, city.DistrictOf, taken);
        Dictionary<int, Snapshot> before = [];
        foreach (SpecialPlan plan in plans)
        {
            before[plan.Zone] = Take(city.Zones[plan.Zone]);
        }

        Dictionary<int, Snapshot> others = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => !before.ContainsKey(z.Id)))
        {
            others[zone.Id] = Take(zone);
        }

        PlaceDressing.Apply(plans, city.Zones, seed);
        Dressed result = new(city, plans, before, others);
        cache[seed] = result;
        return result;
    }

    private static Snapshot Take(ZoneInfo zone)
        => new(zone.Props.Count, zone.Blockers.Count, zone.Containers.Count, [.. zone.Props.Select(p => (p.Def.Id, p.X, p.FootY, p.Seed))], [.. zone.Blockers]);

    private static IEnumerable<PlacedProp> Added(Dressed dressed, SpecialPlan plan)
        => dressed.City.Zones[plan.Zone].Props.Skip(dressed.Before[plan.Zone].Props);

    [Test]
    public void EveryPlaceHasADifferentHomeOfEightToFourteenRealPieces()
    {
        SpecialCatalog.All.Select(l => l.Key).ShouldBe(PlaceHomes.Keys, ignoreOrder: true);
        HashSet<string> sets = [];
        HashSet<string> works = [];
        List<string> outOfDistrict = [];
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            IReadOnlyList<HomeProp> home = PlaceHomes.Of(location.Key);
            home.Count.ShouldBeInRange(8, 14, location.Key);
            string repeated = string.Join(",", home.GroupBy(p => p.Id).Where(g => g.Count() > (g.Key == "barricaded_window" ? 2 : 1)).Select(g => g.Key));
            repeated.ShouldBe(string.Empty, location.Key);
            PlaceHomes.WorkOf(location.Key).Count.ShouldBeGreaterThanOrEqualTo(4, location.Key);
            foreach (HomeProp piece in home)
            {
                PropCatalog.TryGet(piece.Id, out PropDef? def).ShouldBeTrue($"{location.Key} {piece.Id}");
                InteriorArt.HasPainter(piece.Id).ShouldBeTrue(piece.Id);
                (def!.Placement == PropPlacement.Wall).ShouldBe(piece.Spot is HomeSpot.Wall or HomeSpot.Window or HomeSpot.DoorSide, $"{location.Key} {piece.Id} {piece.Spot}");
                (def.Placement == PropPlacement.Flat).ShouldBe(piece.Spot == HomeSpot.Flat, $"{location.Key} {piece.Id}");
                def.Hiding.ShouldBeFalse($"{piece.Id} is a hiding place");
                if (PropCatalog.IsDistrict(piece.Id))
                {
                    if (!districtProps.TryGetValue(piece.Id, out District[]? districts) || !districts.Contains(location.District))
                    {
                        outOfDistrict.Add($"district {location.Key}({location.District}):{piece.Id}");
                    }
                }
            }

            sets.Add(string.Join(",", home.Select(p => p.Id).Order())).ShouldBeTrue($"{location.Key} has the home of another place");
            works.Add(string.Join(",", PlaceHomes.WorkOf(location.Key).Select(p => p.Id).Order())).ShouldBeTrue($"{location.Key} has the work station of another place");
        }

        outOfDistrict.ShouldBeEmpty();
        PlaceHomes.Of("nowhere").ShouldBeEmpty();
    }

    [Test]
    public void TheNewPiecesAreOutOfTheOrdinaryFurnishingAndHaveTheirOwnArt()
    {
        foreach (string id in PlaceHomes.NewIds)
        {
            PropDef def = PropCatalog.Get(id);
            def.Rooms.ShouldBe([RoomType.Manor], id);
            def.Container.ShouldBe(ContainerKind.None, id);
            def.Hiding.ShouldBeFalse(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
        }

        PlaceHomes.NewIds.Distinct().Count().ShouldBe(PlaceHomes.NewIds.Length);
    }

    [Test]
    public void ZombiesMayOnlyFollowAPlayerIntoAHomeShortlyAfter()
    {
        // Someone lives there: only a zombie that hunts a player who went in, near the door at that moment and recently, may follow.
        PlaceRules.MayEnter(true, false, true, 120f, 5f).ShouldBeTrue();
        PlaceRules.MayEnter(true, false, true, PlaceRules.FollowRange, PlaceRules.FollowSeconds).ShouldBeTrue();
        PlaceRules.MayEnter(true, false, false, 120f, 5f).ShouldBeFalse("a wanderer, a leaver or a hunter of a person");
        PlaceRules.MayEnter(true, false, true, 400f, 5f).ShouldBeFalse("too far when the player went in");
        PlaceRules.MayEnter(true, false, true, 120f, 21f).ShouldBeFalse("too long ago");
        PlaceRules.MayEnter(true, false, true, float.MaxValue, float.MaxValue).ShouldBeFalse("never near them");
        PlaceRules.MayEnter(true, true, false, float.MaxValue, float.MaxValue).ShouldBeTrue("already in the building");

        // Nobody lives there any more: the usual rules.
        PlaceRules.MayEnter(false, false, false, float.MaxValue, float.MaxValue).ShouldBeTrue();
        PlaceRules.MayEnter(false, false, true, 900f, 90f).ShouldBeTrue();
    }

    [Test]
    public void NoZombieIsPutDownInFrontOfTheDoorOfAPlace()
    {
        PlaceRules.ClearFrontage(1000f, 1000f).ShouldBe(1000f + PlaceRules.FrontageClear);
        PlaceRules.ClearFrontage(1060f, 1000f).ShouldBe(1000f + PlaceRules.FrontageClear);
        PlaceRules.ClearFrontage(990f, 1000f).ShouldBe(1000f - PlaceRules.FrontageClear);
        PlaceRules.ClearFrontage(920f, 1000f).ShouldBe(1000f - PlaceRules.FrontageClear);
        PlaceRules.ClearFrontage(1000f + PlaceRules.FrontageClear, 1000f).ShouldBe(1000f + PlaceRules.FrontageClear);
        PlaceRules.ClearFrontage(300f, 1000f).ShouldBe(300f);
    }

    [Test]
    public void TheExtraResidentsAreAThirdOfThePlacesWithTheirOwnNamesAndTrees()
    {
        PlaceHands.Places().Count().ShouldBeInRange(10, 16);
        HashSet<string> names = [.. SpecialCatalog.All.Select(l => l.Character.Name)];
        HashSet<int> speakers = [.. SpecialCatalog.All.Select(l => l.SpeakerId)];
        HashSet<int> keys = [.. SpecialCatalog.All.Select(l => NpcKeys.Of(NpcKind.Resident, l.Id))];
        string[] dashes = [((char)0x2014).ToString(), ((char)0x2013).ToString()];
        foreach (PlaceHand hand in PlaceHands.All)
        {
            SpecialCatalog.Find(hand.Key).ShouldNotBeNull(hand.Key);
            hand.Index.ShouldBeInRange(1, 3);
            names.Add(hand.Name).ShouldBeTrue($"{hand.Name} shares a name");
            speakers.Add(hand.SpeakerId).ShouldBeTrue($"{hand.Name} shares a speaker id");
            keys.Add(hand.NpcKey).ShouldBeTrue($"{hand.Name} shares a key");
            NpcKeys.KindOf(hand.NpcKey).ShouldBe(NpcKind.Hand);
            SpecialCatalog.OfSpeaker(hand.SpeakerId).ShouldBeNull();
            PlaceHands.OfSpeaker(hand.SpeakerId).ShouldBe(hand);
            PlaceHands.Get(hand.Location.Id, hand.Index).ShouldBe(hand);
            hand.Voice.Barks.ShouldNotBeEmpty();
            hand.Voice.Chat.Length.ShouldBe(2);

            DialogueTree tree = DialogueCatalog.All[hand.TreeKey];
            tree.Validate().ShouldBeEmpty(hand.Name);
            DialogueSpeaker speaker = GameWorld.SpeakerOf(new SpecialPlan(hand.Location, 0, 0, Vector2.Zero), hand);
            DialogueCatalog.For(speaker).ShouldBe(tree);
            speaker.Title.ShouldBe(hand.Title);
            speaker.Id.ShouldBe(hand.SpeakerId);
            IEnumerable<string> text = tree.Nodes.SelectMany(n => n.Lines.Select(l => l.Text).Concat(n.Choices.Select(c => c.Text))).Concat([hand.Name, hand.Title, hand.Personality]);
            foreach (string line in text)
            {
                dashes.ShouldAllBe(d => !line.Contains(d), line);
            }

            hand.Look.ShouldNotBe(hand.Location.Character.Look);
        }

        foreach (string key in PlaceHands.Places())
        {
            PlaceHands.Of(key).Select(h => h.Index).ShouldBe(Enumerable.Range(1, PlaceHands.Of(key).Count()));
        }
    }

    [Test]
    public void ADeadExtraResidentIsSavedAndALivingKeeperDoesNotNeedThem()
    {
        CampaignState campaign = new(new Dictionary<SourceKind, int>(), id => Vector2.Zero);
        campaign.SetBase(0);
        SurvivorRoster roster = new(campaign);
        PlaceHand hand = PlaceHands.All[0];
        roster.Fall(hand.NpcKey).ShouldBeTrue();
        roster.HasFallen(hand.NpcKey).ShouldBeTrue();
        roster.HasFallen(NpcKeys.Of(NpcKind.Resident, hand.Location.Id)).ShouldBeFalse();
        SaveData loaded = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { Survivors = roster.ToData() }))!;
        SurvivorRoster again = new(campaign);
        again.Load(loaded.Survivors);
        again.HasFallen(hand.NpcKey).ShouldBeTrue();
        again.HasFallen(NpcKeys.Of(NpcKind.Resident, hand.Location.Id)).ShouldBeFalse();
        PlaceHands.All.Where(h => h.NpcKey != hand.NpcKey).ShouldAllBe(h => !again.HasFallen(h.NpcKey));
    }

    [Test]
    public void TheHomesOfSeed4AreSoundAndNothingElseMoved()
        => CheckSeed(4);

    [Test]
    public void TheHomesOfSeed15AreSoundAndNothingElseMoved()
        => CheckSeed(15);

    [Test]
    public void TheHomesOfSeed12345AreSoundAndNothingElseMoved()
        => CheckSeed(12345);

    private static void CheckSeed(int seed)
    {
        Dressed dressed = Dress(seed);
        CityMap city = dressed.City;
        dressed.Plans.Count.ShouldBeGreaterThan(30);
        int total = 0;
        int handsPlanned = 0;
        foreach (SpecialPlan plan in dressed.Plans)
        {
            ZoneInfo room = city.Zones[plan.Zone];
            Snapshot before = dressed.Before[plan.Zone];
            string label = $"{seed} {plan.Location.Key}";
            List<PlacedProp> added = [.. Added(dressed, plan)];
            added.Count.ShouldBeGreaterThanOrEqualTo(6, $"{label} placed {string.Join(",", added.Select(a => a.Def.Id))} section {room.SectionAt(plan.Position.X, plan.Position.Y)}");
            added.Count.ShouldBeLessThanOrEqualTo(24, label);
            total += added.Count;

            // Nothing that was there moved, and the furnishing before it is the same.
            room.Props.Take(before.Props).Select(p => (p.Def.Id, p.X, p.FootY, p.Seed)).ShouldBe(before.Existing, label);
            room.Blockers.Take(before.Blockers).ShouldBe(before.Walls, label);
            room.Containers.Count.ShouldBe(before.Containers, label);
            added.ShouldAllBe(p => p.ContainerId < 0, label);
            added.Select((p, i) => p.Index).ShouldBe(Enumerable.Range(before.Props, added.Count), label);

            // The home pieces are blockers that do not overlap each other or anything that was there.
            List<PlacedProp> homeBlocking = [.. added.Where(p => PlaceHomes.Of(plan.Location.Key).Any(h => h.Id == p.Def.Id) && p.Def.Blocks)];
            List<Rect2> rects = [.. homeBlocking.Select(p => Colliders.Of(p.Def, p.X, p.FootY))];
            for (int i = 0; i < rects.Count; i++)
            {
                for (int j = i + 1; j < rects.Count; j++)
                {
                    rects[i].Intersects(rects[j]).ShouldBeFalse($"{label} {homeBlocking[i].Def.Id} overlaps {homeBlocking[j].Def.Id}");
                }

                before.Walls.Any(w => w.Intersects(rects[i])).ShouldBeFalse($"{label} {homeBlocking[i].Def.Id} is on a blocker");
                before.Existing.Select(e => PropCatalog.Get(e.Id)).Zip(before.Existing).Where(e => e.First.Blocks).Any(e => Colliders.Of(e.First, e.Second.X, e.Second.Y).Intersects(rects[i])).ShouldBeFalse($"{label} {homeBlocking[i].Def.Id} is on furniture");
            }

            // Gates and doorways stay open, the keeper stands free and everyone can walk between them.
            NavGrid grid = new(room);
            GateInfo door = room.Gates.First(g => g.Kind == GateKind.FrontDoor);
            int region = grid.Region(room.Arrival(door));
            region.ShouldBeGreaterThanOrEqualTo(0, label);
            foreach (GateInfo gate in room.Gates)
            {
                room.CanStandBody(room.Arrival(gate)).ShouldBeTrue($"{label} blocks a gate");
                grid.Region(room.Arrival(gate)).ShouldBe(region, $"{label} cuts off a gate");
            }

            foreach (Doorway doorway in room.Doorways)
            {
                grid.Region(new Vector2(doorway.X, doorway.Y)).ShouldBe(region, $"{label} cuts off a doorway");
            }

            room.CanStandBody(plan.Position).ShouldBeTrue($"{label} keeper is inside a prop");
            new[] { new Vector2(26f, 0f), new Vector2(-26f, 0f), new Vector2(0f, 18f) }.Any(o => grid.Region(plan.Position + o) == region).ShouldBeTrue($"{label} keeper cannot be reached");
            rects.Any(r => r.HasPoint(plan.Position)).ShouldBeFalse($"{label} covers the keeper");

            // A piece stands in front of the keeper only when it does not draw over them.
            foreach (PlacedProp prop in homeBlocking)
            {
                bool overlapsX = Math.Abs(prop.X - plan.Position.X) < (prop.Def.Width / 2f) + 6f;
                (overlapsX && prop.FootY > plan.Position.Y - 2f && prop.FootY < plan.Position.Y + 60f).ShouldBeFalse($"{label} {prop.Def.Id} hides the keeper");
            }

            // Boards leave one window, and wall pieces keep off windows and the door.
            List<WindowInfo> windows = [.. room.Windows.Where(w => w.Side == GateSide.North)];
            added.Count(p => p.Def.Id == "barricaded_window").ShouldBeLessThanOrEqualTo(Math.Max(0, windows.Count - 1), label);
            foreach (PlacedProp prop in added.Where(p => p.Def.Placement == PropPlacement.Wall && p.Def.Id != "barricaded_window"))
            {
                windows.Any(w => Math.Abs(w.Position - prop.X) < (prop.Def.Width / 2f) + (w.Width / 2f)).ShouldBeFalse($"{label} {prop.Def.Id} covers a window");
                room.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - prop.X) < (prop.Def.Width / 2f) + g.HalfWidth).ShouldBeFalse($"{label} {prop.Def.Id} covers a gate");
            }

            // The extra residents stand free, apart and reachable.
            plan.Hands.Select(h => h.Hand.Key).ShouldAllBe(k => k == plan.Location.Key);
            for (int i = 0; i < plan.Hands.Count; i++)
            {
                HandPlan hand = plan.Hands[i];
                handsPlanned++;
                room.CanStandBody(hand.Position).ShouldBeTrue($"{label} {hand.Hand.Name} is inside a prop");
                grid.Region(hand.Position).ShouldBe(region, $"{label} {hand.Hand.Name} cannot be reached");
                hand.Position.DistanceTo(plan.Position).ShouldBeGreaterThanOrEqualTo(46f, label);
                room.Gates.ShouldAllBe(g => room.Arrival(g).DistanceTo(hand.Position) > 60f, label);
                plan.Hands.Skip(i + 1).ShouldAllBe(o => o.Position.DistanceTo(hand.Position) >= 46f, label);
            }
        }

        GD.Print($"HOMES seed {seed}: {total} pieces over {dressed.Plans.Count} places, {handsPlanned} extra residents placed");
        handsPlanned.ShouldBeGreaterThan(8);

        // Everything outside the rooms of the places is as the generator left it.
        foreach ((int zone, Snapshot before) in dressed.OtherZones)
        {
            Snapshot now = Take(city.Zones[zone]);
            now.Props.ShouldBe(before.Props, $"zone {zone} changed");
            now.Blockers.ShouldBe(before.Blockers, $"zone {zone} changed");
            now.Existing.ShouldBe(before.Existing, $"zone {zone} changed");
        }
    }

    [Test]
    public void TheHomesRepeatForTheSameSeed()
    {
        Dressed first = Dress(4);
        CityMap copy = CityMap.Generate(4);
        List<SpecialPlan> again = [.. first.Plans.Select(p => new SpecialPlan(p.Location, p.Building, p.Zone, p.Position))];
        PlaceDressing.Apply(again, copy.Zones, 4);
        foreach (SpecialPlan plan in first.Plans)
        {
            copy.Zones[plan.Zone].Props.Select(p => (p.Def.Id, p.X, p.FootY, p.Seed)).ShouldBe(first.City.Zones[plan.Zone].Props.Select(p => (p.Def.Id, p.X, p.FootY, p.Seed)), plan.Location.Key);
            again.First(a => a.Location.Id == plan.Location.Id).Hands.Select(h => (h.Hand.NpcKey, h.Position)).ShouldBe(plan.Hands.Select(h => (h.Hand.NpcKey, h.Position)));
        }
    }

    [Test]
    public void PlacesWithMoreThanOneResidentNameThemAmongThePlanned()
    {
        Dressed dressed = Dress(4);
        IEnumerable<SpecialPlan> multiple = dressed.Plans.Where(p => p.Hands.Count > 0);
        multiple.ShouldNotBeEmpty();
        foreach (SpecialPlan plan in multiple)
        {
            PlaceHands.Places().ShouldContain(plan.Location.Key);
            plan.Hands.Count.ShouldBeLessThanOrEqualTo(2);
        }

        dressed.Plans.Where(p => !PlaceHands.Places().Contains(p.Location.Key)).ShouldAllBe(p => p.Hands.Count == 0);
    }

    [Test]
    public void EveryHomeHangsItsOwnEmblemBesideTheDoor()
    {
        List<(string Shape, int Accent)> pairs = [];
        foreach (string key in PlaceHomes.Keys)
        {
            (string Shape, int Accent)? emblem = SocialArt.HomeEmblemOf(key);
            emblem.ShouldNotBeNull(key);
            pairs.Add(emblem.Value);
            SocialArt.Texture(SocialArt.HomeEmblem(key)).GetWidth().ShouldBe(14);
        }

        pairs.Distinct().Count().ShouldBe(pairs.Count);
    }
}
