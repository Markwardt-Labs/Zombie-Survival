namespace Markwardt.ZombieSurvival;

/// <summary>Single place the game gets every painted texture from, cached by what was asked for. Painting is plain CPU work that can run on a worker thread (<see cref="Prepare"/> and the Prepare methods start it in the background), but textures are only ever made on the main thread: the main thread calls the getters, which wait for a background job of the same key if there is one and otherwise paint on the spot.</summary>
public static class ArtLibrary
{
    private static readonly object gate = new();

    /// <summary>Gets the pool all background painting runs on.</summary>
    public static WorkerPool Workers => WorkerPool.Art;

    /// <summary>How many figure sheets stay cached: the sheets painted ahead (every zombie kind in five looks and the player with each weapon) and a good many more. The one used longest ago goes first and is painted again when asked for (<see cref="SheetCache{T}"/>).</summary>
    public static readonly int MaxSheets = 260;

    private static readonly SheetCache<FigureFrames> figures = new(MaxSheets);

    // Dropped textures are native memory the garbage collector does not see, so it is asked to look now and then.
    private static readonly int sheetsPerSweep = 32;

    private static int sheetsSwept;

    private static readonly ConcurrentDictionary<string, Lazy<FacadeInfo>> facades = [];

    /// <summary>How many facades the library keeps: about four cities, so starting new games in one session does not keep every old city's buildings.</summary>
    public static readonly int MaxFacades = 800;

    private static readonly RecentKeys<string> recentFacades = new(MaxFacades);

    private static readonly ConcurrentDictionary<StreetEndSpec, Lazy<FacadeResult>> endBuildings = [];

    // About four cities of street ends, for the same reason as the facades.
    private static readonly RecentKeys<StreetEndSpec> recentEnds = new(120);

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static readonly Dictionary<string, Task<FigureSheet.Painted>> figureJobs = [];

    private static readonly Dictionary<string, Task<PixelCanvas>> canvasJobs = [];

    private static readonly ConcurrentDictionary<int, Lazy<ManorArt>> manorExteriors = [];

    private static readonly RecentKeys<int> recentManors = new(4);

    private static readonly ConcurrentDictionary<District, Lazy<Image[][]>> skylineJobs = [];

    private static readonly Dictionary<District, SkyLayers[]> districtSkies = [];

    private static GroundSet? ground;

    private static Task<GroundArt.Painted>? groundJob;

    private static ManorInterior? manorInterior;

    private static List<string>? collector;

    /// <summary>Gets the ground textures, built on first use; <see cref="PrepareGround"/> paints them in the background first.</summary>
    public static GroundSet Ground
    {
        get
        {
            if (ground == null)
            {
                using (StartupTrace.Begin("art ground set"))
                {
                    Task<GroundArt.Painted>? job;
                    lock (gate)
                    {
                        job = groundJob;
                        groundJob = null;
                    }

                    ground = BuildGround((WorkerPool.Taken(job) ?? GroundArt.Paint(1)).Upload());
                }
            }

            return ground;
        }
    }

    /// <summary>Gets whether <see cref="Ground"/> can be had without painting, because it is built or its background job has finished.</summary>
    public static bool GroundReady
    {
        get
        {
            lock (gate)
            {
                return ground != null || (groundJob?.IsCompleted ?? false);
            }
        }
    }

    /// <summary>Returns the four skies (night, dawn, day, dusk) behind a district: the shared backdrop (gradient, stars, sun and moon) with the skyline shapes, far horizon with smoke and cloud forms of the district. Main thread only.</summary>
    public static SkyLayers[] Skies(District district)
    {
        if (!districtSkies.TryGetValue(district, out SkyLayers[]? skies))
        {
            using (StartupTrace.Begin($"art skyline {district}"))
            {
                Image[][] images = SkylinePaint(district).Value;
                skies = [.. Ground.Skies.Select((sky, i) => sky with
                {
                    Skyline = [.. images[i].Take(3).Select(image => (Texture2D)ImageTexture.CreateFromImage(image))],
                    Horizon = ImageTexture.CreateFromImage(images[i][3]),
                    Clouds = ImageTexture.CreateFromImage(images[i][4]),
                    Backdrop = images[i].Length > 5 ? ImageTexture.CreateFromImage(images[i][5]) : sky.Backdrop,
                })];
            }

            districtSkies[district] = skies;
        }

        return skies;
    }

    /// <summary>Returns whether <see cref="Skies"/> is cheap now: the district's skies are built or their background paint has finished. Main thread only.</summary>
    public static bool SkiesReady(District district)
        => districtSkies.ContainsKey(district) || (skylineJobs.TryGetValue(district, out Lazy<Image[][]>? job) && job.IsValueCreated);

