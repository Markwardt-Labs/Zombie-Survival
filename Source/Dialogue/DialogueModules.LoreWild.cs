namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the fifth page of lore: slings and darts, nets, the forge and the loom, the dark and the quiet ways through it, prowlers and sludge, smoke and wind, bells, crows, humming generators, salvage jobs and medevacs.</summary>
    internal static readonly string[] WildTopics = ["slings", "darts", "nets", "forge", "loom", "prowlers", "sludge", "stealthnight", "pack", "smoke", "wind", "bells", "crows", "humming", "jobs"];

    /// <summary>Adds the fifth page of lore topics. Each waits for something the speaker could see: an item in your bag, a kind of the dead met, the weather.</summary>
    internal static void AddLoreWild(DialogueBuilder b)
    {
        b.Node("lore.wild")
            .Voice(
                "You are still listening? Good. Which one?",
                "A few more odds and ends. Pick.",
                "These are the things I learned last. Choose.",
                "Anything else I can tell you?",
                "The long tail of what I know. Which?",
                "That is nearly all of it. One last pick.")
            .Choice("A sling and a pocket of stones.", "lore.slings", when: Req.Any(Req.HasAny("slingshot", "slingstone"), Req.Group(3)))
            .Choice("Darts.", "lore.darts", when: Req.Any(Req.HasAny("darts"), Req.Group(3)))
            .Choice("A net.", "lore.nets", when: Req.Any(Req.HasAny("castnet"), Req.Group(3)))
            .Choice("A forge in the base.", "lore.forge", when: Req.Any(Req.HasAny("billhook", "warpick", "scrapcuirass", "stunprod"), Req.Discovered(DiscoveryFlag.Items)))
            .Choice("A loom in the base.", "lore.loom", when: Req.Any(Req.HasAny("quiltedcoat", "firecoat", "cloth"), Req.Discovered(DiscoveryFlag.Items)))
            .Choice("The ones that wait in the dark.", "lore.prowlers", when: Req.Any(c => HintSeen(c, "prowler"), Req.Night, Req.Group(3)))
            .Choice("The ones that drip.", "lore.sludge", when: Req.Any(c => HintSeen(c, "sludge"), Req.Group(3)))
            .Choice("Moving at night.", "lore.stealthnight", when: Req.Any(Req.Night, Req.Skill(SkillKind.Stealth, 3), Req.Group(3)))
            .Choice("Why they walk together.", "lore.pack", when: Req.Group(3))
            .Choice("A smoke pall.", "lore.smoke", when: Req.Group(2))
            .Choice("A wind that will not stop.", "lore.wind", when: Req.Group(2))
            .Choice("Bells in the afternoon.", "lore.bells", when: Req.Group(2))
            .Choice("Crows.", "lore.crows", when: Req.Group(2))
            .Choice("A hum that is not the wind.", "lore.humming", when: Req.Group(3))
            .Choice("The odd jobs on the board.", "lore.jobs", when: Req.Any(Req.Reputation(1), Req.Group(3)))
            .Choice("Beyond that.", "lore.late", when: Req.Group(3))
            .Choice("Back", "lore.deep");
        AddLoreNode(b, "lore.slings", "A sling is the cheapest weapon in the city and the quietest. Stones fly down your lane and hit the first thing ahead, and there is no bang to call the rest. A good share of the stones can be picked up again where they fell. Do not rely on one against anything armored.", [
            (Req.Skill(SkillKind.Marksmanship, 3), "You will find more stones than you lose. Steady hands pay for themselves."),
            (Req.Trade(SurvivorTrade.Scout), "I took a sling over a rifle for a whole winter. Nobody came looking for the noise.")]);
        AddLoreNode(b, "lore.darts", "A dart is small and it bleeds what it hits. It will not stop anything big, but a bleeding zombie slows down and sometimes never arrives. Pick them up when it is safe. About one in three comes back to you.", [
            (Req.Skill(SkillKind.Marksmanship, 5), "At your level a lot of them come back. Do not go hunting for the ones that fell in the open."),
            (Req.Night, "Darts at night are for things you can hear. Count your steps.")]);
        AddLoreNode(b, "lore.nets", "A cast net does not hurt anything. It holds the one it lands on for a few seconds and the one behind it too, and that is enough to walk away or to swing twice. It is a good tool at a door. Use it on the big ones, not on a crowd.", [
            (Req.Trade(SurvivorTrade.Farmer), "The old fishermen are right about nets. Fold it wet, not dry, or it tangles."),
            (Req.Skill(SkillKind.Mechanics, 3), "You could weave one yourself with some rope and patience.")]);
        AddLoreNode(b, "lore.forge", "A forge turns scrap and bricks into things with weight. Billhooks that open a wound, a pick that goes through a helmet, a stun prod with a car battery behind it, and a plate cuirass. It needs fuel and a workbench beside it, and it is loud. Do not run it with the lamp on at night.", [
            (Req.Trade(SurvivorTrade.Mechanic), "Hot metal teaches you quickly. Keep a bucket by the door."),
            (Req.Skill(SkillKind.Crafting, 5), "You will get more out of a forge than most. The bench saves you the odd bar.")]);
        AddLoreNode(b, "lore.loom", "A loom turns rags and cloth into a quilted coat and a fire coat that shrugs off burns. It is slow and quiet work, and worth it. Keep your rope dry and your cloth off the floor.", [
            (Req.Trade(SurvivorTrade.Nurse), "A quilt is a bandage with ambitions. I would wear one before a helmet."),
            (Req.Skill(SkillKind.Crafting, 3), "You have steady hands for it. The seams are what hold.")]);
        AddLoreNode(b, "lore.prowlers", "A prowler is thin and quick, and it sees better after dark. It keeps to the edges of a street, comes at you from the side and goes for the one who is alone. Keep a wall at your back, make some light, and do not walk where you cannot see its feet.", [
            (Req.Night, "It is dark and you are asking? Keep moving and keep a hand on a wall."),
            (Req.InDistrict(District.Downtown, District.Waterfront), "They love the narrow places and the gaps between buildings.")]);
        AddLoreNode(b, "lore.sludge", "A sludge walker is slow and heavy and does not feel a blow the way the rest do. It sloughs a green slick where it falls, and the slick eats at boots and lungs for a while. Hit it with fire or with a heavy weapon, then step around the puddle. Do not stand in it.", [
            (Req.InDistrict(District.Medical, District.Industrial), "The old plants and clinics leave a lot of it behind. Wear boots you do not like."),
            (Req.Sick, "You are sick. Keep away from anything that drips.")]);
        AddLoreNode(b, "lore.stealthnight", "The dead notice you less in the dark if you do not give them light. Crouch, stay still when they pass, and keep a lamp low. A beacon or a campfire gives you away from far off. Wet grass and carpets are quiet, boots on metal are not.", [
            (Req.Skill(SkillKind.Stealth, 5), "You know all of this. Practice makes the circle smaller."),
            (Req.Trade(SurvivorTrade.Scout), "I count to ten before I move after they pass. Every time.")]);
        AddLoreNode(b, "lore.pack", "Some of the dead follow each other. When one hears a noise the ones near it come too, so a lure draws a line and not a dot. Do not bash a door in front of them. It rings through the block and brings the rest. They are scared of fire, and you can use that.", [
            (Req.Trade(SurvivorTrade.Soldier), "Noise discipline. Same rules as the field. Same price for breaking them."),
            (Req.Night, "At night the whole block hears a hit. Do not hammer.")]);
        AddLoreNode(b, "lore.smoke", "A pall of smoke from a fire that nobody tends sits over a street for a while. It hides you, and it dulls the noise, and it makes the dead a little less sure of what they hear. It does not make the air good. Cover your face if you must stay.", [
            (Req.Skill(SkillKind.Stealth, 3), "Smoke is cover. Use it for a crossing and be gone before it thins."),
            (Req.Trade(SurvivorTrade.Farmer), "Burnt fields smell like that. It means somebody lost a lot.")]);
        AddLoreNode(b, "lore.wind", "A windstorm blows everything sideways. It carries sound away, so the dead notice you less, and it knocks flames flat so a fire spreads slower and a molotov does less. It is a good day to cross a street. It is a bad day to light anything.", [
            (Req.Trade(SurvivorTrade.Scout), "On a windy day I go as far as I can. Nobody hears the boots."),
            (Req.Has("poncho"), "A poncho in a wind is a sail. Hold it down.")]);
        AddLoreNode(b, "lore.bells", "Somebody rings a bell in the afternoon and nobody knows who. Every dead thing within a long way turns toward it, and then it stops. If you can hear it, go the other way and shut the door.", [
            (Req.InDistrict(District.OldTown, District.Waterfront), "They say the churches did it for a hundred years. The dead have a long memory."),
            (Req.Night, "At night it carries even farther. Do not go to see.")]);
        AddLoreNode(b, "lore.crows", "Crows follow a body, and where they gather something is left. A sack, a pack, a coat. It is a cheap thing to look for and often worth it. Sometimes they have only been fed from a bin. Look before you reach.", [
            (Req.Skill(SkillKind.Scavenging, 3), "You have the eye for it. Watch where they go up."),
            (Req.Trade(SurvivorTrade.Farmer), "Crows are not stupid. If they are not afraid of it, it is already dead.")]);
        AddLoreNode(b, "lore.humming", "A generator that runs on its own is a lure. The dead come to a hum. Sometimes there is a stash beside it, and sometimes only a tank gone dry. If you go, go quickly and quietly, and leave before the fuel runs out.", [
            (Req.Trade(SurvivorTrade.Mechanic), "Somebody left it running on purpose. I would like to know why."),
            (Req.Night, "At night the sound carries. So does your light.")]);
        AddLoreNode(b, "lore.jobs", "The board has more than raids and runs. Scouts are paid for looking, nest jobs for clearing out a block, strip jobs for hauling scrap, medevacs for getting a patient somewhere quickly and chaperones for walking a stranger across the city. A medevac pays well but the clock is short. A chaperone pays for patience.", [
            (Req.Reputation(3), "You have a name for it. The board offers you the good ones first."),
            (Req.Trade(SurvivorTrade.Nurse), "A medevac is a race. If you can do one without losing the patient, do it.")]);
    }
}
