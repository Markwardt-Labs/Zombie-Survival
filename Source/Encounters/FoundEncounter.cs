namespace Markwardt.ZombieSurvival;

/// <summary>A street find built from data: one or two existing street props, a held action (optionally needing a tool in the bag) and a few stacks of loot. The fifth round kinds (a forge cart, a seamstress's trunk, a kids' fort, a dead drop, a fisherman's bucket and a herbalist's cart) are all instances of it.</summary>
public sealed partial class FoundEncounter : OneShotEncounter
{
    private readonly string name;

    private readonly string prop;

    private readonly string extra;

    private readonly int shadow;

    private readonly Func<District, float> weight;

    private readonly string label;

    private readonly float seconds;

    private readonly string[] tools;

    private readonly Func<EncounterPlan, SeededRandom, List<(string Id, int Count)>> loot;

    private readonly string sound;

    private FoundNight? night;

    private float scale = 1f;

    /// <summary>Creates the rules of one find.</summary>
    /// <param name="kind">The kind id.</param>
    /// <param name="name">The name shown in lists.</param>
    /// <param name="prop">The street prop of the main piece.</param>
    /// <param name="extra">The street prop of the second piece, left standing after the find is done is not drawn.</param>
    /// <param name="shadow">The width of the shadow under the main piece.</param>
    /// <param name="weight">How often the kind turns up in a district.</param>
    /// <param name="label">The prompt, for example "Hold to search the cart".</param>
    /// <param name="seconds">How long the hold takes.</param>
    /// <param name="tools">Items of which any one in the bag is needed, or empty for none.</param>
    /// <param name="loot">What a find gives.</param>
    /// <param name="sound">The sound played when it opens.</param>
    public FoundEncounter(EncounterKind kind, string name, string prop, string extra, int shadow, Func<District, float> weight, string label, float seconds, string[] tools, Func<EncounterPlan, SeededRandom, List<(string Id, int Count)>> loot, string sound = "pickup")
    {
        Kind = kind;
        this.name = name;
        this.prop = prop;
        this.extra = extra;
        this.shadow = shadow;
        this.weight = weight;
        this.label = label;
        this.seconds = seconds;
        this.tools = tools;
        this.loot = loot;
        this.sound = sound;
    }

    /// <inheritdoc />
    public override EncounterKind Kind { get; }

    /// <inheritdoc />
    public override string Name => name;

    /// <inheritdoc />
    protected override string Focus => "main";

    /// <inheritdoc />
    public override float Weight(District district)
        => StreetPropContext.Allows(prop, district) && StreetPropContext.Allows(extra, district) ? weight(district) * scale : 0f;

    /// <inheritdoc />
    public override EncounterPicture Draw(EncounterPlan plan, EncounterState state)
    {
        List<EncounterSprite> sprites = [Prop(plan, "main", prop, plan.Seed % 2 == 0, shadow)];
        if (!state.Done)
        {
            sprites.Add(Prop(plan, "side", extra, plan.Seed % 3 == 0, 12));
        }

        FindCircumstance circumstance = FindCircumstances.Of(plan);
        if (circumstance != FindCircumstance.Plain)
        {
            // In front of the main piece and to the side away from the other, where it is walked past.
            Vector2 at = plan.Point("main") + new Vector2(-(shadow / 2f) - 14f, 7f);
            sprites.Add(new EncounterSprite("clue", at.Round(), string.Empty, EncounterPaint.Clue(circumstance, plan.Seed, state.Done), false, 0));
        }

        return new([.. sprites], []);
    }

    /// <inheritdoc />
    protected override void Layout(EncounterPlan plan, SeededRandom random)
    {
        plan.Put("main", 0, 0);
        plan.Put("side", 36, 6);
        plan.Spot("main", 24, 54, 20);
    }

    /// <inheritdoc />
    protected override EncounterAction? Offer(EncounterPlan plan, EncounterWho who)
        => tools.Length == 0 || tools.Any(t => who.Count(t) > 0)
            ? (night != null && who.Night ? new($"E  {label} ({night.Warning})", ActionIcon.Search, "take", seconds + night.ExtraSeconds) : new($"E  {label}", ActionIcon.Search, "take", seconds))
            : new($"{Name}. It is shut tight and needs something to open it with", ActionIcon.Use);

