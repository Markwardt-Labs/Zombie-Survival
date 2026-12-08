namespace Markwardt.ZombieSurvival;

public static partial class BarkPlan
{
    private static readonly Dictionary<BarkSituation, string[]> livingGeneral = new()
    {
        [BarkSituation.Morning] = ["Kettle is on. Who wants the first cup?", "Slept like a stone. Mostly.", "Sun is up, so are the chores.", "Anyone seen my left boot?", "Quiet night. I will take quiet.", "Rise and shine, the beans will not plant."],
        [BarkSituation.Meal] = ["Soup is hot, bowls are by the door.", "Eat slowly, it has to last.", "Pass the bread, if there is bread.", "Smells better than it looks, trust me.", "Save the crust for the dog.", "Chew first, talk after. We all heard it twice."],
        [BarkSituation.Evening] = ["Dusk already. The days are short.", "Sit a while, the work will keep.", "Count the lamps before it gets dark.", "Somebody tell a story. A good one.", "Hands hurt. Worth it.", "Bar the door, light the stove."],
        [BarkSituation.NightWatch] = ["All quiet. I do not trust it.", "Two more hours and I am done.", "Keep your voice down, the others are asleep.", "Eyes on the street, not on the stars.", "Something moved by the fence. Wind, probably.", "Cold hands, warm coffee, long night."],
        [BarkSituation.RaidCrawlers] = ["Listen to that moaning. They are low and many!", "Watch your ankles, they crawl!", "Low ones coming, aim down!", "A whole tide of them, hold the step!", "Do not let them under the gate!"],
        [BarkSituation.RaidArmor] = ["Riot gear in the street, hear the boots?", "Armored ones, save the good rounds!", "Plates and helmets. Aim for the gaps!", "Slow, but they do not stop. Hold!", "Heavy hitters, brace the gate!"],
        [BarkSituation.RaidSwarm] = ["That siren means runners. From both ends!", "They are fast, watch both sides!", "Back to back, they will wrap around us!", "Swarm! Everyone on the corners!", "Fast and thin, hit them as they come!"],
        [BarkSituation.RaidSiege] = ["That rumble came from under the street!", "They are coming up out of the drains!", "Watch the manholes, the gates!", "Tunnel rats, they know the way in!", "Cover the grates, now!"],
        [BarkSituation.RaidNight] = ["Howling in the dark. Lamps up!", "They come at night because we are tired!", "Stalkers in the shadows, watch the corners!", "Light the barrels, they hate the glow!", "Wake the others, quietly. No, loudly!"],
        [BarkSituation.RaidCaller] = ["That scream will call more. Find it, kill it!", "Shoot the screamer, stop the calling!", "It is calling more. There will be waves!", "Put it down and the rest will thin out!", "Do not let it scream twice!"],
        [BarkSituation.RaidSpit] = ["Spitters at the back, stay off the puddles!", "Acid in the air, move, move!", "Break their line, get behind something!", "Do not stand in the green!", "Rinse the burns, hold the line!"],
        [BarkSituation.Deeds] = ["You felled that guardian. People talk.", "The base held. The street knows your names.", "They say you hold outposts like grudges.", "I used to doubt. Not anymore.", "You have a name out there. Do not waste it.", "Folk came by to ask about you today.", "A kid drew you on the wall. It is you, sort of.", "A story about you grows with every telling."],
    };
}
