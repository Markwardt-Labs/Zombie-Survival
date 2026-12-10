namespace Markwardt.ZombieSurvival;

/// <summary>Paints the furniture, wall and floor textures and doors of building interiors.</summary>
public static class InteriorArt
{
    private static readonly Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> painters = Build();

    private static Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> Build()
    {
        Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> map = new()
        {
            ["sofa"] = LivingProps.Sofa,
            ["armchair"] = LivingProps.Armchair,
            ["coffee_table"] = LivingProps.CoffeeTable,
            ["tv_stand"] = LivingProps.TvStand,
            ["bookcase"] = LivingProps.Bookcase,
            ["floor_lamp"] = LivingProps.FloorLamp,
            ["plant"] = LivingProps.Plant,
            ["piano"] = LivingProps.Piano,
            ["rug"] = LivingProps.Rug,
            ["desk"] = OfficeProps.Desk,
            ["office_chair"] = OfficeProps.OfficeChair,
            ["filing_cabinet"] = OfficeProps.FilingCabinet,
            ["printer"] = OfficeProps.Printer,
            ["water_cooler"] = OfficeProps.WaterCooler,
            ["safe"] = OfficeProps.Safe,
            ["teller_counter"] = OfficeProps.TellerCounter,
            ["evidence_locker"] = OfficeProps.EvidenceLocker,
            ["reading_table"] = OfficeProps.ReadingTable,
            ["register"] = OfficeProps.Register,
            ["shelf_goods"] = ShopProps.ShelfGoods,
            ["display_fridge"] = ShopProps.DisplayFridge,
            ["clothes_rack"] = ShopProps.ClothesRack,
            ["crate_stack"] = ShopProps.CrateStack,
            ["barrels"] = ShopProps.Barrels,
            ["shopping_cart"] = ShopProps.ShoppingCart,
            ["boxes"] = ShopProps.Boxes,
            ["bin"] = ShopProps.Bin,
            ["pallet_boxes"] = ShopProps.PalletBoxes,
            ["rack_shelving"] = ShopProps.RackShelving,
            ["hospital_bed"] = InstitutionProps.HospitalBed,
            ["med_cabinet"] = InstitutionProps.MedCabinet,
            ["iv_stand"] = InstitutionProps.IvStand,
            ["school_desk"] = InstitutionProps.SchoolDesk,
            ["chalkboard"] = InstitutionProps.Chalkboard,
            ["lockers"] = InstitutionProps.Lockers,
            ["pew"] = InstitutionProps.Pew,
            ["altar"] = InstitutionProps.Altar,
            ["cell_bars"] = InstitutionProps.CellBars,
            ["tire_stack"] = GarageProps.TireStack,
            ["toolbox"] = GarageProps.Toolbox,
            ["workbench"] = GarageProps.Workbench,
            ["washer"] = GarageProps.Washer,
            ["dryer"] = GarageProps.Dryer,
            ["folding_table"] = GarageProps.FoldingTable,
            ["car"] = GarageProps.Car,
            ["picture"] = WallProps.Picture,
            ["wall_clock"] = WallProps.WallClock,
            ["poster"] = WallProps.Poster,
            ["fridge"] = KitchenProps.Fridge,
            ["stove"] = KitchenProps.Stove,
            ["sink_counter"] = KitchenProps.SinkCounter,
            ["counter"] = KitchenProps.Counter,
            ["kitchen_table"] = KitchenProps.KitchenTable,
            ["chair"] = KitchenProps.Chair,
            ["wall_cupboard"] = KitchenProps.WallCupboard,
            ["stool"] = KitchenProps.Stool,
            ["round_table"] = KitchenProps.RoundTable,
            ["booth"] = KitchenProps.Booth,
            ["bar_counter"] = KitchenProps.BarCounter,
            ["jukebox"] = KitchenProps.Jukebox,
            ["bed"] = BedBathProps.Bed,
            ["nightstand"] = BedBathProps.Nightstand,
            ["wardrobe"] = BedBathProps.Wardrobe,
            ["dresser"] = BedBathProps.Dresser,
            ["toilet"] = BedBathProps.Toilet,
            ["bathtub"] = BedBathProps.Bathtub,
            ["bath_sink"] = BedBathProps.BathSink,
            ["medicine_cabinet"] = BedBathProps.MedicineCabinet,
        };
        foreach (Dictionary<string, Action<PixelCanvas, RandomNumberGenerator>> group in new[] { ResidentialDecor.Painters, OfficeLobbyDecor.Painters, ShopBarDecor.Painters, InstitutionDecor.Painters, IndustrialDecor.Painters, StorageDecor.Painters, HomeDecor.Painters, PublicDecor.Painters, SurfaceDecor.Painters, DistrictDecor.Painters, SafehouseDecor.Painters, VarietyDecor.Painters, VarietyDecorPlace.Painters, ThirdDecor.Painters, FourthDecor.Painters, SixthDecor.Painters, SeventhDecor.Painters, EighthDecor.Painters, NinthDecor.Painters, TenthDecor.Painters, EleventhDecor.Painters, FifteenthDecor.Painters, SceneDecor.Painters, StationDecor.Painters })
        {
            foreach ((string id, Action<PixelCanvas, RandomNumberGenerator> painter) in group)
            {
                map[id] = painter;
            }
        }

        return map;
    }