    /// <summary>Starts painting the skyline, horizon and clouds of a district in the background; <see cref="Skies"/> then waits for it. Safe on any thread.</summary>
    public static void PrepareSkies(District district)
        => Workers.Run(() => SkylinePaint(district).Value);

    private static Lazy<Image[][]> SkylinePaint(District district)
        => skylineJobs.GetOrAdd(district, d => new Lazy<Image[][]>(() => [.. Enum.GetValues<SkyPhase>().Select(phase => (Image[])[.. GroundSky.DistrictSky(1, phase, d), .. GroundSky.DistrictBackdrop(1, phase, d)])]));

    /// <summary>Starts painting the ground textures in the background.</summary>
    public static void PrepareGround()
    {
        PrepareSkies(District.Suburbs);
        lock (gate)
        {
            if (ground == null && groundJob == null)
            {
                groundJob = Workers.Run(() => Traced("art ground paint", () => GroundArt.Paint(1)));
            }
        }
    }

    /// <summary>Returns the frames of a survivor, uploading them when they were painted in the background.</summary>
    public static FigureFrames Survivor(SurvivorLook look, WeaponStyle weapon, int weaponCode = 0)
    {
        (string key, Func<FigureSheet.Painted> paint) = SurvivorArt(look, weapon, weaponCode);
        return Figure(key, paint);
    }

    /// <summary>Starts painting the frames of a survivor in the background.</summary>
    public static void PrepareSurvivor(SurvivorLook look, WeaponStyle weapon, int weaponCode = 0)
    {
        (string key, Func<FigureSheet.Painted> paint) = SurvivorArt(look, weapon, weaponCode);
        PrepareFigure(key, paint);
    }

    /// <summary>Returns whether <see cref="Survivor"/> is cheap now: the frames are built or painted and waiting for upload.</summary>
    public static bool SurvivorReady(SurvivorLook look, WeaponStyle weapon, int weaponCode = 0)
        => FigureReady(SurvivorArt(look, weapon, weaponCode).Key);

    /// <summary>Returns the frames of a zombie, uploading them when they were painted in the background.</summary>
    public static FigureFrames Zombie(ZombieKind kind, int variant, int style = 0)
    {
        (string key, Func<FigureSheet.Painted> paint) = ZombieArt(kind, variant, style);
        return Figure(key, paint);
    }

    /// <summary>Starts painting the frames of a zombie in the background.</summary>
    public static void PrepareZombie(ZombieKind kind, int variant, int style = 0)
    {
        (string key, Func<FigureSheet.Painted> paint) = ZombieArt(kind, variant, style);
        PrepareFigure(key, paint);
    }

    /// <summary>Returns whether <see cref="Zombie"/> is cheap now: the frames are built or painted and waiting for upload.</summary>
    public static bool ZombieReady(ZombieKind kind, int variant, int style = 0)
        => FigureReady(ZombieArt(kind, variant, style).Key);

    /// <summary>Returns the frames of an enemy survivor, uploading them when they were painted in the background.</summary>
    public static FigureFrames Hostile(HostileKind kind, int variant, District? district = null, int worn = 0)
        => Figure(HostileArt.Key(kind, variant, district, worn), () => HostileArt.Paint(kind, variant, district, worn));

    /// <summary>Starts painting the frames of an enemy survivor in the background.</summary>
    public static void PrepareHostile(HostileKind kind, int variant, District? district = null, int worn = 0)
        => PrepareFigure(HostileArt.Key(kind, variant, district, worn), () => HostileArt.Paint(kind, variant, district, worn));

    /// <summary>Returns whether <see cref="Hostile"/> is cheap now.</summary>
    public static bool HostileReady(HostileKind kind, int variant, District? district = null, int worn = 0)
        => FigureReady(HostileArt.Key(kind, variant, district, worn));

    /// <summary>Returns the facade of a building, painting it the first time. It is safe on a worker thread: the pixels are painted there and the texture is made when it is first used on the main thread.</summary>
    public static FacadeInfo Facade(BuildingInfo building)
    {
        string key = $"{building.Type}:{building.Seed}:{building.Width}:{building.Ruin}:{building.CustomName}:{building.District}:{building.NameRotation}:{building.NameSlot}";
        FacadeInfo info = facades.GetOrAdd(key, _ => new Lazy<FacadeInfo>(() => PaintFacade(building))).Value;
        foreach (string old in recentFacades.Add(key))
        {
            facades.TryRemove(old, out _);
        }

        building.Height = info.Height;
        building.RoofProfile = info.Roof;
        return info;
    }

