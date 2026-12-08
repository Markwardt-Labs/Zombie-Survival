namespace Markwardt.ZombieSurvival;

/// <summary>The reusable parts every dialogue tree is made from: each method adds a few nodes with fixed ids to a builder, so all kinds of speaker share the same topics.</summary>
internal static partial class DialogueModules
{
    /// <summary>The items a player can give as a gift to raise trust.</summary>
    internal static readonly string[] GiftItems = ["beans", "water", "bandage", "bar", "soda"];

    /// <summary>What a friend gives back, by trade: the item and how many.</summary>
    internal static readonly Dictionary<SurvivorTrade, (string Item, int Count)> FriendGifts = new()
    {
        [SurvivorTrade.Cook] = ("jerky", 2),
        [SurvivorTrade.Nurse] = ("bandage", 2),
        [SurvivorTrade.Mechanic] = ("scrap", 3),
        [SurvivorTrade.Carpenter] = ("planks", 2),
        [SurvivorTrade.Scout] = ("mapfragment", 1),
        [SurvivorTrade.Soldier] = ("flare", 1),
        [SurvivorTrade.Farmer] = ("fruit", 2),
    };

    /// <summary>Adds a line for each tone, with a generic line (the practical one) for a node that must always have one. With a condition the lines only hold when it does, at a priority.</summary>
    internal static NodeBuilder Voice(this NodeBuilder node, string friendly, string grim, string jumpy, string practical, string funny, string gentle, DialogueCondition? when = null, int priority = 1)
    {
        (DialogueTone Tone, string Text)[] lines =
        [
            (DialogueTone.Friendly, friendly), (DialogueTone.Grim, grim), (DialogueTone.Jumpy, jumpy), (DialogueTone.Practical, practical), (DialogueTone.Funny, funny), (DialogueTone.Gentle, gentle),
        ];
        foreach ((DialogueTone tone, string text) in lines)
        {
            node.Say(when == null ? Req.Tone(tone) : Req.All(when, Req.Tone(tone)), text, priority);
        }

        if (when == null)
        {
            node.Say(practical);
        }

        return node;
    }

    /// <summary>Adds three lines: a warm one for friendly and gentle speakers, an edgy one for grim and jumpy ones and a dry one for practical and funny ones.</summary>
    internal static NodeBuilder Voice3(this NodeBuilder node, string warm, string edgy, string dry, DialogueCondition? when = null, int priority = 1)
        => node.Voice(warm, edgy, edgy, dry, dry, warm, when, priority);

    /// <summary>Adds the parting node every tree has.</summary>
    internal static void AddBye(DialogueBuilder b)
    {
        b.Node("bye")
            .Voice(
                "Take care of yourself out there, {player}.",
                "Go. Stay alive.",
                "Be careful. Be quiet. Go.",
                "Do not waste the daylight.",
                "Do not die. I would have to find new company.",
                "May the road be kind to you.")
            .Voice3("It was good to talk.", "Keep your head down.", "Watch the corners.", Req.Night, 2)
            .Choice("Leave", null);
    }

    /// <summary>Adds small talk: two nodes, the second about the speaker's trade.</summary>
    internal static void AddChat(DialogueBuilder b)
    {
        b.Node("chat")
            .Voice(
                "Between you and me, I keep a list of what I will cook when this is over. Number one: anything with butter.",
                "I stopped counting days. Day {day} or so. It does not matter. We last or we do not.",
                "Do you hear that? No? Good. Probably the pipes. Probably.",
                "We have until the cold sets in to get walls up and food stored. After that it is a different game.",
                "I keep a tally of dumb things I did before: never stocked up, never learned to bake. You would be surprised how long the list is.",
                "The stars are brighter since the lights went out. I try to look at them when I can.")
            .Voice3("The nights are long, but a lamp and good company help.", "Nights are the long part. Do not be out in them.", "Night is when the dead wander. Plan around it.", Req.Night, 2)
            .Choice("What was your life like before?", "chat.more")
            .Choice("Back", "hub");
        b.Node("chat.more")
            .Say(Req.Trade(SurvivorTrade.Cook), "Salt, a good pan and a bit of patience. People forgive a lot of things if you feed them well.", 2)
            .Say(Req.Trade(SurvivorTrade.Nurse), "Night shifts teach you to sleep anywhere and to notice who is lying about the pain.", 2)
            .Say(Req.Trade(SurvivorTrade.Mechanic), "Everything speaks, if you listen. Engines, pipes, hinges. Lately they all say the same thing: tired.", 2)
            .Say(Req.Trade(SurvivorTrade.Carpenter), "A wall is only honest wood and a few nails. People forget that most of life is just keeping a roof up.", 2)
            .Say(Req.Trade(SurvivorTrade.Scout), "I used to know which alleys were shortcuts. Now I know which ones are quiet. Not the same thing.", 2)
            .Say(Req.Trade(SurvivorTrade.Soldier), "Drills, rotation, sleep when you can. Most of it was boredom. I miss the boredom.", 2)
            .Say(Req.Trade(SurvivorTrade.Farmer), "You learn to read the sky. A storm tells you about a week before it comes. Weather is the one thing that did not change.", 2)
            .Say("Everyone used to be so busy. Now I mostly remember the small things.")
            .Choice("I know what you mean.", "chat")
            .Choice("Back", "hub");
    }

    /// <summary>Adds gifts: the player gives food or medicine to raise trust, and a friend gives something back once.</summary>
    internal static void AddGift(DialogueBuilder b, params SurvivorTrade[] friendTrades)
    {
        DialogueCondition canGive = Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust);
        NodeBuilder gift = b.Node("gift")
            .Voice(
                "You do not have to, you know. But I will not say no.",
                "What is this for? ...Fine. Show me.",
                "A gift? Now? Okay. Okay. What is it?",
                "Anything useful, I will take. Show me.",
                "Bribery! My favorite. Go on.",
                "That is kind of you. What did you bring?");
        foreach (string item in GiftItems)
        {
            gift.Choice($"Give them {ItemCatalog.Get(item).Name.ToLowerInvariant()}", "gift.thanks", when: Req.All(Req.Has(item), c => c.Trust < DialogueState.MaxTrust), effects: [Fx.Take(item), Fx.Trust(1)]);
        }

        gift.Choice("Back", "hub");
        NodeBuilder thanks = b.Node("gift.thanks")
            .Voice(
                "Thank you, {player}. Truly. I will not forget it.",
                "Hm. Fine. I owe you one.",
                "Oh! Thank you. Thank you. I will remember that.",
                "Noted. I look after people who look after me.",
                "You are spoiling me. Do not stop.",
                "Bless you. That means more than you know.")
            .Voice3("You have a friend here now.", "Do not mistake this for softness. But you are all right.", "Anyone who shares is all right with me.", Req.Trust(3), 2);
        foreach (SurvivorTrade trade in friendTrades)
        {
            (string item, int count) = FriendGifts[trade];
            thanks.Choice("Accept what they offer", "gift.friend", when: Req.All(Req.Trade(trade), Req.Trust(3), Req.Not(Req.SpeakerFlag("friend.{id}"))), effects: [Fx.Give(item, count), Fx.Flag("friend.{id}")]);
        }

        thanks.Choice("Give something else", "gift", when: canGive).Choice("Back", "hub");
        if (friendTrades.Length == 0)
        {
            return;
        }

        b.Node("gift.friend")
            .Say("Here. Keep it, for luck. A friend of mine always says that. I have no idea why.")
            .Choice("Thank you.", "hub");
    }
}
