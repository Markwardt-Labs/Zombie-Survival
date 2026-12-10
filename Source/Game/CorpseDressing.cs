namespace Markwardt.ZombieSurvival;

/// <summary>What lies round one body: the pool that spreads under it and dries, the thing that slipped from it and, in time, flies. It sits behind the figure; the flies are drawn by a node of their own over it.</summary>
public sealed partial class CorpseDressing : Node2D
{
    private readonly Sprite2D pool = new() { Centered = true, Visible = false };

    private readonly Sprite2D litter = new() { Centered = true, Visible = false };

    private readonly PoolKind kind;

    private readonly int shape;

    private int stage;

    /// <summary>Creates the dressing of a body: the zombie's id, kind, outfit and how it fell, whether it faced right and whether it burned.</summary>
    public CorpseDressing(int id, ZombieKind zombie, int outfit, ZombieFall fall, bool facingRight, bool charred)
    {
        float direction = facingRight ? 1f : -1f;
        kind = CorpseRules.PoolOf(zombie, outfit, charred);
        shape = CorpseRules.ShapeOf(id);
        pool.Position = new Vector2(CorpseRules.ChestOffset(fall) * direction, 0f);
        pool.FlipH = !facingRight;
        AddChild(pool);
        CorpseLitter dropped = CorpseRules.LitterOf(id, zombie, outfit);
        if (dropped != CorpseLitter.None)
        {
            Vector2 at = CorpseRules.LitterOffset(id, fall);
            litter.Texture = CorpseArt.Litter(dropped);
            litter.Position = new Vector2(at.X * direction, at.Y - 3f);
            litter.FlipH = !facingRight;
            AddChild(litter);
        }
        else
        {
            litter.Free();
        }

        Dropped = dropped;
    }

    /// <summary>Gets what slipped from the body.</summary>
    public CorpseLitter Dropped { get; }

    /// <summary>Gets the seconds the body has lain.</summary>
    public float Age { get; private set; }

    /// <summary>Gets how far the pool has spread, from 0 to 3.</summary>
    public int Stage => stage;

    /// <summary>Gets whether flies have gathered.</summary>
    public bool Flies => flies != null;

    private FlySwarm? flies;

    /// <summary>Lets the body lie for a while longer.</summary>
    public void Advance(float delta)
    {
        Age += delta;
        int now = CorpseRules.Stage(Age);
        if (now > 0 && IsInstanceValid(litter))
        {
            litter.Visible = true;
        }

        if (now != stage)
        {
            stage = now;
            pool.Texture = CorpseArt.Pool(kind, shape, stage);
            pool.Visible = true;
        }

        if (Age >= CorpseRules.DrySeconds)
        {
            pool.Modulate = new Color(0.72f, 0.82f, 0.82f, 0.8f);
        }

        if (flies == null && Age >= CorpseRules.FlySeconds && kind != PoolKind.Ash && GetParent() is { } body)
        {
            flies = new FlySwarm(shape) { Position = new Vector2(Position.X + pool.Position.X, -9f) };
            body.AddChild(flies);
        }
    }

    /// <summary>A few flies that circle over a body.</summary>
    private sealed partial class FlySwarm(int seed) : Node2D
    {
        private float clock;

        private int shown = -1;

        // Bodies stay for minutes in rooms nobody looks at; their flies rest meanwhile.
        public override void _Ready()
            => SetProcess(IsVisibleInTree());

        public override void _Notification(int what)
        {
            if (what == NotificationVisibilityChanged)
            {
                SetProcess(IsVisibleInTree());
            }
        }

        public override void _Process(double delta)
        {
            clock += (float)delta;

            // They move in jumps, so a field of bodies redraws only a dozen times a second.
            int tick = (int)(clock * 12f);
            if (tick != shown)
            {
                shown = tick;
                QueueRedraw();
            }
        }

        public override void _Draw()
        {
            float time = shown / 12f;
            for (int i = 0; i < 3; i++)
            {
                float turn = (time * (2.1f + (i * 0.7f))) + (i * 2.1f) + seed;
                Vector2 at = new(MathF.Round(MathF.Cos(turn) * (5f + (i * 3f))), MathF.Round((MathF.Sin(turn * 1.7f) * 3f) - (i * 1.5f)));
                DrawRect(new Rect2(at, Vector2.One), new Color(0.06f, 0.05f, 0.06f));
                if ((shown + i) % 2 == 0)
                {
                    DrawRect(new Rect2(at + new Vector2(1f, -1f), Vector2.One), new Color(0.75f, 0.8f, 0.86f, 0.7f));
                }
            }
        }
    }
}
