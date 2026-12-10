namespace Markwardt.ZombieSurvival;

/// <summary>Guards how often one picture repeats in a room and on a screen of street: the further designs differ from each other, copies take them in turn, and no new prop crowds rooms with one picture.</summary>
public class RepeatedPictureTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    // Props that rooms hold several of and that are meant to be alike: architecture, fixtures bought as a set and rows of equipment.
    private static readonly HashSet<string> uniform =
    [
        "stone_pillar", "barracks_bunk", "wall_sconce", "transformer", "bullion_stack", "defib_cart", "chair_mobile", "map_table",
        "prayer_kneeler", "exit_sign", "umbrella_stand", "ornate_chest", "cryo_tank",
    ];

    // Two pictures read as one when hardly any of their pixels differ, however the dust fell.
    private static bool Alike(Image a, Image b)
    {
        int different = 0;
        int solid = 0;
        for (int y = 0; y < a.GetHeight(); y++)
        {
            for (int x = 0; x < a.GetWidth(); x++)
            {
                Color p = a.GetPixel(x, y);
                Color q = b.GetPixel(x, y);
                if (p.A < 0.25f && q.A < 0.25f)
                {
                    continue;
                }

                solid++;
                if (Math.Abs(p.R - q.R) + Math.Abs(p.G - q.G) + Math.Abs(p.B - q.B) + Math.Abs(p.A - q.A) > 0.2f)
                {
                    different++;
                }
            }
        }

        return different < solid * 0.1f;
    }

    private static bool Stands(PixelCanvas canvas)
        => Enumerable.Range(0, canvas.Width).Any(x => canvas.Image.GetPixel(x, canvas.Height - 1).A > 0.3f || canvas.Image.GetPixel(x, canvas.Height - 2).A > 0.3f);

    [Test]
    public void FurtherRoomDesignsDifferAndKeepTheirSize()
    {
        foreach (string id in RepeatVariety.Ids)
        {
            PropDef def = PropCatalog.Get(id);
            InteriorArt.Variants(id).ShouldBe(RepeatVariety.Looks(id), id);
            List<Image> seen = [];
            for (int look = 0; look < RepeatVariety.Looks(id); look++)
            {
                PixelCanvas canvas = InteriorArt.Prop(id, look);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                seen.Any(s => Alike(s, canvas.Image)).ShouldBeFalse($"{id} look {look} repeats another");
                seen.Add(canvas.Image);
                if (def.Placement is PropPlacement.Back or PropPlacement.Floor)
                {
                    Stands(canvas).ShouldBeTrue($"{id} {look} floats");
                }
            }
        }
    }

    [Test]
    public void FurtherStreetDesignsDifferAndKeepTheirSize()
    {
        foreach (string id in RepeatStreetArt.Ids)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            StreetArt.Variants(id).ShouldBe(RepeatStreetArt.Looks(id), id);
            List<Image> seen = [];
            for (int look = 0; look < RepeatStreetArt.Looks(id); look++)
            {
                PixelCanvas canvas = StreetArt.Prop(id, look);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                seen.Any(s => Alike(s, canvas.Image)).ShouldBeFalse($"{id} look {look} repeats another");
                seen.Add(canvas.Image);
            }
        }
    }

    [Test]
    public void CopiesInARowOfRoomsTakeTheLooksInTurn()
    {
        foreach (ZoneInfo floor in seeds.SelectMany(seed => TestCities.Get(seed).Zones).Where(z => z.IsRoom))
        {
            IEnumerable<IGrouping<(string Id, int Row), PlacedProp>> rows = floor.Props.Where(p => RepeatVariety.Has(p.Def.Id)).GroupBy(p => (p.Def.Id, floor.SectionAt(p.X, p.FootY)?.Row ?? 0));
            foreach (IGrouping<(string Id, int Row), PlacedProp> copies in rows)
            {
                int looks = RepeatVariety.Looks(copies.Key.Id);
                List<int> dealt = [.. copies.OrderBy(p => p.X).ThenBy(p => p.Index).Select(p => RoomLooks.Of(floor, p))];
                for (int i = 0; i < dealt.Count; i++)
                {
                    dealt.Skip(i).Take(looks).Distinct().Count().ShouldBe(Math.Min(looks, dealt.Count - i), $"{copies.Key.Id} on floor {floor.Id}");
                }
            }
        }
    }

    [Test]
    public void StreetCopiesBesideEachOtherDiffer()
    {
        foreach (ZoneInfo zone in seeds.SelectMany(seed => TestCities.Get(seed).Zones).Where(z => z.HasStreetProps))
        {
            foreach (IGrouping<string, int> copies in Enumerable.Range(0, zone.StreetProps.Count).Where(i => RepeatStreetArt.Has(zone.StreetProps[i].Id)).GroupBy(i => zone.StreetProps[i].Id))
            {
                List<int> dealt = [.. copies.OrderBy(i => zone.StreetProps[i].Position.X).ThenBy(i => i).Select(i => StreetLooks.Seed(zone.StreetProps, i) % StreetArt.Variants(copies.Key))];
                for (int i = 1; i < dealt.Count; i++)
                {
                    dealt[i].ShouldNotBe(dealt[i - 1], $"{copies.Key} in zone {zone.Id}");
                }
            }
        }
    }

    // For every look of a prop, the first look that paints the same picture.
    private static int[] Pictures(string id)
    {
        List<Image> kept = [];
        return [.. Enumerable.Range(0, InteriorArt.Variants(id)).Select(look =>
        {
            Image image = InteriorArt.Prop(id, look).Image;
            int found = kept.FindIndex(k => Alike(k, image));
            if (found >= 0)
            {
                return found;
            }

            kept.Add(image);
            return kept.Count - 1;
        })];
    }

    [Test]
    public void RoomsRarelyHoldThreeOfOnePicture()
    {
        Dictionary<string, int[]> pictures = [];
        int crowded = 0;
        Dictionary<string, int> plain = [];
        foreach (ZoneInfo floor in seeds.SelectMany(seed => TestCities.Get(seed).Zones).Where(z => z.IsRoom))
        {
            foreach (RoomSection section in floor.Sections)
            {
                IEnumerable<IGrouping<string, PlacedProp>> kinds = floor.Props.Where(p => p.X >= section.X0 && p.X < section.X1 && p.FootY >= section.Y0 - 4 && p.FootY < section.Y1 + 4 && !p.Def.Id.StartsWith("manor_", StringComparison.Ordinal))
                    .GroupBy(p => p.Def.Id)
                    .Where(g => g.Count() >= 3);
                foreach (IGrouping<string, PlacedProp> kind in kinds)
                {
                    if (!pictures.TryGetValue(kind.Key, out int[]? picture))
                    {
                        pictures[kind.Key] = picture = Pictures(kind.Key);
                    }

                    int groups = kind.GroupBy(p => picture[RoomLooks.Of(floor, p)]).Count(g => g.Count() >= 3);
                    crowded += groups;
                    if (groups > 0 && picture.Distinct().Count() < 3 && !uniform.Contains(kind.Key))
                    {
                        plain[kind.Key] = plain.GetValueOrDefault(kind.Key) + groups;
                    }
                }
            }
        }

        GD.Print($"REPETITION crowded {crowded}; plain {string.Join(" ", plain.OrderByDescending(p => p.Value).Select(p => $"{p.Key}:{p.Value}"))}");

        // The three cities held about 2000 of these before copies had looks of their own.
        crowded.ShouldBeLessThan(300);

        // A prop with fewer than three pictures that fills this many rooms needs designs of its own (RepeatVariety), or a place in the uniform list.
        plain.Where(p => p.Value >= 12).Select(p => $"{p.Key}:{p.Value}").ShouldBeEmpty();
    }
}
