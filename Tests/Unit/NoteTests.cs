namespace Markwardt.ZombieSurvival;

public class NoteTests(Node testScene) : TestClass(testScene)
{
    private static readonly char emDash = '\u2014';

    private static readonly char enDash = '–';

    [Test]
    public void SixtyDistinctNotesInThreeKinds()
    {
        NoteCatalog.Count.ShouldBe(60);
        NoteCatalog.All.Select(n => n.Text).Distinct().Count().ShouldBe(60);
        NoteCatalog.All.Select(n => n.Title).Distinct().Count().ShouldBe(60);
        NoteCatalog.All.Select(n => n.Id).Distinct().Count().ShouldBe(60);
        NoteCatalog.All.Count(n => n.Kind == NoteKind.Map).ShouldBe(12);
        NoteCatalog.All.Count(n => n.Kind == NoteKind.Hint).ShouldBeGreaterThanOrEqualTo(15);
        NoteCatalog.All.Count(n => n.Kind == NoteKind.Lore).ShouldBeGreaterThanOrEqualTo(25);
    }

    [Test]
    public void NoteTextsAreShortAndFreeOfDashes()
    {
        foreach (NoteDef note in NoteCatalog.All)
        {
            note.Text.ShouldNotContain(emDash.ToString());
            note.Text.ShouldNotContain(enDash.ToString());
            note.Title.ShouldNotContain(emDash.ToString());
            note.Text.Trim().ShouldBe(note.Text);
            int sentences = note.Text.Count(c => c is '.' or '!' or '?');
            sentences.ShouldBeInRange(1, 4, note.Id);
            note.Text.Length.ShouldBeLessThan(260, note.Id);
        }
    }

    [Test]
    public void NoteIdsMapToIndicesAndItems()
    {
        NoteCatalog.IdOf(0).ShouldBe("note01");
        NoteCatalog.IdOf(59).ShouldBe("note60");
        NoteCatalog.IndexOf("note01").ShouldBe(0);
        NoteCatalog.IndexOf("note60").ShouldBe(59);
        NoteCatalog.IndexOf("note61").ShouldBe(-1);
        NoteCatalog.IndexOf("note00").ShouldBe(-1);
        NoteCatalog.IndexOf("notes1").ShouldBe(-1);
        NoteCatalog.IndexOf("bandage").ShouldBe(-1);
        NoteCatalog.IsNote("note30").ShouldBeTrue();
        foreach (NoteDef note in NoteCatalog.All)
        {
            ItemCatalog.Exists(note.Id).ShouldBeTrue();
            ItemDef def = ItemCatalog.Get(note.Id);
            def.MaxStack.ShouldBe(1);
            def.IsWeapon.ShouldBeFalse();
            def.IsUsable.ShouldBeFalse();
            ItemStack.Create(note.Id).Def.Name.ShouldBe(note.Title);
        }

        ItemCatalog.All.ShouldAllBe(i => !NoteCatalog.IsNote(i.Id));
        ItemCatalog.Exists(ItemCatalogNotes.Keepsake).ShouldBeTrue();
        ItemCatalog.Get(ItemCatalogNotes.Keepsake).Name.ShouldBe("Lost Keepsake");
    }

    [Test]
    public void NotesDrawAnIconAndAreRareInLoot()
    {
        ItemIcons.Icon("note01").Width.ShouldBe(24);
        ItemIcons.Icon(NoteCatalog.IdOf(50)).ShouldNotBeNull();
        ItemIcons.Icon(ItemCatalogNotes.Keepsake).ShouldNotBeNull();

        foreach (ContainerKind kind in Enum.GetValues<ContainerKind>())
        {
            foreach (BuildingType building in Enum.GetValues<BuildingType>())
            {
                NoteCatalog.Chance(kind, building).ShouldBeInRange(0f, 0.2f);
            }
        }

        NoteCatalog.Chance(ContainerKind.None, BuildingType.Office).ShouldBe(0f);
        NoteCatalog.Chance(ContainerKind.Safe, BuildingType.House).ShouldBeGreaterThan(NoteCatalog.Chance(ContainerKind.Fridge, BuildingType.House));
        NoteCatalog.Chance(ContainerKind.Desk, BuildingType.Office).ShouldBeGreaterThan(NoteCatalog.Chance(ContainerKind.Desk, BuildingType.House));

        int notes = 0;
        int total = 0;
        HashSet<string> seen = [];
        for (int i = 0; i < 3000; i++)
        {
            foreach ((string id, int _) in LootTable.Roll(new SeededRandom(i), ContainerKind.Desk, BuildingType.Office))
            {
                total++;
                if (NoteCatalog.IsNote(id))
                {
                    notes++;
                    seen.Add(id);
                }
            }
        }

        notes.ShouldBeGreaterThan(total / 40);
        notes.ShouldBeLessThan(total / 5);
        seen.Count.ShouldBeGreaterThan(40);
    }

    [Test]
    public void FreshNoteSkipsOnesAlreadyRead()
    {
        NoteBook book = new();
        NoteCatalog.Fresh(5, book).ShouldBe(5);
        book.Add(5);
        NoteCatalog.Fresh(5, book).ShouldBe(6);
        book.Add(6);
        NoteCatalog.Fresh(59, book).ShouldBe(59);
        book.Add(59);
        NoteCatalog.Fresh(59, book).ShouldBe(0);
        for (int i = 0; i < NoteCatalog.Count; i++)
        {
            book.Add(i);
        }

        NoteCatalog.Fresh(12, book).ShouldBe(12);
    }

    [Test]
    public void NoteBookRemembersOnceAndRoundTripsThroughSaves()
    {
        NoteBook book = new();
        book.Add(3).ShouldBeTrue();
        book.Add(3).ShouldBeFalse();
        book.Add(50, 17).ShouldBeTrue();
        book.Add(-1).ShouldBeFalse();
        book.Add(60).ShouldBeFalse();
        book.Has(3).ShouldBeTrue();
        book.Has(4).ShouldBeFalse();
        book.Find(50)!.Building.ShouldBe(17);

        PlayerSave save = new() { Notes = book.ToData() };
        PlayerSave back = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(save))!;
        NoteBook loaded = new();
        loaded.Load(back.Notes);
        loaded.Read.Select(r => (r.Note, r.Building)).ShouldBe([(3, -1), (50, 17)]);

        loaded.Load([new NoteRead { Note = 2 }, new NoteRead { Note = 2 }, new NoteRead { Note = 99 }]);
        loaded.Read.Count.ShouldBe(1);
        loaded.Load(null);
        loaded.Read.ShouldBeEmpty();
        new PlayerSave().Notes.ShouldBeEmpty();
    }

    [Test]
    public void MapNotesPointAtTheSameSurvivorBuildingForASeed()
    {
        List<int> buildings = [4, 9, 12, 30, 41];
        int first = NoteRules.MapTarget(77, 50, buildings);
        buildings.ShouldContain(first);
        NoteRules.MapTarget(77, 50, buildings).ShouldBe(first);
        NoteRules.MapTarget(77, 50, [.. buildings.AsEnumerable().Reverse()]).ShouldBe(first);
        NoteRules.MapTarget(77, 50, []).ShouldBe(-1);
        Enumerable.Range(0, 30).Select(seed => NoteRules.MapTarget(seed, 50, buildings)).Distinct().Count().ShouldBeGreaterThan(2);
        NoteRules.MapBanner("Corner Shop", "Maple Street").ShouldBe("The note mentions a survivor hiding in Corner Shop on Maple Street");
    }
}
