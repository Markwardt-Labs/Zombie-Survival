namespace Markwardt.ZombieSurvival;

/// <summary>Paints the outdoor props of the city; every sprite is exactly the catalog size with its ground contact on the bottom row.</summary>
public static class StreetArt
{
    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator, int>> painters = new()
    {
        ["lamp_post"] = (c, r, s) => StreetPoles.Lamp(c, r, s),
        ["stop_sign"] = (c, r, _) => StreetPoles.StopSign(c, r),
        ["car_sedan"] = (c, r, s) =>
        {
            if (StreetLivery.IsLivery(s))
            {
                VehicleLiveries.Sedan(c, r, s);
            }
            else
            {
                StreetVehicles.Sedan(c, r, s, false);
            }
        },
        ["car_wreck"] = (c, r, s) => StreetVehicles.Sedan(c, r, s, true),
        ["car_van"] = (c, r, s) =>
        {
            if (StreetLivery.IsLivery(s))
            {
                VehicleLiveries.Van(c, r, s);
            }
            else
            {
                StreetVehicles.Van(c, r, s);
            }
        },
        ["truck"] = (c, r, s) =>
        {
            if (StreetLivery.IsLivery(s))
            {
                VehicleLiveries.Truck(c, r, s);
            }
            else
            {
                StreetVehicles.Truck(c, r, s);
            }
        },
        ["barricade_wood"] = (c, r, _) => StreetBarriers.Wood(c, r),
        ["barricade_sandbags"] = (c, r, _) => StreetBarriers.Sandbags(c, r),
        ["cone"] = (c, r, s) => StreetBarriers.Cone(c, r, s),
        ["debris"] = (c, r, _) => StreetBarriers.Debris(c, r),
        ["fence_chain"] = (c, r, _) => StreetBarriers.Fence(c, r),
        ["crate_pile"] = (c, r, _) => StreetBarriers.Crates(c, r),
        ["bench"] = (c, r, _) => StreetFurniture.Bench(c, r),
        ["hydrant"] = (c, r, s) => StreetFurniture.Hydrant(c, r, s),
        ["trash_can"] = (c, r, s) => StreetFurniture.TrashCan(c, r, s),
        ["dumpster"] = (c, r, s) => StreetFurniture.Dumpster(c, r, s),
        ["mailbox"] = (c, r, s) => StreetFurniture.Mailbox(c, r, s),
        ["news_box"] = (c, r, s) => StreetFurniture.NewsBox(c, r, s),
        ["bus_stop"] = (c, r, _) => StreetFurniture.BusStop(c, r),
        ["phone_booth"] = (c, r, _) => StreetFurniture.PhoneBooth(c, r),
        ["planter"] = (c, r, _) => StreetFurniture.Planter(c, r),
        ["porta_potty"] = StreetStructures.PortaPotty,
        ["shipping_container"] = StreetStructures.ShippingContainer,
        ["scaffolding"] = (c, r, _) => StreetStructures.Scaffolding(c, r),
        ["stall_abandoned"] = StreetStructures.AbandonedStall,
        ["graffiti_wall"] = StreetStructures.GraffitiWall,
        ["tent"] = StreetStructures.Tent,
        ["concrete_barrier"] = (c, r, _) => StreetStructures.ConcreteBarrier(c, r),
        ["burned_car"] = (c, r, _) => StreetStructures.BurnedCar(c, r),
        ["newsstand"] = StreetStructures.Newsstand,
        ["bench_wood"] = (c, r, _) => StreetClutter.BenchWood(c, r),
        ["street_vending"] = StreetClutter.StreetVending,
        ["bike_rack"] = (c, r, _) => StreetClutter.BikeRack(c, r),
        ["cart_street"] = (c, r, _) => StreetClutter.StreetCart(c, r),
        ["street_sign"] = StreetClutter.StreetSign,
        ["parking_meter"] = (c, r, _) => StreetClutter.ParkingMeter(c, r),
        ["flower_pots"] = (c, r, _) => StreetClutter.FlowerPots(c, r),
        ["awning_table"] = StreetClutter.AwningTable,
        ["barrels_st"] = (c, r, _) => StreetClutter.BarrelsStreet(c, r),
        ["tire_pile"] = (c, r, _) => StreetClutter.TirePile(c, r),
        ["pallets_st"] = (c, r, _) => StreetClutter.PalletsStreet(c, r),
        ["trash_bags"] = (c, r, _) => StreetClutter.TrashBags(c, r),
        ["trash_heap"] = (c, r, _) => StreetClutter.TrashHeap(c, r),
        ["puddle"] = (c, r, _) => StreetClutter.Puddle(c, r),
        ["manhole"] = (c, r, _) => StreetClutter.Manhole(c, r),
        ["blood_pool"] = (c, r, _) => StreetClutter.BloodPool(c, r),
        ["skid_marks"] = (c, r, _) => StreetClutter.SkidMarks(c, r),
        ["fire_barrel"] = (c, r, _) => StreetClutter.FireBarrel(c, r),
        ["boxes_st"] = (c, r, _) => StreetClutter.BoxesStreet(c, r),
        ["suitcase_st"] = StreetClutter.SuitcaseStreet,
        ["stroller"] = StreetClutter.Stroller,
        ["ladder_st"] = (c, r, _) => StreetClutter.LadderStreet(c, r),
        ["road_sign"] = StreetClutter.RoadSign,
        ["bollard"] = (c, r, _) => StreetClutter.Bollard(c, r),
        ["mattress_st"] = (c, r, _) => StreetClutter.Mattress(c, r),
        ["utility_box"] = (c, r, _) => StreetClutter.UtilityBox(c, r),
        ["cable_spool"] = (c, r, _) => StreetClutter.CableSpool(c, r),
        ["rubble_heap"] = StreetDistricts.RubbleHeap,
        ["collapsed_front"] = StreetDistricts.CollapsedFront,
        ["pipe_run"] = StreetDistricts.PipeRun,
        ["razor_fence"] = StreetDistricts.RazorFence,
        ["boat_hull"] = StreetDistricts.BoatHull,
        ["statue_stone"] = StreetDistricts.StatueStone,
        ["gas_lamp"] = StreetDistricts.GasLamp,
        ["smoke_plume"] = StreetDistricts.SmokePlume,
        ["tunnel_pillar"] = StreetDistricts.TunnelPillar,
        ["train_wreck"] = StreetDistricts.TrainWreck,
        ["sewer_nest"] = StreetDistricts.SewerNest,
        ["bone_pile"] = StreetDistricts.BonePile,
        ["flood_water"] = StreetDistricts.FloodWater,
    };

