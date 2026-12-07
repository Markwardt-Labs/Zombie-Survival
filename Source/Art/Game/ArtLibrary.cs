namespace Markwardt.ZombieSurvival;

/// <summary>Single place the game gets every painted texture from, cached by what was asked for.</summary>
public static class ArtLibrary
{
    private static readonly Dictionary<string, FigureFrames> figures = [];

    private static readonly Dictionary<string, FacadeInfo> facades = [];

    private static readonly Dictionary<string, Texture2D> textures = [];

    private static GroundSet? ground;

    private static ManorInterior? manorInterior;

    private static readonly Dictionary<int, ManorArt> manorExteriors = [];

    public static GroundSet Ground => ground ??= BuildGround();

    public static FigureFrames Survivor(SurvivorLook look, WeaponStyle weapon)
    {
        string key = $"s{look.Encode()}:{weapon}";
        if (!figures.TryGetValue(key, out FigureFrames? frames))
        {
            FigureLook figure = FigureLook.Survivor(
                SurvivorLook.Shirts[look.Shirt % SurvivorLook.Shirts.Length],
                SurvivorLook.Pants[look.Pant % SurvivorLook.Pants.Length],
                look.HairStyle,
                SurvivorLook.HairColors[look.HairColor % SurvivorLook.HairColors.Length],
                SurvivorLook.Skins[look.Skin % SurvivorLook.Skins.Length],
                look.Female) with
            { Headwear = look.Headwear, Accessory = look.Accessory, Helmet = look.Helmet, Vest = look.Vest, Seed = look.Shirt * 31 + look.Pant };
            frames = Convert(FigureSheet.Build(figure, Enum.Parse<FigureWeapon>(weapon.ToString())));
            figures[key] = frames;
        }

        return frames;
    }

    public static FigureFrames Zombie(ZombieKind kind, int variant)
    {
        string key = $"z{kind}:{variant}";
        if (!figures.TryGetValue(key, out FigureFrames? frames))
        {
            FigureKind figureKind = Enum.Parse<FigureKind>(kind.ToString());
            frames = Convert(FigureSheet.Build(FigureLook.RandomZombie(figureKind, (variant * 977) + 13), FigureWeapon.None));
            figures[key] = frames;
        }

        return frames;
    }

    public static FacadeInfo Facade(BuildingInfo building)
    {
        string key = $"{building.Type}:{building.Seed}:{building.Width}:{building.Ruin}:{building.CustomName}";
        if (!facades.TryGetValue(key, out FacadeInfo? info))
        {
            FacadeResult result = FacadePainter.Paint(new FacadeSpec
            {
                Kind = Enum.Parse<BuildingKind>(building.Type.ToString()),
                Seed = building.Seed,
                Width = building.Width,
                Ruin = building.Ruin,
                Name = building.CustomName,
            });
            building.Height = result.Size.Y;
            info = new FacadeInfo { Texture = result.Texture, DoorCenterX = result.DoorCenterX, DoorWidth = result.DoorWidth, Name = result.Name, Openings = result.Openings, Floors = result.Floors, DoorOpening = result.DoorOpening };
            facades[key] = info;
        }

        return info;
    }

    public static ManorArt ManorExterior(int seed)
    {
        if (!manorExteriors.TryGetValue(seed, out ManorArt? art))
        {
            art = ManorArt.Build(seed);
            manorExteriors[seed] = art;
        }

        return art;
    }

    public static ManorInterior ManorInside => manorInterior ??= ManorInterior.Build(1);

    public static Texture2D Prop(PropDef def, int seed)
        => def.Id.StartsWith("manor_", StringComparison.Ordinal) ? ManorProp(def.Id) : Cached($"p{def.Id}:{seed % 3}", () => InteriorArt.Prop(def.Id, seed % 3).ToTexture());

    public static Texture2D StreetProp(string id, int seed)
        => Cached($"sp{id}:{seed % 3}", () => StreetArt.Prop(id, seed % 3).ToTexture());

    public static Texture2D Wall(RoomType room, int seed)
        => room == RoomType.Manor ? ManorInside.WallTile : Cached($"w{room}:{seed % 4}", () => InteriorArt.Wall(room, seed % 4).ToTexture());

    public static Texture2D Floor(RoomType room, int seed)
        => room == RoomType.Manor ? ManorInside.FloorTile : Cached($"f{room}:{seed % 4}", () => InteriorArt.Floor(room, seed % 4).ToTexture());

    public static Texture2D Door(int seed, bool open)
        => Cached($"d{open}:{seed % 4}", () => InteriorArt.Door(seed % 4, open).ToTexture());

    public static Texture2D Partition(int length, int seed)
        => Cached($"pa{length}:{seed % 3}", () => InteriorArt.Partition(length, seed % 3).ToTexture());

    public static Texture2D Shadow(int width)
        => Cached($"sh{width}", () => InteriorArt.Shadow(width).ToTexture());

    public static Texture2D ItemIcon(string id)
        => Cached($"i{id}", () => ItemIcons.Icon(id).ToTexture());

    public static Texture2D UiIcon(string name)
        => Cached($"u{name}", () => UiIcons.Icon(name).ToTexture());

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
            Feet = FigureSheet.Feet,
        };

    private static Texture2D Cached(string key, Func<Texture2D> make)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = make();
            textures[key] = texture;
        }

        return texture;
    }

    private static GroundSet BuildGround()
    {
        GroundArt art = GroundArt.Build(1);
        return new GroundSet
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
    }

    public static Texture2D AlleyWall(int seed)
        => Cached($"aw{seed % 3}", () => BackdropArt.AlleyWall(seed % 3).ToTexture());

    public static Texture2D AlleyNorth(int seed)
        => Cached($"an{AlleyStyle.Of(seed).Key}", () => BackdropArt.AlleyNorth(AlleyStyle.Of(seed).Key).ToTexture());

    public static Texture2D FenceTile(int seed)
        => Cached($"ft{((seed % 4) + 4) % 4}", () => BackdropArt.FenceTile(((seed % 4) + 4) % 4).ToTexture());

    public static Texture2D FenceGapAlley(int seed)
        => Cached($"fa{AlleyStyle.Of(seed).Key}", () => BackdropArt.FenceGapAlley(AlleyStyle.Of(seed).Key).ToTexture());

    public static Texture2D FenceGapService(int seed)
        => Cached($"fs{seed % 2}", () => BackdropArt.FenceGapService(seed % 2).ToTexture());

    public static Texture2D FrontWallStrip(int seed)
        => Cached($"fw{seed % 2}", () => BackdropArt.FrontWallStrip(seed % 2).ToTexture());

    public static Texture2D FrontDoor(bool open)
        => Cached($"fd{open}", () => BackdropArt.FrontDoor(open).ToTexture());

    public static Texture2D SideDoor(bool open)
        => Cached($"sd{open}", () => BackdropArt.SideDoor(open).ToTexture());

    public static Texture2D StreetEnd(int seed)
        => Cached($"se{seed % 2}", () => BackdropArt.StreetEnd(seed % 2).ToTexture());
}
