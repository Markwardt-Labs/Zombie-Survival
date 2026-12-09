namespace Markwardt.ZombieSurvival;

/// <summary>A ferryman at a flooded landing with a skiff tied to the posts. A can of fuel buys a crossing for his crates: he loads the skiff, casts off a few seconds later and rows away, and leaves a stash on the landing behind him.</summary>
public sealed class FerryDockEncounter : EncounterBase
{
    /// <summary>Gets the seconds the skiff takes to load and cast off.</summary>
    public static readonly float LoadSeconds = 6f;

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.FerryDock;

    /// <inheritdoc />
    public override string Name => "Ferryman's landing";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Waterfront => 2.6f,
            District.Industrial => 1f,
            District.OldTown => 0.6f,
            _ => 0f,
        };

    /// <summary>Returns the stage of the landing: 0 skiff tied, 1 loaded and casting off, 2 skiff gone.</summary>
    public static int Stage(EncounterState state)
        => state.Done ? 2 : state.Has("paid") ? 1 : 0;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        int stage = Stage(state);
        List<EncounterFigure> figures = stage == 2 ? [] : [new("ferryman", LookOf(plan, 1), plan.Point("ferryman"), AnimClip.Idle, true)];
        return new([Painted(plan, "landing", EncounterPaint.FerryDock(plan.Seed, stage), 84)], figures);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("landing", 0, 0);
        plan.Put("left", -50, 0);
        plan.Put("right", 50, 0);
        plan.Put("ferryman", -30, 12);
        plan.Spot("ferryman", 6, 24, 16);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        switch (Stage(state))
        {
            case 0:
                return who.Has("fuel")
                    ? new EncounterAction("E  Hold to give the ferryman a can of fuel for his crossing", ActionIcon.Trade, "pay", 2f, "fuel", 1)
                    : new EncounterAction("The ferryman waits by a skiff. He needs a can of fuel to cross", ActionIcon.Talk);
            case 1:
                return new EncounterAction("The ferryman loads the skiff", ActionIcon.Use);
            default:
                return null;
        }
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (step != "pay" || Stage(state) != 0)
        {
            return false;
        }

        host.Flag(plan, "paid");
        host.Sound("pour", plan.Zone, plan.Point("landing"));
        host.Bark(plan.Zone, plan.Point("ferryman"), "That will do. Give me a moment to load her.");
        state.StartTimer("cast", LoadSeconds);
        return true;
    }

    /// <inheritdoc />
    protected override void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
        // A host that reloaded with the skiff loaded has lost the timer, so the loading starts again.
        if (Stage(state) == 1 && state.Timer("cast") < 0f)
        {
            state.StartTimer("cast", LoadSeconds);
        }
    }

    /// <inheritdoc />
    protected override void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
        if (timer != "cast" || Stage(state) != 1)
        {
            return;
        }

        host.Flag(plan, "done");
        host.PlaceStash(plan.Zone, plan.Point("landing") + new Vector2(0f, 18f), plan.Seed);
        host.Bark(plan.Zone, plan.Point("landing"), "Left you a crate on the planks. Mind the water.");
        host.Sound("skiffbump", plan.Zone, plan.Point("landing"));
    }
}