    static StreetArt()
    {
        foreach ((string id, Action<PixelCanvas, RandomNumberGenerator, int> painter) in StreetDistrictProps.Painters)
        {
            painters[id] = painter;
        }

        foreach ((string id, Action<PixelCanvas, RandomNumberGenerator, int> painter) in StreetContainerProps.Painters)
        {
            painters[id] = painter;
        }

        foreach ((string id, Action<PixelCanvas, RandomNumberGenerator, int> painter) in RoofProps.Painters)
        {
            painters[id] = painter;
        }

        foreach ((string id, Action<PixelCanvas, RandomNumberGenerator, int> painter) in StreetEndProps.Painters)
        {
            painters[id] = painter;
        }

        foreach ((string id, Action<PixelCanvas, RandomNumberGenerator, int> painter) in StreetVarietyProps.Painters.Concat(StreetVarietyVehicles.Painters).Concat(StreetVarietyMore.Painters).Concat(StreetThirdSets.Painters).Concat(StreetThirdMore.Painters).Concat(StreetBikes.Painters).Concat(StreetFourthProps.Painters).Concat(StreetSixthProps.Painters).Concat(StreetSeventhProps.Painters).Concat(StreetEighthProps.Painters).Concat(StreetEighthNature.Painters).Concat(StreetNinthVehicles.Painters).Concat(StreetNinthProps.Painters).Concat(StreetSeventhFarProps.Painters).Concat(StreetEleventhProps.Painters).Concat(StreetLairProps.Painters).Concat(StreetEleventhVehicles.Painters).Concat(StreetUndergroundProps.Painters).Concat(RoofWorkProps.Painters).Concat(RoofLifeProps.Painters).Concat(TunnelFloorProps.Painters))
        {
            painters[id] = painter;
        }
    }

