namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Builds the tree of an extra resident of a special location: who they are, what they do, a word about the keeper, local advice, small talk and rumours. They sell nothing and the keeper's service is not theirs.</summary>
    internal static DialogueTree Hand(PlaceHand hand)
    {
        DialogueBuilder b = new(hand.TreeKey);
        HandVoice voice = hand.Voice;
        string keeper = hand.Location.Character.Name;
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 0, 0, true));
        b.Node("start")
            .Say(Req.ZombiesNear, "Keep your voice down, something is moving out there.", 4)
            .Say(Req.FirstMeeting, voice.First, 3)
            .Say(Req.Met, voice.Back, 2)
            .Say(voice.Back)
            .Choice("Who are you?", "about")
            .Choice("What do you do here?", "work")
            .Choice($"What is {keeper} like?", "keeper")
            .Choice("Any advice?", "advice")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Say(hand.Tone switch
            {
                DialogueTone.Friendly => "Anything else, {player}?",
                DialogueTone.Grim => "What else.",
                DialogueTone.Jumpy => "Something else? Quickly.",
                DialogueTone.Practical => "What next?",
                DialogueTone.Funny => "Go on, I am not going anywhere.",
                _ => "Is there something else you would like?",
            })
            .Choice("Who are you?", "about")
            .Choice("What do you do here?", "work")
            .Choice($"What is {keeper} like?", "keeper")
            .Choice("Any advice?", "advice")
            .Choice("Just talking for a while.", "chat")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("I brought you something.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Goodbye.", "bye");
        b.Node("about").Say(voice.About).Choice("What do you do here?", "work").Choice("Just talking for a while.", "chat").Choice("Back", "hub");
        b.Node("work").Say(voice.Work).Choice("Who are you?", "about").Choice("Back", "hub");
        b.Node("keeper").Say(voice.Keeper).Choice("Just talking for a while.", "chat").Choice("Back", "hub");
        b.Node("advice").Say(voice.Advice).Choice("Back", "hub");
        b.Node("chat").Say(voice.Chat[0]).Choice("Go on.", "chat.more").Choice("Back", "hub");
        b.Node("chat.more").Say(voice.Chat[1]).Choice("I know what you mean.", "chat").Choice("Back", "hub");
        AddRumors(b, 0, 0, 0, true);
        AddGift(b);
        b.Node("bye").Say(voice.Bye).Choice("Leave", null);
        return b.Build();
    }
}