    /// <summary>Starts painting the facade of a building on a worker thread; <see cref="Facade"/> then waits for it. Safe on any thread.</summary>
    public static void PrepareFacade(BuildingInfo building)
        => Workers.Run(() => Facade(building));

    /// <summary>Starts painting the manor exterior on a worker thread; <see cref="ManorExterior"/> then waits for it. Safe on any thread.</summary>
    public static void PrepareManorExterior(int seed)
        => Workers.Run(() => ManorExterior(seed));

    /// <summary>Returns the manor exterior; the painting is safe on a worker thread and its textures are made on the main thread as they are used.</summary>
    public static ManorArt ManorExterior(int seed)
    {
        ManorArt art = manorExteriors.GetOrAdd(seed, s => new Lazy<ManorArt>(() =>
        {
            using (StartupTrace.Begin("art manor exterior"))
            {
                return ManorArt.Build(s);
            }
        })).Value;
        foreach (int old in recentManors.Add(seed))
        {
            manorExteriors.TryRemove(old, out _);
        }

        return art;
    }

    /// <summary>Gets the manor interior art, built on first use on the main thread.</summary>
    public static ManorInterior ManorInside
    {
        get
        {
            if (manorInterior == null)
            {
                using (StartupTrace.Begin("art manor interior"))
                {
                    manorInterior = ManorInterior.Build(1);
                }
            }

            return manorInterior;
        }
    }

    public static Texture2D Prop(PropDef def, int seed)
        => IsFixedManorProp(def.Id) ? ManorProp(def.Id) : Cached(PropArt(def, seed));

    /// <summary>Returns a room scene as it looks once its keepsake has been taken.</summary>
    public static Texture2D EmptiedScene(PropDef def, int seed)
    {
        int look = seed % InteriorArt.Variants(def.Id);
        return Cached(($"p{def.Id}:{look}:taken", () => InteriorArt.Prop(def.Id, look, true)));
    }

    /// <summary>Starts painting a room prop in the background.</summary>
    public static void PrepareProp(PropDef def, int seed)
    {
        if (!IsFixedManorProp(def.Id))
        {
            Prepare(PropArt(def, seed));
        }
    }

    public static Texture2D StreetProp(string id, int seed)
        => Cached(StreetPropArt(id, seed));

    /// <summary>Starts painting a street prop in the background.</summary>
    public static void PrepareStreetProp(string id, int seed)
        => Prepare(StreetPropArt(id, seed));

    /// <summary>Returns a placed prop of a district's street, which may wear the district's livery (<see cref="StreetLivery"/>).</summary>
    public static Texture2D StreetPropIn(string id, int seed, District district)
        => Cached(StreetLookArt(id, StreetLivery.Look(id, seed, district)));

    /// <summary>Starts painting <see cref="StreetPropIn"/> in the background.</summary>
    public static void PrepareStreetPropIn(string id, int seed, District district)
        => Prepare(StreetLookArt(id, StreetLivery.Look(id, seed, district)));

    /// <summary>Returns the back wall tile of a room; a look has a bounded number of variants (<see cref="InteriorSurfaces"/>), so the cache stays small.</summary>
    public static Texture2D Wall(RoomType room, SurfaceLook look)
        => room == RoomType.Manor ? ManorInside.WallTile : Cached(WallArt(room, look));

    /// <summary>Starts painting a room wall in the background.</summary>
    public static void PrepareWall(RoomType room, SurfaceLook look)
    {
        if (room != RoomType.Manor)
        {
            Prepare(WallArt(room, look));
        }
    }

    /// <summary>Returns the floor tile of a room.</summary>
    public static Texture2D Floor(RoomType room, SurfaceLook look)
        => room == RoomType.Manor ? ManorInside.FloorTile : Cached(FloorArt(room, look));

    /// <summary>Starts painting a room floor in the background.</summary>
    public static void PrepareFloor(RoomType room, SurfaceLook look)
    {
        if (room != RoomType.Manor)
        {
            Prepare(FloorArt(room, look));
        }
    }

    public static Texture2D Door(int seed, bool open)
        => Cached(($"d{open}:{seed % 4}", () => InteriorArt.Door(seed % 4, open)));

    public static Texture2D Partition(int length, int seed)
        => Cached(($"pa{length}:{seed % 3}", () => InteriorArt.Partition(length, seed % 3)));

    /// <summary>Returns one of the <see cref="WoundArt.Variants"/> wound textures shown on hurt zombies.</summary>
    public static Texture2D Wound(int variant)
        => Cached(($"wound{variant % WoundArt.Variants}", () => WoundArt.Paint(variant % WoundArt.Variants)));

