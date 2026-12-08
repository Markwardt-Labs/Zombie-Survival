namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Sixty lines, three for each of twenty situations, for the seventh wave: dressing for the weather, quiet and loud gear, dogs that know, hymns and whistles, and the quiet days of a base that is holding.
    private static readonly Dictionary<BarkSituation, string[]> seventhGeneral = new()
    {
        [BarkSituation.Idle] = ["Wool coat in July. Whose idea was that?", "The dog sat at the cellar door again.", "Quiet day. I do not trust it. I will take it."],
        [BarkSituation.Zombie] = ["Pitchfork, long and low! Keep them out there!", "Hold the doorway, I have reach!", "Stay in line and let the pole do the work!"],
        [BarkSituation.Hurt] = ["Plate rang like a bell, they all heard that.", "Wet hands, I dropped my grip!", "Cough syrup is not working, it still stings!"],
        [BarkSituation.LowHealth] = ["Smelling salts, quick, I am fading!", "Pass the stew, hot, and make it a big one!", "Aloe, somebody, I am bleeding through!"],
        [BarkSituation.Loot] = ["That cane has a lead core, I can feel it.", "Oilskin, folded on a hook. Lucky day.", "A sallet under the bench. Still bright."],
        [BarkSituation.Night] = ["Hunting cloak on, boots off. Walk soft.", "I hear a hymn somewhere. Do not go and look.", "A radio plays old songs in an empty room."],
        [BarkSituation.Rain] = ["Oilskin on, hood up, no excuses.", "Everything is wet and everything is loud.", "Rain on the roof, tea on the stove. Fine night."],
        [BarkSituation.Raid] = ["The garrison holds the line, rank by rank!", "Pole and shield at the gate, go!", "Smaller than before, but they still come!"],
        [BarkSituation.Job] = ["The board wants a beat walked in the north.", "Somebody needs a cache dug up by dusk.", "A bounty on a rotter. Gloves and a bar of soap."],
        [BarkSituation.Taunt] = ["I will make you sing that hymn backwards.", "Nice sallet. Ring it for me again.", "Pitchfork and a lantern, that is all I need."],
        [BarkSituation.Greeting] = ["Cider, hot or cold! Pemmican by the strip!", "Coats, caps and oilskins, mended and warm!", "Pikes and mallets, balanced and honest!"],
        [BarkSituation.Cower] = ["The whistle blew and now the street is full.", "That scaffold came down. I heard nothing else.", "Do not look at the roof. It is still coming."],
        [BarkSituation.Fog] = ["Fog and a pike pole. Reach is everything.", "The dog whined at the corner. Listen to her.", "I hear a hymn, or something that thinks so."],
        [BarkSituation.Heat] = ["The brigandine is an oven. Take it off.", "Sun hat and a bottle of water. That is the plan.", "Heavy plate in a heat wave. You will faint."],
        [BarkSituation.Outage] = ["Lights out. Cider and candles, that is all.", "The radio died mid song. Good riddance.", "Dark enough that the dog barked at nothing."],
        [BarkSituation.Morning] = ["Quiet night. Somebody put the kettle on.", "The dog was right about the cellar. Cans.", "An inspector at the gate before breakfast."],
        [BarkSituation.Meal] = ["Game stew, farmer's soup, cornbread. A feast.", "Pemmican for the road, cider for the evening.", "Salt pork again, and I am grateful."],
        [BarkSituation.Evening] = ["Chamomile and a blanket. That is the evening.", "One more round of the wall, then bed.", "The visitors' book says four since Monday."],
        [BarkSituation.NightWatch] = ["A shift whistle somewhere, no one is working.", "Firecrackers to the east. Somebody is playing.", "A cart rattles down the hill. Nobody pushes it."],
        [BarkSituation.Deeds] = ["They say you dug a cache out in the rain.", "The wardens speak well of you at the checkpoint.", "The traders say your word is good."],
    };
}
