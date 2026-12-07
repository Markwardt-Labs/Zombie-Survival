namespace Markwardt.ZombieSurvival;

public class WorldEventTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void CooldownIsFourToNineMinutes()
    {
        WorldEventPlan.Cooldown(0f).ShouldBe(240f);
        WorldEventPlan.Cooldown(1f).ShouldBe(540f);
        WorldEventPlan.Cooldown(0.5f).ShouldBe(390f);
        WorldEventPlan.Cooldown(7f).ShouldBe(540f);
    }

    [Test]
    public void EarlyGroupsOnlyGetTheGentleEvents()
    {
        WorldEventKind[] kinds = WorldEventPlan.Weights(1, District.Suburbs, true).Select(w => w.Kind).ToArray();
        kinds.ShouldContain(WorldEventKind.SupplyDrop);
        kinds.ShouldContain(WorldEventKind.Storm);
        kinds.ShouldNotContain(WorldEventKind.Convoy);
        kinds.ShouldNotContain(WorldEventKind.Distress);
        kinds.ShouldNotContain(WorldEventKind.Blackout);
    }

    [Test]
    public void LaterGroupsAndDistrictsUnlockMoreEvents()
    {
        WorldEventKind[] mid = WorldEventPlan.Weights(2, District.Midtown, false).Select(w => w.Kind).ToArray();
        mid.ShouldContain(WorldEventKind.Distress);
        mid.ShouldContain(WorldEventKind.Migration);
        mid.ShouldNotContain(WorldEventKind.Convoy);
        WorldEventPlan.Weights(3, District.Military, false).Select(w => w.Kind).ShouldContain(WorldEventKind.Convoy);
        WorldEventPlan.Weights(3, District.Military, false).Select(w => w.Kind).ShouldNotContain(WorldEventKind.Blackout);
        WorldEventPlan.Weights(3, District.Military, true).Select(w => w.Kind).ShouldContain(WorldEventKind.Blackout);
    }

    [Test]
    public void DistrictsShiftTheWeights()
    {
        float Weight(District district, WorldEventKind kind)
            => WorldEventPlan.Weights(4, district, false).First(w => w.Kind == kind).Weight;

        Weight(District.Medical, WorldEventKind.Distress).ShouldBeGreaterThan(Weight(District.Industrial, WorldEventKind.Distress));
        Weight(District.Military, WorldEventKind.Convoy).ShouldBeGreaterThan(Weight(District.OldTown, WorldEventKind.Convoy));
        Weight(District.Military, WorldEventKind.SupplyDrop).ShouldBeGreaterThan(Weight(District.Medical, WorldEventKind.SupplyDrop));
    }

    [Test]
    public void PickFollowsTheRollAcrossTheWeights()
    {
        IReadOnlyList<(WorldEventKind Kind, float Weight)> weights = [(WorldEventKind.SupplyDrop, 1f), (WorldEventKind.Storm, 3f)];
        WorldEventPlan.Pick(weights, 0f).ShouldBe(WorldEventKind.SupplyDrop);
        WorldEventPlan.Pick(weights, 0.24f).ShouldBe(WorldEventKind.SupplyDrop);
        WorldEventPlan.Pick(weights, 0.3f).ShouldBe(WorldEventKind.Storm);
        WorldEventPlan.Pick(weights, 1f).ShouldBe(WorldEventKind.Storm);
        WorldEventPlan.Pick([], 0.5f).ShouldBe(WorldEventKind.None);
    }

    [Test]
    public void HordesAndRaidsBlockEvents()
    {
        WorldEventPlan.Blocked(false, false, DirectorPhase.Quiet).ShouldBeFalse();
        WorldEventPlan.Blocked(false, false, DirectorPhase.Skirmish).ShouldBeFalse();
        WorldEventPlan.Blocked(true, false, DirectorPhase.Quiet).ShouldBeTrue();
        WorldEventPlan.Blocked(false, true, DirectorPhase.Quiet).ShouldBeTrue();
        WorldEventPlan.Blocked(false, false, DirectorPhase.Warning).ShouldBeTrue();
        WorldEventPlan.Blocked(false, false, DirectorPhase.Horde).ShouldBeTrue();
    }

    [Test]
    public void TimedEventsHaveTheirDurationsAndEffects()
    {
        WorldEventPlan.Duration(WorldEventKind.Storm).ShouldBe(180f);
        WorldEventPlan.Duration(WorldEventKind.Migration).ShouldBe(60f);
        WorldEventPlan.IsTimed(WorldEventKind.SupplyDrop).ShouldBeFalse();
        WorldEventPlan.DetectMultiplier(WorldEventKind.Storm).ShouldBeLessThan(1f);
        WorldEventPlan.DetectMultiplier(WorldEventKind.ColdSnap).ShouldBe(1f);
        WorldEventPlan.StaminaMultiplier(WorldEventKind.ColdSnap).ShouldBeLessThan(1f);
        WorldEventPlan.StaminaMultiplier(WorldEventKind.Storm).ShouldBe(1f);
        WorldEventPlan.Gloom(WorldEventKind.Blackout).ShouldBeGreaterThan(WorldEventPlan.Gloom(WorldEventKind.Storm));
        WorldEventPlan.Gloom(WorldEventKind.None).ShouldBe(0f);
    }

    [Test]
    public void BannersNameThePlace()
    {
        WorldEventPlan.Banner(WorldEventKind.SupplyDrop).ShouldBe("A supply crate dropped nearby");
        WorldEventPlan.Banner(WorldEventKind.Distress, "Harrow Depot").ShouldBe("You hear a distress signal from Harrow Depot");
    }

    [Test]
    public void SavedIdsRoundTripOnlyForTimedEvents()
    {
        WorldEventPlan.FromId(WorldEventPlan.Id(WorldEventKind.Storm)).ShouldBe(WorldEventKind.Storm);
        WorldEventPlan.FromId(WorldEventPlan.Id(WorldEventKind.ColdSnap)).ShouldBe(WorldEventKind.ColdSnap);
        WorldEventPlan.FromId("SupplyDrop").ShouldBe(WorldEventKind.None);
        WorldEventPlan.FromId("nonsense").ShouldBe(WorldEventKind.None);
        WorldEventPlan.FromId(string.Empty).ShouldBe(WorldEventKind.None);
    }

    [Test]
    public void ConvoysAreMadeOfWreckPropsThatExist()
    {
        foreach (District district in Enum.GetValues<District>())
        {
            IReadOnlyList<string> props = WorldEventPlan.ConvoyProps(district);
            props.Count.ShouldBeGreaterThanOrEqualTo(3);
            foreach (string id in props)
            {
                StreetPropCatalog.TryGet(id, out StreetPropDef? found).ShouldBeTrue(id);
                found.ShouldNotBeNull();
            }
        }
    }

    [Test]
    public void EventSitesLiveForAWhileAndOnlyCratesOpen()
    {
        EventSite crate = new() { Id = 1, Kind = EventSiteKind.Crate, Zone = 0, Position = Vector2.Zero, Prop = "supply_crate", Seed = 1 };
        EventSite wreck = new() { Id = 2, Kind = EventSiteKind.Wreck, Zone = 0, Position = Vector2.Zero, Prop = "army_truck", Seed = 1 };
        crate.CanOpen.ShouldBeTrue();
        wreck.CanOpen.ShouldBeFalse();
        crate.Opened = true;
        crate.CanOpen.ShouldBeFalse();
        EventSite.Lifetime.ShouldBeGreaterThan(300f);
    }
}
