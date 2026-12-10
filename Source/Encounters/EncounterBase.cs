namespace Markwardt.ZombieSurvival;

/// <summary>Shared plumbing of the encounter kinds: laying out and checking a plan, finding the spot a player stands at, and running host timers.</summary>
public abstract class EncounterBase : IEncounter
{
    /// <inheritdoc />
    public abstract EncounterKind Kind { get; }

    /// <inheritdoc />
    public abstract string Name { get; }

    /// <inheritdoc />
    public abstract float Weight(District district);

    /// <summary>Gets whether the encounter has vehicles, which stand on the road above the lane instead of the sidewalk.</summary>
    protected virtual bool OnRoad => false;

    /// <inheritdoc />
    public abstract EncounterPicture Draw(EncounterPlan plan, EncounterState state);

    /// <inheritdoc />
    public EncounterPlan? Plan(EncounterSite site, SeededRandom random)
    {
        for (int attempt = 0; attempt < 6; attempt++)
        {
            EncounterPlan plan = site.NewPlan(Kind, random, OnRoad);
            Layout(plan, random);
            if (site.Accepts(plan))
            {
                return plan;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public EncounterAction? Interact(EncounterPlan plan, EncounterState state, EncounterWho who)
    {
        foreach (EncounterSpot spot in plan.Spots)
        {
            if (spot.Reaches(who.Position) && ActionAt(plan, state, who, spot.Id) is { } action)
            {
                return action;
            }
        }

        return null;
    }

    /// <inheritdoc />
    public bool Act(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step)
        => Apply(host, plan, state, peer, step);

    /// <inheritdoc />
    public void Tick(IEncounterHost host, EncounterPlan plan, EncounterState state, float dt)
    {
        foreach (string timer in state.Advance(dt))
        {
            OnTimer(host, plan, state, timer);
        }

        Idle(host, plan, state);
    }

    /// <inheritdoc />
    public virtual void Animate(CanvasItem canvas, EncounterPlan plan, EncounterState state, double clock)
    {
    }

    /// <inheritdoc />
    public virtual float Hazard(EncounterPlan plan, EncounterState state, double clock, EncounterWho who)
        => 0f;

    /// <summary>Puts the pieces of the plan at offsets from its anchor and adds the spots.</summary>
    protected abstract void Layout(EncounterPlan plan, SeededRandom random);

    /// <summary>Returns what a player at a spot can do, or null.</summary>
    protected abstract EncounterAction? ActionAt(EncounterPlan plan, EncounterState state, EncounterWho who, string spot);

    /// <summary>Runs a step on the host; false refuses it.</summary>
    protected abstract bool Apply(IEncounterHost host, EncounterPlan plan, EncounterState state, int peer, string step);

    /// <summary>Runs when a host timer ends.</summary>
    protected virtual void OnTimer(IEncounterHost host, EncounterPlan plan, EncounterState state, string timer)
    {
    }

    /// <summary>Runs every host frame, after the timers.</summary>
    protected virtual void Idle(IEncounterHost host, EncounterPlan plan, EncounterState state)
    {
    }

    /// <summary>Returns a weight when every street prop the encounter stands on may stand in the district, and zero when one may not.</summary>
    protected static float WhenAllowed(District district, float weight, params string[] props)
        => props.All(p => StreetPropContext.Allows(p, district)) ? weight : 0f;

    /// <summary>Returns the random that rolls the rewards of an encounter, the same on every run.</summary>
    protected static SeededRandom Reward(EncounterPlan plan, int salt)
        => SeededRandom.From(plan.Seed, 961, salt);

    /// <summary>Returns the look of the person of an encounter.</summary>
    protected static SurvivorLook LookOf(EncounterPlan plan, int salt)
        => SurvivorLook.Random(SeededRandom.From(plan.Seed, 962, salt));

    /// <summary>Returns the lowercase name of an item for a prompt.</summary>
    protected static string NameOf(string item)
        => ItemCatalog.Get(item).Name.ToLowerInvariant();

    /// <summary>The name of an item as it is offered: a bandage, an energy bar, some canned beans.</summary>
    protected static string Some(string item)
        => SocialVisualRules.AskedFor(NameOf(item));

    /// <summary>A number of an item with its name: 2 bandages, 3 canned beans.</summary>
    protected static string Amount(string item, int count)
        => $"{count} {SocialVisualRules.Counted(NameOf(item), count)}";

    /// <summary>Starts a host timer that barks when it ends, once a player is near and none runs.</summary>
    protected static void ScheduleBark(IEncounterHost host, EncounterPlan plan, EncounterState state, string point, float radius, float seconds)
    {
        if (state.Timer("bark") < 0f && host.PlayerNear(plan.Zone, plan.Point(point), radius))
        {
            state.StartTimer("bark", seconds);
        }
    }

    /// <summary>Returns a prop piece at a named point.</summary>
    protected static EncounterSprite Prop(EncounterPlan plan, string point, string prop, bool flip = false, int shadow = 0)
        => new(point, plan.Point(point), prop, null, flip, shadow);

    /// <summary>Returns a piece painted for the encounter at a named point.</summary>
    protected static EncounterSprite Painted(EncounterPlan plan, string point, PixelCanvas canvas, int shadow = 0)
        => new(point, plan.Point(point), string.Empty, canvas, false, shadow);
}
