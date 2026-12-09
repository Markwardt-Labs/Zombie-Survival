namespace Markwardt.ZombieSurvival;

public class LocationListModelTests(Node testScene) : TestClass(testScene)
{
    private static LocationInfo Fake(LocationKind kind, int value, int group = 0)
        => new() { Id = new LocationId(kind, value), Name = $"{kind}{value}", Noun = "x", Zone = 0, X = 0f, Point = Vector2.Zero, District = District.Suburbs, Group = group };

    private static List<LocationInfo> Sample()
        =>
        [
            Fake(LocationKind.Place, 3),
            Fake(LocationKind.Source, (int)SourceKind.Water, 2),
            Fake(LocationKind.Survivor, 40),
            Fake(LocationKind.Source, (int)SourceKind.Food, 1),
            Fake(LocationKind.Specialist, (int)Specialist.Scout, 3),
            Fake(LocationKind.Base, 0),
            Fake(LocationKind.Node, CampaignState.NodeBase + 1),
            Fake(LocationKind.Place, 9),
        ];

    private static LocationBook BookWith(params LocationId[] ids)
    {
        LocationBook book = new();
        foreach (LocationId id in ids)
        {
            book.Add(id);
        }

        return book;
    }

    [Test]
    public void OnlyTheLocationsThatHaveToBeFoundCanBeArchived()
    {
        LocationListModel.CanArchive(LocationId.Of(SourceKind.Food)).ShouldBeTrue();
        LocationListModel.CanArchive(LocationId.Of(Specialist.Scout)).ShouldBeTrue();
        LocationListModel.CanArchive(LocationId.OfPlace(3)).ShouldBeTrue();
        LocationListModel.CanArchive(LocationId.OfSurvivor(40)).ShouldBeTrue();
        LocationListModel.CanArchive(LocationId.BaseId).ShouldBeFalse();
        LocationListModel.CanArchive(new LocationId(LocationKind.Outpost, 7)).ShouldBeFalse();
        LocationListModel.CanArchive(new LocationId(LocationKind.Node, CampaignState.NodeBase)).ShouldBeFalse();
    }

    [Test]
    public void ActiveRowsGroupByKindWithSourcesInGroupOrder()
    {
        IReadOnlyList<LocationSection> sections = LocationListModel.Sections(Sample(), _ => false);
        sections.Select(s => s.Title).ShouldBe(["Sources", "Specialists", "Places", "Survivors in hiding", LocationListModel.PostsTitle]);
        sections[0].Rows.Select(r => r.Id.Value).ShouldBe([(int)SourceKind.Food, (int)SourceKind.Water]);
        sections[2].Rows.Select(r => r.Id.Value).ShouldBe([3, 9]);
        sections[4].Rows.Select(r => r.Id.Kind).ShouldBe([LocationKind.Base, LocationKind.Node]);
    }

    [Test]
    public void ArchivedRowsLeaveTheSectionsAndFillTheArchiveInTheSameOrder()
    {
        HashSet<LocationId> archived = [LocationId.OfPlace(3), LocationId.Of(SourceKind.Food), LocationId.OfSurvivor(40)];
        IReadOnlyList<LocationSection> sections = LocationListModel.Sections(Sample(), archived.Contains);
        sections.Select(s => s.Title).ShouldBe(["Sources", "Specialists", "Places", LocationListModel.PostsTitle]);
        sections.SelectMany(s => s.Rows).Count().ShouldBe(5);
        sections.SelectMany(s => s.Rows).ShouldAllBe(r => !archived.Contains(r.Id));
        LocationListModel.Archived(Sample(), archived.Contains).Select(r => r.Id).ShouldBe([LocationId.Of(SourceKind.Food), LocationId.OfPlace(3), LocationId.OfSurvivor(40)]);
        LocationListModel.Archived(Sample(), _ => false).ShouldBeEmpty();
        LocationListModel.Sections([], _ => false).ShouldBeEmpty();
    }

    [Test]
    public void ARowIsEitherListedOrArchivedNeverBoth()
    {
        List<LocationInfo> known = Sample();
        for (int mask = 0; mask < 1 << known.Count; mask++)
        {
            HashSet<LocationId> archived = known.Where((_, i) => (mask & (1 << i)) != 0).Select(k => k.Id).ToHashSet();
            List<LocationId> shown = LocationListModel.Sections(known, archived.Contains).SelectMany(s => s.Rows).Select(r => r.Id).ToList();
            List<LocationId> kept = LocationListModel.Archived(known, archived.Contains).Select(r => r.Id).ToList();
            (shown.Count + kept.Count).ShouldBe(known.Count);
            shown.Intersect(kept).ShouldBeEmpty();
        }
    }

