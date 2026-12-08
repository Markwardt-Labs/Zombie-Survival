namespace Markwardt.ZombieSurvival;

/// <summary>The animated night street behind the main menu: dim buildings and zombies that shamble across the whole screen. It covers the whole view, which is wider or taller than the 640x360 it is drawn for on other window shapes.</summary>
public sealed partial class MenuBackdrop : Control
{
    private readonly List<(Texture2D Texture, Vector2 Position)> buildings = [];

    private readonly List<(ActorSprite Sprite, float Speed)> walkers = [];

    private readonly List<BuildingInfo> infos = [];

    private readonly Task<FacadeInfo[]>? facades;

    private int stage;

    private static readonly float edgeMargin = 70f;

    private static readonly float screenWidth = 640f;

    private static readonly int zombieLooks = 5;

    public MenuBackdrop()
    {
        SetAnchorsPreset(LayoutPreset.TopLeft);
        Size = new Vector2(screenWidth, 360f);
        PivotOffset = new Vector2(screenWidth / 2f, 360f);
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        Modulate = new Color(1, 1, 1, 0);
        BuildingType[] types = [BuildingType.House, BuildingType.Diner, BuildingType.Apartments, BuildingType.Church, BuildingType.Pharmacy, BuildingType.Office, BuildingType.Bar];
        for (int i = 0; i < types.Length; i++)
        {
            infos.Add(new BuildingInfo
            {
                Id = 1000 + i,
                Type = types[i],
                Seed = 4000 + (i * 37),
                Width = Math.Clamp(BuildingSizes.Range(types[i]).X + 20, 120, 320),
                Ruin = 2,
                CenterX = 0,
                Infestation = Infestation.Empty,
                Street = 0,
            });
        }

        // The art is painted on worker threads while the menu is already usable, and put together a piece per frame, then faded in.
        ArtLibrary.PrepareGround();
        facades = Task.Run(() => infos.Select(ArtLibrary.Facade).ToArray());
        for (int i = 0; i < zombieLooks; i++)
        {
            ArtLibrary.PrepareZombie(KindOf(i), i);
        }
    }

    /// <summary>Gets whether the backdrop has all its art and is shown.</summary>
    public bool IsAssembled => stage > zombieLooks + 1;

    private static ZombieKind KindOf(int i)
        => i == 3 ? ZombieKind.Brute : i == 1 ? ZombieKind.Runner : ZombieKind.Walker;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        Cover();
        if (!IsAssembled)
        {
            Assemble();
            return;
        }

        for (int i = 0; i < walkers.Count; i++)
        {
            (ActorSprite sprite, float speed) = walkers[i];
            sprite.Step(dt);
            sprite.Position += new Vector2(speed * dt, 0);
            sprite.Face(true);
            if (sprite.Position.X > screenWidth + edgeMargin)
            {
                sprite.Position = new Vector2(-edgeMargin, sprite.Position.Y);
            }
        }
    }

    // One piece per call: the ground, then the facades, then each zombie, each only once its painting has finished.
    private void Assemble()
    {
        if (stage == 0)
        {
            if (ArtLibrary.GroundReady)
            {
                _ = ArtLibrary.Ground;
                stage = 1;
            }
        }
        else if (stage == 1)
        {
            if (facades!.IsCompleted)
            {
                float x = -20;
                foreach (FacadeInfo facade in facades.GetAwaiter().GetResult())
                {
                    if (x >= 660)
                    {
                        break;
                    }

                    buildings.Add((facade.Texture, new Vector2(x, 262 - facade.Height)));
                    x += facade.Width + 6;
                }

                stage = 2;
            }
        }
        else
        {
            int i = stage - 2;
            if (ArtLibrary.ZombieReady(KindOf(i), i))
            {
                ActorSprite zombie = new();
                zombie.SetFrames(ArtLibrary.Zombie(KindOf(i), i));
                zombie.Position = new Vector2(i * 130f, 296 + ((i * 17) % 40));
                zombie.Play(AnimClip.Walk);
                walkers.Add((zombie, 14f + (i * 4f)));
                AddChild(zombie);
                stage++;
            }
        }

        if (IsAssembled)
        {
            QueueRedraw();
            CreateTween().TweenProperty(this, "modulate:a", 1f, 0.6);
        }
    }

    // The view is larger than 640x360 on a window that is not 16 to 9, so the street is scaled up about its bottom centre until it covers the view, and the sky or the sides are cropped.
    private void Cover()
    {
        Vector2 view = GetViewportRect().Size;
        float scale = Math.Max(1f, Math.Max(view.X / screenWidth, view.Y / 360f));
        Scale = new Vector2(scale, scale);
        Position = new Vector2((view.X - screenWidth) / 2f, view.Y - 360f);
    }

    public override void _Draw()
    {
        if (!IsAssembled)
        {
            DrawRect(new Rect2(0, 0, 640, 360), new Color(0.04f, 0.03f, 0.07f));
            return;
        }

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
