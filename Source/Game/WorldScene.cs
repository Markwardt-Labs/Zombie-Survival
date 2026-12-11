namespace Markwardt.ZombieSurvival;

/// <summary>One prop reaction of the street (<see cref="WorldSceneKind"/>): a bell swinging, a car blinking, a window glowing, a flock bursting up. It is cosmetic, built where an event or noise happens on every machine, y sorted with the actors by its foot, hidden when far from the camera and freed when its time is up. Lights also glow at the edge of the screen when the spot is out of sight.</summary>
public sealed partial class WorldScene : Node2D
{
    private readonly GameWorld world;

    private readonly WorldSceneKind kind;

    private readonly int seed;

    private readonly Node2D body = new();

    private readonly DrawLayer glow;

    private readonly DrawLayer dust;

    private readonly Node2D? pivot;

    private readonly Sprite2D? prop;

    private readonly PointLight2D? fireLight;

    private readonly Vector2 target;

    private float seconds;

    private float age;

    private float cameraX;

    private bool onScreen;

    private bool reduced;

    private Color counter = Colors.White;

    public WorldScene(GameWorld world, WorldSceneKind kind, Vector2 foot, int seed, Vector2 target = default, (float Y, int Way)? run = null)
    {
        this.world = world;
        this.kind = kind;
        this.seed = seed;
        this.target = target;
        Position = foot;
        seconds = WorldSceneRules.SecondsOf(kind);
        TextureFilter = TextureFilterEnum.Nearest;
        AddChild(body);
        dust = new DrawLayer(PaintDust, 1);
        AddChild(dust);
        glow = new DrawLayer(PaintGlow, 3) { Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add }, LightMask = 2 };
        AddChild(glow);
        if (kind == WorldSceneKind.RaidSmash)
        {
            AddFront(run ?? (CityMap.LaneY - 14f, 1));
        }

        switch (kind)
        {
            case WorldSceneKind.ChurchBell:
                pivot = Hang(WorldSceneArt.Bell(0), 92f, 1f);
                break;
            case WorldSceneKind.SchoolBell:
                pivot = Hang(WorldSceneArt.Bell(1), 70f, 0.8f);
                break;
            case WorldSceneKind.BuoySwing:
                pivot = Hang(WorldSceneArt.Buoy, 70f, 1f);
                break;
            case WorldSceneKind.CanSway:
                pivot = Hang(WorldSceneArt.Can, 56f, 1f);
                break;
            case WorldSceneKind.Generator:
                prop = Stand(WorldSceneArt.Generator);
                break;
            case WorldSceneKind.GateShake:
                prop = Stand(WorldSceneArt.Gate);
                break;
            case WorldSceneKind.TowerSway:
                pivot = Node(0f, 0f);
                prop = Add(WorldSceneArt.Texture(WorldSceneArt.Tower), new Vector2(-9f, -70f), pivot);
                break;
            case WorldSceneKind.CartRattle:
                prop = Stand(WorldSceneArt.Cart);
                break;
            case WorldSceneKind.ShutterDrop:
                prop = Stand(WorldSceneArt.Shutter);
                break;
            case WorldSceneKind.PackDrop or WorldSceneKind.LootBag:
                prop = Stand(WorldMarkArt.Bag(seed), true);
                break;
            case WorldSceneKind.RubbleHeap:
                prop = Stand(WorldMarkArt.Pile(seed), true);
                break;
            case WorldSceneKind.OwlRoof:
                prop = Stand(WorldSceneArt.Owl);
                break;
            case WorldSceneKind.AmbushDust:
                prop = Stand(WorldMarkArt.Lantern(true), true);
                fireLight = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 110f / 64f, Color = new Color(1f, 0.58f, 0.24f), Position = new Vector2(14f, -8f) };
                body.AddChild(fireLight);
                break;
            case WorldSceneKind.TheftCrates:
                prop = Stand(WorldMarkArt.Crates(seed), true);
                break;
            case WorldSceneKind.DogFlock:
                for (int i = 0; i < 3; i++)
                {
                    Sprite2D dog = Add(WorldSceneArt.Texture(WorldSceneArt.Dog(seed + i)), new Vector2((i * 26f) - 34f, -15f - (i % 2 * 3f)));
                    dog.FlipH = i == 1;
                }

                break;
        }
    }

    /// <summary>Gets the kind of the scene.</summary>
    public WorldSceneKind Kind => kind;

    /// <summary>Gets the seconds since the scene started or last pulsed.</summary>
    public float Age => age;

    /// <summary>Moves a new scene on to an age, for one that started before this machine could show it.</summary>
    public void Skip(float seconds)
        => age += Math.Max(0f, seconds);

    /// <summary>Starts the scene over, for a noise that repeats.</summary>
    public void Renew()
    {
        age = 0f;
        seconds = WorldSceneRules.SecondsOf(kind);
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= seconds)
        {
            QueueFree();
            return;
        }

        Camera2D? camera = GetViewport().GetCamera2D();
        cameraX = camera?.GetScreenCenterPosition().X ?? Position.X;
        float away = Math.Abs(Position.X - cameraX);
        bool near = away < WorldSceneRules.DrawRange;
        bool edge = !near && WorldSceneRules.IsLight(kind) && away < WorldSceneRules.DrawRange * 3f;
        if (!near && !edge)
        {
            if (body.Visible)
            {
                body.Visible = false;
                glow.Visible = false;
                dust.Visible = false;
                ShowFront(false);
            }

            return;
        }

        body.Visible = near;
        dust.Visible = near;
        ShowFront(near);
        glow.Visible = true;
        onScreen = near;
        reduced = GameSettings.Current.ReduceFlashing;
        counter = Counter();
        glow.Modulate = new Color(counter.R, counter.G, counter.B, 1f);
        if (near)
        {
            Animate();
            body.Modulate = new Color(1f, 1f, 1f, Math.Clamp((seconds - age) / 0.8f, 0f, 1f));
            dust.QueueRedraw();
            front?.QueueRedraw();
        }

        glow.QueueRedraw();
    }

    private Color Counter()
    {
        Color ambient = world.Lighting?.Ambient ?? Colors.White;
        return new Color(Math.Min(6f, 1f / Math.Max(0.15f, ambient.R)), Math.Min(6f, 1f / Math.Max(0.15f, ambient.G)), Math.Min(6f, 1f / Math.Max(0.15f, ambient.B)));
    }

    private Node2D Node(float x, float y)
    {
        Node2D node = new() { Position = new Vector2(x, y) };
        body.AddChild(node);
        return node;
    }

    private Sprite2D Add(Texture2D texture, Vector2 offset, Node2D? parent = null)
    {
        Sprite2D sprite = new() { Texture = texture, Centered = false, Position = offset };
        (parent ?? body).AddChild(sprite);
        return sprite;
    }

    private Sprite2D Stand(string key, bool mark = false)
    {
        Texture2D texture = mark ? WorldMarkArt.Texture(key) : WorldSceneArt.Texture(key);
        return Add(texture, new Vector2(-(texture.GetWidth() / 2f), -texture.GetHeight() + 2f));
    }

    private Node2D Hang(string key, float height, float scale)
    {
        Node2D swing = Node(0f, -height);
        Texture2D texture = WorldSceneArt.Texture(key);
        Sprite2D sprite = Add(texture, new Vector2(-(texture.GetWidth() / 2f), 0f), swing);
        sprite.Scale = new Vector2(scale, scale);
        sprite.Position = new Vector2(-(texture.GetWidth() * scale / 2f), 0f);
        return swing;
    }
}
