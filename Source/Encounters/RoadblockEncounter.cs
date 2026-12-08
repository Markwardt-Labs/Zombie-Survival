namespace Markwardt.ZombieSurvival;

/// <summary>A barricade of cars with a dead fuse box. A breaker crate nearby has to be thrown first, then the fuse box opens the barricade and a loot cache behind it.</summary>
public sealed class RoadblockEncounter : EncounterBase
{
    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.Roadblock;

    /// <inheritdoc />
    public override string Name => "Roadblock";

    /// <inheritdoc />
    protected override bool OnRoad => true;

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military or District.Industrial => 3f,
            District.Downtown or District.Midtown => 2f,
            District.Suburbs => 1.5f,
            District.Waterfront => 1f,
            _ => 0.4f,
        };

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        bool open = state.Has("open");
        List<EncounterSprite> sprites =
        [
            Prop(plan, "carA", "car_wreck", false, 70),
            Prop(plan, open ? "carBOpen" : "carB", plan.Seed % 2 == 0 ? "car_van" : "burned_car", true, 70),
            Prop(plan, "carC", "car_sedan", false, 70),
            Painted(plan, "fuse", EncounterPaint.FuseBox(state.Has("switch"), open), 14),
            Painted(plan, "switch", EncounterPaint.SwitchCrate(state.Has("switch")), 24),
        ];
        if (open)
        {
            sprites.Add(Prop(plan, "cache", "supply_crate", false, 30));
        }

        return new EncounterPicture(sprites, []);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        float side = random.Chance(0.5f) ? 1f : -1f;
        plan.Put("carA", -64, 2);
        plan.Put("carB", 0, 0);
        plan.Put("carBOpen", 0, -22);
        plan.Put("carC", 64, 3);
        plan.Put("fuse", 110, 5);
        plan.Put("cache", 0, -6);
        plan.Put("switch", side * random.Range(180f, 240f), 2);
        plan.Spot("fuse", 8, 26, 18);
        plan.Spot("switch", 8, 34, 18);
        plan.Spot("cache", 14, 34, 22);
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        switch (spot)
        {
            case "switch" when !state.Has("switch"):
                return new EncounterAction("E  Hold to throw the breaker", ActionIcon.Switch, "switch", 2.5f);
            case "fuse" when !state.Has("switch"):
                return new EncounterAction("The fuse box is dead: a breaker crate stands somewhere along this street", ActionIcon.Switch);
            case "fuse" when !state.Has("open"):
                return new EncounterAction("E  Hold to throw the fuse and open the road", ActionIcon.Switch, "open", 2f);
            case "cache" when state.Has("open") && !state.Done:
                return new EncounterAction("E  Hold to open the cache behind the cars", ActionIcon.Search, "loot", 3f);
            default:
                return null;
        }
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        switch (step)
        {
            case "switch" when !state.Has("switch"):
                host.Flag(plan, "switch");
                host.Sound("click", plan.Zone, plan.Point("switch"));
                host.Sound("click", plan.Zone, plan.Point("fuse"));
                return true;
            case "open" when state.Has("switch") && !state.Has("open"):
                host.Flag(plan, "open");
                host.Sound("crash", plan.Zone, plan.Point("carB"));
                return true;
            case "loot" when state.Has("open") && !state.Done:
                host.Flag(plan, "done");
                host.Give(peer, EncounterLoot.Rich(plan.District, Reward(plan, 2), 7));
                host.Sound("pickup", plan.Zone, plan.Point("cache"));
                return true;
            default:
                return false;
        }
    }
}
