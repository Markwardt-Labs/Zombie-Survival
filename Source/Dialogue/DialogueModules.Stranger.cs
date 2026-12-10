namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Builds the tree of a stranger passing through a street: a greeting that tells whether they are alone or with a party, the road, a few rumours, advice and lore. They never trade, join or fight.</summary>
    internal static DialogueTree Stranger()
    {
        DialogueBuilder b = new("stranger");
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 0, 1, false));
        b.Node("start")
            .Say(Req.ZombiesNear, "Quiet. One of them is close. Keep talking low.", 4)
            .Voice(
                "Hello there! Not many people about. I am {name}, passing through.",
                "{name}. Passing through. Do not ask where to.",
                "Oh! Hello. I am {name}. We are not looking for trouble. Are you?",
                "{name}. Passing through. We are checking the cars on this side.",
                "{name}. Professional wanderer, amateur survivor. Pleased to meet you.",
                "Hello. I am {name}. It is good to see another face.",
                Req.FirstMeeting,
                2)
            .Voice(
                "Back again, {player}? The road is small. Good to see you.",
                "You again. Fine.",
                "Oh, it is you. Keep your voice down.",
                "Still here. What now?",
                "{player}! The one with the good stories. Go on.",
                "Welcome back. What can I do for you?",
                Req.Met,
                2)
            .Say("Hello. I am {name}, passing through.")
            .Choice("Where are you headed?", "about")
            .Choice("What is the road like?", "area")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Any advice?", "advice")
            .Choice("Just talking.", "chat")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Say("Anything else, {player}?")
            .Choice("Where are you headed?", "about")
            .Choice("What is the road like?", "area")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Any advice?", "advice")
            .Choice("Just talking.", "chat")
            .Choice("Goodbye.", "bye");
        b.Node("about")
            .Voice(
                "Wherever the road goes. I have a list of places I used to visit and I am working through it.",
                "Away from here, mostly. I will not stay long enough to be a problem.",
                "Nowhere safe. Everywhere is a bit less safe than the last.",
                "A circuit of a few streets, checking what is left. Not glamorous, but it feeds us.",
                "Somewhere with a roof and a decent view. I will know it when I see it.",
                "I am looking for a place to stay for a while. Perhaps a base like yours.")
            .Say(Req.Trade(SurvivorTrade.Scout), "I walk and I draw what I see. It is how I stay lost on purpose.", 3)
            .Say(Req.Trade(SurvivorTrade.Mechanic), "Wherever there is a wreck worth stripping. It has been a good week for wrecks.", 3)
            .Choice("Tell me about the {story.thing}.", "story", when: Req.HasStory)
            .Choice("What is the road like?", "area")
            .Choice("I brought you something.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Back", "hub");
        AddStory(b);
        AddArea(b, true, rumors);
        AddRumors(b, 0, 0, 1, false);
        AddAdvice(b);
        AddLore(b);
        b.Node("advice.own")
            .Say("Keep moving, keep quiet and keep an eye on the ends of the street. Nothing clever, but I am still here.")
            .Choice("Anything else?", "advice")
            .Choice("Back", "hub");
        AddChat(b);
        AddGift(b);
        AddBye(b);
        return b.Build();
    }
}