    /// <summary>Returns one of the <see cref="HideGrowthArt.Variants"/> growths on the dead of later campaign groups.</summary>
    public static Texture2D HideGrowth(int variant)
        => Cached(($"hide{variant % HideGrowthArt.Variants}", () => HideGrowthArt.Paint(variant % HideGrowthArt.Variants)));

    /// <summary>Returns the picture of a bundle lying on the ground.</summary>
    public static Texture2D Spill(SpillLook look)
        => Cached(($"spill{look}", () => SpillArt.Paint(look)));

    public static Texture2D Shadow(int width)
        => Cached(ShadowArt(width));

    /// <summary>Starts painting a soft shadow in the background.</summary>
    public static void PrepareShadow(int width)
        => Prepare(ShadowArt(width));

    /// <summary>Returns an item shrunk to the size it is seen in a figure's hand.</summary>
    public static Texture2D Goods(string id)
        => Cached(($"goods{id}", () => ItemIcons.InHand(ItemIcons.Shown(id))));

    public static Texture2D ItemIcon(string id)
        => Cached(($"i{id}", () => ItemIcons.Shown(id)));

    /// <summary>Returns the icon of a stack, which shows the bench parts of the mods fitted to a weapon.</summary>
    public static Texture2D ItemIcon(ItemStack stack)
    {
        int mask = stack.Def.IsWeapon ? ModLook.Mask(stack.Mods) : 0;
        return mask == 0 ? ItemIcon(stack.Id) : Cached(($"i{stack.Id}+{mask}", () => ItemIcons.WithMods(ItemIcons.Shown(stack.Id), mask, RangedRules.IsRanged(stack.Id))));
    }

    /// <summary>Returns the sidewalk tile of a style, where 0 is the original slabs.</summary>
    public static Texture2D GroundSidewalk(int style)
        => style == 0 ? Ground.Sidewalk : Cached(($"gs{style}", () => GroundDetail.SidewalkStrip(style)));

    /// <summary>Returns the curb tile of a style, where 0 is the original curb.</summary>
    public static Texture2D GroundCurb(int style)
        => style == 0 ? Ground.Curb : Cached(($"gc{style}", () => GroundDetail.Curb(style)));

    /// <summary>Returns the picture of a flat ground mark.</summary>
    public static Texture2D GroundMarkTexture(GroundMark mark)
        => Cached(($"gm{mark}", () => GroundDetail.Mark(mark)));

    /// <summary>Starts painting the sidewalk and curb styles and the marks a district can use in the background.</summary>
    public static void PrepareGroundDetail(District district)
    {
        (IReadOnlyList<int> sidewalks, IReadOnlyList<int> curbs) = GroundPlan.StylesOf(district);
        foreach (int style in sidewalks.Where(s => s > 0))
        {
            Prepare(($"gs{style}", () => GroundDetail.SidewalkStrip(style)));
        }

        foreach (int style in curbs.Where(s => s > 0))
        {
            Prepare(($"gc{style}", () => GroundDetail.Curb(style)));
        }

        foreach (GroundMark mark in Enum.GetValues<GroundMark>())
        {
            Prepare(($"gm{mark}", () => GroundDetail.Mark(mark)));
        }
    }

    /// <summary>Returns the icon of an action marker; a blocked one is dimmed with a crossed circle in its corner.</summary>
    public static Texture2D ActionGlyph(ActionIcon icon, bool blocked)
        => Cached(($"ai{icon}:{blocked}", () => ActionIconArt.Paint(icon, blocked)));

    /// <summary>Returns the keycap of an action marker for a key name such as "E" or "Space".</summary>
    public static Texture2D Keycap(string label)
        => Cached(($"kc{label}", () => KeycapArt.Paint(label)));

    /// <summary>Returns the name plate that floats over another player (see <see cref="NameTagArt"/>).</summary>
    public static Texture2D NameTag(string name)
        => Cached(($"nt{NameTagArt.TextOf(name)}:{NameTagArt.AccentOf(name).ToHtml()}", () => NameTagArt.Paint(name)));

    // The older manor pieces are painted by ManorInside, the fifth round manor pieces go through the ordinary prop painters.
    private static bool IsFixedManorProp(string id)
        => id.StartsWith("manor_", StringComparison.Ordinal) && !SixthDecor.Painters.ContainsKey(id);

