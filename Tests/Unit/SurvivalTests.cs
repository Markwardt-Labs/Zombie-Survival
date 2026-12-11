namespace Markwardt.ZombieSurvival;

public class SurvivalTests(Node testScene) : TestClass(testScene)
{
    private static readonly SurvivalStep calm = new();

    private static SurvivalState With(float food = 100f, float water = 100f, float rest = 100f, float temperature = 0f, float wetness = 0f)
    {
        SurvivalState body = new();
        body.Load(new SurvivalData { Food = food, Water = water, Rest = rest, Temperature = temperature, Wetness = wetness });
        return body;
    }

    private static void Pass(SurvivalState body, float seconds, SurvivalStep step, float harshness = 1f)
    {
        for (float t = 0f; t < seconds; t += 1f)
        {
            body.Tick(1f, step, harshness);
        }
    }

    [Test]
    public void ThirstComesBeforeHungerAndHungerBeforeTiredness()
    {
        SurvivalState body = new();
        body.Signs.ShouldBe(SurvivalSigns.None);
        List<SurvivalSigns> order = [];
        for (int t = 0; t < 3600; t++)
        {
            body.Tick(1f, calm);
            foreach (SurvivalSigns sign in new[] { SurvivalSigns.Thirsty, SurvivalSigns.Hungry, SurvivalSigns.Tired })
            {
                if (body.Signs.HasFlag(sign) && !order.Contains(sign))
                {
                    order.Add(sign);
                    // A new game has well over a quarter of an hour before anything is felt.
                    t.ShouldBeGreaterThan(900);
                }
            }
        }

        order.ShouldBe([SurvivalSigns.Thirsty, SurvivalSigns.Hungry, SurvivalSigns.Tired]);
        body.Signs.HasFlag(SurvivalSigns.Parched | SurvivalSigns.Starving | SurvivalSigns.Exhausted).ShouldBeTrue();
        body.HealthDrain.ShouldBeGreaterThan(0f);
    }

    [Test]
    public void HarderGamesRunDownFasterAndOnlyNightmareCanKill()
    {
        float[] left = [.. Enum.GetValues<DifficultyLevel>().Select(level =>
        {
            SurvivalState body = new();
            Pass(body, 300f, calm, SurvivalRules.Harshness(level));
            return body.Water;
        })];
        left.ShouldBe(left.OrderByDescending(w => w).ToArray());
        left.Distinct().Count().ShouldBe(left.Length);
        foreach (DifficultyLevel level in Enum.GetValues<DifficultyLevel>())
        {
            (SurvivalRules.HealthFloor(level) <= 0f).ShouldBe(level == DifficultyLevel.Nightmare);
        }
    }

    [Test]
    public void EveryFoodFeedsOrWatersAndEatingFillsTheNeed()
    {
        foreach (ItemDef def in ItemCatalog.All.Where(i => i.Kind == ItemKind.Food))
        {
            Nutrition value = NutritionRules.Of(def.Id);
            (value.Food + value.Water).ShouldBeGreaterThan(0f, def.Id);
        }

        foreach (string item in new[] { "bandage", "planks", "bat", "no_such_item" })
        {
            NutritionRules.Of(item).Empty.ShouldBeTrue(item);
        }

        SurvivalState body = With(food: 10f, water: 10f, rest: 10f);
        body.Consume(NutritionRules.Of("stew"));
        body.Consume(NutritionRules.Of("water"));
        body.Consume(NutritionRules.Of("coffee"));
        body.Food.ShouldBeGreaterThan(60f);
        body.Water.ShouldBeGreaterThan(70f);
        body.Rest.ShouldBe(35f);
        With().Wants(NutritionRules.Of("beans")).ShouldBeFalse();
        With(food: 50f).Wants(NutritionRules.Of("beans")).ShouldBeTrue();
        NutritionRules.Describe(NutritionRules.Of("soup")).ShouldBe("30 food, 20 water");
    }