    /// <summary>Returns whether a prop id has a painter of its own.</summary>
    public static bool HasPainter(string propId)
        => painters.ContainsKey(propId);

    /// <summary>Returns how many looks a room prop is painted in: the wall decorations (<see cref="WallVariety"/>), the small clutter (<see cref="ClutterVariety"/>) and the pieces that repeat most (<see cref="RepeatVariety"/>) have their own counts, everything else 3. The art cache and the container states use it, so both stay bounded.</summary>
    public static int Variants(string propId)
        => WallVariety.Has(propId) ? WallVariety.Looks : ClutterVariety.Has(propId) ? ClutterVariety.Looks : RepeatVariety.Has(propId) ? RepeatVariety.Looks(propId) : 3;

    /// <summary>Paints a prop at exactly its catalog size, with its ground contact on the bottom row.</summary>
    public static PixelCanvas Prop(string propId, int seed)
    {
        PropDef def = PropCatalog.Get(propId);
        PixelCanvas canvas = new(def.Width, def.Height);
        RandomNumberGenerator random = InteriorPalette.Random(seed);
        if (seed % WallVariety.Looks != 0 && WallVariety.Has(propId))
        {
            WallVariety.Paint(propId, canvas, random, seed % WallVariety.Looks);
        }
        else if (seed % ClutterVariety.Looks >= ClutterVariety.First && ClutterVariety.Has(propId))
        {
            ClutterVariety.Paint(propId, canvas, random, seed % ClutterVariety.Looks);
        }
        else if (RepeatVariety.Has(propId) && seed % RepeatVariety.Looks(propId) != 0)
        {
            RepeatVariety.Paint(propId, canvas, random, seed % RepeatVariety.Looks(propId));
        }
        else if (painters.TryGetValue(propId, out Action<PixelCanvas, RandomNumberGenerator>? painter))
        {
            painter(canvas, random);
        }
        else
        {
            canvas.Part(0, 0, def.Width, def.Height, InteriorPalette.Cardboard);
        }

        if (!SurfaceDecor.Soft.Contains(propId) && !FourthDecor.Soft.Contains(propId) && !SixthDecor.Soft.Contains(propId) && !SeventhDecor.Soft.Contains(propId) && !EleventhDecor.Soft.Contains(propId))
        {
            canvas.Seal();
        }

        return canvas;
    }

    /// <summary>Paints a 32 x 96 back wall tile that repeats horizontally.</summary>
    public static PixelCanvas Wall(RoomType room, SurfaceLook look)
        => InteriorWallStyles.Wall(room, look);

    /// <summary>Paints a 32 x 32 floor tile that repeats both ways.</summary>
    public static PixelCanvas Floor(RoomType room, SurfaceLook look)
        => InteriorFloorStyles.Floor(room, look);

    /// <summary>Paints an interior door, 36 x 56 including its frame, closed or open.</summary>
    public static PixelCanvas Door(int seed, bool open)
        => InteriorWalls.Door(seed, open);

    /// <summary>Paints an edge on interior wall, 8 wide and length + 96 tall.</summary>
    public static PixelCanvas Partition(int length, int seed)
        => InteriorWalls.Partition(length, seed);

    /// <summary>Paints a soft dithered contact shadow, width x width / 4.</summary>
    public static PixelCanvas Shadow(int width)
        => InteriorFloors.Shadow(width);
}
