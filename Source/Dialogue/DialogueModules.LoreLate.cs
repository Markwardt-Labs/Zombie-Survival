namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the sixth page of lore: the three new dead, honey, boots, the mill, tin, flares, horns, sirens, floodlights, the garrison, the radio network, the farm and the medic's bag.</summary>
    internal static readonly string[] LateTopics = ["lurkers", "rotters", "maulers", "honey", "boots", "oats", "tin", "flares", "horns", "sirens", "floodlights", "garrison", "network", "farmland", "medbag"];

    /// <summary>Adds the sixth page of lore topics. Each waits for something the speaker could see: an item in your bag, a kind of the dead met, a place visited or the state of the base.</summary>
    internal static void AddLoreLate(DialogueBuilder b)
    {
        b.Node("lore.late")
            .Voice(
                "Still here? Then pick one more.",
                "A last handful. Choose.",
                "Odds and ends, the quiet kind. Which?",
                "Anything left you want to hear?",
                "These are the things I think about at night. Pick.",
                "That is the bottom of the barrel. Which?")
            .Choice("The one in the corner.", "lore.lurkers", when: Req.Any(c => HintSeen(c, "lurker"), Req.Night, Req.Group(3)))
            .Choice("The ones that stink.", "lore.rotters", when: Req.Any(c => HintSeen(c, "rotter"), Req.Group(3)))
            .Choice("The big ones.", "lore.maulers", when: Req.Any(c => HintSeen(c, "mauler"), Req.Group(3)))
            .Choice("Honey.", "lore.honey", when: Req.Any(Req.HasAny("honey", "honeycake", "resinbalm"), Req.Group(2)))
            .Choice("Good boots.", "lore.boots", when: Req.Any(Req.HasAny("boots", "workgloves", "leatherapron"), Req.Group(2)))
            .Choice("Oats and the mill.", "lore.oats", when: Req.Any(Req.HasAny("oatcake", "porridge"), Req.Group(2)))
            .Choice("Tin.", "lore.tin", when: Req.Any(Req.HasAny("sheet", "pothelm", "canteen"), Req.Group(2)))
            .Choice("A red flare.", "lore.flares", when: Req.Any(c => HintSeen(c, "flare"), Req.Group(3)))
            .Choice("A horn down the line.", "lore.horns", when: Req.Any(c => HintSeen(c, "horn"), Req.Group(3)))
            .Choice("A siren that will not stop.", "lore.sirens", when: Req.Any(c => HintSeen(c, "shutter"), Req.Group(3)))
            .Choice("Lights in the yard.", "lore.floodlights", when: Req.BaseSet)
            .Choice("Ranks for the guards.", "lore.garrison", when: Req.Any(Req.Beacon(BeaconPhase.Won), Req.Group(3)))
            .Choice("A network of radios.", "lore.network", when: Req.Any(Req.Beacon(BeaconPhase.Won), Req.Group(3)))
            .Choice("More land to farm.", "lore.farmland", when: Req.Any(Req.Beacon(BeaconPhase.Won), Req.Group(3)))
            .Choice("A medic's bag.", "lore.medbag", when: Req.Any(Req.HasAny("medbag", "bandage"), Req.Group(2)))
            .Choice("One more handful.", "lore.last")
            .Choice("Back", "lore.wild");
        AddLoreNode(b, "lore.lurkers", "A lurker stands still in a dark corner and waits. It does not groan and it does not shuffle until you are close. If a doorway feels wrong, throw something into it from a distance and see what comes out.", [
            (Req.Night, "At night they are everywhere you cannot see. Look into the dark places before you walk past them."),
            (Req.Skill(SkillKind.Stealth, 3), "You walk quietly, so you will pass many of them. That is a gift, but they are patient.")]);
        AddLoreNode(b, "lore.rotters", "A rotter is slow and rank and carries a sickness in its hands. Fight it with room behind you and keep a remedy for afterward. Charcoal tablets and elderberry cordial help, and so does a clean bed.", [
            (Req.Sick, "You have the look of someone a rotter touched. Drink something warm and rest."),
            (Req.Trade(SurvivorTrade.Nurse), "I treat three or four of those every week. Wash the hands, then the wound, and not the other way round.")]);
        AddLoreNode(b, "lore.maulers", "A mauler is wide and slow, with arms like fence posts. Do not stand in front of it. Step to the side of the swing, strike, and step away. A spear or a scythe suits the work better than a knife.", [
            (Req.Skill(SkillKind.Melee, 5), "At your level you can trade a blow and win. Do it with armor on, though."),
            (Req.Trade(SurvivorTrade.Soldier), "We lost two to one, once. The lesson was reach. Everything else is bravado.")]);
        AddLoreNode(b, "lore.honey", "Honey keeps for years and heals more than most things in a jar. A beekeeper trades it, and a cake or a balm from it is better still. Keep a spoon in the bag for a bad hour.", [
            (Req.Has("honeycake"), "Honey cake is the best thing you can carry. It is dense, it is sweet, and it gives your breath back."),
            (Req.Night, "A spoon of honey at night does more for a bad mood than any speech.")]);
        AddLoreNode(b, "lore.boots", "A cobbler will resole a pair for a bit of cloth and sell you leather by the piece. Good boots keep your feet quiet and your stride long. A leather apron is stiff, but it turns a bite on the body.", [
            (Req.Has("leatherapron"), "That apron looks good on you. Oil it every few weeks and it will outlast the rest of us."),
            (Req.Trade(SurvivorTrade.Mechanic), "Boots first, armor second. A person with bad feet is a person who cannot run.")]);
        AddLoreNode(b, "lore.oats", "A mill keeps going when the grid does not. Oat cakes keep for weeks and porridge makes a bad morning better. A hot bowl once a day will put your legs back under you.", [
            (Req.Has("oatcake"), "An oat cake in each pocket and you are never hungry for long. They are dry, so keep some water close."),
            (Req.Night, "A bowl of porridge at night is the closest thing left to being tucked in.")]);
        AddLoreNode(b, "lore.tin", "A tinsmith makes canteens, bottles and pot helms, and mends a weapon with a square of sheet and a hot iron. The helm is more helm than pot, though it will dent. Sheet is worth keeping a few of.", [
            (Req.Has("pothelm"), "That helm will take a blow to the head. Do not wear it for dinner."),
            (Req.Trade(SurvivorTrade.Mechanic), "Tin is a modest metal. It does a lot and never asks for credit.")]);
        AddLoreNode(b, "lore.flares", "A flare going up means somebody needs help or somebody is making noise on purpose. The dead in the street turn toward it for a minute. If you see one, go the other way unless you mean to help.", [
            (Req.Night, "At night a flare lights half a district. Whoever lit it wanted to be found. I hope they were."),
            (Req.Trade(SurvivorTrade.Scout), "I always check the roofs after a flare. The one who fired it is rarely far.")]);
        AddLoreNode(b, "lore.horns", "A train horn, a ship horn, a pack of dogs: they carry across a whole district and the dead go to the sound, not to you. Stay out of the street until it fades and nothing is left to follow.", [
            (Req.Night, "The horns come mostly at night, when nothing else makes a noise to hide behind."),
            (Req.Skill(SkillKind.Stealth, 5), "You could slip past while they are looking at the horn. I would not.")]);
        AddLoreNode(b, "lore.sirens", "A siren, a slammed shutter, breaking glass. None of them is aimed at you, but each pulls the dead for a few moments. Keep still, keep low and let it pass. Do not make your own noise on top of theirs.", [
            (Req.Night, "At night the shutters seem louder. They are not. You are only listening harder."),
            (Req.Hurt, "You are bleeding. Tie it off before the next noise, or the dead will smell it too.")]);
        AddLoreNode(b, "lore.floodlights", "Lamps on poles around the yard make the base a little safer. Night raids come in smaller against a lit, well defended base. A dark and poorly defended one draws a bigger crowd.", [
            (Req.BaseSet, "If you have a generator, put the floodlights on it. The raids will notice, and so will the neighbors."),
            (Req.Night, "Tonight, look at the yard from the road. You will see what I mean.")]);
        AddLoreNode(b, "lore.garrison", "After the beacon, a garrison gives the guards ranks. Every few raids held earns a rank, and each rank adds one to the defense. The top rank is Marshal. It is slow work and nobody can buy it.", [
            (Req.BaseSet, "A garrison needs a training yard and a roll with names on it. Start the roll."),
            (Req.Trade(SurvivorTrade.Soldier), "Rank is a promise that someone is in charge. It keeps people alive more than armor does.")]);
        AddLoreNode(b, "lore.network", "A radio network of repeaters on the roofs lets the base be heard. After the beacon, traders and strangers come more often, and they stay longer if you have a stall at the gate. Be ready to trade.", [
            (Req.BaseSet, "Put the repeaters high and spread them out. One rooftop is a candle, five are a lighthouse."),
            (Req.TraderHere, "I heard your broadcast two districts over. That is the only reason I came.")]);
        AddLoreNode(b, "lore.farmland", "After the beacon, the neighboring lots can be turned over and fenced. A farm expansion brings in a good deal more beans and herbs with every harvest. It costs supplies, not courage, which is a nice change.", [
            (Req.BaseSet, "Start with the lots on the sunny side. Rain will do the rest."),
            (Req.Trade(SurvivorTrade.Farmer), "I would give a year of my life for a fenced lot. Do it before the weeds do.")]);
        AddLoreNode(b, "lore.medbag", "A medic's bag keeps everything in its place, so bandages and medicine heal a little more. A shelf at the base does the same for the whole base. Neither will save a person who waits too long to use them.", [
            (Req.Has("medbag"), "Good, you carry one. Pack it the same way every time so your hands know where things are in the dark."),
            (Req.Trade(SurvivorTrade.Nurse), "If I could take one thing to a desert island, I would take the bag and leave the island.")]);
    }
}
