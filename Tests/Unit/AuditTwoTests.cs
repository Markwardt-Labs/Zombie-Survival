namespace Markwardt.ZombieSurvival;

/// <summary>The second mechanics audit and round eleven interiors: the hands of the figure for field items, the new room props and their layouts.</summary>
public class AuditTwoTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryEleventhInteriorPropIsInTheCatalogWithAPainterTheRightSizeAndNoContainer()
    {
        PropCatalog.EleventhIds.Count.ShouldBe(20);
        PropCatalog.EleventhIds.Distinct().Count().ShouldBe(20);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.EleventhIds)
        {
            PropCatalog.TryGet(id, out PropDef? def).ShouldBeTrue(id);
            InteriorArt.HasPainter(id).ShouldBeTrue(id);
            def!.Container.ShouldBe(ContainerKind.None, id);
            def.Rooms.Length.ShouldBeGreaterThan(0, id);
            PixelCanvas canvas = InteriorArt.Prop(id, 3);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
            PropCatalog.IsDistrict(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void TheSixRoomDetailsHavePaintersSizesAndRoomsAndTheCitiesShowThem()
    {
        PropCatalog.EleventhDetailIds.Count.ShouldBe(6);
        HashSet<string> hashes = [];
        foreach (string id in PropCatalog.EleventhDetailIds)
        {
            PropDef def = PropCatalog.Get(id);
            def.Container.ShouldBe(ContainerKind.None, id);
            def.Blocks.ShouldBeFalse(id);
            PixelCanvas canvas = InteriorArt.Prop(id, 5);
            canvas.Width.ShouldBe(def.Width, id);
            canvas.Height.ShouldBe(def.Height, id);
            hashes.Add(Hash(canvas.Image)).ShouldBeTrue(id);
        }

        HashSet<string> found = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (ZoneInfo room in map.Zones.Where(z => z.IsRoom))
            {
                foreach (PlacedProp prop in room.Props.Where(p => PropCatalog.EleventhDetailIds.Contains(p.Def.Id)))
                {
                    found.Add(prop.Def.Id);
                    room.Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                }
            }
        }

        found.Count.ShouldBeGreaterThanOrEqualTo(4, string.Join(",", found));
    }

    [Test]
    public void EleventhLayoutsUseRealPropsInTheRightSlotAndRoomAndEachCanReplaceAnOlderLayoutWithTheSameFurniture()
    {
        List<string> wrong = [];
        foreach ((string id, char slot, string room) in InteriorGenerator.EleventhLayoutTokens())
        {
            if (!PropCatalog.TryGet(id, out PropDef? def))
            {
                wrong.Add($"{id} missing");
                continue;
            }

            bool ok = slot switch
            {
                'b' => def.Placement == PropPlacement.Back,
                'w' => def.Placement == PropPlacement.Wall,
                _ => def.Placement is PropPlacement.Floor or PropPlacement.Flat or PropPlacement.Back,
            };
            if (!ok)
            {
                wrong.Add($"{id} is {def.Placement} in slot {slot}");
            }

            if (PropCatalog.EleventhIds.Contains(id) && !def.Rooms.Contains(Enum.Parse<RoomType>(room)))
            {
                wrong.Add($"{id} is not made for a {room}");
            }
        }

        wrong.Distinct().ShouldBeEmpty(string.Join(", ", wrong.Distinct()));
        InteriorGenerator.EleventhRecipeKeys().Sum(k => k.Count).ShouldBeGreaterThanOrEqualTo(12);
        foreach (string id in PropCatalog.EleventhIds)
        {
            InteriorGenerator.EleventhLayoutTokens().Any(t => t.Id == id).ShouldBeTrue($"{id} is in no layout");
        }

        List<string> orphans = [.. InteriorGenerator.EleventhPartners().Where(p => !p.HasPartner).Select(p => p.Key)];
        orphans.ShouldBeEmpty($"no older layout has the same furniture as the new one of {string.Join(", ", orphans)}");
    }

    [Test]
    public void TheSharedCitiesUseTheEleventhPropsOnlyInRoomsTheyBelongToAndRepeatForASeed()
    {
        HashSet<string> used = [];
        foreach (int seed in seeds)
        {
            CityMap map = TestCities.Get(seed);
            foreach (BuildingInfo building in map.Buildings.Where(b => !b.IsManor))
            {
                foreach (int id in building.Rooms)
                {
                    foreach (PlacedProp prop in map.Zones[id].Props.Where(p => PropCatalog.EleventhIds.Contains(p.Def.Id)))
                    {
                        used.Add(prop.Def.Id);
                        map.Zones[id].Sections.Any(s => prop.Def.Rooms.Contains(s.Type)).ShouldBeTrue($"{prop.Def.Id} in a room it does not belong to");
                    }
                }
            }
        }

        used.Count.ShouldBeGreaterThanOrEqualTo(3, string.Join(",", used));
    }

    [Test]
    public void FieldItemsAreUsedWithAToolInHandThatHasArtAndRaisedToolsAreHeldStill()
    {
        FieldUseLook.RepairKit.ShouldBe(CrewTool.Wrench);
        FieldUseLook.PatchKit.ShouldBe(CrewTool.Bandage);
        FieldUseLook.Medicine(ItemKind.Medicine).ShouldBe(CrewTool.Bandage);
        FieldUseLook.Medicine(ItemKind.Food).ShouldBe(CrewTool.None);
        foreach (CrewTool tool in new[] { CrewTool.Binoculars, CrewTool.Paper, CrewTool.Compass, CrewTool.Plate, CrewTool.RawPlate })
        {
            FieldUseLook.Raised(tool).ShouldBeTrue(tool.ToString());
            FieldUseLook.Height(tool).ShouldBeInRange(0.4f, 0.9f);
        }

        FieldUseLook.Raised(CrewTool.Wrench).ShouldBeFalse();
        FieldUseLook.Raised(CrewTool.Bandage).ShouldBeFalse();
        FieldUseLook.Swing(CrewTool.Bandage).ShouldBe(CrewPose.Dress);
        FieldUseLook.Swing(CrewTool.Wrench).ShouldBe(CrewPose.Hammer);
        FieldUseLook.HeldSeconds.ShouldBeGreaterThan(1f);
        foreach (CrewTool tool in new[] { CrewTool.Binoculars, CrewTool.Paper, CrewTool.Compass })
        {
            BaseDetailArt.Paint(BaseDetailArt.Tool(tool)).Width.ShouldBeGreaterThan(4);
        }
    }

    [Test]
    public void HelpTextNamesTheKeysThePlayerHasBound()
    {
        KeyBindings.Fill("press {interact} or {base}").ShouldBe($"press {KeyBindings.Label(GameInput.Interact)} or {KeyBindings.Label(GameInput.Base)}");
        KeyBindings.Fill("no tokens").ShouldBe("no tokens");
        KeyBindings.Fill("{nothing}").ShouldBe("{nothing}");
        HintPlan.All.Where(h => h.Text.Contains('{', StringComparison.Ordinal)).ShouldAllBe(h => KeyBindings.Fill(h.Text) != h.Text || !h.Text.Contains("{interact}", StringComparison.Ordinal));
    }
}