    private static Texture2D ManorProp(string id)
        => id switch
        {
            "manor_fireplace" => ManorInside.Fireplace,
            "manor_table" => ManorInside.BanquetTable,
            "manor_bookcase" => ManorInside.Bookcase,
            "manor_clock" => ManorInside.GrandClock,
            "manor_bed" => ManorInside.FourPoster,
            "manor_range" => ManorInside.KitchenRange,
            "manor_workbench" => ManorInside.Workbench,
            "manor_map" => ManorInside.MapTable,
            "manor_chest" => ManorInside.StorageChest,
            "manor_cupboard" => ManorInside.Cupboard,
            _ => ManorInside.Armchair,
        };

    private static FigureFrames Convert(FigureSheet sheet)
        => new()
        {
            Idle = sheet.Idle,
            Walk = sheet.Walk,
            Attack = sheet.Attack,
            Hurt = sheet.Hurt,
            Die = sheet.Die,
            Sprint = sheet.Sprint,
            Search = sheet.Search,
            HitFrame = FigureSheet.AttackHitFrame,
            Feet = sheet.Anchor,
            Eyes = sheet.Eyes,
        };

    private static (string Key, Func<PixelCanvas> Paint) PropArt(PropDef def, int seed)
        => ($"p{def.Id}:{seed % InteriorArt.Variants(def.Id)}", () => InteriorArt.Prop(def.Id, seed % InteriorArt.Variants(def.Id)));

    private static (string Key, Func<PixelCanvas> Paint) StreetPropArt(string id, int seed)
        => StreetLookArt(id, seed % StreetArt.Variants(id));

    private static (string Key, Func<PixelCanvas> Paint) StreetLookArt(string id, int look)
        => ($"sp{id}:{look}", () => StreetArt.Prop(id, look));

    private static (string Key, Func<PixelCanvas> Paint) WallArt(RoomType room, SurfaceLook look)
        => ($"w{room}:{look.Group}:{look.Wall}:{look.Wear}", () => InteriorArt.Wall(room, look));

    private static (string Key, Func<PixelCanvas> Paint) FloorArt(RoomType room, SurfaceLook look)
        => ($"f{room}:{look.Group}:{look.Floor}:{look.Wear}", () => InteriorArt.Floor(room, look));

    private static (string Key, Func<PixelCanvas> Paint) ShadowArt(int width)
        => ($"sh{width}", () => InteriorArt.Shadow(width));

    /// <summary>Returns the figure look that paints a survivor look.</summary>
    internal static FigureLook FigureOf(SurvivorLook look)
        => FigureLook.Survivor(
            SurvivorLook.Shirts[look.Shirt % SurvivorLook.Shirts.Length],
            SurvivorLook.Pants[look.Pant % SurvivorLook.Pants.Length],
            look.HairStyle,
            SurvivorLook.HairColors[look.HairColor % SurvivorLook.HairColors.Length],
            SurvivorLook.Skins[look.Skin % SurvivorLook.Skins.Length],
            look.Female) with
        { Headwear = look.Headwear, Accessory = look.Accessory, Helmet = look.Helmet, Vest = look.Vest, Pack = look.Pack, Beard = look.Beard, Build = look.Build, Kit = look.Kit, Top = look.Top, Legs = look.Legs, Footwear = look.Shoes, Shoes = SurvivorLook.ShoeColors[look.ShoeColor % SurvivorLook.ShoeColors.Length], Eyewear = look.Eyewear, Neck = look.Neck, Seed = look.Shirt * 31 + look.Pant };

    private static (string Key, Func<FigureSheet.Painted> Paint) SurvivorArt(SurvivorLook look, WeaponStyle weapon, int weaponCode = 0)
    {
        WeaponLook? held = weapon == WeaponStyle.None ? null : WeaponLooks.Get(weaponCode);
        if (held is not null && held.Style != weapon)
        {
            held = null;
        }

        return ($"s{look.Encode()}:{weapon}{(held is null ? string.Empty : $":w{held.Code}")}{(look.Kit == FigureKit.None ? string.Empty : $":k{(uint)look.Kit:x}")}", () =>
        {
            FigureLook figure = FigureOf(look);
            return Traced($"art survivor {weapon}", () => FigureSheet.Paint(figure, Enum.Parse<FigureWeapon>(weapon.ToString()), held));
        }
        );
    }

