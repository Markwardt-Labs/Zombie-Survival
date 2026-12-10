namespace Markwardt.ZombieSurvival;

/// <summary>A test over a <see cref="DialogueContext"/> that decides whether a line is said or a choice is shown or can be taken.</summary>
public delegate bool DialogueCondition(DialogueContext context);

/// <summary>Short ways to write the conditions of a dialogue. Every one is a pure function of the context.</summary>
public static class Req
{
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<DialogueCondition, Limit> limits = [];

    /// <summary>Holds when nothing is asked.</summary>
    public static DialogueCondition Always { get; } = _ => true;

    /// <summary>Holds when the condition does not.</summary>
    public static DialogueCondition Not(DialogueCondition condition)
        => c => !condition(c);

    /// <summary>Holds when every condition holds.</summary>
    public static DialogueCondition All(params DialogueCondition[] conditions)
    {
        DialogueCondition all = c => conditions.All(t => t(c));
        if (conditions.Select(t => LimitOf(t)).FirstOrDefault(l => l != null) is { } limit)
        {
            limits.Add(all, limit);
        }

        return all;
    }

    /// <summary>Holds when any condition holds.</summary>
    public static DialogueCondition Any(params DialogueCondition[] conditions)
        => c => conditions.Any(t => t(c));

    /// <summary>Holds when the speaker has a tone.</summary>
    public static DialogueCondition Tone(DialogueTone tone)
        => c => c.Speaker.Tone == tone;

    /// <summary>Holds when the speaker has one of the trades.</summary>
    public static DialogueCondition Trade(params SurvivorTrade[] trades)
        => c => c.Speaker.Kind is not (DialogueKind.Trader or DialogueKind.Place) && trades.Contains(c.Speaker.Trade);

    /// <summary>Holds when the talk happens in a district.</summary>
    public static DialogueCondition InDistrict(params District[] districts)
        => c => districts.Contains(c.District);

    /// <summary>Holds when a flag of this speaker was set; {id} in the name stands for the speaker.</summary>
    public static DialogueCondition SpeakerFlag(string flag)
        => c => c.Flags.Contains(flag.Replace("{id}", c.Speaker.Id.ToString(System.Globalization.CultureInfo.InvariantCulture), StringComparison.Ordinal));

    /// <summary>Holds when the speaker has a personal story.</summary>
    public static DialogueCondition HasStory { get; } = c => c.Story != null;

    /// <summary>Holds when the speaker's story is the one with an id.</summary>
    public static DialogueCondition Story(string id)
        => c => c.Story?.Id == id;

    /// <summary>Holds when the favour of the speaker's story was done.</summary>
    public static DialogueCondition StoryDone { get; } = c => c.Flags.Contains(SurvivorStory.DoneFlag(c.Speaker.Id));

    /// <summary>Holds when the speaker is a specialist of a kind.</summary>
    public static DialogueCondition Specialist(Specialist kind)
        => c => c.Speaker.Specialist == kind;

    /// <summary>Holds when the speaker is a specialist.</summary>
    public static DialogueCondition IsSpecialist { get; } = c => c.Speaker.Specialist != null;

    /// <summary>Holds when the players never talked to the speaker before.</summary>
    public static DialogueCondition FirstMeeting { get; } = c => !c.Met;

    /// <summary>Holds when the players talked to the speaker before.</summary>
    public static DialogueCondition Met { get; } = c => c.Met;

    /// <summary>Holds when the players talked to the speaker at least a number of times before.</summary>
    public static DialogueCondition Visits(int count)
        => c => c.Visits >= count;

    /// <summary>Holds when the speaker trusts the players at least this much.</summary>
    public static DialogueCondition Trust(int level)
        => c => c.Trust >= level;

    /// <summary>Holds when the bag holds at least a number of an item.</summary>
    public static DialogueCondition Has(string item, int count = 1)
        => c => c.Count(item) >= count;

    /// <summary>Holds when the bag holds at least a number of any of the items.</summary>
    public static DialogueCondition HasAny(params string[] items)
        => c => items.Any(i => c.Count(i) > 0);

    /// <summary>Holds when the bag holds everything the speaker asks for to join.</summary>
    public static DialogueCondition CanAfford { get; } = c => c.CanAfford;

    /// <summary>Holds when the speaker asks for something to join.</summary>
    public static DialogueCondition AsksFor { get; } = c => c.Speaker.Cost.Count > 0;