    [Test]
    public void TheNightIsColdInTheOpenAndARoofAFireOrACoatHelps()
    {
        ClimateInput night = new() { Daylight = 0f, Zone = ZoneKind.Street };
        float open = ClimateRules.Target(night);
        float inside = ClimateRules.Target(night with { Zone = ZoneKind.Room });
        float soaked = ClimateRules.Target(night with { Wetness = 100f });
        float snap = ClimateRules.Target(night with { Weather = WorldEventKind.ColdSnap });
        open.ShouldBeGreaterThan(SurvivalRules.ColdAt);
        inside.ShouldBeGreaterThan(open);
        soaked.ShouldBeLessThan(SurvivalRules.ColdAt);
        snap.ShouldBeLessThan(SurvivalRules.FreezingAt);
        ClimateRules.Target(night with { Weather = WorldEventKind.ColdSnap, ByFire = true }).ShouldBeGreaterThan(SurvivalRules.ColdAt);
        ClimateRules.Target(night with { Weather = WorldEventKind.ColdSnap, Warmth = 0.6f }).ShouldBeGreaterThan(SurvivalRules.FreezingAt);
        ClimateRules.Target(night with { Weather = WorldEventKind.ColdSnap, Zone = ZoneKind.Room }).ShouldBeGreaterThan(SurvivalRules.ColdAt);
    }

    [Test]
    public void AHeatwaveBakesTheStreetAndTheShadeIsComfortable()
    {
        ClimateInput noon = new() { Daylight = 1f, Zone = ZoneKind.Street, Weather = WorldEventKind.Heatwave };
        ClimateRules.Target(noon).ShouldBeGreaterThan(SurvivalRules.HotAt);
        ClimateRules.Target(noon with { Zone = ZoneKind.Room }).ShouldBeLessThan(SurvivalRules.HotAt);
        ClimateRules.Target(noon with { Heavy = 0.3f }).ShouldBeGreaterThan(SurvivalRules.OverheatingAt);
        ClimateRules.Target(noon with { Cooling = 0.3f }).ShouldBeLessThan(ClimateRules.Target(noon));
        ClimateRules.Target(noon with { Weather = WorldEventKind.None }).ShouldBeLessThan(SurvivalRules.HotAt);
    }

    [Test]
    public void FreezingLongBringsAFeverThatMedicineBreaks()
    {
        SurvivalState body = With(temperature: -90f);
        SurvivalStep frost = new() { Air = -90f };
        Pass(body, SurvivalRules.ChillSeconds - 5f, frost);
        body.FeverLeft.ShouldBe(0f);
        Pass(body, 10f, frost);
        body.Signs.HasFlag(SurvivalSigns.Fever).ShouldBeTrue();
        body.Treats("bandage").ShouldBeFalse();
        body.Treat("feverbrew").ShouldBeTrue();
        body.FeverLeft.ShouldBe(0f);
    }

    [Test]
    public void RainSoaksAndShelterDries()
    {
        SurvivalState body = new();
        Pass(body, 40f, new SurvivalStep { Soak = 3f });
        body.Signs.HasFlag(SurvivalSigns.Wet).ShouldBeTrue();
        Pass(body, 30f, new SurvivalStep { Dry = 5f, ByFire = true });
        body.Wetness.ShouldBe(0f);
        body.Tick(1f, new SurvivalStep { Wading = true });
        body.Wetness.ShouldBeGreaterThanOrEqualTo(70f);
    }

    [Test]
    public void AFesteringWoundDrainsUntilItIsCleanedOrRunsItsCourse()
    {
        SurvivalState body = new();
        body.Fester();
        body.Signs.ShouldBe(SurvivalSigns.Festering);
        body.HealthDrain.ShouldBeGreaterThan(0f);
        body.Treat("antiseptic").ShouldBeTrue();
        body.Signs.ShouldBe(SurvivalSigns.None);
        body.Fester();
        Pass(body, SurvivalRules.FesterSeconds, calm);
        body.FesterLeft.ShouldBe(0f);
    }

