namespace Markwardt.ZombieSurvival;

/// <summary>Something about the base, besides a prop, that a person who lives there can see and speak of.</summary>
public enum RemarkTopic
{
    /// <summary>The stash is nearly empty.</summary>
    BareStash,

    /// <summary>The stash is well filled.</summary>
    FullStash,

    /// <summary>A dog is near.</summary>
    Dog,

    /// <summary>A small animal friend is near.</summary>
    Pet,

    /// <summary>The group has lost somebody.</summary>
    Fallen,

    /// <summary>Medals hang in the case.</summary>
    Medals,

    /// <summary>People have started to come home.</summary>
    Homecoming,

    /// <summary>It is raining and the barrels fill.</summary>
    Rain,
}

/// <summary>What the people of the base say about the things around them. A line is only said by somebody who stands by the thing, and they look at it as they say it.</summary>
public static class BaseRemarks
{
    /// <summary>How near sideways a thing must be to be spoken of.</summary>
    public static readonly float Reach = 190f;

    /// <summary>How near up and down a thing must be to be spoken of.</summary>
    public static readonly float Depth = 230f;

    /// <summary>The longest line, so a bubble reads at a glance.</summary>
    public static readonly int LongestLine = 44;

    private static readonly Dictionary<BaseProp, string[]> props = new()
    {
        [BaseProp.Stash] = ["Count it twice before you take it.", "Somebody put the tins label out. Bless.", "Who keeps stacking boxes on the beans?"],
        [BaseProp.Workbench] = ["That vise has more grip than me.", "Somebody left the file out again.", "Sawdust in everything. Good sign."],
        [BaseProp.ToolWall] = ["Every tool back on its own nail.", "The small wrench is missing. Again.", "I drew the outlines so nobody can fib."],
        [BaseProp.Bunk] = ["That bunk squeaks. I know whose it is.", "Fresh straw. Nearly a hotel.", "I could lie down for a week."],
        [BaseProp.Stove] = ["Keep the lid on, it spits.", "Warmest spot in the house. Mine.", "Who scraped the bottom of the pot?"],
        [BaseProp.Forge] = ["Mind the coals, they bite.", "You can hear that hammer on the street.", "Good heat today."],
        [BaseProp.LabBench] = ["Do not touch the green one.", "It bubbles. I am told that is correct.", "Smells like a swimming pool."],
        [BaseProp.RadioSet] = ["Static again. Or somebody breathing.", "I heard a voice at four. I think.", "Do not turn that knob. I just found it."],
        [BaseProp.Planters] = ["Look at that. Actual green.", "Water them low, not on the leaves.", "The third one is sulking."],
        [BaseProp.PotatoBed] = ["Potatoes do not care about the dead.", "A few more weeks in that bed."],
        [BaseProp.FarmField] = ["That is a real field. Our field.", "Crows have been at the far row."],
        [BaseProp.Greenhouse] = ["Warm as June in there.", "Tomatoes. I could cry."],
        [BaseProp.HenHouse] = ["The brown one lays. The rest supervise.", "Shut that latch or we chase hens."],
        [BaseProp.Apiary] = ["Slow hands near the bees.", "They are loud today. Good."],
        [BaseProp.RainBarrel] = ["Boil it first. I mean it.", "Half full. I choose half full."],
        [BaseProp.Purifier] = ["Drip, drip. That is the sound of living.", "Change the cloth before it turns brown."],
        [BaseProp.Generator] = ["Kick it once if it coughs.", "Smells of fuel. Open something.", "That hum is the best sound we own."],
        [BaseProp.FuelStore] = ["No smoking within ten steps of those cans.", "I check the caps every morning."],
        [BaseProp.Turret] = ["That thing gives me the creeps.", "I oiled the swivel. You are welcome."],
        [BaseProp.TrainingDummy] = ["Poor dummy. Lost an ear this week.", "Hit it like you mean it."],
        [BaseProp.Armory] = ["Sizes in their own tins, please.", "Count the rounds, then count again."],
        [BaseProp.ArmorStand] = ["That vest stopped something once.", "Dry it or it grows things."],
        [BaseProp.Memorial] = ["I still set out the cup.", "Say the names. Do not skip one."],
        [BaseProp.FeastTable] = ["Sit anywhere. Not there.", "A long table. We filled it once."],
        [BaseProp.SaltBox] = ["Salted things at the back.", "Mice have been counting too."],
        [BaseProp.ColdLarder] = ["Shut it quick, the cold gets out."],
        [BaseProp.Loom] = ["Mind the threads, I just set them."],
        [BaseProp.Hearth] = ["Feet up, boots off.", "Bank it before you sleep."],
        [BaseProp.TallyWall] = ["Another stroke on the slate.", "Whoever draws those, draw them straight."],
        [BaseProp.PinBoard] = ["Who pinned up the recipe for eel?", "That note is older than my boots."],
        [BaseProp.Vehicle] = ["She starts if you ask nicely.", "Check the tyres before anyone drives."],
        [BaseProp.BoatStand] = ["Bail her before you trust her."],
        [BaseProp.HandcarCradle] = ["Grease the axle, it screams."],
        [BaseProp.Kennel] = ["Clean straw for somebody good."],
        [BaseProp.Watchtower] = ["You can see the river from up there.", "Cold up top. Take the blanket."],
        [BaseProp.Palisade] = ["Mind your sleeves on those spikes."],
        [BaseProp.ElectricFence] = ["Never. Touch. The. Wire."],
        [BaseProp.SentryBell] = ["Ring it twice and I come running."],
        [BaseProp.Mast] = ["Higher than the church, nearly."],
        [BaseProp.SirenPole] = ["I hope we never hear that thing."],
        [BaseProp.Cot] = ["Clean sheet on the sick cot.", "Hope nobody needs that tonight."],
        [BaseProp.DryingRack] = ["Turn them or they go black.", "Smells like a good winter."],
        [BaseProp.BakeOven] = ["Bread. Do not open it early."],
        [BaseProp.TradeBoard] = ["Someone wants soap. Do not we all."],
        [BaseProp.MarketStall] = ["Fair prices, short temper."],
        [BaseProp.Scarecrow] = ["He keeps better watch than Monday did."],
        [BaseProp.DogBowl] = ["That bowl is licked silver."],
        [BaseProp.BootRow] = ["Whose boots are these? Move them."],
        [BaseProp.WashTub] = ["Your socks. Your turn at the tub."],
        [BaseProp.ScoutMap] = ["That red thread goes where, exactly?"],
        [BaseProp.DoseRack] = ["Labels face out. Every one."],
        [BaseProp.ChargeShelf] = ["I walk wide around that shelf."],
        [BaseProp.PinMap] = ["Red pins for trouble. Too many red pins.", "Somebody moved the river again."],
        [BaseProp.MedCabinet] = ["Keep that cabinet shut. Dust.", "Two rolls of gauze left. Maybe three."],
        [BaseProp.PotRail] = ["Hang it back where you found it."],
        [BaseProp.Bedroll] = ["Shake that bedroll out first."],
        [BaseProp.MopBucket] = ["Floor is wet. Walk round."],
        [BaseProp.WaterJugs] = ["Fill it if you empty it."],
        [BaseProp.WoodStack] = ["Split side up, it dries faster."],
        [BaseProp.CoalBin] = ["Black hands again. Lovely."],
        [BaseProp.Wheelbarrow] = ["One wheel, one squeak, all mine."],
        [BaseProp.RosterBoard] = ["Who put me on nights twice?"],
        [BaseProp.AmmoTins] = ["Those tins stay shut and dry."],
        [BaseProp.Whetstone] = ["Edge like that, mind your thumb."],
        [BaseProp.TrapBench] = ["Springs everywhere. Do not touch."],
        [BaseProp.HerbLoft] = ["Smells like a summer up there."],
        [BaseProp.MedalCase] = ["Look at that lot. Who earned the red one?", "Polish them. Somebody earned them.", "I want one for peeling potatoes."],
    };