    /// <summary>Holds when a skill of the player is at a level.</summary>
    public static DialogueCondition Skill(SkillKind kind, int level)
        => c => c.Level(kind) >= level;

    /// <summary>Holds when the standing of the players is at least a tier.</summary>
    public static DialogueCondition StandingAtLeast(StandingTier tier)
        => c => c.Standing.Tier >= tier;

    /// <summary>Holds when the players have done a deed the people know of: deed.elite, deed.raid, deed.outpost or deed.base.</summary>
    public static DialogueCondition Deed(string flag)
        => c => c.Flags.Contains(flag);

    /// <summary>Holds when the contract reputation level is at least this.</summary>
    public static DialogueCondition Reputation(int level)
        => c => c.Reputation >= level;

    /// <summary>Holds when a flag was set in an earlier talk.</summary>
    public static DialogueCondition Flag(string flag)
        => c => c.Flags.Contains(flag);

    /// <summary>Holds when the player has found something out.</summary>
    public static DialogueCondition Discovered(DiscoveryFlag flag)
        => c => c.Discovered.Contains(flag) || c.Discovered.Contains(DiscoveryFlag.Everything);

    /// <summary>Holds when a hint is not in the journal yet.</summary>
    public static DialogueCondition HintNew(string id)
        => c => !c.HintsShown.Contains(id);

    /// <summary>Holds when a rumour has a place now and was not heard.</summary>
    public static DialogueCondition CanTell(string rumor)
        => c => c.CanTell(rumor);

    /// <summary>Holds when a rumour was heard.</summary>
    public static DialogueCondition Heard(string rumor)
        => c => c.Heard.Contains(rumor);

    /// <summary>Holds at night.</summary>
    public static DialogueCondition Night { get; } = c => c.IsNight;

    /// <summary>Holds by day.</summary>
    public static DialogueCondition DayTime { get; } = c => !c.IsNight;

    /// <summary>Holds from a day on.</summary>
    public static DialogueCondition FromDay(int day)
        => c => c.Day >= day;

    /// <summary>Holds when a base was chosen.</summary>
    public static DialogueCondition BaseSet { get; } = c => c.BaseSet;

    /// <summary>Holds when the zombie group reached is at least this one.</summary>
    public static DialogueCondition Group(int group)
        => c => c.Groups >= group;

    /// <summary>Holds when the beacon is in a phase.</summary>
    public static DialogueCondition Beacon(BeaconPhase phase)
        => c => c.Beacon == phase;

    /// <summary>Holds when at least this many outposts are held.</summary>
    public static DialogueCondition Outposts(int count)
        => c => c.Outposts >= count;

    /// <summary>Holds when the party has at least this many members.</summary>
    public static DialogueCondition Party(int count)
        => c => c.PartySize >= count;

    /// <summary>Holds when the player is under half health.</summary>
    public static DialogueCondition Hurt { get; } = c => c.HealthFraction < 0.5f;

    /// <summary>Holds when a living zombie is in the zone.</summary>
    public static DialogueCondition ZombiesNear { get; } = c => c.ZombiesNear > 0;

    /// <summary>Holds when the waiting survivor is stopped by a reason.</summary>
    public static DialogueCondition Blocked(DialogueBlock block)
        => c => c.Block == block;

    /// <summary>Holds when a role can be given to the speaker now.</summary>
    public static DialogueCondition RoleOpen(SurvivorRole role)
        => c => c.OpenRoles.Contains(role);

    /// <summary>Holds when the speaker has this role.</summary>
    public static DialogueCondition HasRole(SurvivorRole role)
        => c => c.Role == role;

    /// <summary>Holds when the speaker missed a meal.</summary>
    public static DialogueCondition Hungry { get; } = c => c.Missed > 0;

    /// <summary>Holds when the base storage holds food.</summary>
    public static DialogueCondition FoodInStash { get; } = c => c.StashFood > 0;

    /// <summary>Holds when the speaker has a request open.</summary>
    public static DialogueCondition HasRequest { get; } = c => c.HasRequest;

    /// <summary>Holds when the speaker can be asked for a request.</summary>
    public static DialogueCondition CanAskRequest { get; } = c => c.CanAskRequest;

    /// <summary>Holds when a trader stands in a street.</summary>
    public static DialogueCondition TraderHere { get; } = c => c.TraderHere;

    /// <summary>Holds when the local party holds its ground.</summary>
    public static DialogueCondition PartyHolding { get; } = c => c.PartyHolding;

