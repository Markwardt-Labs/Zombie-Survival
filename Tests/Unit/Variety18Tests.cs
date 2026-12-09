namespace Markwardt.ZombieSurvival;

/// <summary>Round eighteen variety: district vehicle liveries, more looks for the most repeated props and wall decorations, and cosmetic zombie styles.</summary>
public class Variety18Tests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] liveried = ["car_sedan", "car_van", "truck"];

    private static string Hash(Image image)
        => Convert.ToHexString(System.Security.Cryptography.SHA1.HashData(image.GetData()));

    [Test]
    public void EveryDistrictLiveryKeepsTheSizeStandsOnTheGroundAndDiffers()
    {
        foreach (string id in liveried)
        {
            StreetPropDef def = StreetPropCatalog.Get(id);
            HashSet<string> seen = [];
            foreach (District district in Enum.GetValues<District>())
            {
                for (int sub = 0; sub < StreetLivery.PerDistrict; sub++)
                {
                    PixelCanvas canvas = StreetArt.Prop(id, StreetLivery.Of(district, sub));
                    (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                    Enumerable.Range(0, canvas.Width).Any(x => canvas.Get(x, canvas.Height - 1).A > 0.5f || canvas.Get(x, canvas.Height - 2).A > 0.5f).ShouldBeTrue($"{id} {district} {sub}");
                    seen.Add(Hash(canvas.Image)).ShouldBeTrue($"{id} {district} {sub} repeats a livery");
                }
            }
        }
    }

    [Test]
    public void LiveriesAreAStableChoiceOfPartOfTheVehicles()
    {
        foreach (string id in liveried)
        {
            int themed = 0;
            for (int seed = 1; seed <= 2000; seed++)
            {
                int look = StreetLivery.Look(id, seed, District.Medical);
                look.ShouldBe(StreetLivery.Look(id, seed, District.Medical));
                if (StreetLivery.IsLivery(look))
                {
                    themed++;
                    StreetLivery.DistrictOf(look).ShouldBe(District.Medical);
                    StreetLivery.SubOf(look).ShouldBeInRange(0, StreetLivery.PerDistrict - 1);
                }
                else
                {
                    look.ShouldBe(seed % StreetArt.Variants(id));
                }
            }

            (themed / 2000f).ShouldBeInRange(StreetLivery.Share(id) - 0.05f, StreetLivery.Share(id) + 0.05f);
        }

        StreetLivery.Look("bench", 12345, District.Military).ShouldBe(12345 % StreetArt.Variants("bench"));
    }

    [Test]
    public void TheMostRepeatedPropsHaveManyDifferentLooks()
    {
        foreach (string id in new[] { "car_sedan", "car_van", "truck", "car_wreck", "graffiti_wall", "billboard_ads", "mural_wall", "trash_can", "dumpster", "maple_tree", "willow_tree", "flowering_bush" })
        {
            StreetArt.Variants(id).ShouldBeGreaterThanOrEqualTo(6, id);
            int distinct = Enumerable.Range(0, StreetArt.Variants(id)).Select(v => Hash(StreetArt.Prop(id, v).Image)).Distinct().Count();
            distinct.ShouldBeGreaterThanOrEqualTo(StreetArt.Variants(id) - 1, id);
        }
    }

    [Test]
    public void WallDecorationsComeInEightDesigns()
    {
        foreach (string id in new[] { "picture", "poster", "calendar", "wall_clock" })
        {
            PropDef def = PropCatalog.Get(id);
            InteriorArt.Variants(id).ShouldBe(WallVariety.Looks, id);
            HashSet<string> seen = [];
            for (int design = 0; design < WallVariety.Looks; design++)
            {
                PixelCanvas canvas = InteriorArt.Prop(id, design);
                (canvas.Width, canvas.Height).ShouldBe((def.Width, def.Height), id);
                seen.Add(Hash(canvas.Image)).ShouldBeTrue($"{id} {design}");
            }
        }

        InteriorArt.Variants("bed").ShouldBe(3);
    }

    [Test]
    public void ZombieStylesComeFromTheIdAndOnlyForOrdinaryPeople()
    {
        int[] counts = new int[ZombieOutfits.Styles];
        for (int id = 1; id <= 300; id++)
        {
            counts[ZombieOutfits.StyleOf(id, ZombieKind.Walker)]++;
            ZombieOutfits.StyleOf(id, ZombieKind.Walker).ShouldBe(ZombieOutfits.StyleOf(id, ZombieKind.Walker));
            ZombieOutfits.StyleOf(id, ZombieKind.Soldier).ShouldBe(0);
        }

        counts.ShouldAllBe(c => c > 50);
    }

    [Test]
    public void ZombieStylesLookDifferentAndKeepTheDistrictClothes()
    {
        foreach (int outfit in new[] { 0, 1, 2 })
        {
            FigureLook plain = ZombieOutfits.Dress(FigureLook.RandomZombie(FigureKind.Walker, 990), outfit);
            ZombieOutfits.Restyle(plain, outfit, 0).ShouldBe(plain);
            HashSet<string> sheets = [];
            for (int style = 0; style < ZombieOutfits.Styles; style++)
            {
                FigureLook styled = ZombieOutfits.Restyle(plain, outfit, style);
                styled.Outfit.ShouldBe(plain.Outfit);
                styled.Vest.ShouldBe(plain.Vest);
                styled.Skin.ShouldBe(plain.Skin);
                sheets.Add(Hash(ArtLibrary.Zombie(ZombieKind.Walker, ZombieOutfits.Variant(outfit, 1), style).Idle[0].GetImage())).ShouldBeTrue($"outfit {outfit} style {style}");
            }
        }
    }
}
