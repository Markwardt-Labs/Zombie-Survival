namespace Markwardt.ZombieSurvival;

/// <summary>A cat stuck on top of a snapped post with its owner's satchel at the foot of it. A fish or a strip of meat coaxes it down to sit and wash; lifting it down bare handed earns a yowl that carries. Its eyes shine once the light goes.</summary>
public sealed class TreedCatEncounter : DailyEncounter
{
    private static readonly string[] food = ["tuna", "sardines", "fish", "smokedfish", "jerky"];

    private static readonly float duskHour = 19f;

    private static readonly double climbSeconds = 1.4d;

    /// <summary>Gets where the cat sits on the post, from the foot of it.</summary>
    public static Vector2 Perch => new(0f, -38f);

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.TreedCat;

    /// <inheritdoc />
    public override string Name => "Stranded cat";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Suburbs or District.Midtown or District.OldTown => 2f,
            District.Downtown or District.Medical => 1.2f,
            _ => 0f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, Focus, EncounterPaint.CatPost(plan.Seed, state.Done))], []);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        Vector2 foot = plan.Point(Focus);
        int coat = Math.Abs(plan.Seed) % CritterRules.Variants(CritterKind.Cat);
        double beat = clock + (plan.Seed % 11);
        if (state.Has("fed"))
        {
            Vector2 ground = new(-17f, 2f);
            if (Just(state, "fed", clock, climbSeconds, out float since))
            {
                float share = since / (float)climbSeconds;
                Vector2 at = Perch.Lerp(ground, share) + new Vector2(0f, -MathF.Sin(share * MathF.PI) * 9f);
                EncounterPaint.Cat(canvas, foot + at, coat, 2 + ((int)(since * 10f) % 2), true);
                return;
            }

            // Down and content: it washes a paw now and then, and curls up between.
            int calm = beat % 11d < 6d ? (int)(beat * 2d) % 5 == 0 ? 1 : 0 : 4;
            EncounterPaint.Cat(canvas, foot + ground, coat, calm, false);
            return;
        }

        if (state.Has("grabbed"))
        {
            if (Just(state, "grabbed", clock, 2d, out float since))
            {
                float drop = Math.Min(1f, since * 3f);
                Vector2 at = Perch.Lerp(new Vector2(0f, 2f), drop) + new Vector2(Math.Max(0f, since - 0.33f) * 130f, 0f);
                EncounterPaint.Cat(canvas, foot + at, coat, 2 + ((int)(since * 14f) % 2), false);
            }

            return;
        }

        int frame = beat % 5d < 0.9d ? 1 : 0;
        float shift = beat % 7d < 0.35d ? 1f : 0f;
        bool left = beat % 9d < 4.5d;
        EncounterPaint.Cat(canvas, foot + Perch + new Vector2(shift, 0f), coat, frame, left);
        if (state.Has("dusk") && beat % 4d < 2.6d)
        {
            EncounterPaint.Eyes(canvas, foot + Perch + new Vector2(left ? -5f : 3f, -11f));
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        return who.FirstOf(food) is { } treat
            ? new EncounterAction($"E  Hold to coax the cat down with {Some(treat)}", ActionIcon.Search, "fed", 2f, treat, 1)
            : new EncounterAction("E  Hold to lift the cat down. It will not thank you", ActionIcon.Search, "grabbed", 3.5f);
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done || step is not ("fed" or "grabbed"))
        {
            return false;
        }

        bool fed = step == "fed";
        host.Flag(plan, step);
        host.Flag(plan, "done");
        SeededRandom random = Reward(plan, 1);
        host.Give(peer, fed ? [("bandage", random.Int(1, 3)), ("battery", random.Int(1, 3)), ("bar", random.Int(1, 3))] : [("battery", 1), ("bar", 1)]);
        host.Sound(fed ? "pet_purr" : "pet_meow", plan.Zone, plan.Point(Focus));
        if (!fed)
        {
            host.Lure(plan.Zone, plan.Anchor, 480f);
        }

        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        if (state.Done)
        {
            return;
        }

        if (!state.Has("dusk") && Late(host.Hour, duskHour))
        {
            host.Flag(plan, "dusk");
        }

        if (Every(host, plan, state, "mew", 300f, 6f))
        {
            host.Sound("pet_mew", plan.Zone, plan.Point(Focus));
        }
    }
}