    /// <summary>Holds when any rumour the speaker trusts the players enough to tell can be told: a rumour key and the trust it needs for each.</summary>
    public static DialogueCondition AnyRumor(params (string Key, int Trust)[] rumors)
        => c => rumors.Any(r => c.Trust >= r.Trust && c.CanTell(r.Key));

    /// <summary>Holds when the bag holds at least the count of every item listed.</summary>
    public static DialogueCondition HasAll(params (string Item, int Count)[] items)
        => c => items.All(i => c.Count(i.Item) >= i.Count);

    /// <summary>Holds when a limited service of the speaker was used fewer than a limit of times today.</summary>
    public static DialogueCondition Left(string service, int limit)
    {
        DialogueCondition left = c => c.UsedToday(service) < limit;
        limits.Add(left, new Limit(service, limit));
        return left;
    }

    /// <summary>Returns the daily limit a condition built with <see cref="Left"/> (alone or inside <see cref="All"/>) checks, so a panel can show the uses of a day as pips, or null when it has none.</summary>
    public static Limit? LimitOf(DialogueCondition? condition)
        => condition != null && limits.TryGetValue(condition, out Limit? limit) ? limit : null;

    /// <summary>Holds when the speaker's service is open: the day, the contract reputation and the trust a location asks for are reached.</summary>
    public static DialogueCondition Open(SpecialRule rule)
        => c => c.Day >= rule.FromDay && c.Reputation >= rule.Reputation && c.Trust >= rule.Trust;

    /// <summary>Holds when the trust of the speaker is at the level of friends, where prices drop and better services open.</summary>
    public static DialogueCondition Friend { get; } = c => c.Trust >= PlaceRules.FriendTrust;

    /// <summary>Holds when the player is sick.</summary>
    public static DialogueCondition Sick { get; } = c => c.Sick;

    /// <summary>Holds when the player is below full health.</summary>
    public static DialogueCondition Wounded { get; } = c => c.HealthFraction < 0.95f;

    /// <summary>Holds when the player holds a weapon.</summary>
    public static DialogueCondition HoldsWeapon { get; } = c => c.Held is { } held && held.Def.IsWeapon;

    /// <summary>Holds when the held weapon is worn, at least a share of its condition lost.</summary>
    public static DialogueCondition WeaponWorn(float share)
        => c => c.Held is { } held && held.Def.IsWeapon && PlaceRules.Wear(held.Durability, ModRules.MaxDurability(held)) >= share;

    /// <summary>Holds when the worn armor is worn, at least a share of its condition lost.</summary>
    public static DialogueCondition ArmorWorn(float share)
        => c => c.ArmorWorn > 0 && c.ArmorWear >= share;

    /// <summary>Holds when a mod could be fitted to the held weapon, whatever the materials in the bag: it is a weapon that takes this kind of mod and has room.</summary>
    public static DialogueCondition ModFits(string mod)
        => c => ModRules.Find(mod) is { } found && ModRules.Blocker(c.Held, found, _ => true, _ => int.MaxValue) == null;

    /// <summary>Holds when the mod can be fitted now and the bag holds its materials and an extra fee.</summary>
    public static DialogueCondition CanFit(string mod, params (string Item, int Count)[] fee)
        => c => ModRules.Find(mod) is { } found && ModRules.Blocker(c.Held, found, _ => true, c.Count) == null && fee.All(f => c.Count(f.Item) >= f.Count);

    /// <summary>Holds when a dog walks with the player.</summary>
    public static DialogueCondition HasDog { get; } = c => c.HasDog;

    /// <summary>Holds when that dog is hurt or hungry.</summary>
    public static DialogueCondition DogNeedsCare { get; } = c => c.DogNeedsCare;

    /// <summary>Holds when the player carries a buff from a place.</summary>
    public static DialogueCondition Buffed { get; } = c => c.Buffed;

    /// <summary>Holds when the latest wager of the speaker today was won: the dice are fixed by the world, the person, the day and the number of wagers before it.</summary>
    public static DialogueCondition WagerWon { get; } = c => PlaceRules.WagerWon(c.Seed, c.Speaker.Id, c.Day, Math.Max(0, c.UsedToday("wager") - 1));
}

/// <summary>A limited service and how many times a day it can be used.</summary>
/// <param name="Service">The key the uses are counted under.</param>
/// <param name="PerDay">The most uses a day.</param>
public sealed record Limit(string Service, int PerDay);