    [Test]
    public void TheArchiveTitleCarriesItsCount()
    {
        LocationListModel.ArchiveTitle(3).ShouldBe("Archived (3)");
        LocationListModel.ArchiveTitle(0).ShouldBe("Archived (0)");
    }

    [Test]
    public void TheKeyOrderHasTheArchiveHeadingOnlyWhenThereIsAnArchive()
    {
        List<LocationInfo> known = Sample();
        HashSet<LocationId> archived = [LocationId.OfPlace(3), LocationId.OfSurvivor(40)];
        IReadOnlyList<LocationSection> sections = LocationListModel.Sections(known, archived.Contains);
        IReadOnlyList<LocationInfo> kept = LocationListModel.Archived(known, archived.Contains);
        IReadOnlyList<LocationId> closed = LocationListModel.KeyOrder(sections, kept, false);
        closed[^1].ShouldBe(LocationListModel.HeaderId);
        closed.Count.ShouldBe(sections.Sum(s => s.Rows.Count) + 1);
        IReadOnlyList<LocationId> open = LocationListModel.KeyOrder(sections, kept, true);
        open.Count.ShouldBe(known.Count + 1);
        open.SkipWhile(i => i != LocationListModel.HeaderId).Skip(1).ShouldBe([LocationId.OfPlace(3), LocationId.OfSurvivor(40)]);
        LocationListModel.KeyOrder(LocationListModel.Sections(known, _ => false), [], true).ShouldNotContain(LocationListModel.HeaderId);
    }

    [Test]
    public void TheSelectionStopsAtBothEndsAndStartsAtTheNearEnd()
    {
        List<LocationId> order = [LocationId.OfPlace(1), LocationId.OfPlace(2), LocationId.OfPlace(3)];
        LocationListModel.Neighbour(order, null, 1).ShouldBe(order[0]);
        LocationListModel.Neighbour(order, null, -1).ShouldBe(order[2]);
        LocationListModel.Neighbour(order, order[0], 1).ShouldBe(order[1]);
        LocationListModel.Neighbour(order, order[2], 1).ShouldBe(order[2]);
        LocationListModel.Neighbour(order, order[0], -1).ShouldBe(order[0]);
        LocationListModel.Neighbour(order, LocationId.OfPlace(99), 1).ShouldBe(order[0]);
        LocationListModel.Neighbour([], null, 1).ShouldBeNull();
    }

    [Test]
    public void ARemovedRowHandsTheSelectionToTheNextOrThePreviousRow()
    {
        List<LocationId> before = [LocationId.OfPlace(1), LocationId.OfPlace(2), LocationId.OfPlace(3)];
        LocationListModel.AfterRemoval(before, [before[0], before[2]], before[1]).ShouldBe(before[2]);
        LocationListModel.AfterRemoval(before, [before[0], before[1]], before[2]).ShouldBe(before[1]);
        LocationListModel.AfterRemoval(before, [before[1], before[2]], before[0]).ShouldBe(before[1]);
        LocationListModel.AfterRemoval(before, [], before[0]).ShouldBeNull();
    }

    [Test]
    public void ArchivingMovesALocationAndRestoringBringsItBack()
    {
        LocationId food = LocationId.Of(SourceKind.Food);
        LocationBook book = BookWith(food, LocationId.OfPlace(3));
        int version = book.Version;
        book.Archive(food).ShouldBeTrue();
        book.IsArchived(food).ShouldBeTrue();
        book.Has(food).ShouldBeTrue("an archived location is still known");
        book.Version.ShouldBeGreaterThan(version);
        book.Archive(food).ShouldBeFalse("twice does nothing");
        book.Restore(food).ShouldBeTrue();
        book.IsArchived(food).ShouldBeFalse();
        book.Restore(food).ShouldBeFalse();
    }

    [Test]
    public void OnlyKnownLocationsThatCanBeArchivedAreArchived()
    {
        LocationBook book = BookWith(LocationId.Of(SourceKind.Food));
        book.Archive(LocationId.OfPlace(3)).ShouldBeFalse("not known");
        book.Archive(LocationId.BaseId).ShouldBeFalse("the base stays");
        book.Archived.ShouldBeEmpty();
    }

