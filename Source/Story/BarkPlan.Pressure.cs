namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // The moments of a fight and a search come round far more often than anything else, so they get the most to say.
    private static readonly Dictionary<BarkSituation, string[]> pressureGeneral = new()
    {
        [BarkSituation.Zombie] = ["Mind your back!", "Do not let it get close!", "Another one. Of course.", "Aim for the head!", "I see it. It sees us.", "Hold your swing... now!"],
        [BarkSituation.Hurt] = ["That one drew blood.", "Get it off me!", "I felt that in my teeth.", "Still standing. Barely.", "Not the same arm again!"],
        [BarkSituation.LowHealth] = ["Go on without me. Joking. Wait.", "Everything is going gray.", "I need to sit this one out.", "Hands will not stop shaking."],
        [BarkSituation.Loot] = ["Nobody has touched that yet.", "Hang on, worth a rummage.", "Dibs on anything edible.", "Check under it too."],
        [BarkSituation.Taunt] = ["Nice boots. Take them off.", "You walk loud for a dead one.", "That pack looks heavy. Let me help.", "Plenty of room in the ground.", "Run. We like it when they run.", "Your friends will not hear you."],
    };

    private static readonly Dictionary<(BarkSituation, SurvivorTrade), string[]> pressureByTrade = new()
    {
        [(BarkSituation.Zombie, SurvivorTrade.Cook)] = ["I have cut up bigger than that."],
        [(BarkSituation.Zombie, SurvivorTrade.Nurse)] = ["Do not get bitten, I am low on gauze!"],
        [(BarkSituation.Zombie, SurvivorTrade.Mechanic)] = ["That one needs taking apart."],
        [(BarkSituation.Zombie, SurvivorTrade.Carpenter)] = ["Hit it like a bent nail!"],
        [(BarkSituation.Zombie, SurvivorTrade.Scout)] = ["Slow one in front, watch the side."],
        [(BarkSituation.Zombie, SurvivorTrade.Soldier)] = ["Pick targets. No wild swings."],
        [(BarkSituation.Zombie, SurvivorTrade.Farmer)] = ["Dealt with worse in the barn."],
        [(BarkSituation.Loot, SurvivorTrade.Cook)] = ["Spices. Please let it be spices."],
        [(BarkSituation.Loot, SurvivorTrade.Nurse)] = ["Anything sealed, we take."],
        [(BarkSituation.Loot, SurvivorTrade.Mechanic)] = ["Even a spring is worth keeping."],
        [(BarkSituation.Loot, SurvivorTrade.Carpenter)] = ["Hinges. You can never have enough."],
        [(BarkSituation.Loot, SurvivorTrade.Scout)] = ["Dust is broken. Someone looked here."],
        [(BarkSituation.Loot, SurvivorTrade.Soldier)] = ["Search it. Fast and quiet."],
        [(BarkSituation.Loot, SurvivorTrade.Farmer)] = ["Twine, tins, anything."],
    };
}