    [Test]
    public void SleepRestsAndDeathDoesNotBringTheDangerBack()
    {
        SurvivalState body = With(food: 0f, water: 0f, rest: 0f, temperature: -90f, wetness: 100f);
        body.Fester();
        body.Sleep();
        body.Rest.ShouldBe(100f);
        body.Wetness.ShouldBe(0f);
        body.Revive();
        body.Signs.ShouldBe(SurvivalSigns.None);
        body.HealthDrain.ShouldBe(0f);
    }

    [Test]
    public void TheStateSurvivesASaveAndAnOldSaveLoadsFed()
    {
        SurvivalState body = With(food: 31f, water: 42f, rest: 53f, temperature: -20f, wetness: 64f);
        body.Fester();
        string json = JsonSerializer.Serialize(new PlayerSave { Survival = body.ToData() });
        SurvivalState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<PlayerSave>(json)!.Survival);
        loaded.ToData().ShouldBe(body.ToData());
        loaded.Load(JsonSerializer.Deserialize<PlayerSave>("{}")!.Survival);
        loaded.ToData().ShouldBe(new SurvivalData());
    }

    [Test]
    public void EverySignShowsOnTheFigureAndReachesTheOtherPlayers()
    {
        foreach (SurvivalSigns sign in Enum.GetValues<SurvivalSigns>().Where(s => s is not (SurvivalSigns.None or SurvivalSigns.Starving or SurvivalSigns.Parched or SurvivalSigns.Exhausted)))
        {
            FigureTellRules.ForSigns(sign).ShouldNotBe(FigureTell.None, sign.ToString());
        }

        FigureTell all = Enum.GetValues<SurvivalSigns>().Aggregate(FigureTell.None, (tells, sign) => tells | FigureTellRules.ForSigns(sign));
        (FigureTellRules.FromWire(FigureTellRules.ToWire(all, false)) | FigureTellRules.NeedsFromWire(FigureTellRules.NeedsToWire(all))).ShouldBe(all);

        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        PlayerWire wire = new(1, 2, Vector2.One, true, AnimClip.Idle, 0, WeaponStyle.None, 0, 50f, 0, 0u, Needs: FigureTellRules.NeedsToWire(all));
        wire.Write(writer);
        stream.Position = 0;
        using BinaryReader reader = new(stream);
        PlayerWire.Read(reader).ShouldBe(wire);
    }

    [Test]
    public void FiresAndHeatersWarmButCandlesLanternsAndTorchesOnlyLight()
    {
        PropFires.Of("roof_brazier")!.Value.Warms.ShouldBeTrue();
        PropFires.Of("boil_pot")!.Value.Warms.ShouldBeTrue();
        PropFires.Of("candle_shrine")!.Value.Warms.ShouldBeFalse();
        PropFires.Of("lantern_stand")!.Value.Warms.ShouldBeFalse();
        PropFires.Warms(AmbientLoopKind.Flame).ShouldBeTrue();
        PropFires.Warms(AmbientLoopKind.Campfire).ShouldBeTrue();
        PropFires.Warms(AmbientLoopKind.PatioGlow).ShouldBeTrue();
        PropFires.Warms(AmbientLoopKind.TorchFlame).ShouldBeFalse();
        PropFires.Warms(AmbientLoopKind.HangingLantern).ShouldBeFalse();
    }

    [Test]
    public void ACounterServesOnlyWhatItSaysAndTheStoveWarmsThrough()
    {
        PlaceRules.Serving("drill").ShouldBeNull();
        PlaceRules.Serving("sole").ShouldBeNull();
        PlaceRules.Serving("bless").ShouldBeNull();
        PlaceRules.Serving("plate")!.Value.Food.ShouldBeGreaterThan(0f);
        PlaceRules.Serving("cup")!.Value.Food.ShouldBe(0f);
        PlaceRules.Serving("cup")!.Value.Water.ShouldBeGreaterThan(0f);
        PlaceRules.Serving("warm")!.Value.WarmsThrough.ShouldBeTrue();

        SurvivalState body = With(temperature: -80f, wetness: 90f);
        body.WarmThrough();
        body.Signs.ShouldBe(SurvivalSigns.None);
        SurvivalState hot = With(temperature: 60f);
        hot.WarmThrough();
        hot.Temperature.ShouldBe(60f);
    }

    [Test]
    public void HotBrewsAreDrunkFromABottleNotEatenFromAPlate()
    {
        foreach (string brew in new[] { "poppytea", "feverbrew", "nettletea" })
        {
            FieldUseLook.Using(brew, ItemKind.Food).ShouldBe(CrewTool.Bottle, brew);
        }

        FieldUseLook.Using("friedeggs", ItemKind.Food).ShouldBe(CrewTool.Plate);
    }

    [Test]
    public void SteamOffWetClothesIsWorkedOutOnEachMachine()
    {
        (FigureTellRules.WireMask & FigureTell.Steaming).ShouldBe(FigureTell.None);
        FigureTellRules.ForSigns(SurvivalSigns.Wet).ShouldBe(FigureTell.Wet);
    }

    [Test]
    public void TheCharacterPageNamesEveryTroubleWithItsIconAndTheWorstOfAPair()
    {
        SurvivalState body = With(food: 0f, water: 20f, rest: 20f, temperature: -80f, wetness: 80f);
        body.Fester();
        IReadOnlyList<StatusLine> lines = CharacterModel.Needs(body);
        lines.Select(l => l.Name).ShouldBe(["Festering wound", "Starving", "Thirsty", "Tired", "Freezing", "Soaked"]);
        foreach (StatusLine line in lines)
        {
            MenuIcons.ConditionNames.ShouldContain(line.Icon);
        }

        CharacterModel.Statuses(false, 0f, 1f, body.Signs).ShouldBeEmpty();
        CharacterModel.Needs(new SurvivalState()).ShouldBeEmpty();
    }

    [Test]
    public void TheStartingDistrictHoldsFarMoreFoodAndDrinkThanTheNeedsEat()
    {
        CityMap city = TestCities.Get(4);
        District start = city.DistrictOf(city.StartZone);
        SeededRandom random = new(11);
        float food = 0f;
        float water = 0f;
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom && city.DistrictOf(z.Id) == start))
        {
            BuildingInfo building = city.Buildings[room.BuildingId];
            foreach (ContainerInfo container in room.Containers)
            {
                foreach ((string id, int count) in LootTable.Roll(random, container.Kind, building.Type, start))
                {
                    Nutrition value = NutritionRules.Of(id);
                    food += value.Food * count;
                    water += value.Water * count;
                }
            }
        }

        // One player for two hours, even with the scarcest loot of the hardest game.
        float hours = 2f * 3600f * SurvivalRules.Harshness(DifficultyLevel.Nightmare) * 100f;
        (food * 0.6f).ShouldBeGreaterThan(hours / SurvivalRules.FoodSeconds, $"food {food:0}");
        (water * 0.6f).ShouldBeGreaterThan(hours / SurvivalRules.WaterSeconds, $"water {water:0}");
    }

    [Test]
    public void TheTableServesOnlyWhatIsWanted()
    {
        TableRules.Wants(false, 100f, 100f).ShouldBe(0);
        TableRules.Wants(false, 100f, 20f).ShouldBe(TableRules.Drink);
        TableRules.Wants(false, 20f, 100f).ShouldBe(TableRules.Dish);
        TableRules.Wants(true, 100f, 100f).ShouldBe(TableRules.Dish);
        TableRules.Wants(true, 20f, 20f).ShouldBe(TableRules.Dish | TableRules.Drink);
    }
}
