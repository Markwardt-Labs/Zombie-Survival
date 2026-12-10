namespace Markwardt.ZombieSurvival;

/// <summary>Round nineteen variety: further shapes of the small things seen in room after room, and street greenery built of leaves.</summary>
public class ClutterVarietyTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    private static readonly string[] greenery = ["maple_tree", "willow_tree", "flowering_bush", "pine_pair", "hedge_row", "planter", "planter_wall", "cafe_rail", "flower_pots", "fishing_net"];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    private static bool Stands(PixelCanvas canvas)
        => Enumerable.Range(0, canvas.Width).Any(x => canvas.Get(x, canvas.Height - 1).A > 0.5f || canvas.Get(x, canvas.Height - 2).A > 0.5f);

    [Test]
    public void FurtherShapesKeepTheSizeStandOnTheFloorAndAreDifferentThings()
    {
        ClutterVariety.Ids.Count.ShouldBeGreaterThanOrEqualTo(27);
        foreach (string id in ClutterVariety.Ids)
        {
            PropDef def = PropCatalog.Get(id);
            InteriorArt.Variants(id).ShouldBe(ClutterVariety.LooksOf(id), id);
            HashSet<string> seen = [.. Enumerable.Range(0, ClutterVariety.First).Select(v => Hash(InteriorArt.Prop(id, v).Image))];
            for (int look = ClutterVariety.First; look < ClutterVariety.LooksOf(id); look++)
            {
                PixelCanvas canvas = InteriorArt.Prop(id, look);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                Stands(canvas).ShouldBeTrue($"{id} {look} floats");
                seen.Add(Hash(canvas.Image)).ShouldBeTrue($"{id} {look} repeats a look");
            }
        }
    }

    [Test]
    public void EveryShapeTurnsUpInGeneratedCities()
    {
        HashSet<(string Id, int Look)> placed = [];
        foreach (int seed in seeds)
        {
            foreach (PlacedProp prop in TestCities.Get(seed).Zones.SelectMany(z => z.Props))
            {
                if (ClutterVariety.Has(prop.Def.Id))
                {
                    placed.Add((prop.Def.Id, prop.Seed % InteriorArt.Variants(prop.Def.Id)));
                }
            }
        }

        foreach (string id in ClutterVariety.Ids)
        {
            for (int look = 0; look < ClutterVariety.LooksOf(id); look++)
            {
                placed.ShouldContain((id, look));
            }
        }
    }

    [Test]
    public void EveryLanternKeepsItsGlassWhereTheLightIsDrawn()
    {
        for (int look = 0; look < InteriorArt.Variants("lantern"); look++)
        {
            PixelCanvas canvas = InteriorArt.Prop("lantern", look);
            for (int y = 6; y < 12; y++)
            {
                for (int x = 4; x < 8; x++)
                {
                    canvas.Get(x, y).A.ShouldBeGreaterThan(0.5f, $"lantern {look} at {x},{y}");
                }
            }
        }
    }

    [Test]
    public void GreeneryKeepsTheSizeStandsAndDiffers()
    {
        foreach (string id in greenery)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            HashSet<string> seen = [];
            for (int look = 0; look < StreetArt.Variants(id); look++)
            {
                PixelCanvas canvas = StreetArt.Prop(id, look);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                Stands(canvas).ShouldBeTrue($"{id} {look} floats");
                seen.Add(Hash(canvas.Image));
            }

            seen.Count.ShouldBeGreaterThanOrEqualTo(StreetArt.Variants(id) - 1, id);
        }
    }

    [Test]
    public void GreeneryTurnsUpOnGeneratedStreets()
    {
        HashSet<string> placed = [.. seeds.SelectMany(seed => TestCities.Get(seed).Zones).SelectMany(z => z.StreetProps).Select(p => p.Id)];
        foreach (string id in greenery)
        {
            placed.ShouldContain(id);
        }
    }
}
