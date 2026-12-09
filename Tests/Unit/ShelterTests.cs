namespace Markwardt.ZombieSurvival;

public class ShelterTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] interiorIds =
    [
        "wardrobe", "lockers", "bed", "bunk_bed", "hospital_bed", "shower_stall", "car", "closet", "supply_closet", "big_crate",
        "confession_booth", "confessional", "armoire_empty", "coat_closet", "broom_closet", "linen_cabinet", "pantry", "gear_locker", "evidence_locker",
        "walkin_shower", "toilet_stalls", "fitting_room", "welding_booth", "barracks_bunk", "cell_bunk", "ward_bed", "casket_stand",
    ];

    private static readonly string[] streetIds =
    [
        "dumpster", "car_wreck", "car_van", "truck", "porta_potty", "shipping_container",
        "container_stack", "phone_booth", "sentry_booth", "checkpoint_booth", "garden_shed", "newsstand", "subway_kiosk", "crypt_small", "decon_shower",
        "tent", "tent_dome", "field_tent_small", "army_tent_big",
        "car_sedan", "burned_car", "taxi", "police_car", "police_cruiser_suv", "paramedic_suv", "scout_car", "limo_wreck", "overturned_car", "armored_carrier",
        "delivery_van", "police_van", "ambulance", "ambulance_boxy", "ambulance_wreck", "mail_truck", "ice_cream_truck", "box_truck", "fire_engine", "school_bus", "city_bus", "crashed_bus", "army_truck", "rv_camper", "burned_food_truck",
        "boxcar", "subway_car", "subway_car_open", "tram_car", "lifeboat", "sailboat_dry", "tarped_boat", "boat_hull", "trawler_hull",
    ];

    [Test]
    public void TheCatalogFlagIsTheOnlySourceOfInteriorHidingPlaces()
    {
        PropCatalog.All.Where(p => p.Hiding).Select(p => p.Id).Order().ShouldBe(interiorIds.Order());
        foreach (PropDef def in PropCatalog.All)
        {
            Shelters.IsInterior(def.Id).ShouldBe(def.Hiding, def.Id);
            def.Shelter.ShouldBe(def.Hiding, def.Id);
        }

        Shelters.IsInterior("not_a_prop").ShouldBeFalse();
    }

    [Test]
    public void ClosetsLockersAndTheirKindAreHidingPlaces()
    {
        string[] words = ["closet", "locker", "wardrobe", "armoire", "bunk", "shower", "confess", "casket", "stalls"];
        foreach (PropDef def in PropCatalog.All.Where(p => !p.Id.StartsWith("manor_", StringComparison.Ordinal) && words.Any(w => p.Id.Contains(w, StringComparison.Ordinal))))
        {
            bool excluded = def.Id is "locker_bench" or "choir_stalls" or "footlocker" or "bunker_sandbags";
            def.Hiding.ShouldBe(!excluded, def.Id);
        }
    }

    [Test]
    public void HidingPlacesAreBlockingFloorOrBackPiecesBigEnoughForAPerson()
    {
        foreach (PropDef def in PropCatalog.All.Where(p => p.Hiding))
        {
            def.Placement.ShouldBeOneOf(PropPlacement.Back, PropPlacement.Floor);
            def.Blocks.ShouldBeTrue(def.Id);
            def.WallHeight.ShouldBe(0, def.Id);
            def.Width.ShouldBeGreaterThanOrEqualTo(26, def.Id);
            def.Height.ShouldBeGreaterThanOrEqualTo(30, def.Id);
            def.Id.StartsWith("manor_", StringComparison.Ordinal).ShouldBeFalse(def.Id);
            def.Pushable.ShouldBeFalse(def.Id);
        }
    }

    [Test]
    public void PiecesTooSmallOrOpenToHideInStayPlain()
    {
        foreach (string id in new[] { "filing_cabinet", "fridge", "dresser", "heavy_dresser", "cabinet_heavy", "china_cabinet", "laundry_hamper", "washer", "vending_machine", "shelf_goods", "rack_shelving", "cubicle", "cell_bars", "crate_stack", "barrels", "boxes", "folding_screen", "locker_bench", "sofa", "booth" })
        {
            PropCatalog.Get(id).Hiding.ShouldBeFalse(id);
        }
    }

    [Test]
    public void EveryOutdoorHidingPlaceExistsBlocksAndFitsAPerson()
    {
        Shelters.StreetIds.Order().ShouldBe(streetIds.Order());
        foreach (string id in streetIds)
        {
            Shelters.IsStreet(id).ShouldBeTrue(id);
            StreetPropCatalog.TryGet(id, out StreetPropDef? def).ShouldBeTrue(id);
            def!.Blocks.ShouldBeTrue(id);
            def.Height.ShouldBeGreaterThanOrEqualTo(36, id);
            def.FootWidth.ShouldBeGreaterThanOrEqualTo(18, id);
        }

        foreach (string id in new[] { "bench", "hedge_row", "flowering_bush", "gazebo", "bus_shelter", "tractor", "motorcycle", "utility_trailer", "emergency_locker", "bus_locker", "crate_pile", "cargo_crate", "atm_kiosk" })
        {
            Shelters.IsStreet(id).ShouldBeFalse(id);
        }
    }

    [Test]
    public void SearchablePiecesOfARoomAreNeverHidingPlaces()
    {
        int hideable = 0;
        int searchableHidingKinds = 0;
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
            {
                foreach (ContainerInfo container in room.Containers)
                {
                    PlacedProp? prop = room.Props.FirstOrDefault(p => p.Index == container.PropIndex);
                    if (prop != null && prop.Def.Hiding)
                    {
                        searchableHidingKinds++;
                        Shelters.CanHideIn(room, prop).ShouldBeFalse($"{prop.Def.Id} in zone {room.Id}");
                    }
                }

                hideable += room.Props.Count(p => Shelters.CanHideIn(room, p));
                room.Props.Where(p => Shelters.CanHideIn(room, p)).ShouldAllBe(p => p.Def.Placement != PropPlacement.Wall && p.Def.Placement != PropPlacement.Flat);
            }
        }

        hideable.ShouldBeGreaterThan(300);
        searchableHidingKinds.ShouldBeGreaterThan(0);
    }

    [Test]
    public void TheNewHidingPlacesAppearInGeneratedBuildingsAndStreets()
    {
        HashSet<string> rooms = [];
        HashSet<string> streets = [];
        foreach (int seed in new[] { 4, 15, 12345 })
        {
            CityMap city = TestCities.Get(seed);
            foreach (ZoneInfo zone in city.Zones)
            {
                foreach (PlacedProp prop in zone.Props.Where(p => Shelters.CanHideIn(zone, p)))
                {
                    rooms.Add(prop.Def.Id);
                }

                foreach (StreetProp prop in zone.StreetProps.Where(p => Shelters.IsStreet(p.Id)))
                {
                    streets.Add(prop.Id);
                }
            }
        }

        rooms.Count.ShouldBeGreaterThanOrEqualTo(10);
        streets.Count.ShouldBeGreaterThanOrEqualTo(10);
        rooms.ShouldBeSubsetOf(interiorIds);
        streets.ShouldBeSubsetOf(streetIds);
    }

    [Test]
    public void EveryHidingPlaceHasATellForSomeoneInside()
    {
        SocialVisualRules.CueOf("closet").ShouldBe(HideCue.Door);
        SocialVisualRules.CueOf("coat_closet").ShouldBe(HideCue.Door);
        SocialVisualRules.CueOf("ward_bed").ShouldBe(HideCue.Bed);
        SocialVisualRules.CueOf("tent").ShouldBe(HideCue.Bed);
        SocialVisualRules.CueOf("casket_stand").ShouldBe(HideCue.Lid);
        SocialVisualRules.CueOf("container_stack").ShouldBe(HideCue.Lid);
        foreach (string id in new[] { "ambulance", "school_bus", "taxi", "lifeboat", "boxcar", "car_sedan" })
        {
            SocialVisualRules.CueOf(id).ShouldBe(HideCue.Vehicle, id);
        }

        foreach (string id in interiorIds.Concat(streetIds))
        {
            SocialArt.Hide(SocialVisualRules.CueOf(id), 40, 60).ShouldNotBeNullOrEmpty(id);
        }
    }
}
