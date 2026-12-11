namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>How far the skyline is lifted so its towers stand just behind the back parapet of a roof instead of behind a street.</summary>
    private static readonly float roofSkylineLift = CityMap.BaseY - RoofLayout.Top + 4f;

    private int RoofStyle => Math.Abs(Zone.Seed) % RoofArt.SurfaceStyles;

    private void BuildRoof()
    {
        sky = new SkyView(Zone.Width, Zone.District);
        sky.RaiseFliers();
        sky.TakeSearchlight();
        AddChild(sky);
        skyline = new SkylineView(Zone.Width, Zone.Seed, Zone.District) { Position = new Vector2(0f, -roofSkylineLift) };
        AddChild(skyline);
        AddChild(new DrawLayer(PaintRoof, -2));
        snowLayer = new DrawLayer(PaintSnow, -1) { Visible = false };
        AddChild(snowLayer);
        fireflies = new FireflyView(FireflyView.Greenery(Zone.StreetProps));
        AddChild(fireflies);
        searchlight = new RoofSearchlight(Zone.Floor);
        AddChild(searchlight);
        AddChild(Entities);
        for (int i = 0; i < Zone.StreetProps.Count; i++)
        {
            StreetProp prop = Zone.StreetProps[i];
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            int seed = StreetLooks.Seed(Zone.StreetProps, i);
            Texture2D texture = RoofSight.MastDown(Zone, i) ? ArtLibrary.FallenMast(seed) : ArtLibrary.StreetProp(prop.Id, seed);
            if (def.FootDepth == 0)
            {
                AddSprite(texture, prop.Position, prop.Flip).GetParent<Node2D>().ZIndex = -1;
            }
            else
            {
                Sprite2D standing = AddShadowed(texture, prop.Position, def.FootWidth, prop.Flip);
                RegisterContainer(i, standing, $"{prop.Id}:{seed % StreetArt.Variants(prop.Id)}");
                RegisterCan(i, prop, standing, seed % StreetArt.Variants(prop.Id));
                AddPropFire(Entities, prop);
            }
        }

        foreach (GateInfo gate in Zone.Gates.Where(g => g.IsStairs))
        {
            Entities.AddChild(new StairsVisual(gate.Kind == GateKind.StairsUp, world.Door(gate.DoorId)) { Position = new Vector2(gate.Position, RoofLayout.Top + 2f) });
        }
    }

    private DrawLayer? snowLayer;

    private RoofSearchlight? searchlight;

    // A cold snap dusts the roof: white drifts along the parapet foot and a scatter of thin patches that melt away when the weather ends.
    private void UpdateRoofSnow()
    {
        if (snowLayer == null)
        {
            return;
        }

        // The same snow as lies in the street: a view built in the middle of a cold snap, or seen again after it, shows what is there now.
        float cover = world.GroundSnow;
        bool show = cover > 0.01f;
        if (snowLayer.Visible != show)
        {
            snowLayer.Visible = show;
        }

        snowLayer.Modulate = new Color(1f, 1f, 1f, cover);
    }

    private void PaintSnow(DrawLayer layer)
    {
        SeededRandom random = SeededRandom.From(Zone.Seed, 33);
        Rect2 floor = Zone.Floor;
        Color drift = new(0.9f, 0.94f, 1f, 0.55f);
        float x = floor.Position.X;
        while (x < floor.End.X)
        {
            float length = random.Range(30f, 90f);
            layer.DrawRect(new Rect2(x, RoofLayout.Top + 2f, Math.Min(length, floor.End.X - x), random.Range(3f, 7f)), drift);
            x += length + random.Range(10f, 60f);
        }

        int patches = 8 + (int)(floor.Size.X * floor.Size.Y / 20000f);
        for (int i = 0; i < patches; i++)
        {
            float pw = random.Range(10f, 46f);
            Vector2 at = new(random.Range(floor.Position.X, floor.End.X - pw), random.Range(floor.Position.Y + 4f, floor.End.Y - 6f));
            layer.DrawRect(new Rect2(at, new Vector2(pw, random.Range(2f, 6f))), new Color(0.88f, 0.93f, 1f, random.Range(0.25f, 0.5f)));
        }
    }

    private void PaintRoof(DrawLayer layer)
    {
        float width = Zone.Width;
        float height = Zone.Height;
        int style = RoofStyle;
        Texture2D parapet = ArtLibrary.RoofParapet(style);
        layer.DrawTextureRect(parapet, new Rect2(0, RoofLayout.Top - 30f, width, 32f), true);
        layer.DrawTextureRect(ArtLibrary.RoofSurface(style), new Rect2(0, RoofLayout.Top + 2f, width, height - RoofLayout.Top - 2f), true, RoofSurfacePlan.Tint(Zone.Seed));
        RoofSurfaceArt.Draw(layer, RoofSurfacePlan.Surface(Zone.Seed, style, width, height), style);
        RoofSurfaceArt.Draw(layer, RoofSurfacePlan.Parapet(Zone.Seed, 0, width, RoofLayout.Top - 30f), style);
        Rect2 floor = Zone.Floor;
        foreach (RoofDecal decal in RoofDecals.Plan(Zone).Where(d => !RoofSight.UnderProp(Zone, d)))
        {
            layer.DrawTexture(ArtLibrary.RoofDecal(decal.Id, decal.Seed), decal.Rect.Position);
        }

        // The parapet shades the roof along its foot, and the roof darkens toward the viewer like the other outdoor places.
        Fade(layer, 0, RoofLayout.Top + 2f, width, 16, 0.4f, 0f);
        Fade(layer, 0, floor.End.Y - 30f, width, 34, 0f, 0.22f);
        foreach (GateInfo gate in Zone.Gates.Where(g => g.IsStairs))
        {
            Texture2D hut = ArtLibrary.RoofHut(style);
            layer.DrawTexture(hut, new Vector2(gate.Position - (hut.GetWidth() / 2f), RoofLayout.Top + 4f - hut.GetHeight()));
        }

        foreach (GateInfo gate in Zone.Gates.Where(g => g.IsBackLadder))
        {
            Texture2D ladder = ArtLibrary.LadderOverParapet();
            layer.DrawTexture(ladder, new Vector2(gate.Position - (ladder.GetWidth() / 2f), RoofLayout.Top + 8f - ladder.GetHeight()));
        }

        Color cap = StreetPalette.Concrete.Mid;
        layer.DrawRect(new Rect2(0, RoofLayout.Top - 30f, RoofLayout.SideMargin, height - RoofLayout.Top + 30f), cap);
        layer.DrawRect(new Rect2(width - RoofLayout.SideMargin, RoofLayout.Top - 30f, RoofLayout.SideMargin, height - RoofLayout.Top + 30f), cap);
        layer.DrawRect(new Rect2(RoofLayout.SideMargin - 3f, RoofLayout.Top, 3f, height - RoofLayout.Top), new Color(0f, 0f, 0f, 0.35f));
        layer.DrawRect(new Rect2(width - RoofLayout.SideMargin, RoofLayout.Top, 3f, height - RoofLayout.Top), new Color(0f, 0f, 0f, 0.35f));
        layer.DrawRect(new Rect2(RoofLayout.SideMargin - 1f, RoofLayout.Top - 30f, 1f, height), StreetPalette.Concrete.Glint);
        layer.DrawTextureRect(parapet, new Rect2(0, height - 32f, width, 32f), true);
        RoofSurfaceArt.Draw(layer, RoofSurfacePlan.Parapet(Zone.Seed, 1, width, height - 32f), style);
        foreach (GateInfo gate in Zone.Gates.Where(g => g.IsLadder))
        {
            Texture2D ladder = ArtLibrary.RoofLadder(52, true);
            layer.DrawTexture(ladder, new Vector2(gate.Position - (ladder.GetWidth() / 2f), height - ladder.GetHeight()));
        }
    }
}
