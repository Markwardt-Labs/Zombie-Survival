namespace Markwardt.ZombieSurvival;

/// <summary>The animated night street behind the main menu: dim buildings and zombies that shamble across the whole screen. It covers the whole view, which is wider or taller than the 640x360 it is drawn for on other window shapes.</summary>
public partial class MenuBackdrop : Control
{
    private readonly List<(Texture2D Texture, Vector2 Position)> buildings = [];

    private readonly List<(ActorSprite Sprite, float Speed)> walkers = [];

    private static readonly float EdgeMargin = 70f;

    private static readonly float ScreenWidth = 640f;

    public MenuBackdrop()
    {
        SetAnchorsPreset(LayoutPreset.TopLeft);
        Size = new Vector2(ScreenWidth, 360f);
        PivotOffset = new Vector2(ScreenWidth / 2f, 360f);
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        BuildingType[] types = [BuildingType.House, BuildingType.Diner, BuildingType.Apartments, BuildingType.Church, BuildingType.Pharmacy, BuildingType.Office, BuildingType.Bar];
        float x = -20;
        for (int i = 0; i < types.Length && x < 660; i++)
        {
            BuildingInfo info = new()
            {
                Id = 1000 + i,
                Type = types[i],
                Seed = 4000 + (i * 37),
                Width = Math.Clamp(BuildingSizes.Range(types[i]).X + 20, 120, 320),
                Ruin = 2,
                CenterX = 0,
                Infestation = Infestation.Empty,
                Street = 0,
            };
            FacadeInfo facade = ArtLibrary.Facade(info);
            buildings.Add((facade.Texture, new Vector2(x, 262 - facade.Texture.GetHeight())));
            x += facade.Texture.GetWidth() + 6;
        }

        for (int i = 0; i < 5; i++)
        {
            ActorSprite zombie = new();
            zombie.SetFrames(ArtLibrary.Zombie(i == 3 ? ZombieKind.Brute : i == 1 ? ZombieKind.Runner : ZombieKind.Walker, i));
            zombie.Position = new Vector2(i * 130f, 296 + ((i * 17) % 40));
            zombie.Play(AnimClip.Walk);
            walkers.Add((zombie, 14f + (i * 4f)));
            AddChild(zombie);
        }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        Cover();
        for (int i = 0; i < walkers.Count; i++)
        {
            (ActorSprite sprite, float speed) = walkers[i];
            sprite.Step(dt);
            sprite.Position += new Vector2(speed * dt, 0);
            sprite.Face(true);
            if (sprite.Position.X > ScreenWidth + EdgeMargin)
            {
                sprite.Position = new Vector2(-EdgeMargin, sprite.Position.Y);
            }
        }
    }

    // The view is larger than 640x360 on a window that is not 16 to 9, so the street is scaled up about its bottom centre until it covers the view, and the sky or the sides are cropped.
    private void Cover()
    {
        Vector2 view = GetViewportRect().Size;
        float scale = Math.Max(1f, Math.Max(view.X / ScreenWidth, view.Y / 360f));
        Scale = new Vector2(scale, scale);
        Position = new Vector2((view.X - ScreenWidth) / 2f, view.Y - 360f);
    }

    public override void _Draw()
    {
        GroundSet ground = ArtLibrary.Ground;
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.07f, 0.06f, 0.11f));
        SkyLayers sky = ground.Skies[(int)SkyPhase.Dusk];
        DrawTextureRect(sky.Backdrop, new Rect2(0, 0, 640, 200), false);
        DrawTextureRect(sky.Clouds, new Rect2(0, 0, 640, 200), false);
        foreach (Texture2D layer in sky.Skyline)
        {
            DrawTextureRect(layer, new Rect2(0, 0, 640, 200), false);
        }

        foreach ((Texture2D texture, Vector2 position) in buildings)
        {
            DrawTexture(texture, position, new Color(0.62f, 0.6f, 0.75f));
        }

        DrawTextureRect(ground.Sidewalk, new Rect2(0, 262, 640, 30), true, new Color(0.7f, 0.7f, 0.8f));
        DrawTextureRect(ground.Curb, new Rect2(0, 292, 640, 12), true, new Color(0.7f, 0.7f, 0.8f));
        DrawTextureRect(ground.Asphalt, new Rect2(0, 304, 640, 56), true, new Color(0.75f, 0.75f, 0.85f));
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.02f, 0.01f, 0.05f, 0.35f));
    }
}