    private static (string Key, Func<FigureSheet.Painted> Paint) ZombieArt(ZombieKind kind, int variant, int style)
        => (style > 0 ? $"z{kind}:{variant}:t{style}" : $"z{kind}:{variant}", () =>
        {
            ZombieKind drawn = ZombieRoster.LookKind(kind);
            FigureKind figureKind = Enum.Parse<FigureKind>(drawn.ToString());
            FigureLook look = ZombieOutfits.Dress(FigureLook.RandomZombie(figureKind, (ZombieOutfits.LookOf(variant) * 977) + 13), ZombieOutfits.Wears(drawn) ? ZombieOutfits.OutfitOf(variant) : 0) with { Build = ZombieRoster.BuildOf(kind) ?? ZombieOutfits.BuildOf(variant, drawn), Torn = ZombieOutfits.TornOf(variant, drawn), Mutation = ZombieRoster.MutationOf(kind) };
            if (ZombieOutfits.Wears(drawn))
            {
                look = ZombieOutfits.Restyle(look, ZombieOutfits.OutfitOf(variant), style);
            }

            if (ZombieTraits.Applies(kind))
            {
                look = look with { Carriage = ZombieTraits.CarriageOf(kind, variant, style), Fall = ZombieTraits.FallOf(kind, variant, style), Relic = ZombieTraits.RelicOf(kind, variant, style) };
            }

            return Traced($"art zombie {kind}", () => FigureSheet.Paint(look, FigureWeapon.None));
        }
    );

    private static T Traced<T>(string name, Func<T> work)
    {
        using (StartupTrace.Begin(name))
        {
            return work();
        }
    }

    private static FacadeInfo PaintFacade(BuildingInfo building)
    {
        FacadeResult result;
        using (StartupTrace.Begin($"facade {building.Type}"))
        {
            result = FacadePainter.Paint(new FacadeSpec
            {
                Kind = Enum.Parse<BuildingKind>(building.Type.ToString()),
                Seed = building.Seed,
                Width = building.Width,
                Ruin = building.Ruin,
                Name = building.CustomName,
                District = building.District,
                NameRotation = building.NameRotation,
                NameSlot = building.NameSlot,
            });
        }

        return new FacadeInfo { Painted = result, DoorCenterX = result.DoorCenterX, DoorWidth = result.DoorWidth, Name = result.Name, Openings = result.Openings, Floors = result.Floors, DoorOpening = result.DoorOpening, SignArea = result.SignArea, NumberPlate = result.NumberPlate, Tags = result.Tags, Roof = result.Roof, RoofItems = result.RoofItems };
    }

    private static FigureFrames Figure(string key, Func<FigureSheet.Painted> paint)
    {
        Task<FigureSheet.Painted>? job;
        lock (gate)
        {
            if (figures.TryGet(key, out FigureFrames? cached))
            {
                return cached;
            }

            figureJobs.Remove(key, out job);
        }

        FigureSheet.Painted painted = WorkerPool.Taken(job) ?? paint();
        FigureFrames frames;
        using (StartupTrace.Begin("art upload figure"))
        {
            frames = Convert(painted.Upload());
        }

        bool sweep = false;
        lock (gate)
        {
            figures.Add(key, frames);
            if (figures.Dropped - sheetsSwept >= sheetsPerSweep)
            {
                sheetsSwept = figures.Dropped;
                sweep = true;
            }
        }

        if (sweep)
        {
            GC.Collect(2, GCCollectionMode.Forced, false);
        }

        return frames;
    }

    private static void PrepareFigure(string key, Func<FigureSheet.Painted> paint)
    {
        lock (gate)
        {
            if (!figures.Contains(key) && !figureJobs.ContainsKey(key))
            {
                figureJobs[key] = Workers.Run(paint);
            }
        }
    }

    private static bool FigureReady(string key)
    {
        lock (gate)
        {
            return figures.Contains(key) || (figureJobs.TryGetValue(key, out Task<FigureSheet.Painted>? job) && job.IsCompleted);
        }
    }

    /// <summary>Returns the entry counts of the art caches, for the leak check of automated runs.</summary>
    internal static string CacheSizes()
    {
        lock (gate)
        {
            return $"art caches: figures {figures.Count} (dropped {figures.Dropped}), textures {textures.Count}, facades {facades.Count}, end buildings {endBuildings.Count}, figure jobs {figureJobs.Count}, canvas jobs {canvasJobs.Count}";
        }
    }

    /// <summary>Returns the texture of a small painted piece kept by key, painting it on first use. Call it on the main thread.</summary>
    public static Texture2D Piece(string key, Func<PixelCanvas> paint)
        => Cached((key, paint));

    private static Texture2D Cached((string Key, Func<PixelCanvas> Paint) art)
    {
        if (textures.TryGetValue(art.Key, out Texture2D? texture))
        {
            return texture;
        }

        Task<PixelCanvas>? job;
        lock (gate)
        {
            canvasJobs.Remove(art.Key, out job);
        }

        PixelCanvas canvas;
        using (StartupTrace.Begin($"art {art.Key}"))
        {
            canvas = WorkerPool.Taken(job) ?? art.Paint();
            texture = canvas.ToTexture();
        }

        textures[art.Key] = texture;
        return texture;
    }

