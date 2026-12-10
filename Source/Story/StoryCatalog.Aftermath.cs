namespace Markwardt.ZombieSurvival;

public static partial class StoryCatalog
{
    // The days after the win: Harbor Watch has closed the band, and the people it passed messages between find that they can talk to each other.
    private static List<StoryBeat> AftermathBeats()
        =>
        [
            Beat("after_band", "An open band", boatman, After(1), "Teague here. Harbor Watch is asleep, so I borrowed the band.", "There is smoke from kitchen chimneys on the hill road. Kitchen smoke.", "Somebody is cooking in a house that was dark yesterday."),
            Beat("after_doors", "Doors opening", pharmacist, After(2), "Dell. I had a family at the counter this morning. A whole family.", "They asked which house was safe to take.", "I told them: the one you are willing to sweep."),
            Beat("after_wash", "Washing day", archivist, After(4), "Miss Finch. I am recording that washing hangs on Cobble Lane.", "Children have drawn on three walls. I have not scolded them.", "I copied one drawing into the city book instead."),
            Beat("after_posts", "Standing down", soldier, After(6), "Reyes. I stood the night watch down to two.", "The others did not know what to do with a whole night.", "One of them planted something. I did not ask what."),
            Beat("after_lights", "Windows", foreman, After(9), "Haskell. From the crane I can count lit windows again.", "I gave up at ninety.", "Whoever kept them dark so long, keep them lit."),
            Beat("after_market", "Market morning", boatman, After(14), "Teague. First market on the quay since the sirens.", "Nine stalls, one fiddle, a man selling only spoons.", "Come down if you can. Leave the bat by the door."),
            Beat("after_band_last", "The kept lamp", Station, After(21), "...this is Harbor Watch. I know. I said goodnight.", "I slept for most of three weeks, and I recommend it.", "I only wanted to say the lamp is still on the sill.", "Someone else can have the night now."),
        ];

    private static Func<StorySnapshot, bool> After(int days)
        => s => s.FinalWon && s.DaysSinceWin >= days;
}
