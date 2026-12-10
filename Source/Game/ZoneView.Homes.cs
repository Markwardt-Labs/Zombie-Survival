namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly HashSet<string> gardens = ["seeds", "greengrocer", "apiary", "healer", "bitterleaf", "kitchen", "teahouse", "hollow"];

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

        if (SocialArt.HasHomeGoods(location.Key))
        {
            Texture2D wares = SocialArt.Texture(SocialArt.HomeGoods(location.Key));
            // The goods stand past what is already beside the door: on the side of the entrance piece when there is room, else past the rain barrel.
            int entranceGap = entrance switch
            {
                "sandbags" => 6 + SocialArt.Texture(SocialArt.HomeBags(3 + (seed % 2))).GetWidth() + 2,
                "planks" => 6 + SocialArt.Texture(SocialArt.HomeCrate()).GetWidth() + 2,
                "cross" => 5,
                _ => 6 + SocialArt.Texture(SocialArt.HomeBags(2)).GetWidth() + 2,
            };
            int barrelGap = 8 + barrel.GetWidth() + 2;
            if (WorldMarkRules.Beyond(door.Position.X, door.End.X, facade.Width, wares.GetWidth(), other, entranceGap, barrelGap) is { } at)
            {
                front.AddPiece(wares, new Vector2(at, ground - wares.GetHeight()));
            }
        }

        if (gardens.Contains(location.Key) && windows.Count > 0)
        {
            FacadeOpening sill = windows[(peephole + 1 + windows.Count) % windows.Count];
            Texture2D box = SocialArt.Texture(SocialArt.HomeBox());
            front.AddPiece(box, new Vector2(sill.CenterX - (box.GetWidth() / 2), sill.Top + sill.Height - 2));
        }
    }
}
