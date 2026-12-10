namespace Markwardt.ZombieSurvival;

/// <summary>The signal pistol and the crates that come down on parachutes.</summary>
public class SignalTests(Node testScene) : TestClass(testScene)
{
    [Test]
    public void OnlyPlaneCratesFallAndTheyCannotBeOpenedInTheAir()
    {
        SignalRules.Falls(EventSiteKind.Crate, EventSite.AirdropSeed).ShouldBeTrue();
        SignalRules.Falls(EventSiteKind.Crate, 12).ShouldBeFalse();
        SignalRules.Falls(EventSiteKind.Crate, EventSite.BagSeed).ShouldBeFalse();
        SignalRules.Falls(EventSiteKind.Cargo, EventSite.AirdropSeed).ShouldBeFalse();
        EventSite site = new() { Id = 1, Kind = EventSiteKind.Crate, Zone = 0, Position = Vector2.Zero, Prop = "supply_crate", Seed = EventSite.AirdropSeed + 1 };
        site.Falling.ShouldBeTrue();
        site.CanOpen.ShouldBeFalse();
        site.Age = SignalRules.LandSeconds;
        site.Falling.ShouldBeFalse();
        site.CanOpen.ShouldBeTrue();
    }

    [Test]
    public void TheCrateComesDownSteadilyAfterThePlaneLetsItGo()
    {
        float last = SignalRules.CrateHeight(0f);
        last.ShouldBeGreaterThan(100f);
        SignalRules.CrateHeight(SignalRules.ReleaseSeconds).ShouldBe(last);
        for (float age = SignalRules.ReleaseSeconds + 0.5f; age <= SignalRules.LandSeconds; age += 0.5f)
        {
            float height = SignalRules.CrateHeight(age);
            height.ShouldBeLessThan(last);
            last = height;
        }

        last.ShouldBe(0f);
    }

    [Test]
    public void ThePistolNeedsTheSkyAndAFlare()
    {
        SignalRules.Refusal(ZoneKind.Street, 1).ShouldBeNull();
        SignalRules.Refusal(ZoneKind.Yard, 1).ShouldBeNull();
        SignalRules.Refusal(ZoneKind.Room, 1).ShouldNotBeNull();
        SignalRules.Refusal(ZoneKind.Tunnel, 1).ShouldNotBeNull();
        SignalRules.Refusal(ZoneKind.Street, 0).ShouldNotBeNull();
    }

    [Test]
    public void ThePistolCanBeFoundOrMadeAndHasItsPictures()
    {
        ItemCatalog.Get(SignalRules.Pistol).Kind.ShouldBe(ItemKind.Gadget);
        ItemCatalog.Exists(SignalRules.Flare).ShouldBeTrue();
        Recipes.All.ShouldContain(r => r.Output == SignalRules.Pistol);
        LootTable.Entries(ContainerKind.Armory).ShouldContain(e => e.Id == SignalRules.Pistol);
        SignalArt.PaintPlane().Image.IsEmpty().ShouldBeFalse();
        SignalArt.PaintCanopy().Image.IsEmpty().ShouldBeFalse();
        SignalArt.PaintDraped().Image.IsEmpty().ShouldBeFalse();
        new SaveData().Signal.Waiting.ShouldBe(0f);
    }

    [Test]
    public void AFlareFirstSeenLateHangsWhereItWouldBeByThen()
    {
        SkyFlare early = new(() => Colors.White);
        SkyFlare late = new(() => Colors.White, SignalRules.FlareSeconds - 2f);
        late.Height.ShouldBeGreaterThan(early.Height);
        late.Height.ShouldBeLessThan(SignalRules.FlareHeight);
        early.Free();
        late.Free();
    }
}