    /// <summary>Starts painting a canvas in the background unless it is built or already being painted.</summary>
    private static void Prepare((string Key, Func<PixelCanvas> Paint) art)
    {
        collector?.Add(art.Key);
        lock (gate)
        {
            if (!textures.ContainsKey(art.Key) && !canvasJobs.ContainsKey(art.Key))
            {
                canvasJobs[art.Key] = Workers.Run(art.Paint);
            }
        }
    }

    /// <summary>Returns whether a canvas of this kind is built or painted and waiting for its texture.</summary>
    private static bool CanvasReady(string key)
    {
        lock (gate)
        {
            return textures.ContainsKey(key) || (canvasJobs.TryGetValue(key, out Task<PixelCanvas>? job) && job.IsCompleted);
        }
    }

    private static GroundSet BuildGround(GroundArt art)
        => new()
        {
            Asphalt = art.Asphalt,
            Sidewalk = art.Sidewalk,
            Curb = art.Curb,
            RoadDash = art.RoadDash,
            Crosswalk = art.Crosswalk,
            Roof = art.Roof,
            Grass = art.Grass,
            Gravel = art.Gravel,
            Skies = art.Skies,
            Decals = art.Decals,
        };

    public static Texture2D AlleyWall(int seed)
        => Cached(($"aw{seed % 3}", () => BackdropArt.AlleyWall(seed % 3)));

    public static Texture2D AlleyNorth(int seed)
        => Cached(AlleyNorthArt(seed));

    public static Texture2D FenceTile(BarrierPiece piece)
        => Cached(FenceTileArt(piece));

    public static Texture2D FenceGapAlley(int seed, BarrierStyle barrier)
        => Cached(FenceGapAlleyArt(seed, barrier));

    public static Texture2D FenceGapService(int seed)
        => Cached(($"fs{seed % 2}", () => BackdropArt.FenceGapService(seed % 2)));

    public static Texture2D FrontWallStrip(int seed)
        => Cached(FrontWallStripArt(seed));

    public static Texture2D FrontDoor(bool open)
        => Cached(($"fd{open}", () => BackdropArt.FrontDoor(open)));

    public static Texture2D SideDoor(bool open)
        => Cached(($"sd{open}", () => BackdropArt.SideDoor(open)));

    /// <summary>Returns a tile of the roof surface of a style, painted on first use.</summary>
    public static Texture2D RoofSurface(int style)
        => Cached(($"rs{style % RoofArt.SurfaceStyles}", () => RoofArt.Surface(style)));

    /// <summary>Returns a set piece of a tunnel wall in one of its looks.</summary>
    public static Texture2D TunnelWallPiece(string id, int seed)
        => Cached(($"tw{id}:{seed % TunnelWall.Variants}", () => TunnelWallArt.Paint(id, seed % TunnelWall.Variants)));

    /// <summary>Returns the pillar of a kind of tunnel.</summary>
    public static Texture2D TunnelPillar(AccessType access, int seed)
        => Cached(($"tpl{access}:{seed % 3}", () => TunnelWallArt.Pillar(access, seed % 3)));

    /// <summary>Returns the pipe that carries a drip pipe up to the tunnel ceiling.</summary>
    public static Texture2D PipeRiser(int height)
        => Cached(($"pr{height}", () => StreetUndergroundProps.PipeRiser(height)));

    /// <summary>Returns something painted flat on a roof in one of its looks.</summary>
    public static Texture2D RoofDecal(string id, int seed)
        => Cached(($"rd{id}:{seed % RoofDecals.Variants}", () => RoofDecalArt.Paint(id, seed % RoofDecals.Variants)));

    /// <summary>Returns a snapped roof mast lying at its footing, in one of two looks.</summary>
    public static Texture2D FallenMast(int seed)
        => Cached(($"rfm{Math.Abs(seed % 2)}", () => RoofProps.FallenMast(Math.Abs(seed % 2))));

    /// <summary>Returns a tile of the parapet around a roof.</summary>
    public static Texture2D RoofParapet(int style)
        => Cached(($"rp{style % RoofArt.SurfaceStyles}", () => RoofArt.Parapet(style)));

    /// <summary>Returns the stair hut that stands on a roof.</summary>
    public static Texture2D RoofHut(int style)
        => Cached(($"rh{style % RoofArt.SurfaceStyles}", () => RoofArt.Hut(style)));