    [Test]
    public void ArchivingTheTrackedLocationStopsTrackingAndAnArchivedOneCannotBeTracked()
    {
        LocationId food = LocationId.Of(SourceKind.Food);
        LocationId place = LocationId.OfPlace(3);
        LocationBook book = BookWith(food, place);
        book.Track(food);
        book.Archive(place);
        book.Tracked.ShouldBe(food, "archiving another location keeps the compass");
        book.Archive(food);
        book.Tracked.ShouldBeNull();
        book.Track(food);
        book.Tracked.ShouldBeNull();
        book.Restore(food);
        book.Track(food);
        book.Tracked.ShouldBe(food);
    }

    [Test]
    public void ALocationFoundLaterStartsInTheList()
    {
        LocationBook book = BookWith(LocationId.Of(SourceKind.Food));
        book.Archive(LocationId.Of(SourceKind.Food));
        LocationId found = LocationId.OfPlace(5);
        book.Discover(found).ShouldBeTrue();
        book.IsArchived(found).ShouldBeFalse();
        book.Archived.Count.ShouldBe(1);
    }

    [Test]
    public void TheArchiveSurvivesTheSavedForm()
    {
        LocationId food = LocationId.Of(SourceKind.Food);
        LocationId place = LocationId.OfPlace(3);
        LocationBook book = BookWith(food, place, LocationId.OfSurvivor(40));
        book.Archive(place);
        book.Archive(LocationId.OfSurvivor(40));
        book.Track(food);
        LocationData data = book.ToData();
        data.Archived.ShouldBe(["Place:3", "Survivor:40"]);
        LocationData back = JsonSerializer.Deserialize<LocationData>(JsonSerializer.Serialize(data))!;
        LocationBook loaded = new();
        loaded.Load(back);
        loaded.Archived.ToHashSet().ShouldBe([place, LocationId.OfSurvivor(40)], ignoreOrder: true);
        loaded.Tracked.ShouldBe(food);
        loaded.Known.ShouldBe(book.Known);
    }

    [Test]
    public void ASaveFromBeforeTheArchiveLoadsWithNothingArchived()
    {
        LocationData old = JsonSerializer.Deserialize<LocationData>("{\"Known\":[\"Source:Food\",\"Place:3\"],\"Pity\":2,\"Tracked\":\"Place:3\"}")!;
        old.Archived.ShouldBeEmpty();
        LocationBook book = new();
        book.Load(old);
        book.Archived.ShouldBeEmpty();
        book.Tracked.ShouldBe(LocationId.OfPlace(3));
        new LocationData().Archived.ShouldBeEmpty();
    }

    [Test]
    public void ASavedTrackedLocationThatIsArchivedLoadsUntracked()
    {
        LocationBook book = new();
        book.Load(new LocationData { Known = ["Place:3"], Tracked = "Place:3", Archived = ["Place:3"] });
        book.IsArchived(LocationId.OfPlace(3)).ShouldBeTrue();
        book.Tracked.ShouldBeNull();
    }

    [Test]
    public void LoadingDropsArchivedKeysThatAreNotArchivable()
    {
        LocationBook book = new();
        book.Load(new LocationData { Known = ["Place:3"], Archived = ["Base:0", "Outpost:7", "Nonsense", "Place:3"] });
        book.Archived.ShouldBe([LocationId.OfPlace(3)]);
    }

    [Test]
    public void MergingTakesTheArchiveOfTheClientLikeItsTracking()
    {
        LocationId food = LocationId.Of(SourceKind.Food);
        LocationId place = LocationId.OfPlace(3);
        LocationBook host = BookWith(food);
        host.Merge(new LocationData { Known = [food.Key, place.Key], Archived = [place.Key], Tracked = food.Key });
        host.Has(place).ShouldBeTrue();
        host.IsArchived(place).ShouldBeTrue();
        host.Tracked.ShouldBe(food);
        host.Merge(new LocationData { Known = [food.Key, place.Key], Archived = [], Tracked = food.Key });
        host.IsArchived(place).ShouldBeFalse("a restore on the client reaches the host");
        host.Merge(new LocationData { Known = [food.Key], Archived = [food.Key], Tracked = food.Key });
        host.Tracked.ShouldBeNull("the compass never points at an archived location");
        host.Merge(null);
        host.IsArchived(food).ShouldBeTrue();
    }
}
