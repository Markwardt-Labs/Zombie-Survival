namespace Markwardt.ZombieSurvival;

public class LocationNoticeTests(Node testScene) : TestClass(testScene)
{
    private static LocationId Source(int index)
        => LocationId.OfPlace(100 + index);

    private static void Fill(LocationNoticeQueue queue, int count)
    {
        for (int i = 0; i < count; i++)
        {
            queue.Enqueue(Source(i), $"Place {i}", LocationKind.Place);
        }
    }

    [Test]
    public void NotesComeInTheOrderTheLocationsWereLearned()
    {
        LocationNoticeQueue queue = new();
        queue.Enqueue(LocationId.Of(SourceKind.Food), "Corner Grocer", LocationKind.Source);
        queue.Enqueue(LocationId.Of(Specialist.Scout), "Scout's Loft", LocationKind.Specialist);
        queue.Next().ShouldBe(new LocationNotice(LocationKind.Source, LocationNotice.One, "Corner Grocer"));
        queue.Next().ShouldBe(new LocationNotice(LocationKind.Specialist, LocationNotice.One, "Scout's Loft"));
        queue.Next().ShouldBeNull();
    }

    [Test]
    public void ALocationThatWaitsIsNotQueuedTwice()
    {
        LocationNoticeQueue queue = new();
        queue.Enqueue(Source(1), "Pharmacy", LocationKind.Place);
        queue.Enqueue(Source(1), "Pharmacy", LocationKind.Place);
        queue.Pending.ShouldBe(1);
    }

    [Test]
    public void AfterThreeNotesInARowTheRestIsSummedUp()
    {
        LocationNoticeQueue queue = new();
        Fill(queue, 7);
        for (int i = 0; i < LocationNoticeQueue.MaxInRun; i++)
        {
            queue.Next()!.Name.ShouldBe($"Place {i}");
        }

        LocationNotice rest = queue.Next()!;
        rest.Name.ShouldBe("and 4 more");
        rest.Caption.ShouldBe(LocationNotice.Many);
        rest.Kind.ShouldBeNull();
        queue.Next().ShouldBeNull();
    }

    [Test]
    public void AloneLocationAfterTheRunIsNamedInsteadOfCountedAsOneMore()
    {
        LocationNoticeQueue queue = new();
        Fill(queue, 4);
        for (int i = 0; i < 3; i++)
        {
            queue.Next();
        }

        queue.Next()!.Name.ShouldBe("Place 3");
    }

    [Test]
    public void AQuietMomentStartsANewRun()
    {
        LocationNoticeQueue queue = new();
        Fill(queue, 3);
        while (queue.Next() != null)
        {
        }

        Fill(queue, 6);
        for (int i = 0; i < 3; i++)
        {
            queue.Next()!.Name.ShouldBe($"Place {i}");
        }

        queue.Next()!.Name.ShouldBe("and 3 more");
    }

    [Test]
    public void ALargePanelSendsTheNoteToTheBottomEdge()
    {
        HudNoteLayout.Y(false, 360f, 31f).ShouldBe(HudNoteLayout.Top);
        HudNoteLayout.Y(true, 360f, 31f).ShouldBe(360f - 31f - HudNoteLayout.BottomGap);
        HudNoteLayout.Y(true, 40f, 31f).ShouldBe(HudNoteLayout.Top);
    }

    [Test]
    public void TheNoteNeverLiesAcrossTheEdgeOfAPanel()
    {
        Vector2 note = new(170f, 31f);
        Vector2 corner = new(HudNoteLayout.Left, 360f - 31f - HudNoteLayout.BottomGap);

        // A small panel clear of the corner leaves the note there.
        HudNoteLayout.Place(new Rect2(76f, 126f, 488f, 107f), true, 360f, note).ShouldBe(corner);
        HudNoteLayout.Place(new Rect2(), false, 360f, note).ShouldBe(new Vector2(HudNoteLayout.Left, HudNoteLayout.Top));

        // A panel that fills the screen takes it inside its frame.
        Rect2 full = new(8f, 6f, 624f, 348f);
        Vector2 at = HudNoteLayout.Place(full, true, 360f, note);
        full.Encloses(new Rect2(at, note)).ShouldBeTrue();
    }