    /// <summary>Returns a steel ladder: against a facade, or hanging from a parapet and sticking up above it.</summary>
    public static Texture2D RoofLadder(int height, bool above)
        => Cached(($"rl{height}:{above}", () => RoofArt.Ladder(height, above)));

    /// <summary>Returns the caged ladder that stands at the bottom edge of a street and leads to the roof of the building behind it.</summary>
    public static Texture2D BackLadder()
        => Cached(("rlback", RoofArt.BackLadder));

    /// <summary>Returns the top of a back ladder, hooked over the back parapet of a roof.</summary>
    public static Texture2D LadderOverParapet()
        => Cached(("rlover", RoofArt.LadderOverParapet));

    /// <summary>Runs calls to the Prepare methods and returns a check that says when everything they started is painted, so the textures can be had without waiting. Call it on the main thread.</summary>
    public static Func<bool> Batch(Action prepare)
    {
        List<string> keys = [];
        collector = keys;
        try
        {
            prepare();
        }
        finally
        {
            collector = null;
        }

        return () => keys.All(CanvasReady);
    }

    /// <summary>Starts painting everything a room shows in the background: its props, walls, floors and the strip along its front.</summary>
    public static void PrepareRoom(ZoneInfo room, CityMap city)
    {
        foreach (PlacedProp prop in room.Props)
        {
            PrepareProp(prop.Def, RoomLooks.Of(room, prop));
        }

        SurfaceLook[] looks = InteriorSurfaces.ForZone(room, city);
        for (int i = 0; i < looks.Length; i++)
        {
            PrepareWall(room.Sections[i].Type, looks[i]);
            PrepareFloor(room.Sections[i].Type, looks[i]);
        }

        PrepareFrontWallStrip(room.Seed);
    }

    /// <summary>Starts painting the alley opening of a street in the background.</summary>
    public static void PrepareAlleyNorth(int seed)
        => Prepare(AlleyNorthArt(seed));

    /// <summary>Starts painting the fence gap of an alley in the background.</summary>
    public static void PrepareFenceGapAlley(int seed, BarrierStyle barrier)
        => Prepare(FenceGapAlleyArt(seed, barrier));

    /// <summary>Starts painting a piece of street fence in the background.</summary>
    public static void PrepareFenceTile(BarrierPiece piece)
        => Prepare(FenceTileArt(piece));

    /// <summary>Returns the cut-off building at the end of a street, painting it the first time. It is safe on a worker thread: the pixels are painted there and the texture is made when it is first used on the main thread.</summary>
    public static FacadeResult StreetEndBuilding(StreetEndSpec spec)
    {
        FacadeResult result = endBuildings.GetOrAdd(spec, s => new Lazy<FacadeResult>(() => StreetEndPainter.Paint(s))).Value;
        foreach (StreetEndSpec old in recentEnds.Add(spec))
        {
            endBuildings.TryRemove(old, out _);
        }

        return result;
    }

    /// <summary>Starts painting the building at the end of a street on a worker thread. Safe on any thread.</summary>
    public static void PrepareStreetEndBuilding(StreetEndSpec spec)
        => Workers.Run(() => StreetEndBuilding(spec));

    /// <summary>Starts painting a back wall tile of a street in the background.</summary>
    public static void PrepareAlleyWall(int seed)
        => Prepare(($"aw{seed % 3}", () => BackdropArt.AlleyWall(seed % 3)));

    /// <summary>Starts painting the strip along the front of a room in the background.</summary>
    public static void PrepareFrontWallStrip(int seed)
        => Prepare(FrontWallStripArt(seed));

    private static (string Key, Func<PixelCanvas> Paint) AlleyNorthArt(int seed)
        => ($"an{AlleyStyle.Of(seed).Key}", () => BackdropArt.AlleyNorth(AlleyStyle.Of(seed).Key));

    private static (string Key, Func<PixelCanvas> Paint) FenceTileArt(BarrierPiece piece)
        => ($"ft{(int)piece.Style}.{piece.Variant}.{(piece.Post ? 1 : 0)}", () => BackdropArt.FenceTile(piece.Style, piece.Variant, piece.Post));

    private static (string Key, Func<PixelCanvas> Paint) FenceGapAlleyArt(int seed, BarrierStyle barrier)
        => ($"fa{AlleyStyle.Of(seed).Key}.{(int)barrier}", () => BackdropArt.FenceGapAlley(AlleyStyle.Of(seed).Key, barrier));

    private static (string Key, Func<PixelCanvas> Paint) FrontWallStripArt(int seed)
        => ($"fw{seed % 2}", () => BackdropArt.FrontWallStrip(seed % 2));
}