    private static readonly Dictionary<RemarkTopic, string[]> topics = new()
    {
        [RemarkTopic.BareStash] = ["The shelves are showing wood.", "We are down to the crumbs.", "Somebody needs to go out. Today."],
        [RemarkTopic.FullStash] = ["Never seen the shelves this full.", "We could feed a street off that.", "Careful, the top box is leaning."],
        [RemarkTopic.Dog] = ["Who is a good watchman?", "He knows where the food is.", "Do not give it the whole tin."],
        [RemarkTopic.Pet] = ["That one thinks it owns the place.", "Look, it followed me again.", "Small thing. Big opinions."],
        [RemarkTopic.Fallen] = ["I keep looking for them at supper.", "Their cup is still on the shelf."],
        [RemarkTopic.Medals] = ["We have done a thing or two."],
        [RemarkTopic.Homecoming] = ["There is smoke from the house across.", "I heard a child laughing out there.", "Somebody asked to borrow our broom."],
        [RemarkTopic.Rain] = ["Listen, the barrels are filling.", "Get the washing in!"],
    };

    /// <summary>Returns what may be said about a thing of the base, none where there is nothing to say.</summary>
    public static IReadOnlyList<string> About(BaseProp prop)
        => props.GetValueOrDefault(prop) ?? [];

    /// <summary>Returns what may be said about something else a resident can see.</summary>
    public static IReadOnlyList<string> About(RemarkTopic topic)
        => topics[topic];

    /// <summary>Returns whether a thing is near enough to be spoken of by someone standing at a spot.</summary>
    public static bool Near(Vector2 from, Vector2 thing)
        => Math.Abs(from.X - thing.X) <= Reach && Math.Abs(from.Y - thing.Y) <= Depth;
}
