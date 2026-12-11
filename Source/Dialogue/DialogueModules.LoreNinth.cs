namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the ninth page of lore: eggs, potatoes, flour, raw bacon, spoilage, cold storage, dishes, the camp stove, quiet feet, swarms, gas, the heavy dead, kitchen remedies, feasts and the people of the base.</summary>
    internal static readonly string[] NinthTopics = ["eggs", "potatoes", "flour", "bacon", "spoilage", "coldkeeping", "dishes", "stove", "softfeet", "swarms", "gas", "heavydead", "kitchencure", "feasts", "neighbours"];

    /// <summary>Adds the ninth page of lore topics. Each waits for something the speaker could see: food in your bag, a kind of the dead met, or a base that has people in it.</summary>
    internal static void AddLoreNinth(DialogueBuilder b)
    {
        b.Node("lore.ninth")
            .Voice(
                "Kitchen and company, then. Pick.",
                "Things you learn at a stove. Which?",
                "A little about food and folk. Choose.",
                "Sit, I will tell you what I know of the pantry.",
                "Hungry for more? Which one?",
                "The last of the soup. What do you want?")
            .Choice("Eggs.", "lore.eggs", when: Req.Any(Req.HasAny("eggs", "friedeggs"), Req.Group(2)))
            .Choice("Potatoes.", "lore.potatoes", when: Req.Any(Req.HasAny("potatoes", "bakedpotato"), Req.Group(2)))
            .Choice("Flour.", "lore.flour", when: Req.Any(Req.HasAny("flour", "pancakes"), Req.Group(3)))
            .Choice("Raw bacon.", "lore.bacon", when: Req.Any(Req.HasAny("rawbacon", "friedbacon"), Req.Group(3)))
            .Choice("Food that turns.", "lore.spoilage", when: Req.BaseSet)
            .Choice("Keeping it cold.", "lore.coldkeeping", when: Req.BaseSet)
            .Choice("Hot dishes.", "lore.dishes", when: Req.Any(Req.HasAny("hashbrowns", "potatosoup", "rabbitpie", "bakedbeans"), Req.Group(3)))
            .Choice("A camp stove.", "lore.stove", when: Req.Any(Req.HasAny("campstove", "skillet"), Req.Group(3)))
            .Choice("Quiet feet.", "lore.softfeet", when: Req.Any(Req.HasAny("feltsocks", "gripwrap"), Req.Night, Req.Group(3)))
            .Choice("Packs of fast ones.", "lore.swarms", when: Req.Group(3))
            .Choice("Green gas.", "lore.gas", when: Req.Any(Req.HasAny("bandana", "balaclava"), Req.Group(3)))
            .Choice("Something heavy.", "lore.heavydead", when: Req.Any(Req.HasAny("paddedvest", "motohelmet", "lugwrench"), Req.Group(3)))
            .Choice("Kitchen cures.", "lore.kitchencure", when: Req.Any(Req.HasAny("ointment", "feverbrew", "poppytea", "nettletea"), Req.Sick, Req.Group(3)))
            .Choice("A feast.", "lore.feasts", when: Req.BaseSet)
            .Choice("The people here.", "lore.neighbours", when: Req.BaseSet)
            .Choice("Small things, noises and jars.", "lore.tenth")
            .Choice("Back", "lore.last");
        AddLoreNode(b, "lore.eggs", "Eggs eaten raw can turn the stomach, and cooked they are a proper meal. A hen house at the base gives a few with every harvest. Eat them first: they spoil faster than most things in the stash.", [
            (Req.Has("eggs"), "Fry those soon. A fever from a raw egg is a bad way to lose a day."),
            (Req.Trade(SurvivorTrade.Farmer), "A hen does not ask for much. A fence and a little grain, and she repays you daily.")]);
        AddLoreNode(b, "lore.potatoes", "Potatoes keep better than any other raw food in the stash. Baked, mashed or in a soup, they feed more people than a tin of beans. Raw they are hard on the stomach, but they are rarely worse.", [
            (Req.Has("potatoes"), "Bake them in the embers if you have no stove. A skillet does a better job."),
            (Req.Trade(SurvivorTrade.Cook), "Give me a sack of potatoes and a dull knife, and I can feed the base for a week.")]);
        AddLoreNode(b, "lore.flour", "Flour finds its way into pancakes and little else without a kitchen. A bake oven at the base grinds a little with every harvest. Keep it dry and it keeps for ever.", [
            (Req.Has("flour"), "Do not put that in the damp. I have seen a whole sack turn to paste."),
            (Req.Trade(SurvivorTrade.Cook), "A pinch of flour thickens any soup. Even a bad one.")]);
        AddLoreNode(b, "lore.bacon", "Raw bacon is a gamble for the stomach, and it spoils faster than eggs. Fry it hot, at the kitchen or on a camp stove, and it heals well and warms you going down.", [
            (Req.Has("rawbacon"), "Cook that tonight. Do not trust a cold box that is not running."),
            (Req.Trade(SurvivorTrade.Cook), "Bacon makes the whole base cheerful. I have never found why.")]);
        AddLoreNode(b, "lore.spoilage", "Some food turns in the stash. Eggs, raw bacon and cooked dishes first, potatoes slowly. A cold box, a root cellar and a salt box slow it, and so does a careful hand at the base. Eat what spoils first and keep what keeps.", [
            (Req.Trade(SurvivorTrade.Cook), "Use the oldest first. My grandmother taught me that, and she never lost a pot."),
            (Req.Night, "Count what is in the larder before you sleep. It is cheaper than counting it at dawn.")]);
        AddLoreNode(b, "lore.coldkeeping", "A generator runs a cold box. So does a cold larder, with no power at all, and an engineer at the base can rig one. Cold more than halves what spoils, and a cellar helps further.", [
            (Req.Trade(SurvivorTrade.Mechanic), "A box, a vent and wet sacking. A cold larder is plumbing, not magic."),
            (Req.BaseSet, "If the power goes out in the summer, eat the eggs first.")]);
        AddLoreNode(b, "lore.dishes", "A dish cooked at the kitchen heals more than the raw things that went into it, and a hearth room keeps it warm for half as long again. Some of them cure small ills too. Cook for the road before a long walk.", [
            (Req.Skill(SkillKind.Crafting, 6), "You cook well. Your hot dishes heal a little more, and the base will notice."),
            (Req.Trade(SurvivorTrade.Cook), "A hot dish is the cheapest medicine there is. And the best tasting.")]);
        AddLoreNode(b, "lore.stove", "A camp stove cooks the plain dishes anywhere, even without a kitchen at the base, and a hot meal on the road heals a little more. It does not replace a kitchen. It just lets you stop and eat.", [
            (Req.Has("campstove"), "Keep it dry and it will outlast you. Spare fuel is not needed: it burns whatever is near."),
            (Req.Has("skillet"), "A skillet is a pan that hits back. It cooks and it clubs.")]);
        AddLoreNode(b, "lore.softfeet", "Felt socks make your steps quieter and a grip wrap makes a weapon last longer. Neither stops a bite, but you will wonder how you lived without them.", [
            (Req.Has("feltsocks"), "Wear them at night. The dead listen for boots, and they hear nothing."),
            (Req.Skill(SkillKind.Stealth, 3), "You will use them well. Quiet people make good use of quiet things.")]);
        AddLoreNode(b, "lore.swarms", "Swarmers come in packs of three or four, small and fast. Never fight them in the open. Back into a doorway and let them come one at a time, and a pole or a hook helps there.", [
            (Req.Skill(SkillKind.Melee, 5), "A sweep catches two at once. Wait for them to bunch."),
            (Req.Trade(SurvivorTrade.Soldier), "We held a doorway against forty of them once. A doorway is worth a platoon.")]);
        AddLoreNode(b, "lore.gas", "A miasma is slow and soft, and when it falls it leaves a cloud that burns the lungs. Kill it from a distance, or step away and let the cloud settle. A bandana or a balaclava over your face helps a little, a gas mask far more.", [
            (Req.Skill(SkillKind.Medicine, 8), "You know how to breathe through gas. It still hurts, only less."),
            (Req.Trade(SurvivorTrade.Nurse), "Wet cloth over the face and walk away. Do not be brave about it.")]);
        AddLoreNode(b, "lore.heavydead", "A juggernaut is slow and nearly unstoppable. Plate and a heavy hammer work, and so does a trap and a long stairwell. It breaks doors faster than anything but a brute. Do not let it near the base gate.", [
            (Req.Skill(SkillKind.Marksmanship, 5), "Shoot it from the roof. It cannot climb."),
            (Req.Trade(SurvivorTrade.Carpenter), "A door will not hold it. Build a second one behind the first.")]);
        AddLoreNode(b, "lore.kitchencure", "Ointment closes a cut, a fever brew breaks a fever, poppy tea numbs the pain and nettle tea steadies the stomach. A little herb sense makes them last longer. Save them for when you need them.", [
            (Req.Skill(SkillKind.Medicine, 6), "Your hand with herbs is good. Everything you brew lasts a quarter longer."),
            (Req.Trade(SurvivorTrade.Nurse), "The kitchen cures are the old ones, and they work. Do not let anyone tell you otherwise.")]);
        AddLoreNode(b, "lore.feasts", "Now and then, if the pantry is full of dishes, the base sits down to a feast and everyone goes to bed lighter. A feast table doubles the chance, and a good cook makes it taste like more than it is.", [
            (Req.Trade(SurvivorTrade.Cook), "I save a little each week for it. People forget what hunger is, and then they are cheerful."),
            (Req.BaseSet, "A feast costs nothing but a little patience. It is worth every bean.")]);
        AddLoreNode(b, "lore.neighbours", "People who live together pick favorites. Some are fast friends, some cannot share a room. Friends chat and keep each other company, rivals sometimes have words. A bunk curtain helps, and a calm hand helps more. A wedding is worth a feast.", [
            (Req.Trade(SurvivorTrade.Scout), "I judge a base by who sits with whom at supper."),
            (Req.Night, "You hear more at night. Mostly sighs, now and then a laugh.")]);
    }
}