    /// <inheritdoc />
    protected override void Complete(IEncounterHost host, EncounterPlan plan, int peer, string step)
    {
        SeededRandom random = Reward(plan, 1);
        List<(string Id, int Count)> found = loot(plan, random);
        bool dark = night != null && host.Night;
        if (dark)
        {
            found.Add(night!.Bonus);
        }

        if (FindCircumstances.Extra(plan) is { } left)
        {
            found.Add(left);
        }

        host.Give(peer, found);
        host.Sound(sound, plan.Zone, plan.Anchor);
        int dead = (dark ? night!.Zombies + (host.Group >= 4 ? 1 : 0) : 0) + (FindCircumstances.Of(plan) == FindCircumstance.Struggle ? 1 : 0);
        if (dead > 0)
        {
            host.SpawnZombies(plan.Zone, plan.Anchor, dead, 200f, 320f);
        }
    }

    /// <summary>Returns every item any find can give, found by rolling each find over all districts and a few dozen seeds, including the night bonus.</summary>
    public static IEnumerable<string> AllLootItems()
    {
        HashSet<string> items = [];
        foreach (FoundEncounter find in EncounterRegistry.All.OfType<FoundEncounter>())
        {
            foreach (District district in Enum.GetValues<District>())
            {
                for (int seed = 0; seed < 40; seed++)
                {
                    EncounterPlan plan = new() { Key = "audit", Kind = find.Kind, Zone = 1, Index = 0, District = district, Anchor = Vector2.Zero, Seed = seed };
                    items.UnionWith(find.loot(plan, new SeededRandom(seed)).Select(l => l.Id));
                }
            }

            if (find.night != null)
            {
                items.Add(find.night.Bonus.Id);
            }
        }

        return items;
    }

    /// <summary>Returns the six kinds of the fifth round.</summary>
    public static IEnumerable<FoundEncounter> Fifth()
    {
        yield return new FoundEncounter(EncounterKind.ForgeCart, "Smith's cart", "crate_pile", "fire_barrel", 36, d => d switch { District.Industrial or District.OldTown => 2.2f, District.Midtown or District.Military => 1f, _ => 0.4f }, "Hold to go through the smith's cart", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("scrap", random.Int(3, 7)), ("tape", random.Int(1, 3))];
            found.Add(random.Chance(0.3f) ? ("billhook", 1) : ("nails", random.Int(3, 7)));
            return found;
        });
        yield return new FoundEncounter(EncounterKind.SeamstressTrunk, "Seamstress's trunk", "suitcase_st", "flower_pots", 24, d => d switch { District.OldTown or District.Midtown => 2f, District.Suburbs or District.Downtown => 1.2f, _ => 0.4f }, "Hold to open the sewing trunk", 2f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("cloth", random.Int(3, 7)), ("leather", random.Int(1, 3)), ("rope", random.Int(1, 3))];
            if (random.Chance(0.35f))
            {
                found.Add(("sewingkit", 1));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.KidsFort, "Kids' fort", "tent_dome", "crate_pile", 30, d => d switch { District.Suburbs => 2.4f, District.Midtown => 1f, _ => 0f }, "Hold to crawl in and look", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("slingstone", random.Int(6, 13)), ("bar", random.Int(1, 3)), ("firecracker", random.Int(0, 2) + 1)];
            if (random.Chance(0.3f))
            {
                found.Add(("slingshot", 1));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.DeadDrop, "Dead drop", "toolbox_st", "barricade_sandbags", 20, d => d switch { District.Downtown or District.Military => 1.8f, District.Midtown or District.OldTown => 1f, _ => 0.4f }, "Hold to pick the lock on the box", 3f, ["lockpick", "crowbar", "halligan", "tireiron"], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("mapfragment", 1), EncounterLoot.Flavor(plan.District, random)];
            if (random.Chance(0.5f))
            {
                found.Add(("battery", random.Int(1, 3)));
            }

            return found;
        }, "click");
        yield return new FoundEncounter(EncounterKind.FishermansBucket, "Fisherman's bucket", "lobster_traps", "crate_pile", 40, d => d switch { District.Waterfront => 2.6f, District.Industrial => 0.8f, _ => 0.2f }, "Hold to look through the bucket and nets", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("rope", random.Int(2, 5)), ("tuna", random.Int(1, 3))];
            if (random.Chance(0.35f))
            {
                found.Add(("castnet", 1));
            }

            return found;
        });
        yield return new FoundEncounter(EncounterKind.HerbalistCart, "Herbalist's cart", "awning_table", "flower_pots", 36, d => d switch { District.OldTown or District.Suburbs => 2f, District.Medical => 1.4f, _ => 0.5f }, "Hold to search the herbalist's cart", 2.5f, [], (plan, random) =>
        {
            List<(string Id, int Count)> found = [("herbs", random.Int(2, 5)), ("tea", random.Int(1, 3))];
            found.Add(random.Chance(0.5f) ? ("herbalsalve", 1) : ("antiseptic", random.Int(1, 3)));
            return found;
        });
    }
}
