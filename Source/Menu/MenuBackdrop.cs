namespace Markwardt.ZombieSurvival;

/// <summary>How the street behind the menu looks at a time of day: the sky it shows, the tints of the buildings and the ground and how dark the shade over the picture is (the day is shaded more so the menu stays readable).</summary>
/// <param name="Phase">The sky.</param>
/// <param name="Buildings">The tint of the facades.</param>
/// <param name="Ground">The tint of the pavement and road.</param>
/// <param name="Shade">The opacity of the dark shade over everything.</param>
public readonly record struct MenuLook(SkyPhase Phase, Color Buildings, Color Ground, float Shade);

/// <summary>The animated street behind the main menu: buildings and zombies that shamble across the whole screen under a sky that follows the time of day of the player's clock (dawn, day, dusk or night). It covers the whole view, which is wider or taller than the 640x360 it is drawn for on other window shapes.</summary>
public sealed partial class MenuBackdrop : Control
{
    private readonly MenuLook look;

    private readonly SceneKind scene;

    private readonly SceneView? view;

    private bool shown;

    private double clock;

    private readonly List<(Texture2D Texture, Vector2 Position)> buildings = [];

    private readonly List<(ActorSprite Sprite, float Speed)> walkers = [];

    private readonly List<BuildingInfo> infos = [];

    private readonly Task<FacadeInfo[]>? facades;

    private int stage;

    private static readonly float edgeMargin = 70f;

    private static readonly float screenWidth = 640f;

    private static readonly int zombieLooks = 5;

    /// <summary>Gets or sets an hour to show instead of the clock, for automated screenshots.</summary>
    public static float? HourOverride { get; set; }

    /// <summary>Gets or sets a picture to show instead of the one the hour and the seed pick, for automated screenshots.</summary>
    public static SceneKind? SceneOverride { get; set; }

    /// <summary>Gets the picture the backdrop shows.</summary>
    public SceneKind Scene => scene;

    /// <summary>Returns the look of the backdrop at an hour of the day: dawn from 5 to 8, day to 17, dusk to 20 and night otherwise. Dusk is the look the menu always had.</summary>
    public static MenuLook LookAt(float hour)
    {
        float h = ((hour % 24f) + 24f) % 24f;
        return h switch
        {
            >= 5f and < 8f => new MenuLook(SkyPhase.Dawn, new Color(0.74f, 0.68f, 0.76f), new Color(0.78f, 0.74f, 0.82f), 0.3f),
            >= 8f and < 17f => new MenuLook(SkyPhase.Day, new Color(0.78f, 0.8f, 0.9f), new Color(0.84f, 0.84f, 0.9f), 0.5f),
            >= 17f and < 20f => new MenuLook(SkyPhase.Dusk, new Color(0.62f, 0.6f, 0.75f), new Color(0.7f, 0.7f, 0.8f), 0.35f),
            _ => new MenuLook(SkyPhase.Night, new Color(0.4f, 0.42f, 0.6f), new Color(0.5f, 0.52f, 0.68f), 0.3f),
        };
    }

    public MenuBackdrop()
    {
        float hour = HourOverride ?? DateTime.Now.Hour + (DateTime.Now.Minute / 60f);
        scene = SceneOverride ?? MenuScenes.Pick(hour, System.Environment.TickCount);
        MenuLook day = LookAt(hour);
        look = scene == SceneKind.Rain ? day with { Buildings = day.Buildings * new Color(0.82f, 0.86f, 1f), Ground = day.Ground * new Color(0.8f, 0.84f, 0.95f), Shade = Math.Min(0.7f, day.Shade + 0.16f) } : day;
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

        if (!MenuScenes.IsStreet(scene))
        {
            // A painted picture: one worker job, no street to put together.
            view = new SceneView(scene, System.Environment.TickCount, true);
            AddChild(view);
            view.Size = new Vector2(screenWidth, 360f);
            return;
        }

        // The art is painted on worker threads while the menu is already usable, and put together a piece per frame, then faded in.
        ArtLibrary.PrepareGround();
        facades = WorkerPool.Art.Run(() => infos.Select(ArtLibrary.Facade).ToArray());
        for (int i = 0; i < zombieLooks; i++)
        {
            ArtLibrary.PrepareZombie(KindOf(i), i);
        }
    }

    /// <summary>Gets whether the backdrop has all its art and is shown.</summary>
    public bool IsAssembled => view != null ? view.Painted : stage > zombieLooks + 1;

    private static ZombieKind KindOf(int i)
        => i == 3 ? ZombieKind.Brute : i == 1 ? ZombieKind.Runner : ZombieKind.Walker;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        clock += delta;
        Cover();
        if (view != null)
        {
            if (view.Painted && !shown)
            {
                shown = true;
                CreateTween().TweenProperty(this, "modulate:a", 1f, 0.6);
            }

            return;
        }

        if (!IsAssembled)
        {
            Assemble();
            return;
        }

        if (scene == SceneKind.Rain)
        {
            QueueRedraw();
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
                ActorSprite zombie = new() { NightLift = false };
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
        if (view != null)
        {
            return;
        }

        if (!IsAssembled)
        {
            DrawRect(new Rect2(0, 0, 640, 360), new Color(0.04f, 0.03f, 0.07f));
            return;
        }

        GroundSet ground = ArtLibrary.Ground;
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.07f, 0.06f, 0.11f));
        SkyLayers sky = ground.Skies[(int)look.Phase];
        DrawTextureRect(sky.Backdrop, new Rect2(0, 0, 640, 200), false);
        DrawTextureRect(sky.Clouds, new Rect2(0, 0, 640, 200), false);
        foreach (Texture2D layer in sky.Skyline)
        {
            DrawTextureRect(layer, new Rect2(0, 0, 640, 200), false);
        }

        foreach ((Texture2D texture, Vector2 position) in buildings)
        {
            DrawTexture(texture, position, look.Buildings);
        }

        DrawTextureRect(ground.Sidewalk, new Rect2(0, 262, 640, 30), true, look.Ground);
        DrawTextureRect(ground.Curb, new Rect2(0, 292, 640, 12), true, look.Ground);
        DrawTextureRect(ground.Asphalt, new Rect2(0, 304, 640, 56), true, look.Ground * new Color(1.07f, 1.07f, 1.06f));
        DrawRect(new Rect2(0, 0, 640, 360), new Color(0.02f, 0.01f, 0.05f, look.Shade));
        if (scene == SceneKind.Rain)
        {
            SceneView.DrawRain(this, (float)clock, new Vector2(640f, 360f));
        }
    }
}
