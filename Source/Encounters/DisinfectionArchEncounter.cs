namespace Markwardt.ZombieSurvival;

/// <summary>A decontamination arch with a masked worker, a tank and a hose. A bottle of water is the price of a wash: the nozzles spray for a few seconds, the lamp on the arch turns from red to green, and the worker hands over what the district keeps for the cleaned.</summary>
public sealed class DisinfectionArchEncounter : EncounterBase
{
    private static readonly string[] waters = ["water", "cleanwater"];

    /// <summary>Gets the seconds the nozzles spray.</summary>
    public static readonly float SpraySeconds = 5f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.DisinfectionArch;

    /// <inheritdoc />
    public override string Name => "Decontamination arch";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Medical => 2.4f,
            District.Military => 1.8f,
            District.Downtown or District.Midtown => 0.8f,
            District.Industrial or District.Waterfront => 0.5f,
            _ => 0.3f,
        };

    /// <summary>Returns the stage of the arch: 0 dry with a red lamp, 1 spraying, 2 wet with a green lamp.</summary>
    public static int Stage(EncounterState state)
        => state.Done ? 2 : state.Has("spray") ? 1 : 0;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
        => new([Painted(plan, "arch", EncounterPaint.DisinfectionArch(plan.Seed, Stage(state)), 66)], [new EncounterFigure("worker", LookOf(plan, 1), plan.Point("worker"), AnimClip.Idle, false)]);

    /// <inheritdoc />
    public override void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
        if (Stage(state) != 1)
        {
            return;
        }

        Vector2 foot = plan.Point("arch");
        for (int side = 0; side < 2; side++)
        {
            for (int i = 0; i < 18; i++)
            {
                float phase = (float)(((clock * 1.3d) + (i / 18d) + (side * 0.3d)) % 1d);
                float spread = ((i % 5) - 2) * 3f * phase;
                float x = foot.X - 22f + (side * 44f) + ((side == 0 ? 1f : -1f) * phase * 24f) + spread;
                float y = foot.Y - 46f + (phase * 42f);
                float size = 2f + MathF.Round(phase * 2f);
                canvas.DrawRect(new Rect2(MathF.Round(x), MathF.Round(y), size, size), new Color(0.86f, 0.95f, 1f, 0.85f * (1f - (phase * 0.7f))));
            }
        }
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("arch", 0, 0);
        plan.Put("left", -46, 0);
        plan.Put("right", 46, 0);
        plan.Put("worker", -44, 12);
        plan.Put("through", 0, 10);
        plan.Spot("through", 6, 22, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        switch (Stage(state))
        {
            case 0:
                return who.FirstOf(waters) is { } water
                    ? new EncounterAction($"E  Hold to give the worker a {NameOf(water)} and walk through the arch", ActionIcon.Trade, "wash", 2f, water, 1)
                    : new EncounterAction("The arch is dry and its lamp red. The worker wants a bottle of water for the tank", ActionIcon.Talk);
            case 1:
                return new EncounterAction("The nozzles hiss", ActionIcon.Use);
            default:
                return null;
        }
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "wash" || Stage(state) != 0)
        {
            return false;
        }

        host.Flag(plan, "spray");
        host.Sound("spraymist", plan.Zone, plan.Point("arch"));
        state.StartTimer("rinse", SpraySeconds);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        // A host that reloaded mid spray has lost the timer, so the spray starts again.
        if (Stage(state) == 1 && state.Timer("rinse") < 0f)
        {
            state.StartTimer("rinse", SpraySeconds);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer != "rinse" || Stage(state) != 1)
        {
            return;
        }

        host.Flag(plan, "done");
        host.Bark(plan.Zone, plan.Point("worker"), "Clean. Go on through. Keep that mask on.");
        host.PlaceStash(plan.Zone, plan.Point("worker") + new Vector2(0f, 14f), plan.Seed);
    }
}
