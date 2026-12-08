namespace Markwardt.ZombieSurvival;

/// <summary>The extra greeting lines of the special places: a second way to meet a stranger, a second way to welcome someone back, and what the person says once they trust the player (trust 2) and once they are a friend (trust 3). They tell a loose story of the old neighbourhood watch, the sirens that failed on the first night and the tower by the river, one piece at a time.</summary>
public static partial class PlaceGreetings
{
    /// <summary>The lines of one place.</summary>
    /// <param name="First">An alternative first greeting.</param>
    /// <param name="Return">An alternative greeting for someone who has been before.</param>
    /// <param name="Trusting">What they say at trust 2.</param>
    /// <param name="Friend">What they say at trust 3.</param>
    public sealed record Lines(string First, string Return, string Trusting, string Friend);

    private static readonly Dictionary<string, Lines> all = new()
    {
        ["kitchen"] = new(
            "Mind the floor, it is wet. I am Odessa, and if you can smell soup, you are in the right place.",
            "Back again? Good. The watch used to eat here before every drill, and nobody has left hungry since.",
            "You come in like family now, {player}. The old watch captain used to sit in that very chair on drill nights.",
            "I will tell you something, {player}. On the night the sirens failed, the whole watch ate here one last time. We said it was only a drill."),
        ["seeds"] = new(
            "Oh. A person. Come in, the seedlings do not mind, they never do. I am Tobias.",
            "Hello again. The tomatoes are doing better since you last came. I told them you were coming.",
            "You listen better than most, {player}. I kept seed from the district bank in a coffee tin, just in case.",
            "I trust you with this, {player}. When the drill was called, the county sealed the seed vault. The key is still around the captain's neck, I think."),
        ["round"] = new(
            "Welcome to the Last Round! Everything is on the house, except the drinks, the seats and the stories.",
            "Look who is back! Pull up a stool, {player}. The ghosts have been asking after you.",
            "You are one of the regulars now, {player}. That means I will lie to you only a little.",
            "Fine, {player}, here it is. The night of the failed sirens, the whole watch drank here before the shift. Not one of them said it was a drill. They knew."),
        ["arms"] = new(
            "Hands where I can see them. Good. I am Ines. We sell, we repair, and we do not discuss the previous owner.",
            "Back. Fine. Sit where the door is in your sight, as I do.",
            "You have earned a chair, {player}. I will not turn my back, but I will keep the kettle on.",
            "I made the guns for the old watch, {player}. They asked for plain ones, no engraving. I wondered why. Now I know they expected to bury them."),
        ["clinic"] = new(
            "Sit. Do not talk until I have seen the wound. I am Dr. Okafor, and this is a clinic, not a confession.",
            "You again. Do you have more injuries or more questions? Either way, sit.",
            "You have been steady, {player}. The ward is quieter when you are here, and I am not sure why.",
            "I will say it once, {player}. The first night, a captain came in with a list of names. I treated them all. Not one of them was a patient by morning."),
        ["seams"] = new(
            "Measure first, ask later. I am Lucille, and everything I make is meant to be worn out.",
            "There you are. Your coat is still talking about that last stitch. It wants a visit.",
            "I like your habit of returning, {player}. A tailor remembers every customer by their shoulders.",
            "The old watch had banners, {player}. I sewed every one. The last one had a siren on it, and the thread was red. I still have the scraps."),
        ["reading"] = new(
            "Shh. Oh, it is you, a person! Welcome to the Reading Room. I am Edmund, and the books are fine.",
            "Back so soon? The shelves have missed you. I have set aside a few titles you might not hate.",
            "My favourite visitor, {player}. May I whistle? I will take that as a yes.",
            "I have never shown anyone this, {player}. The drill plans, folded in a hymn book. The sirens were meant to call the whole city to the tower. It was not a drill, it was an evacuation, and nobody read the plan."),
        ["sparks"] = new(
            "Whoa, hello, sorry, I was listening. I am Sparks. Do not make any loud noises, please.",
            "It is you. Good. I was humming. Do not mind me.",
            "You are one of the few I tune in for, {player}. Your footsteps have a rhythm.",
            "I caught a signal once, {player}. It said hold the beacon and gave coordinates, over and over, and the tower is where the coordinates point. I never learned who sent it."),
        ["charts"] = new(
            "Mind the maps. They are older than they look. I am Yasmin, and I know where everything is, mostly.",
            "Welcome back. I have updated the east side. It is a worse place than it was.",
            "You are a good correspondent, {player}. Most people take my maps and never report back.",
            "I charted every siren tower, {player}. There were nine. Seven are down. The tower by the river is still standing, and so is the last siren on it."),
        ["backroom"] = new(
            "You came to the right door. I am Slim. Do not look at what is on the shelves, look at me.",
            "Oh. You. Come in. Close the door, and do not look at the shelves.",
            "You are not like the others, {player}. You keep your word, which is more rare than what I sell.",
            "A secret for a secret, {player}. I took the watch's old kit before it was looted. The captain gave it to me and said keep it until a fire starts. It has not stopped burning."),
        ["paws"] = new(
            "Hello! Do not worry, the rabbit is only stuffed. I am Dr. Priya, and these are my patients.",
            "Welcome back. The dogs have been asking for you. I can tell by the way they listen at the door.",
            "You bring the right kind of quiet, {player}. The animals feel it, and so do I.",
            "I will tell you, {player}. The watch captain brought me her own dog on the last night, and asked me to keep it fed. It still waits at the window for her."),
        ["post"] = new(
            "State your business. I am Cobb. No one comes to the Post by accident.",
            "Back again. Good. Report.",
            "I respect a steady hand, {player}. If you keep it up, I will send you the harder jobs.",
            "The old watch reported to me, {player}. The last order was to hold the beacon at all costs. I kept the order. I have not forgotten who gave it."),
        ["hall"] = new(
            "Hey! Newcomer! Do not just stand there, stretch! I am Coach Briggs, and this is my hall.",
            "Look who is back! Drop and give me five. Or do not, I am a coach, not a tyrant.",
            "You have heart, {player}. I knew it the first day. That kind of heart does not quit.",
            "I trained the district youth, {player}. When the sirens sounded, they ran toward the tower, not away from it. I told them to. I have wondered every night since."),
        ["salvage"] = new(
            "Mind the wrench, it is hot. I am Mabel, and everything in here is nearly working.",
            "Oh, it is you. Come in. Do not touch the left bench, it bites.",
            "You are good company, {player}. Most customers just want their stuff fixed.",
            "I rebuilt the generator for the siren tower, {player}. It ran for three days before the fuel ran out. If anyone brings fuel and a new coil, it will run again."),
        ["ferry"] = new(
            "Cross, or stay on the dock. I am Quill. I do not ask where you are going.",
            "Back from the shore? The river is high. It is always high, when you owe it something.",
            "I like it when you come, {player}. The water has less to say.",
            "I ferried the last of the evacuees across, {player}. The watch had counted them all. There were four fewer on the far shore than the list said. I count them every night."),
        ["sanctuary"] = new(
            "Peace, traveler. The door is open, and so is the cup. I am Sister Agnes.",
            "Peace be with you again. The candle you saw last time is still burning.",
            "You are always welcome, {player}. Come, sit, and be quiet for a while.",
            "I ring the bell once a day, {player}. It was the evening bell of the old watch, and when it was silenced, somebody had to keep it. I do not know who hears it now, but I ring it for them."),
        ["hollow"] = new(
            "You are early. Or late. I never keep track. Maren. Do not touch the strings.",
            "You are back. The strings told me, but only a little.",
            "You are one of the threads now, {player}. Careful where you pull.",
            "The sirens will sound once more, {player}. When they do, the whole district will turn toward the tower. I have seen it, and I have not seen what happens after."),
        ["fletcher"] = new(
            "Quiet, please, the shafts are drying. I am Wren, and I will not shoot at anyone who knocks first.",
            "Back again? The string is yours when you want it. I only ask that you bring the shaft home.",
            "You hold a bow like you mean it, {player}. The old watch used to run its drills on this lane, you know.",
            "I kept the watch's last roster behind the quiver, {player}. Eleven names. I read them at dusk and I draw a line under whoever did not come back."),
        ["bitterleaf"] = new(
            "Come in, mind the drying rack. I am Odalys. You look like you slept badly, and I do not mean that as an insult.",
            "You again. Good. Let me see your tongue. Hm. Drink more water, eat something green.",
            "You listen to me more than most, {player}. The watch doctor used to buy willow from me before the sirens went quiet.",
            "I will tell you something, {player}. The night the sirens failed, the watch doctor came here for the last of the bark. He said it was a drill. He cried while he said it."),
        ["cutlery"] = new(
            "Do not touch the wheel. I am Ferro, and I am not in a mood to be charming.",
            "Back? Show me the edge. Hm. Better than last time. Do not make me say it twice.",
            "You treat a blade well, {player}. The old watch had its knives ground here, every autumn, without being asked twice.",
            "The watch captain wore one of mine, {player}. I made it on the night the sirens failed. He never drew it. I think he was the only one who did not need to."),
        ["teahouse"] = new(
            "Welcome, welcome, shake off the cold. I am Juno, and the kettle is on, and so is the lamp, as you can see.",
            "Look who is back! Sit, I put the good cup by for you. It has a chip, but it keeps the heat.",
            "You feel like a regular, {player}. The old watch used to take its tea here, standing, before the night shift.",
            "I will tell you what I have never told anyone, {player}. On the night the sirens failed, the whole watch came here and drank in silence. One of them left a cup full. I have never poured it out."),
        ["netloft"] = new(
            "Step over the line, not on it. I am Tam. You look like you have never set a trap in your life.",
            "Back with your feet still on the ground. Good. Most do not come back, or come back with someone else's boots.",
            "You walk lightly, {player}. The watch hired me once to string a net across the harbor road on the night the sirens failed. It held the first ones for an hour.",
            "I will tell you where the net went, {player}. It went to the tower, to catch what the sirens could not. They say it is still there. I say nobody has gone to look."),
        ["surplus"] = new(
            "Stand easy. I am Dunn. If you are here to ask where the army went, take a number.",
            "Back again. Good. Come in and mind the crates, they are all signed for.",
            "You carry yourself like someone on the old watch, {player}. I issued their armbands. Plain white, no ribbon.",
            "I will tell you, {player}. The night the sirens failed, the watch captain drew every spare lamp and blanket I had. He said it was a drill. He did not sign for any of it."),
        ["chandlery"] = new(
            "Careful, the coils are damp. I am Harlow. Anything a boat needs, I sell, and so for a person.",
            "There you are. The tide has been odd lately, and so have you. Come in.",
            "You listen like a sailor, {player}. The old watch kept a rope of mine at the tower, in case the sirens failed. I wonder who it caught.",
            "I will say it, {player}. On the night the sirens failed the captain bought every rope I had. He said it was for a drill. He paid in silver, and he never counted."),
        ["locksmith"] = new(
            "Do not mind the jingling, it is not a trap. I am Pim. If it clicks, I can open it.",
            "Hello again! The door opened by itself when it saw you. All right, it was me.",
            "You are good with doors, {player}. The old watch gave me the master list for the tower, in a sealed tin. I never opened the tin. I know how it would end.",
            "I should tell you, {player}. On the night the sirens failed, the captain asked me to cut one last key. It was for the tower. He wore it round his neck. I think I know where it is now."),
        ["lamps"] = new(
            "Oh, mind the light, it is a small one. I am Verity. Come and sit by the flame.",
            "You came back. The lamp did not flicker, which is its way of saying welcome.",
            "You are one of the few who sits quietly, {player}. The old watch used to meet by my lamp before a night shift.",
            "I will tell you what I saw, {player}. On the night the sirens failed, the watch lit every lamp in the quarter, one after another, all the way to the river. It was not a drill. It was a signal."),
    };

    /// <summary>Gets the keys of the places that have extra greetings.</summary>
    public static IReadOnlyCollection<string> Keys => [.. all.Keys, .. sixth.Keys, .. seventh.Keys, .. ninth.Keys];

    /// <summary>Returns the extra lines of a place by its key, or null.</summary>
    public static Lines? Of(string key)
        => all.GetValueOrDefault(key) ?? sixth.GetValueOrDefault(key) ?? seventh.GetValueOrDefault(key) ?? ninth.GetValueOrDefault(key);
}
