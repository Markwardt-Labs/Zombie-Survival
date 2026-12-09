namespace Markwardt.ZombieSurvival;

/// <summary>The content review of the streets: every outdoor prop has a rule saying where it belongs, the pools and set pieces only name props that belong in their district, and generated cities and ground marks keep to the rules.</summary>
public class StreetPropContextTests(Node testScene) : TestClass(testScene)
{
    private static readonly int[] seeds = [4, 15, 12345];

    [Test]
    public void EveryStreetPropOfTheCatalogHasARuleAndEveryRuleNamesAKnownProp()
    {
        foreach (StreetPropDef def in StreetPropCatalog.All.Where(d => !StreetPropCatalog.RoofIds.Contains(d.Id)))
        {
            StreetPropContext.Has(def.Id).ShouldBeTrue($"{def.Id} has no entry in StreetPropContext");
        }

        foreach (string id in StreetPropContext.Whimsical.Concat(StreetPropContext.Retired).Concat(StreetPropContext.TunnelOnly))
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeTrue(id);
        }

        foreach (string id in StreetPropContext.Retired.Concat(StreetPropContext.TunnelOnly))
        {
            StreetPropContext.Of(id).Districts.ShouldBeEmpty(id);
        }
    }

    [Test]
    public void IndoorObjectsAndFarmGearAreNotStreetProps()
    {
        foreach (string id in StreetPropContext.IndoorOnly)
        {
            StreetPropCatalog.TryGet(id, out _).ShouldBeFalse(id);
        }

        foreach (string id in new[] { "scarecrow", "hay_cart", "tractor", "playhouse", "birdbath", "garden_shed", "clothesline_yard", "trampoline", "picnic_table" })
        {
            StreetPropContext.Allows(id, District.Suburbs).ShouldBeFalse(id);
            StreetPropContext.Allows(id, District.OldTown).ShouldBeFalse(id);
        }
    }

    [Test]
    public void BoatsStayOnTheWaterfrontAndMilitaryAndMedicalGearInTheirDistricts()
    {
        foreach (string id in new[] { "boat_hull", "boat_trailer", "trailered_boat", "tarped_boat", "sailboat_dry", "trawler_hull", "lifeboat", "rowboat_hull", "jet_skis", "barge_moored", "motorboat", "swamped_dinghy", "mooring_post" })
        {
            StreetPropContext.Of(id).Districts.ShouldBe([District.Waterfront], id);
        }

        foreach (District district in Enum.GetValues<District>().Where(d => d != District.Military))
        {
            StreetPropContext.Allows("army_truck", district).ShouldBeFalse(district.ToString());
            StreetPropContext.Allows("watch_tower", district).ShouldBeFalse(district.ToString());
        }

        StreetPropContext.Allows("gurney_row", District.Downtown).ShouldBeFalse();
        StreetPropContext.Allows("barrels_st", District.Suburbs).ShouldBeFalse();
        StreetPropContext.Allows("tram_car", District.Industrial).ShouldBeFalse();
        StreetPropContext.Allows("gravestones", District.Downtown).ShouldBeFalse();
        StreetPropContext.Of("gravestones").Fronts.ShouldContain(BuildingType.Church);
        StreetPropContext.Of("swing_set").Fronts.ShouldBe([BuildingType.School]);
    }

    [Test]
    public void EveryPropOfEveryPoolPieceAndPlanBelongsInItsDistrict()
    {
        List<string> misfits = [];
        foreach (District district in Enum.GetValues<District>())
        {
            StreetStyle style = DistrictStyles.Of(district) ?? StreetPropPlacer.Standard;
            List<(string Source, string Id)> named = [];
            named.AddRange(style.Ids().Select(i => ("style", i)));
            named.AddRange(StreetSetPieces.AllPiecesOf(district).SelectMany(p => p.Parts.Select(x => ($"piece {p.Name}", x.Id))));
            named.AddRange(StreetSetPieces.ExtraIdsOf(district).Select(i => ("extra", i)));
            named.AddRange(DistrictStreetProps.IdsOf(district).Select(i => ("district plan", i)));
            named.AddRange(StreetVariety.IdsOf(district).Select(i => ("variety", i)));
            misfits.AddRange(named.Where(n => !StreetPropContext.Allows(n.Id, district)).Select(n => $"{district} {n.Source}: {n.Id}"));
        }

        misfits.ShouldBeEmpty();
    }

    [Test]
    public void EveryPlacedPropOfGeneratedCitiesBelongsToItsDistrictAndFrontage()
    {
        int checkedProps = 0;
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo street in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                foreach (StreetProp prop in street.StreetProps.Where(p => p.Position.X > CityMap.Margin && p.Position.X < street.Width - CityMap.Margin))
                {
                    StreetPropContext.Has(prop.Id).ShouldBeTrue($"seed {seed} zone {street.Id}: {prop.Id} has no rule");
                    StreetPropContext.Fits(street, prop.Id, prop.Position.X).ShouldBeTrue($"seed {seed} zone {street.Id} ({street.District}): {prop.Id} at {prop.Position} does not belong");
                    StreetPropContext.Retired.ShouldNotContain(prop.Id);
                    StreetPropContext.TunnelOnly.ShouldNotContain(prop.Id);
                    checkedProps++;
                }
            }
        }

        checkedProps.ShouldBeGreaterThan(1500);
    }

    [Test]
    public void WhimsicalDecorationsStayRareOnTheStreets()
    {
        float length = 0f;
        int whimsical = 0;
        foreach (int seed in seeds)
        {
            foreach (ZoneInfo street in TestCities.Get(seed).Zones.Where(z => z.Kind == ZoneKind.Street))
            {
                length += street.Width;
                whimsical += street.StreetProps.Count(p => StreetPropContext.Whimsical.Contains(p.Id) && p.Position.X > CityMap.Margin && p.Position.X < street.Width - CityMap.Margin);
                foreach (StreetProp prop in street.StreetProps.Where(p => StreetPropContext.Whimsical.Contains(p.Id)))
                {
                    StreetPropContext.Allows(prop.Id, street.District).ShouldBeTrue($"{prop.Id} in {street.District}");
                }
            }
        }

        (whimsical / (length / 1000f)).ShouldBeLessThanOrEqualTo(StreetPropContext.WhimsicalPerKilometre);
    }

    [Test]
    public void GroundMarksOfOnePlaceStayInTheDistrictsThatHaveIt()
    {
        int hopscotch = 0;
        int feathers = 0;
        float length = 0f;
        foreach (District district in Enum.GetValues<District>())
        {
            for (int chunk = 0; chunk < 120; chunk++)
            {
                (float x0, float x1) = StreetChunking.Span(chunk, 100000f);
                foreach (GroundMarkAt mark in GroundPlan.Marks(7, chunk, x0, x1, 100000f, district))
                {
                    StreetPropContext.AllowsMark(mark.Mark, district).ShouldBeTrue($"{mark.Mark} in {district}");
                    if (district == District.Suburbs)
                    {
                        hopscotch += mark.Mark == GroundMark.ChalkHopscotch ? 1 : 0;
                        feathers += mark.Mark == GroundMark.FeatherScatter ? 1 : 0;
                    }
                }
            }

            length += district == District.Suburbs ? 120f * StreetChunking.Size : 0f;
        }

        (hopscotch / (length / 1000f)).ShouldBeLessThanOrEqualTo(0.4f);
        (feathers / (length / 1000f)).ShouldBeLessThanOrEqualTo(0.4f);
        StreetPropContext.AllowsMark(GroundMark.ChalkHopscotch, District.Industrial).ShouldBeFalse();
        StreetPropContext.AllowsMark(GroundMark.ChalkHopscotch, District.Military).ShouldBeFalse();
        StreetPropContext.AllowsMark(GroundMark.SandDrift, District.Downtown).ShouldBeFalse();
    }

    [Test]
    public void EncounterPropsFollowTheSameDistrictRules()
    {
        EncounterRegistry.Of(EncounterKind.YardSale).Weight(District.Suburbs).ShouldBeGreaterThan(0f);
        EncounterRegistry.Of(EncounterKind.GnomeShed).Weight(District.Waterfront).ShouldBe(0f);
        EncounterRegistry.Of(EncounterKind.PotatoSack).Weight(District.Suburbs).ShouldBe(0f);
        EncounterRegistry.Of(EncounterKind.FloodedUnderpass).Weight(District.Midtown).ShouldBe(0f);
        EncounterRegistry.Of(EncounterKind.Well).Weight(District.Suburbs).ShouldBe(0f);
        EncounterRegistry.Of(EncounterKind.KidsFort).Weight(District.Military).ShouldBe(0f);
    }
}