    [Test]
    public void ClearingForgetsWhatWaits()
    {
        LocationNoticeQueue queue = new();
        Fill(queue, 5);
        queue.Clear();
        queue.Pending.ShouldBe(0);
        queue.Next().ShouldBeNull();
    }

    [Test]
    public void ALocationNoticeBecomesANoteWithItsKindIconAndCaption()
    {
        new LocationNotice(LocationKind.Place, LocationNotice.One, "Pharmacy").ToNote().ShouldBe(new HudNote("place", LocationNotice.One, "Pharmacy"));
        new LocationNotice(null, LocationNotice.Many, "and 4 more").ToNote().ShouldBe(new HudNote("locations", LocationNotice.Many, "and 4 more"));
    }

    [Test]
    public void TheNoteFadesInHoldsAndFadesOut()
    {
        HudNoteTiming.Alpha(0f).ShouldBe(0f);
        HudNoteTiming.Alpha(HudNoteTiming.FadeIn / 2f).ShouldBe(0.5f, 0.001f);
        HudNoteTiming.Alpha(HudNoteTiming.FadeIn).ShouldBe(1f, 0.001f);
        HudNoteTiming.Alpha(HudNoteTiming.FadeIn + (HudNoteTiming.Hold / 2f)).ShouldBe(1f);
        HudNoteTiming.Alpha(HudNoteTiming.Total - (HudNoteTiming.FadeOut / 2f)).ShouldBe(0.5f, 0.001f);
        HudNoteTiming.Alpha(HudNoteTiming.Total).ShouldBe(0f);
        HudNoteTiming.FadeIn.ShouldBe(0.2f);
        HudNoteTiming.Hold.ShouldBeInRange(3.5f, 4.5f);
    }

    [Test]
    public void DiscoveringRaisesTheEventOncePerNewLocation()
    {
        LocationBook book = new();
        List<LocationId> told = [];
        book.Discovered += told.Add;
        LocationId food = LocationId.Of(SourceKind.Food);
        book.Discover(food).ShouldBeTrue();
        book.Discover(food).ShouldBeFalse();
        book.Discover(LocationId.OfPlace(12)).ShouldBeTrue();
        told.ShouldBe([food, LocationId.OfPlace(12)]);
    }

    [Test]
    public void KindsThatAreNotStoredRaiseNothing()
    {
        LocationBook book = new();
        int raised = 0;
        book.Discovered += _ => raised++;
        book.Discover(LocationId.BaseId).ShouldBeFalse();
        book.Discover(new LocationId(LocationKind.Outpost, 3)).ShouldBeFalse();
        book.Discover(new LocationId(LocationKind.Node, 50003)).ShouldBeFalse();
        raised.ShouldBe(0);
    }

    [Test]
    public void LoadingAndMergingAreSilentAndSoIsKnowledgeAddedOutsidePlay()
    {
        LocationBook source = new();
        source.Add(LocationId.Of(SourceKind.Food));
        source.Add(LocationId.OfPlace(12));
        LocationData data = source.ToData();
        LocationBook book = new();
        int raised = 0;
        book.Discovered += _ => raised++;
        book.Load(data);
        book.Merge(data);
        book.Add(LocationId.OfSurvivor(40));
        raised.ShouldBe(0);
        book.Has(LocationId.OfPlace(12)).ShouldBeTrue();
        book.Discover(LocationId.OfPlace(12)).ShouldBeFalse();
        raised.ShouldBe(0);
    }

    [Test]
    public void TheSettingIsOnByDefaultAndOldFilesGetIt()
    {
        new GameSettings().LocationNotices.ShouldBeTrue();
        JsonSerializer.Deserialize<GameSettings>("{\"MasterVolume\":0.5}")!.LocationNotices.ShouldBeTrue();
        JsonSerializer.Deserialize<GameSettings>("{\"LocationNotices\":false}")!.LocationNotices.ShouldBeFalse();
    }
}
