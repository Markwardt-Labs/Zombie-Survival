namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Sixty lines, three for each of twenty situations, for the tenth wave: jars and biscuits, small noises in the street, boxes and yard sales, kettles, clocks, lamps and fires.
    private static readonly Dictionary<BarkSituation, string[]> tenthGeneral = new()
    {
        [BarkSituation.Idle] = ["Is that a kettle, or am I hearing things?", "Somebody left a jar of jam on the sill.", "I chalked a line to the door and lost it."],
        [BarkSituation.Zombie] = ["The lamp drew them, I knew it would!", "They came out of the boxes!", "Mind the lid, something is under it!"],
        [BarkSituation.Hurt] = ["Sticky and sore. Not a good combination.", "That one found the gap in my jacket!", "Ow, my ribs, my jam!"],
        [BarkSituation.LowHealth] = ["Anyone got a drop of cordial?", "Ginger snaps, quick, anything!", "I would trade a jar of pickles for a bandage."],
        [BarkSituation.Loot] = ["Boxes by a door. Always worth a look.", "A hand painted sign. Yard sale, still open.", "That bike has a basket, and it is not empty."],
        [BarkSituation.Night] = ["That lamp is buzzing again.", "A barrel glows red at the end of the street.", "A clock is striking and nobody wound it."],
        [BarkSituation.Rain] = ["The tarp is flapping, tie it down!", "Pickles in the rain, a fine supper.", "Rain on the vane. It will not stop turning."],
        [BarkSituation.Raid] = ["Keep the lamp off, they follow the light!", "Burn the barrel, we need the glow!", "A tarp over the hole, quick!"],
        [BarkSituation.Taunt] = ["You smell like old jam.", "Come closer, I have a mirror and I will use it.", "Is that chalk on your coat?"],
        [BarkSituation.Greeting] = ["Jars and biscuits, jars and biscuits!", "Chalk for the road, mirrors for the lost!", "A cup of cordial and a warm seat!"],
        [BarkSituation.Cower] = ["Quiet. The lid is rattling.", "Do not move. The lamp is humming.", "Hush. A kettle, and no one in the house."],
        [BarkSituation.Fog] = ["Fog on the lamps and fog on the glass.", "I cannot see the clock face from here.", "A vane squeals somewhere. Do not follow it."],
        [BarkSituation.Heat] = ["The pickles will keep, we will not.", "Jam sweats in this heat.", "Keep the tarp up for shade."],
        [BarkSituation.Outage] = ["No power, but the lamp still buzzes.", "Chalk a cross on the door, we are staying in.", "The only light is a barrel at the corner."],
        [BarkSituation.Morning] = ["Jam on stale bread, a fine start.", "Somebody wound the clock. It struck seven.", "Cordial in the tea. Do not tell anyone."],
        [BarkSituation.Meal] = ["Pickles and beans, a feast.", "Spread that jam thin, there is only one jar.", "Biscuits with the soup. Do not dunk them all."],
        [BarkSituation.Evening] = ["The lamps are coming on by themselves.", "One more biscuit, then bed.", "The clock struck eight. Time to bar the door."],
        [BarkSituation.NightWatch] = ["The barrel is still burning at the corner.", "A bottle rolled by itself. Down the gutter.", "The vane is turning. No wind at all."],
        [BarkSituation.Deeds] = ["They say you found the well stash.", "Folk talk about a jar of jam on the roof.", "A trader asked after your chalk marks."],
        [BarkSituation.RaidSwarm] = ["Light the barrel, they hate the glare!", "Low and fast, hold the line!", "Mind the boxes, they are hiding in them!"],
    };
}
