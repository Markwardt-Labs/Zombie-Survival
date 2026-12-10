namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly HashSet<string> gardens = ["seeds", "greengrocer", "apiary", "healer", "bitterleaf", "kitchen", "teahouse", "hollow"];

    private static readonly Dictionary<Texture2D, Image> pictures = [];

    private readonly List<HomeFront> homeFronts = [];

    /// <summary>Gets how many fortified building fronts of the street are built right now.</summary>
    public int HomeFrontCount
        => homeFronts.Count(IsInstanceValid);

    /// <summary>Returns the front of a lived-in special place when its chunk is built, or null.</summary>
    public HomeFront? HomeFrontOf(int building)
        => facadeMarks.TryGetValue(building, out FacadeMarkSlot? slot) && IsInstanceValid(slot.Holder) && slot.Holder.GetParent() is { } facade ? facade.GetNodeOrNull<HomeFront>("HomeFront") : null;

    // Gives the front of a special place where someone lives its boards, door planks, sandbags, lantern, barrel and sign, decided by the place and the building so every machine draws the same. The windows are boarded but one, which keeps a peephole with a lit slit at night.
    private void AddHomeFront(Sprite2D facadeSprite, BuildingInfo building, FacadeInfo facade, StreetChunk chunk)
    {
        if (!world.IsHomeFront(building.Id))
        {
            return;
        }

        SpecialLocation location = world.PlaceOfBuilding(building.Id)!.Location;
        HomeFront front = new() { Name = "HomeFront" };
        facadeSprite.AddChild(front);
        homeFronts.Add(front);
        chunk.Homes.Add(front);
        Rect2I door = facade.DoorOpening;
        int seed = Math.Abs(building.Seed);
        bool right = (building.Seed & 1) == 0;
        string entrance = PlaceHomes.EntranceOf(location.Key);
        List<FacadeOpening> windows = [.. facade.Openings.Where(o => o.Floor == 0 && !o.Barred && o.Width >= 6 && o.Height >= 6)];
        int peephole = windows.Count == 0 ? -1 : seed % windows.Count;
        Texture2D halo = SocialArt.Texture(SocialArt.HomeHalo());
        for (int i = 0; i < windows.Count; i++)
        {
            FacadeOpening window = windows[i];
            int width = window.Width + 2;
            int height = window.Height + 2;
            bool slit = i == peephole && windows.Count > 1 || (windows.Count == 1 && i == 0);
            front.AddPiece(SocialArt.Texture(SocialArt.HomeWindow(width, height, seed + i, slit)), new Vector2(window.CenterX - (width / 2), window.Top - 1));
            if (slit)
            {
                front.AddLight(halo, new Vector2(window.CenterX, window.Top + (window.Height / 2)), new Vector2(window.Width + 10, Math.Max(12, window.Height / 3 + 8)));
            }
        }

        Texture2D planks = SocialArt.Texture(SocialArt.HomeDoor(door.Size.X, door.Size.Y));
        front.AddPiece(planks, new Vector2(door.Position.X - ((planks.GetWidth() - door.Size.X) / 2), door.Position.Y - 10));
        int ground = door.End.Y;
        Texture2D lamp = SocialArt.Texture(SocialArt.HomeLamp());
        int lampX = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, lamp.GetWidth(), right, 6);
        front.AddPiece(lamp, new Vector2(lampX, door.Position.Y + 2));
        front.AddLight(halo, new Vector2(lampX + (lamp.GetWidth() / 2), door.Position.Y + 8), new Vector2(54f, 54f));
        Texture2D barrel = SocialArt.Texture(SocialArt.HomeBarrel());
        int barrelX = WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, barrel.GetWidth(), right, 8);
        front.AddPiece(barrel, new Vector2(barrelX, ground - barrel.GetHeight()));
        Texture2D emblem = SocialArt.Texture(SocialArt.HomeEmblem(location.Key));
        front.AddPiece(emblem, new Vector2(Math.Max(0, lampX + (lamp.GetWidth() / 2) - (emblem.GetWidth() / 2)), Math.Max(0, door.Position.Y - 20)));
        bool other = !right;
        switch (entrance)
        {
            case "sandbags":
                Texture2D bags = SocialArt.Texture(SocialArt.HomeBags(3 + (seed % 2)));
                front.AddPiece(bags, new Vector2(WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, bags.GetWidth(), other, 6), ground - bags.GetHeight()));
                break;
            case "planks":
                Texture2D crate = SocialArt.Texture(SocialArt.HomeCrate());
                front.AddPiece(crate, new Vector2(WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, crate.GetWidth(), other, 6), ground - crate.GetHeight()));
                break;
            case "cross":
                Texture2D cross = SocialArt.Texture(SocialArt.HomeCross());
                front.AddPiece(cross, new Vector2(WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, cross.GetWidth(), other, 8), door.Position.Y + 4));
                break;
            default:
                Texture2D mark = SocialArt.Texture(SocialArt.HomeMark(seed));
                front.AddPiece(mark, new Vector2(WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, mark.GetWidth(), other, 8), door.Position.Y + 6));
                Texture2D sacks = SocialArt.Texture(SocialArt.HomeBags(2));
                front.AddPiece(sacks, new Vector2(WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, sacks.GetWidth(), other, 6), ground - sacks.GetHeight()));
                break;
        }

        if (gardens.Contains(location.Key) && windows.Count > 0)
        {
            FacadeOpening sill = windows[(peephole + 1 + windows.Count) % windows.Count];
            Texture2D box = SocialArt.Texture(SocialArt.HomeBox());
            front.AddPiece(box, new Vector2(sill.CenterX - (box.GetWidth() / 2), sill.Top + sill.Height - 2));
        }

        if (SocialArt.HasHomeGoods(location.Key))
        {
            // The goods stand past what is already beside the door, on the side of the entrance piece when there is room, unless something drawn in front would hide them.
            int entranceGap = entrance switch
            {
                "sandbags" => 6 + SocialArt.Texture(SocialArt.HomeBags(3 + (seed % 2))).GetWidth() + 2,
                "planks" => 6 + SocialArt.Texture(SocialArt.HomeCrate()).GetWidth() + 2,
                "cross" => 5,
                _ => 6 + SocialArt.Texture(SocialArt.HomeBags(2)).GetWidth() + 2,
            };
            AddHomeGoods(front, building, facade, location.Key, other, entranceGap, 8 + barrel.GetWidth() + 2, windows.Count);
        }
    }

    // Puts the goods where the fewest of their pixels are hidden by the pieces of the front, the street props, ladders and roadside scenes standing before it, or lost against the door.
    private void AddHomeGoods(HomeFront front, BuildingInfo building, FacadeInfo facade, string key, bool preferRight, int preferredGap, int otherGap, int windows)
    {
        string goodsKey = SocialArt.HomeGoods(key);
        Texture2D wares = SocialArt.Texture(goodsKey);
        Rect2I door = facade.DoorOpening;
        int ground = door.End.Y;
        HomeGoodsSpot spot = new(facade.Width, ground - wares.GetHeight(), wares.GetHeight());
        spot.Block(door, HomeGoodsSpot.Doorway);
        List<Sprite2D> pieces = [.. front.GetChildren().OfType<Sprite2D>().Where(s => s.Material == null)];
        for (int i = 0; i < pieces.Count; i++)
        {
            Rect2I area = new((Vector2I)pieces[i].Position, (Vector2I)pieces[i].Texture.GetSize());
            if (i < windows)
            {
                spot.Block(area, HomeGoodsSpot.Boards);
            }
            else
            {
                spot.Block(PictureOf(pieces[i].Texture), area.Position, false, HomeGoodsSpot.Hidden);
            }
        }

        Vector2 corner = new(building.CenterX - (facade.Texture.GetWidth() / 2), CityMap.BaseY - facade.Texture.GetHeight());
        void Standing(Texture2D texture, Vector2 foot, bool flip)
        {
            Vector2I at = (Vector2I)(foot - new Vector2(texture.GetWidth() / 2, texture.GetHeight()) - corner).Round();
            if (at.X >= facade.Width || at.X + texture.GetWidth() <= 0)
            {
                return;
            }

            Image picture = PictureOf(texture);
            spot.Block(picture, at, flip, HomeGoodsSpot.Hidden);
            spot.Block(picture, at - new Vector2I(0, 8), flip, HomeGoodsSpot.Crowded);
        }

        HashSet<int> overpainted = StreetPropCatalog.Overpainted(Zone.StreetProps);
        for (int i = 0; i < Zone.StreetProps.Count; i++)
        {
            StreetProp prop = Zone.StreetProps[i];
            if (!overpainted.Contains(i) && !StreetPropCatalog.IsDecal(prop.Id) && Math.Abs(prop.Position.X - building.CenterX) < (facade.Width / 2f) + 80f)
            {
                Standing(ArtLibrary.StreetPropIn(prop.Id, prop.Seed, Zone.District), prop.Position, prop.Flip);
            }
        }

        foreach (GateInfo gate in Zone.Gates.Where(g => g.Kind == GateKind.RoofLadder && Math.Abs(g.Position - building.CenterX) < (facade.Width / 2f) + 20f))
        {
            Standing(ArtLibrary.RoofLadder(RoofArt.FacadeLadderHeight, false), new Vector2(gate.Position, CityMap.BaseY + 1), false);
        }

        // What an encounter sets down is not known until it is drawn, so the ground round its places counts as taken.
        foreach (Vector2 point in world.StreetEncounters.InZone(Zone.Id).SelectMany(p => p.Points.Values))
        {
            spot.Block(new Rect2I((Vector2I)(point - new Vector2(28f, 44f) - corner), new Vector2I(56, 44)), HomeGoodsSpot.Hidden);
        }

        int preferred = WorldMarkRules.Beyond(door.Position.X, door.End.X, facade.Width, wares.GetWidth(), preferRight, preferredGap, otherGap)
            ?? WorldMarkRules.BesideDoor(door.Position.X, door.End.X, facade.Width, wares.GetWidth(), preferRight, otherGap);
        front.AddPiece(wares, new Vector2(spot.Find(PictureOf(wares), preferred), ground - wares.GetHeight()));
    }

    // Reading a picture back from its texture is slow, so each is read once.
    private static Image PictureOf(Texture2D texture)
    {
        if (!pictures.TryGetValue(texture, out Image? picture))
        {
            if (pictures.Count >= 256)
            {
                pictures.Clear();
            }

            picture = texture.GetImage();
            pictures[texture] = picture;
        }

        return picture;
    }
}
