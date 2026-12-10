namespace Markwardt.ZombieSurvival;

/// <summary>What a room scene has to tell and the one small thing somebody left in it.</summary>
/// <param name="Item">The item that can be taken.</param>
/// <param name="Count">How many of it.</param>
/// <param name="Thing">The words for it in the prompt.</param>
/// <param name="Gone">The part of the picture that is cleared once it is taken.</param>
/// <param name="First">What the player says on looking.</param>
/// <param name="Second">What the player says on looking again.</param>
/// <param name="After">What the player says once the thing is gone.</param>
public sealed record SceneStory(string Item, int Count, string Thing, Rect2I Gone, string First, string Second, string After);

/// <summary>The stories of the room scenes (<see cref="RoomScenes"/>). Looking at one is free; its keepsake is taken once, kept as a key in the searched set every machine shares and saves.</summary>
public static class SceneStories
{
    private static readonly string prefix = "scene:";

    private static readonly Dictionary<string, SceneStory> stories = new()
    {
        ["scene_dinner"] = new("beans", 1, "pot", new(22, 9, 7, 7), "Two plates, still half full. Somebody left in a hurry.", "The chair went over backwards. They heard something.", "Sorry. I needed it more than the table did."),
        ["scene_birthday"] = new("soda", 2, "present", new(46, 36, 10, 12), "One slice gone and the candles never blown out.", "Somebody was turning a year older.", "Happy birthday, whoever you are."),
        ["scene_cards"] = new("alcohol", 1, "bottle", new(39, 7, 7, 11), "Chips still stacked. Nobody got to collect.", "One of them was cheating. You can tell by the sleeve cards.", "Their round was on me this time."),
        ["scene_sickbed"] = new("painkillers", 1, "pills", new(46, 11, 9, 9), "Somebody sat up with them as long as they could.", "That rag by the pillow. I know what that cough turns into.", "They will not be needing these."),
        ["scene_laststand"] = new("ammo_rifle", 4, "ammo box", new(54, 24, 11, 9), "A table, a rifle and a lot of brass. They held for a while.", "Facing the door. They never looked behind.", "I will put it to better use."),
        ["scene_fort"] = new("flashlight", 1, "flashlight", new(42, 38, 8, 3), "A kid's fort. The bear is still on watch.", "Somebody told stories in there to cover the noise outside.", "Stay at your post, bear."),
        ["scene_packing"] = new("cloth", 2, "shoes for rags", new(51, 20, 7, 8), "Half packed. They thought there was time.", "The photograph went in first. Then something stopped them.", "Someone ought to get some wear out of them."),
        ["scene_radio"] = new("tea", 1, "thermos", new(9, 12, 4, 10), "The log stops half way down a line.", "Headphones off, chair pushed back. What did they hear?", "Still a mouthful of tea in it. Cold."),
        ["scene_water"] = new("water", 2, "bottles", new(48, 22, 10, 14), "Every bottle in the house, filled before the taps stopped.", "Smart. Not smart enough to stay and drink it.", "Left them the big cans. Those are full of rust."),
        ["scene_surgery"] = new("alcohol", 1, "spirit", new(57, 9, 6, 10), "A door for an operating table. I do not want to know.", "Whoever did this had steady hands and no choice.", "Cleans a wound as well as it ever did."),
        ["scene_bench"] = new("tape", 2, "tape", new(45, 17, 8, 5), "Nails going into a bat. Somebody was getting ready.", "Left it in the vise, one side bare.", "Good tape. Hard to come by."),
        ["scene_haircut"] = new("alcohol", 1, "tonic", new(40, 20, 4, 10), "A haircut. Even now somebody wanted to look right.", "They got one side done.", "Smells like a barber. Burns like one too."),
        ["scene_rations"] = new("beans", 1, "top tin", new(11, 4, 5, 6), "Counted, stacked, written down. Then nobody came back to eat it.", "The tally says twelve days. I wonder which day it was.", "One off the top. The tally is wrong now."),
        ["scene_cradle"] = new("water", 1, "bottle", new(42, 26, 6, 10), "A drawer for a cradle. It is empty. Good, I think.", "Paper shapes on a string. Somebody still tried.", "The blanket stays. In case they come back for it."),
        ["scene_desks"] = new("bar", 2, "lunch tin", new(6, 17, 9, 7), "Desks piled against whatever was coming.", "Small desks. Very small desks.", "Somebody's lunch, never eaten."),
        ["scene_toast"] = new("alcohol", 1, "bottle", new(32, 24, 6, 13), "Glasses turned over, one left full for the one who is gone.", "I will leave the picture and the full glass alone.", "To you, then. Whoever you were."),
        ["scene_washline"] = new("cloth", 3, "trousers", new(27, 11, 12, 24), "Washing hung indoors, so nothing outside would see it.", "Dry as paper. It has been up a long time.", "Sturdy cloth, and clean for once."),
        ["scene_refuge"] = new("oillantern", 1, "lantern", new(66, 15, 4, 9), "Three beds pushed together. Strangers, I would bet, by the end friends.", "Boots left by the beds. They did not walk out.", "Leaving them in the dark. It is not as if they mind."),
        ["scene_booknest"] = new("tea", 1, "mug", new(47, 9, 6, 5), "Walls of books. Not much of a barricade, but a nice place to wait.", "The one on top is open at the last chapter.", "Whoever lived in here kept good tea."),
    };

    /// <summary>Returns the story of a scene prop, or null for any other prop.</summary>
    public static SceneStory? Of(string propId)
        => stories.GetValueOrDefault(propId);

    /// <summary>Returns the key kept in the searched set once the keepsake of a scene is taken.</summary>
    public static string Key(int zone, int prop)
        => $"{prefix}{zone}:{prop}";

    /// <summary>Returns whether a key of the searched set is that of a taken keepsake.</summary>
    public static bool IsKey(string key)
        => key.StartsWith(prefix, StringComparison.Ordinal);
}
