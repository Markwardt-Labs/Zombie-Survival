namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>Builds the tree of a special location: the person's own greeting, who they are, small talk and rumours, then the service of the place.</summary>
    internal static DialogueTree Place(SpecialLocation location)
    {
        DialogueBuilder b = new(location.TreeKey);
        PlaceVoice voice = location.Character.Voice;
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 0, 0, true));
        DialogueCondition open = Req.Open(location.Rule);
        (string giftItem, int giftCount, string giftHint) = PlaceOffers.Gift(location.Service);
        DialogueCondition welcome = Req.Not(Req.SpeakerFlag("welcome.{id}"));
        PlaceGreetings.Lines? extra = PlaceGreetings.Of(location.Key);
        NodeBuilder start = b.Node("start")
            .Say(Req.ZombiesNear, "Keep your voice down, something is moving out there. What do you need?", 4)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Renowned)), "They tell stories about you in the next street. Welcome, always. What do you need?", 3)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Trusted)), "You, I trust. Ask what you like.", 3)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Respected)), "Back again. People speak well of you. What do you need?", 3)
            .Say(Req.FirstMeeting, voice.First, 3)
            .Say(Req.Met, voice.Back, 2)
            .Say(voice.Back);
        if (extra != null)
        {
            start.Say(Req.FirstMeeting, extra.First, 3)
                .Say(Req.Met, extra.Return, 2)
                .Say(Req.All(Req.Met, Req.Trust(2), Req.Not(Req.Trust(3))), extra.Trusting, 2)
                .Say(Req.All(Req.Met, Req.Trust(3)), extra.Friend, 2);
        }

        start
            .Choice("What do you do here?", "svc")
            .Choice("Take the welcome gift", "welcome", when: welcome, effects: [Fx.Flag("welcome.{id}")])
            .Choice("Who are you?", "about")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Say(location.Character.Tone switch
            {
                DialogueTone.Friendly => "Anything else, {player}?",
                DialogueTone.Grim => "What else.",
                DialogueTone.Jumpy => "Something else? Quickly.",
                DialogueTone.Practical => "What next?",
                DialogueTone.Funny => "Go on, I am not going anywhere. Literally.",
                _ => "Is there something else you would like?",
            })
            .Choice("What do you do here?", "svc")
            .Choice("Tell me about yourself.", "about")
            .Choice("Just talking for a while.", "chat")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("I brought you something.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Goodbye.", "bye");
        NodeBuilder greeting = b.Node("welcome").Say(voice.Gift);
        List<DialogueEffect> gift = [];
        if (giftItem.Length > 0)
        {
            gift.Add(Fx.Give(giftItem, giftCount));
        }

        if (giftHint.Length > 0)
        {
            gift.Add(Fx.Hint(giftHint));
        }

        greeting.OnEnter([.. gift]).Choice("Thank you.", "hub");
        b.Node("about")
            .Say(voice.About)
            .Choice("How did you come to be here?", "about.past")
            .Choice("What can you do for me?", "svc")
            .Choice("Back", "hub");
        NodeBuilder past = b.Node("about.past")
            .Say(voice.Past)
            .Choice("Just talking for a while.", "chat");
        if (LegendaryRules.PlaceGift(location.Key) is { } named)
        {
            past.Choice("Is there something you would hand to a friend?", "named", when: Req.All(Req.Trust(LegendaryRules.GiftTrust), Req.Not(Req.SpeakerFlag("named.{id}"))));
            b.Node("named")
                .Say(LegendaryRules.GiftLine(named))
                .OnEnter(Fx.Give(named, 1), Fx.Flag("named.{id}"))
                .Choice("I will look after it.", "hub");
        }

        past.Choice("Back", "hub");
        b.Node("chat")
            .Say(voice.Chat[0])
            .Choice("Go on.", "chat.more")
            .Choice("Back", "hub");
        b.Node("chat.more")
            .Say(Req.Visits(2), voice.Chat[2], 2)
            .Say(voice.Chat[1])
            .Choice("I know what you mean.", "chat")
            .Choice("Back", "hub");
        b.Node("svc")
            .Say(Req.Not(open), ClosedLine(location), 5)
            .Say(voice.Work);
        AddService(b, location, open);
        b.Node("svc").Choice("Never mind.", "hub");
        b.Node("svc.done")
            .Say(DoneLine(location.Character.Tone))
            .Choice("Anything else at the counter?", "svc")
            .Choice("Back", "hub");
        AddRumors(b, 0, 0, 0, true);
        b.Node("rumor").Say(Req.Always, voice.Rumors, 9);
        AddGift(b);
        b.Node("bye")
            .Say(voice.Bye)
            .Choice("Leave", null);
        return PanelLinks.Apply(b.Build());
    }

    private static string ClosedLine(SpecialLocation location)
    {
        SpecialRule rule = location.Rule;
        if (rule.FromDay > 1)
        {
            return $"Not yet. I am still getting the place in order. Give it until day {rule.FromDay}, and come back.";
        }

        if (rule.Reputation > 1)
        {
            return "I deal with people the district speaks well of. Take some work from the contract board, and come back with a name.";
        }

        return "I do not know you well enough. Bring me something for the pot, a little food or medicine, and we will see.";
    }

    private static string DoneLine(DialogueTone tone)
        => tone switch
        {
            DialogueTone.Friendly => "There you go. Anything else?",
            DialogueTone.Grim => "Done. Next.",
            DialogueTone.Jumpy => "Done, done. Anything else?",
            DialogueTone.Practical => "Done. A fair deal is a good deal.",
            DialogueTone.Funny => "Sold! I should write that down. I will not.",
            _ => "There. Is there anything else?",
        };

    /// <summary>Returns the lower case name of an item for a line.</summary>
    internal static string ItemName(string item)
        => ItemCatalog.Get(item).Name.ToLowerInvariant();

    /// <summary>Returns a count and an item name, such as 3 canned beans.</summary>
    internal static string Stack(string item, int count)
        => $"{count} {ItemName(item)}";
}
