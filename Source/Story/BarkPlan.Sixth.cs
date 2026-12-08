namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    // Sixty lines, three for each of twenty situations, for the sixth wave: honey and boots, lurkers, rotters and maulers, flares, horns, sirens and shutters, and the long quiet days of a base that is holding.
    private static readonly Dictionary<BarkSituation, string[]> sixthGeneral = new()
    {
        [BarkSituation.Idle] = ["Honey on the bread today. Tell no one.", "Somebody oiled my boots. I am not complaining.", "Quiet enough to hear the bees from here."],
        [BarkSituation.Zombie] = ["Something stood in that doorway the whole time!", "Wide as a door! Stay out of its reach!", "It smells like a bin! Rotter, coming slow!"],
        [BarkSituation.Hurt] = ["It came out of the dark and I never saw it.", "Rotten hands. I can feel it already.", "That one hit like a sack of bricks."],
        [BarkSituation.LowHealth] = ["Get the bag, the medic's bag, please!", "Pour the broth, I need something warm.", "I am not going to make it to the poultice!"],
        [BarkSituation.Loot] = ["Bee boxes in that yard, I would swear it.", "Smells like leather behind this door.", "A tin shop, look at the sheen on that sign."],
        [BarkSituation.Night] = ["Lurkers wait in the dark. Check every corner.", "Floodlights on? Good, keep the yard bright.", "Do not look at the dark doorways too long."],
        [BarkSituation.Rain] = ["Rain on the tin roof, I could sleep to that.", "The hives are shut tight. Smart bees.", "My boots are soaked right through."],
        [BarkSituation.Raid] = ["Rank up, the garrison stands together!", "Big ones coming! Hold, and stay to the side!", "Rotters! Hit them from range, no touching!"],
        [BarkSituation.Job] = ["The board wants a hive moved. Gentle hands only.", "Somebody needs a roof patched with tin.", "A cobbler wants a delivery, boots and all."],
        [BarkSituation.Taunt] = ["Nice boots. I will take them off you.", "A pot on your head? Brave. Stupid, but brave.", "Come closer and see what a scythe does."],
        [BarkSituation.Greeting] = ["Honey cakes, warm! Oat cakes, a bundle a bar!", "Boots, gloves and aprons, soled by hand!", "Tin and bottles, rinsed and corked!"],
        [BarkSituation.Cower] = ["It stands in the corner. All night, it stands.", "That siren will not stop. They are coming.", "The shutter slammed. Now they know we are here."],
        [BarkSituation.Fog] = ["A lurker could be a foot away, unseen.", "Fog and flares, I do not like it.", "A train horn, somewhere out in the white."],
        [BarkSituation.Heat] = ["Honey melts on the shelf in this.", "A ring vest on a day like this is cruel.", "The bees are loud today. They hate the heat too."],
        [BarkSituation.Outage] = ["Floodlights out. Everyone stay inside the yard.", "No lights, no radio, only the hum of the hives.", "Candle only, and keep it low."],
        [BarkSituation.Morning] = ["Good honey this morning. Thank the bees.", "The garrison bell woke the whole yard.", "Someone patched my canteen. I owe them honey."],
        [BarkSituation.Meal] = ["Bone broth and a crust. That is a feast.", "Oat cakes, honey, a mug of coffee. Done.", "Fish chowder, hot. Bless whoever made it."],
        [BarkSituation.Evening] = ["Banking the oven, then the lamps.", "One more spoon of honey, then bed.", "Count the sentries, then count them again."],
        [BarkSituation.NightWatch] = ["A flare went up, east side. Someone needs help.", "Every dog in the district is howling at once.", "Pipe burst somewhere. I can hear the steam."],
        [BarkSituation.Deeds] = ["They say you felled a mauler with a pick handle.", "Folk say the garrison has a Captain now.", "You walked a long way for that honey, I hear."],
    };
}