    /// <summary>Flat marks on the ground and things that run off the top of their sprite (a pillar or cable reaching the ceiling, smoke), which keep no closing outline at the sprite edge.</summary>
    private static readonly HashSet<string> openEdged = ["puddle", "blood_pool", "drag_blood", "skid_marks", "manhole", "leaf_drift", "paper_litter", "rubble_scatter", "flood_water", "smoke_plume", "flare_plume", "tunnel_pillar", "hanging_cables", "roof_cables"];

    /// <summary>Returns whether a prop closes its outline along the left, right and top edge of its sprite.</summary>
    public static bool ClosesEdges(string propId)
        => !openEdged.Contains(propId);

    /// <summary>The ids of the vehicles, which get many looks (paints and doors) because they are big and common.</summary>
    private static readonly HashSet<string> vehicles = ["car_sedan", "car_wreck", "car_van", "truck", "burned_car", "taxi", "police_car", "ambulance", "mail_truck", "ice_cream_truck", "overturned_car", "tow_truck", "pickup", "motorcycle", "bicycle", "bike_wreck", "scooter", "city_bus", "delivery_van", "burned_food_truck", "rv_camper", "scout_car", "dump_truck", "limo_wreck", "trailered_boat", "fire_engine", "school_bus", "box_truck", "tram_car", "ambulance_boxy", "paramedic_suv", "police_cruiser_suv", "police_van", "stake_pickup", "tractor", "golf_cart", "flatbed_tow", "cement_mixer", "armored_carrier", "family_minivan", "station_wagon", "hearse", "shuttle_minibus", "reefer_truck", "street_sweeper", "camper_pickup"];

    private static readonly Dictionary<string, int> manyLooks = new()
    {
        ["car_sedan"] = 12,
        ["car_van"] = 12,
        ["truck"] = 12,
        ["car_wreck"] = 12,
        ["graffiti_wall"] = 8,
        ["billboard_ads"] = 8,
        ["mural_wall"] = 8,
        ["trash_can"] = 6,
        ["dumpster"] = 6,
        ["maple_tree"] = 6,
        ["willow_tree"] = 6,
        ["flowering_bush"] = 6,
    };

    /// <summary>Returns how many looks a prop is painted in: the most repeated vehicles, walls, bins and trees list their own count, as do the pieces of <see cref="RepeatStreetArt"/>, other vehicles and two wheelers get 6 and everything else 3. <see cref="ArtLibrary"/> reduces a placed prop's seed to this range (or to a district livery, <see cref="StreetLivery"/>), so the number of cached textures stays bounded.</summary>
    public static int Variants(string propId)
        => manyLooks.TryGetValue(propId, out int count) ? count : RepeatStreetArt.Has(propId) ? RepeatStreetArt.Looks(propId) : vehicles.Contains(propId) ? 6 : 3;

    /// <summary>Returns whether a prop id has a painter of its own.</summary>
    public static bool HasPainter(string propId)
        => painters.ContainsKey(propId);

    /// <summary>Paints one prop, deterministic for the seed.</summary>
    public static PixelCanvas Prop(string propId, int seed)
    {
        StreetPropDef def = StreetPropCatalog.Get(propId);
        PixelCanvas canvas = new(def.Width, def.Height);
        RandomNumberGenerator random = StreetPalette.Random(Stable(propId) + (seed * 7919));
        if (painters.TryGetValue(propId, out Action<PixelCanvas, RandomNumberGenerator, int>? painter))
        {
            if (RepeatStreetArt.Has(propId) && seed % RepeatStreetArt.Looks(propId) != 0)
            {
                RepeatStreetArt.Paint(propId, canvas, random, seed % RepeatStreetArt.Looks(propId));
            }
            else
            {
                painter(canvas, random, seed);
            }

            if (!openEdged.Contains(propId))
            {
                StreetPaint.SealBorder(canvas);
            }
        }
        else
        {
            canvas.Rect(2, 2, canvas.Width - 4, canvas.Height - 3, StreetPalette.Rust.Mid);
            canvas.Outline(StreetPalette.Outline);
        }

        return canvas;
    }

    private static int Stable(string text)
    {
        int hash = 17;
        foreach (char ch in text)
        {
            hash = (hash * 31) + ch;
        }

        return hash & 0xffffff;
    }
}
