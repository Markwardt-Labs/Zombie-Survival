namespace Markwardt.ZombieSurvival;

/// <summary>A locked drop crate with three big buttons on stands and a stenciled plate that shows the order to press them in. A wrong button sets off the crate's alarm and draws a straggler; the right order lights the lamps one by one until the lid can be lifted.</summary>
public sealed class KeypadDropEncounter : EncounterBase
{
    private static readonly string[] colors = ["red", "green", "blue"];

    /// <inheritdoc />
    public override EncounterKind Kind => EncounterKind.KeypadDrop;

    /// <inheritdoc />
    public override string Name => "Keypad drop";

    /// <inheritdoc />
    public override float Weight(District district)
        => district switch
        {
            District.Military => 2.4f,
            District.Industrial => 1.2f,
            District.Downtown => 1f,
            District.Waterfront or District.Medical => 0.8f,
            _ => 0.3f,
        };

    /// <summary>Returns the order the three buttons must be pressed in, as the indexes of red, green and blue.</summary>
    public static IReadOnlyList<int> Order(EncounterPlan plan)
    {
        List<int> order = [0, 1, 2];
        SeededRandom.From(plan.Seed, 964, 1).Shuffle(order);
        return order;
    }

    /// <summary>Returns how many buttons were pressed in the right order so far.</summary>
    public static int Steps(EncounterState state)
        => (state.Has("k1") ? 1 : 0) + (state.Has("k2") ? 1 : 0) + (state.Has("k3") ? 1 : 0);

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        IReadOnlyList<int> order = Order(plan);
        int steps = Steps(state);
        List<EncounterSprite> sprites = [Painted(plan, "plate", EncounterPaint.KeypadPlate(order)), Painted(plan, "crate", EncounterPaint.KeypadCrate(steps, state.Done), 42)];
        for (int i = 0; i < colors.Length; i++)
        {
            bool lit = state.Done || order.Take(steps).Contains(i);
            sprites.Add(Painted(plan, colors[i], EncounterPaint.KeypadButton(i, lit)));
        }

        return new EncounterPicture(sprites, []);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("plate", -58, 6);
        plan.Put("crate", 0, 0);
        plan.Put("red", 44, 12);
        plan.Put("green", 72, 12);
        plan.Put("blue", 100, 12);
        plan.Spot("crate", 14, 30, 16);
        foreach (string color in colors)
        {
            plan.Spot(color, 8, 12, 16);
        }
    }

    /// <inheritdoc />
    protected override EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot)
    {
        if (state.Done)
        {
            return null;
        }

        int steps = Steps(state);
        if (spot == "crate")
        {
            return steps >= 3 ? new EncounterAction("E  Hold to lift the lid of the drop crate", ActionIcon.Search, "open", 2.5f) : new EncounterAction("A locked drop crate. The plate beside it shows three colors in order", ActionIcon.Use);
        }

        int index = Array.IndexOf(colors, spot);
        return index >= 0 && steps < 3 ? new EncounterAction($"E  Press the {spot} button", ActionIcon.Use, spot, 0.5f) : null;
    }

    /// <inheritdoc />
    protected override bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
    {
        if (state.Done)
        {
            return false;
        }

        int steps = Steps(state);
        if (step == "open")
        {
            if (steps < 3)
            {
                return false;
            }

            host.Flag(plan, "done");
            SeededRandom random = Reward(plan, 1);
            List<(string Id, int Count)> loot = EncounterLoot.Rich(plan.District, random, 1);
            if (plan.District == District.Military)
            {
                loot.Add(EncounterLoot.Ammo(host.Group, random));
            }

            host.Give(peer, loot);
            host.Sound("unlock", plan.Zone, plan.Point("crate"));
            return true;
        }

        int index = Array.IndexOf(colors, step);
        if (index < 0 || steps >= 3)
        {
            return false;
        }

        if (Order(plan)[steps] == index)
        {
            host.Flag(plan, $"k{steps + 1}");
            host.Sound("click", plan.Zone, plan.Point(step));
            return true;
        }

        host.Sound("alarmbell", plan.Zone, plan.Point("crate"));
        host.SpawnZombies(plan.Zone, plan.Point("crate"), 1, 200f, 320f);
        return true;
    }
}
