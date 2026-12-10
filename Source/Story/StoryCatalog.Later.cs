namespace Markwardt.ZombieSurvival;

public static partial class StoryCatalog
{
    // The long game: what Harbor Watch says once the first ten nights and the first walls are behind you.
    private static List<StoryBeat> LaterBeats()
        =>
        [
            Beat("raids_three", "Three horns", Station, s => s.Raids >= 3, "Three raids, and your door is still your door.", "They learn the way here. Change what they find when they arrive.", "A new trap in an old place does more than a new wall."),
            Beat("hordes_five", "The tally of roars", Station, s => s.Hordes >= 5, "Five times I have heard that roar from your side of the city.", "Dell asks if you are still alive. I told her the lamp is lit.", "Count your bandages after, not during."),
            Beat("sources_eight", "Half the board", Station, s => s.Connected >= 8, "Eight lines open on my board. I ran out of green pins.", "A city is only pipes, wires and people who bother.", "You are the people who bother."),
            Beat("nights_fifteen", "A clean page", Station, s => s.Nights >= 15, "Fifteen nights. I turned the log to a clean page for you.", "I used to write down who stopped answering.", "Tonight I am writing down who still does."),
            Beat("survivors_ten", "A full table", Station, s => s.Survivors >= 10, "Ten at your table. That is more voices than I hear in a week.", "Somebody will quarrel over a blanket. Let them.", "A quarrel over a blanket means nobody is thinking about teeth."),
            Beat("outposts_nine", "Street by street", Station, s => s.Outposts >= 9, "Nine lights. I can trace your streets from up here.", "I turned my own lamp down a notch. It has company now."),
            Beat("nights_twenty", "Twenty nights", Station, s => s.Nights >= 20, "Twenty nights. My generator and I are both coughing.", "If I miss an evening, it is the fuel and not the other thing.", "Do not come looking. Keep your own lamp fed."),
            Beat("raids_six", "Old hands", Station, s => s.Raids >= 6, "Six raids. Your people have stopped shouting on the horn.", "They just take their places now. I can hear the difference.", "That quiet is worth more than any rifle I know."),
            Beat("nights_thirty", "A month", Station, s => s.Nights >= 30, "Thirty nights. That is a month, if anyone is still counting those.", "I found a calendar and crossed them off. It felt foolish.", "It felt like next month might be worth printing."),
            Beat("nights_forty", "The same chair", Station, s => s.Nights >= 40, "Forty nights. I have worn a shape into this chair.", "Miss Finch says forty is a number for floods and deserts.", "I told her ours has had a bit of both."),
            Beat("hordes_ten", "Weather, not war", Station, s => s.Hordes >= 10, "Ten hordes. You treat them like weather now.", "That is the right way. Board up, sit it out, sweep after.", "Only never forget the weather wants in."),
            Beat("nights_fifty", "Fifty", Station, s => s.Nights >= 50, "Fifty nights. I have no speech for fifty.", "Teague rang the harbor bell once, very softly, for all of you.", "Goodnight, old friends. Same band tomorrow."),
        ];
}
