namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the third page of lore: raids by kind, sleeping rough, prices, named weapons, base projects, lightning, looters, strangers, the base's hours and what people say of the players.</summary>
    internal static readonly string[] LifeTopics = ["bedroll", "raidkinds", "crawlers", "armored", "screamers", "tunnels", "prices", "named", "watch", "barrels", "yard", "lightning", "looters", "strangers", "hours", "renown"];

    /// <summary>Adds the third page of lore topics, each with extra lines when the speaker has a reason to say more.</summary>
    internal static void AddLoreLife(DialogueBuilder b)
    {
        b.Node("lore.life")
            .Voice(
                "Still more? All right, ask.",
                "There is always more. Pick one.",
                "Quietly. Which one?",
                "A few left. Choose.",
                "My well of wisdom is deep and mostly dry. Try me.",
                "Of course. What would you like to hear?")
            .Choice("Sleeping rough.", "lore.bedroll")
            .Choice("The kinds of raid.", "lore.raidkinds", when: Req.All(Req.BaseSet, Req.Group(2)))
            .Choice("The low ones that crawl.", "lore.crawlers", when: Req.Group(2))
            .Choice("The ones in armor.", "lore.armored", when: Req.Group(3))
            .Choice("The ones that scream.", "lore.screamers", when: Req.Group(3))
            .Choice("What comes up from below.", "lore.tunnels", when: Req.Group(3))
            .Choice("Why prices move.", "lore.prices", when: Req.Any(Req.TraderHere, Req.Flag("trader.met")))
            .Choice("Weapons with names.", "lore.named", when: Req.Group(2))
            .Choice("A tower over the base.", "lore.watch", when: Req.BaseSet)
            .Choice("Rain barrels.", "lore.barrels", when: Req.BaseSet)
            .Choice("The salvage yard.", "lore.yard", when: Req.BaseSet)
            .Choice("Lightning.", "lore.lightning", when: Req.Group(2))
            .Choice("Looters on the road.", "lore.looters", when: Req.Group(3))
            .Choice("Strangers on the road.", "lore.strangers")
            .Choice("How the base keeps its hours.", "lore.hours", when: Req.BaseSet)
            .Choice("What people say about us.", "lore.renown", when: Req.StandingAtLeast(StandingTier.Known))
            .Choice("Still more.", "lore.deep")
            .Choice("Back", "lore.more");
        AddLoreDeep(b);
        AddLoreWild(b);
        AddLoreLate(b);
        AddLoreLast(b);
        AddLoreNinth(b);
        AddLoreTenth(b);
        AddLoreNode(b, "lore.bedroll", "A bedroll is a bed you carry. Roll it out where nothing awake is near, rest on it for a third of your health and your breath, and you wake there after the next time you fall. A zombie that finds it tears it apart, so lay it in a corner of a room, not in the open.", [
            (Req.Has("bedroll"), "Good, you carry one. Lay it in a room with a door you can brace. The street is a poor place to sleep."),
            (Req.Night, "Rolled out at night it is a rest and a hiding place in one. Just keep the lamp low.")]);
        AddLoreNode(b, "lore.raidkinds", "No two raids are the same. A long howl is a tide of crawlers, a deep horn is armor, a rising siren is runners from both ends, a rumble is something coming up from the drains and a scream calls the rest. Listen before the horn and you know what you are getting.", [
            (Req.Trade(SurvivorTrade.Soldier), "Learn the warnings. A rumble means the manholes, a siren means both flanks. I would sooner know the sound than the number."),
            (Req.Deed("deed.raid"), "You have held before, so you know. Each kind asks something else of the walls, and the base that held one will not always hold the next.")]);
        AddLoreNode(b, "lore.crawlers", "Crawlers are low and slow and they come in numbers. They go under a swing meant for a head, and a guard cuts them down faster than anything else. Keep your feet off the steps and your gate braced, because a tide at the door is a bad time to find a gap.", [
            (Req.InDistrict(District.Medical), "The wards are full of them. Mind your ankles near the beds."),
            (Req.Night, "Crawlers in the dark are the worst, you do not see them until you step on one.")]);
        AddLoreNode(b, "lore.armored", "Riot gear and army kit do not fall quickly. They come in fewer numbers, slowly, and the guards put them down slowly too. Turrets and a fence matter more than a crowd of hands. Aim for what the plates do not cover.", [
            (Req.InDistrict(District.Military), "The army left plenty of its own behind. They stand where they fell and get up when you are loud."),
            (Req.Skill(SkillKind.Melee, 5), "You hit hard enough to dent a plate. Do not count on it twice.")]);
        AddLoreNode(b, "lore.screamers", "A screamer calls the dead the way a dinner bell does. In a raid it calls two waves behind the first. Put it down early and the calling stops, which is worth three of anyone's guards. Do not chase it into the open.", [
            (Req.InDistrict(District.Downtown), "Downtown is full of them. One scream and the whole block turns."),
            (Req.Hurt, "You look rough. Do not go after a screamer like that.")]);
        AddLoreNode(b, "lore.tunnels", "A street with a manhole or a subway stair can have a siege come up through it. The dead of the tunnels come out of the gates at the ends of your street, stalkers first, and a base on a street with no way down never sees it. Cover the grates if you can.", [
            (Req.InDistrict(District.Waterfront, District.OldTown), "Down here every drain is a door. Hear a rumble in the night and you know where to look."),
            (Req.Outposts(1), "Hold a street with a way down and you hold two streets, the one you see and the one you do not.")]);
        AddLoreNode(b, "lore.prices", "A trader's prices wobble a little each day, and they rise when everyone buys the same thing. Buy three of a kind and you get a small discount, and tomorrow the shelves are different. A trader who knows your name asks for less, but never less than the goods are worth.", [
            (Req.StandingAtLeast(StandingTier.Respected), "They know you now. A tenth off is as far as any of them will go. They have to eat too."),
            (Req.Reputation(3), "Your name on the board helps, and what you did helps more. Keep them both clean.")]);
        AddLoreNode(b, "lore.named", "A few weapons have names: the ones keepers hand to people they trust, the ones that lie in hidden stashes, and the ones that guardians carried. They are better than the plain kind by a little, a longer reach or a steadier edge, and never by magic. They wear out like any other.", [
            (Req.Trust(3), "I will tell you where the good ones go. The keepers do not give them to strangers. Do the things that make you a friend."),
            (Req.Deed("deed.elite"), "The guardians you killed carried something. If you did not look, you should have.")]);
        AddLoreNode(b, "lore.watch", "A watchtower is a frame, a spyglass and someone with patience. With one on the base the journal map says how thick the dead are in every district you have walked, as a word and never as a number. It does not see what you have not been near.", [
            (Req.Outposts(2), "Two outposts and a tower, and you start to see the shape of the city. That is when you stop being surprised."),
            (Req.Trade(SurvivorTrade.Scout), "A tower is worth more than a good pair of boots. You see them coming before you smell them.")]);
        AddLoreNode(b, "lore.barrels", "A rain barrel network is barrels at every downspout joined by hose. In a dry spell it still gives half again as much clean water as a single collector does, and in the rain it gives three times. Cooking and drinking without leaving the base is worth a good deal.", [
            (Req.Trade(SurvivorTrade.Farmer), "The beds love it. A good week of rain and the whole garden drinks."),
            (Req.Flag("trader.met"), "A trader will sell you fittings if you ask. They are the part that is hardest to find.")]);
        AddLoreNode(b, "lore.yard", "A salvage yard is a fenced corner where people tow in wrecks to be stripped. It gives scrap with every harvest and now and then a gear or a spring, and nothing you can count on in a hurry. It is a slow tide, not a spring.", [
            (Req.Trade(SurvivorTrade.Mechanic), "Wrecks give up everything if you are patient. Springs and gears I used to buy by the box."),
            (Req.Group(3), "The big wrecks on the highway are worth the tow. Bring a rope.")]);
        AddLoreNode(b, "lore.lightning", "A bolt that hits a street leaves a fire, and a fire draws the dead from a long way. Keep clear of tall things in a thunderstorm and leave the flames to burn down. There is no point in standing and watching.", [
            (Req.Trade(SurvivorTrade.Farmer), "Count the seconds between the flash and the roll. Under five and it is near enough to hurt."),
            (Req.Night, "At night the flash shows you the whole street for a moment. Look quickly.")]);
        AddLoreNode(b, "lore.looters", "Looters pick over a wrecked car and fight anybody who walks up. They are not the dead and they do not run. Take them one at a time from a corner, and do not walk into a circle of them. There is usually something worth having in the wreck.", [
            (Req.Trade(SurvivorTrade.Soldier), "Two on the left, one with a pipe, one behind. Watch the one that does not move."),
            (Req.Night, "They like the dark, same as everyone, but you can see their lamp from a long way.")]);
        AddLoreNode(b, "lore.strangers", "Not everyone on the road wants a fight. A lone survivor, a trader on foot, a scavenger party going through the same cars you are. Say hello first. A few of them know a street or a stash that you do not, and nobody is poorer for a word.", [
            (Req.Trust(2), "I have said enough to you that I would not mind seeing you again. That is a rare thing."),
            (Req.Night, "Anyone who walks in the dark on purpose has a reason. Ask it from a distance.")]);
        AddLoreNode(b, "lore.hours", "A base keeps hours, and they keep the people steady. Cooks at the stove at dawn, farmers and crafters at their work till noon, a meal, an evening of talk, and bed. Only half the guards stay up at night. Look in the rooms at a different hour and you find different faces.", [
            (Req.Trade(SurvivorTrade.Cook), "I am up before the rest. The stove has to be warm before the first of them comes in."),
            (Req.Night, "Listen. That is the night watch. They are not asleep.")]);
        AddLoreNode(b, "lore.renown", "People talk about you. The ones who held a raid, the ones who killed the guardians, the ones who kept the outposts. It makes the traders a little kinder and the people a little braver. It does not make anyone safer. Do not waste it.", [
            (Req.Deed("deed.elite"), "You took down a guardian. That is the one they tell the children."),
            (Req.Deed("deed.outpost"), "You hold ground. That is rarer than killing, and people know it."),
            (Req.StandingAtLeast(StandingTier.Trusted), "You are the sort people trust with their back. I would trust you with mine.")]);
    }
}
