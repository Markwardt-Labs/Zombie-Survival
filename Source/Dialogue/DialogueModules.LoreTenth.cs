namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The ids of the topics of the tenth page of lore: jam, pickles, biscuits, cordial, chalk, a signal mirror, moving boxes, yard sales, kettles, clocks, manholes, weathervanes, tarps, barrel fires and street lamps.</summary>
    internal static readonly string[] TenthTopics = ["jam", "pickles", "biscuits", "cordial", "chalkmarks", "signalglass", "movingboxes", "yardsales", "kettles", "clocktowers", "manholes", "weathervanes", "tarps", "barrelfires", "streetlamps"];

    /// <summary>Adds the tenth page of lore topics. Each waits for something the speaker could see: a jar or a stick in your bag, a find met, or how far the campaign has come.</summary>
    internal static void AddLoreTenth(DialogueBuilder b)
    {
        b.Node("lore.tenth")
            .Voice(
                "Small things, then. Pick.",
                "Odds and ends. Which?",
                "The little stuff nobody writes down. Choose.",
                "A few last scraps. What do you want?",
                "Jars and noises. Which one?",
                "Go on, I have time for one more.")
            .Choice("Jam.", "lore.jam", when: Req.Any(Req.HasAny("jamjar"), Req.Group(2)))
            .Choice("Pickles.", "lore.pickles", when: Req.Any(Req.HasAny("picklejar"), Req.Group(2)))
            .Choice("Biscuits.", "lore.biscuits", when: Req.Any(Req.HasAny("gingersnaps"), Req.Group(2)))
            .Choice("A cordial.", "lore.cordial", when: Req.Any(Req.HasAny("cordial"), Req.Group(3)))
            .Choice("Chalk.", "lore.chalkmarks", when: Req.Any(Req.HasAny("chalk"), Req.Group(2)))
            .Choice("A signal mirror.", "lore.signalglass", when: Req.Any(Req.HasAny("signalmirror"), Req.Group(3)))
            .Choice("Moving boxes.", "lore.movingboxes", when: Req.Group(2))
            .Choice("A yard sale.", "lore.yardsales", when: Req.Group(2))
            .Choice("A kettle in a window.", "lore.kettles", when: Req.Group(2))
            .Choice("A clock that strikes.", "lore.clocktowers", when: Req.Group(2))
            .Choice("A lid that rattles.", "lore.manholes", when: Req.Group(3))
            .Choice("A weathervane.", "lore.weathervanes", when: Req.Group(2))
            .Choice("A flapping tarp.", "lore.tarps", when: Req.Group(2))
            .Choice("A barrel fire.", "lore.barrelfires", when: Req.Any(Req.Night, Req.Group(3)))
            .Choice("A buzzing lamp.", "lore.streetlamps", when: Req.Any(Req.Night, Req.Group(3)))
            .Choice("Back", "lore.ninth");
        AddLoreNode(b, "lore.jam", "A jar of jam is sugar you can carry: a lot of stamina and a little health, and it keeps. It is not a meal, but it gets you home from a long way off.", [
            (Req.Has("jamjar"), "Do not open it until you need it. The lid is the only thing between you and the ants."),
            (Req.Trade(SurvivorTrade.Cook), "Spread it on anything stale and it is a feast.")]);
        AddLoreNode(b, "lore.pickles", "Pickles keep for years in their brine and still taste of summer. They heal a little and put some breath back in you. Do not drink the brine unless you are desperate, and then drink all of it.", [
            (Req.Has("picklejar"), "Keep that one cold and dry. It will outlive both of us."),
            (Req.Night, "Pickles at night, on watch. Nobody argues with a crunch.")]);
        AddLoreNode(b, "lore.biscuits", "A sleeve of ginger snaps is a long walk in your pocket. They are hard, dry and not much of a meal, but they put some breath back in you faster than most things in a tin.", [
            (Req.Has("gingersnaps"), "Dunk them in tea. Your teeth will thank you."),
            (Req.Skill(SkillKind.Scavenging, 3), "You find them in the strangest places. Desk drawers, mostly.")]);
        AddLoreNode(b, "lore.cordial", "Elderflower cordial is sweet, pale and kind. It heals a little, gives back some breath and steadies the nerves for the better part of a minute. It is the one thing in the bag that makes the shaking stop.", [
            (Req.Has("cordial"), "Save it for the moment your hands start to shake. Not before."),
            (Req.Skill(SkillKind.Medicine, 4), "A drop of that in water and the whole room settles.")]);
        AddLoreNode(b, "lore.chalkmarks", "A stick of chalk is for marking a door, a count of days or a way home. It has no other use I know of, but people who carry it do not get lost. Traders take it for a fair price.", [
            (Req.Has("chalk"), "Draw an arrow at every turn. Coming back in the dark, you will thank yourself."),
            (Req.Trade(SurvivorTrade.Scout), "I mark my route on every corner. Never been lost, never been late.")]);
        AddLoreNode(b, "lore.signalglass", "A signal mirror throws a spot of sun a mile. The dead never look up, so it is no use against them, but a trader will pay well for one, and a lost friend may see it from the roof.", [
            (Req.Has("signalmirror"), "Keep it clean. A smeared mirror is a stone with a hole in it."),
            (Req.Trade(SurvivorTrade.Soldier), "We used them on the ridge. Nothing else carried so far with so little noise.")]);
        AddLoreNode(b, "lore.movingboxes", "Boxes stacked at a door mean someone was leaving in a hurry. Look in the ones with writing on the side: kitchen, books, bedroom. The night ones shift on their own, but that is only the settling. Usually.", [
            (Req.Night, "Open them in the daylight if you can. Boxes at night look like people."),
            (Req.Skill(SkillKind.Scavenging, 3), "You have the eye. Tape and cloth first, jars after.")]);
        AddLoreNode(b, "lore.yardsales", "A table with a hand painted sign is a yard sale, and somebody priced everything before the end. Nobody comes to haggle now. Take what you need and leave the lamp.", [
            (Req.Trade(SurvivorTrade.Scout), "I once found a working radio under a pile of dresses."),
            (Req.Group(3), "Fewer tables each season. The streets are picked over.")]);
        AddLoreNode(b, "lore.kettles", "A kettle whistling in a lit window is not a person. It is a stove that remembers. Do not go up to look, whatever you hear. The sound carries and the dead go to see.", [
            (Req.Night, "That whistle at night will pull every one of them along the street. Keep walking."),
            (Req.Trade(SurvivorTrade.Cook), "I know that sound. I would give a month of rations to hear it from my own kitchen.")]);
        AddLoreNode(b, "lore.clocktowers", "A town clock sometimes strikes the hour long after it should have stopped. The old springs let go all at once. It is loud and slow, so you have time to move before the dead arrive.", [
            (Req.Night, "At night it strikes thirteen. I am not joking, I have counted."),
            (Req.Group(3), "Count the strokes. If it is more than twelve, run.")]);
        AddLoreNode(b, "lore.manholes", "A manhole lid that rattles means something under the street is breathing out: steam, gas, or the dead who found a way up. Step wide of it. It rarely happens twice in one place.", [
            (Req.Skill(SkillKind.Stealth, 4), "A lid like that is a free alarm bell for them. Stay away from the noise."),
            (Req.Trade(SurvivorTrade.Mechanic), "Pressure builds in the pipes. A lid is just a cork.")]);
        AddLoreNode(b, "lore.weathervanes", "A weathervane grinding round on a roof tells you the wind has turned. It also tells everyone nearby, with a squeal that carries. If it spins faster than the wind, look up, not around.", [
            (Req.Night, "A creak at night is only metal. A creak with no wind is something else."),
            (Req.Trade(SurvivorTrade.Carpenter), "A cheap bearing and no oil. I could fix it in a minute, if I felt like climbing.")]);
        AddLoreNode(b, "lore.tarps", "A loose tarp cracks like a whip in a wind and draws the dead to the sound. Tie down what you can and leave what you cannot. A tarp over a hole in the roof is the cheapest wall in the world.", [
            (Req.Trade(SurvivorTrade.Carpenter), "Four ropes and a stone at each corner. It will hold through a storm."),
            (Req.Has("rope"), "Good rope. Tie it down before the weather turns.")]);
        AddLoreNode(b, "lore.barrelfires", "A barrel fire can warm a whole corner, and it flares when the wind drops a bag of something into it. It is a beacon for miles. Warm yourself fast and then go, because someone will see the glow.", [
            (Req.Night, "Do not stand in the light. Stand beside it."),
            (Req.Trade(SurvivorTrade.Soldier), "We burned pallets in a drum and kept the watch round it. Nobody slept, but nobody froze.")]);
        AddLoreNode(b, "lore.streetlamps", "Some street lamps still buzz and flicker on a thread of power from somewhere. The moths love them, and so do the dead, who come toward any light. Keep a wall between you and a lamp that hums.", [
            (Req.Night, "Walk the dark side of the street. The lit side is for the dead."),
            (Req.Trade(SurvivorTrade.Mechanic), "That hum is a bad ballast. Not a ghost, whatever the kids say.")]);
    }
}
