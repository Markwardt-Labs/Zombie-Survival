namespace Markwardt.ZombieSurvival;

internal static partial class DialogueModules
{
    /// <summary>The small swaps the trader makes outside the stall: what they take and what they give. Each asks more than the goods are worth, like every deal of the stall.</summary>
    internal static readonly (string Take, int TakeCount, string Give, int GiveCount)[] Swaps =
    [
        ("scrap", 4, "bandage", 1),
        ("bar", 3, "battery", 1),
        ("planks", 5, "fuel", 1),
    ];

    /// <summary>The odds and ends that are only good for trade: no offer of the stall asks for them, so the trader takes them on the side, listed only when carried.</summary>
    internal static readonly (string Take, int TakeCount, string Give, int GiveCount)[] Keepsakes =
    [
        ("chalk", 2, "battery", 1),
        ("signalmirror", 1, "soup", 2),
        ("pocketwatch", 1, "painkillers", 1),
        ("harmonica", 1, "bandage", 2),
        ("leathergloves", 1, "bandage", 1),
        ("silverspoon", 1, "battery", 1),
        ("relic", 1, "bandage", 1),
    ];

    /// <summary>Builds the tree of the wandering trader.</summary>
    internal static DialogueTree Trader()
    {
        DialogueBuilder b = new("trader");
        DialogueCondition rumors = Req.AnyRumor(RumorList(0, 0, 1, false));
        b.Node("start")
            .OnEnter(Fx.Flag("trader.met"))
            .Say(Req.ZombiesNear, "Not now, not now, with those things about. Make it quick.", 4)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Renowned)), "{player}! They tell stories about you in the next street. For you, a fair hand. What will it be?", 3)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Trusted)), "Friends of the base get a fair hand here, {player}. What will it be?", 3)
            .Say(Req.All(Req.Met, Req.StandingAtLeast(StandingTier.Respected)), "Back again. People speak well of you. What will it be?", 3)
            .Say("Step up. I am {name}. What will it be?")
            .Voice(
                "Step up, step up! I am {name}, wandering trader. Fair deals for honest folk.",
                "{name}. I trade. I do not argue. Well, a little.",
                "Easy now. I am {name}, I trade, I do not want trouble. Buy or move along.",
                "{name}. Barter only: show me what you carry and I will show you what I have.",
                "Welcome to {name}'s fine mobile emporium. Everything is for sale except my dignity.",
                "Welcome, friend. I am {name}. Take your time looking.",
                Req.FirstMeeting,
                2)
            .Voice(
                "Back again, {player}! My best customer, and my only one. What will it be?",
                "You again. Fine. What do you need?",
                "Oh, it is you. Good. Keep it quick and keep your eyes open.",
                "Back so soon. Good. What are we trading?",
                "{player}! My favorite sucker, I mean customer. Come in.",
                "Welcome back. I hoped you would come by.",
                Req.Met,
                2)
            .Choice("Show me your goods.", "hub", effects: [Fx.OpenTrade()])
            .Choice("What are you buying and selling?", "stock")
            .Choice("Can we haggle?", "haggle")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Tell me about yourself.", "about")
            .Choice("Goodbye.", "bye");
        b.Node("hub")
            .Voice(
                "Anything else, {player}?",
                "What else.",
                "Something else? Quickly.",
                "What next?",
                "Anything else? Business is booming, as you can see.",
                "Is there something else you would like?")
            .Voice(
                "Still looking? Look all you like, {player}.",
                "Yes? Speak up.",
                "Anything more? I keep checking the corner.",
                "What else can I do for you?",
                "Go on, empty my cart. I dare you.",
                "I have time, if you do.")
            .Choice("Show me your goods.", "hub", effects: [Fx.OpenTrade()])
            .Choice("What are you buying and selling?", "stock")
            .Choice("Can we haggle?", "haggle")
            .Choice("Heard anything useful?", "rumor", when: rumors)
            .Choice("Tell me about yourself.", "about")
            .Choice("Goodbye.", "bye");
        b.Node("stock")
            .Say("Today I carry {sells}. I take {buys}. Every deal asks a quarter more than the goods are worth. That is how I eat.")
            .Say("The cart holds {sells} today. I am after {buys}. A quarter over, same as ever. My feet are not free.")
            .Say("{sells}: that is what I have. {buys}: that is what I want. The extra quarter pays for new soles.")
            .Say(Req.InDistrict(District.Suburbs, District.Midtown), "Out here I sell {sells}, and I take {buys}. Every deal asks a quarter more than the goods are worth, and I have a long walk home.", 2)
            .Choice("Any advice for a buyer?", "advice")
            .Choice("Back", "hub");
        NodeBuilder haggle = b.Node("haggle")
            .Voice(
                "Haggle? Everyone does. The stall prices are firm, but I will swap small things on the side.",
                "The stall prices are the stall prices. Small swaps I can do.",
                "Okay. Small things only. Quietly.",
                "Stall prices are fixed. I swap small goods for a fair margin.",
                "Haggling is a sport here. I always win, but I let you play.",
                "I cannot change the stall prices, but a few small swaps I can do.")
            .Voice(
                "The price is chalked. The pocket swaps are not.",
                "Prices do not move. Odds and ends might.",
                "Hsh. Not on the stall. In the hand.",
                "The board price stands. A side swap does not hurt it.",
                "You may argue with the sign. It never answers. I will swap, though.",
                "The cart has rules. My coat pockets have fewer.");
        NodeBuilder swaps = b.Node("swaps").Say("Small things on the side, quietly. Every swap still asks a little more than it gives.")
            .Say("Pocket goods. I take a bit more than I give, as is only manners.")
            .Say("Hold it low so the whole street does not queue up. I still come out ahead.");
        foreach ((string take, int takeCount, string give, int giveCount) in Swaps)
        {
            swaps.Choice($"Swap {Stack(take, takeCount)} for {Stack(give, giveCount)}", "haggle.done", needs: Req.Has(take, takeCount), why: $"You need {Stack(take, takeCount)}", effects: [Fx.Swap(take, takeCount, give, giveCount)]);
        }

        foreach ((string take, int takeCount, string give, int giveCount) in Keepsakes)
        {
            swaps.Choice($"Swap {Stack(take, takeCount)} for {Stack(give, giveCount)}", "haggle.done", when: Req.Has(take), needs: Req.Has(take, takeCount), why: $"You need {Stack(take, takeCount)}", effects: [Fx.Swap(take, takeCount, give, giveCount)]);
        }

        swaps.Choice("Back", "hub");
        haggle.Choice("Show me the small swaps", "hub", effects: [Fx.OpenTrade()]);
        haggle.Choice("A little something for a friend?", "haggle.friend", when: Req.All(Req.Trust(2), Req.Not(Req.SpeakerFlag("bonus.{id}"))), effects: [Fx.Give("scrap", 2), Fx.Flag("bonus.{id}")])
            .Choice("Back", "hub");
        b.Node("haggle.done")
            .Voice(
                "Pleasure doing business with you!",
                "Done. Next.",
                "Done, done. Now go, please.",
                "Done. A fair swap is a good swap.",
                "Sold! I should write that down. I will not.",
                "There you are. Thank you.")
            .Voice(
                "Handshake and done. Count your fingers.",
                "Done.",
                "Done. Put it away before somebody sees.",
                "Done. Both a little poorer, both a little better off.",
                "Marvelous. I have never been so slightly richer.",
                "All yours. Use it well.")
            .Choice("Another swap.", "swaps")
            .Choice("Back", "hub");
        b.Node("haggle.friend")
            .Say("Here, take it. Do not tell the others. They will all want one.")
            .Say("A bit of scrap I will never sell. Yours. Do not make me regret it.")
            .Choice("Thanks.", "hub");
        b.Node("about")
            .Voice(
                "I walk the streets and trade what I find. Everybody needs something, and somebody always has it.",
                "I have been on the road since before. I do not talk about it.",
                "I move every few minutes. Never sleep twice in the same place. That is how I am still here.",
                "Wandering trader. A route, a cart and a good memory for prices. That is all there is to it.",
                "A trader is a coward with a good business plan. I stay alive by being useful to everyone and dangerous to nobody.",
                "I try to bring something useful to wherever people have run out.")
            .Voice(
                "I had a shop with a bell on the door. Now the bell is on the cart.",
                "Name, cart, that is plenty.",
                "I push the cart. I listen for feet. Mostly feet.",
                "I keep a ledger. Who has nails, who needs soup. It is most of what I am.",
                "I was born to sell. The world simply had to end to prove it.",
                "People tell me things while I weigh their goods. I try to be kind with them.")
            .Choice("What is the road like?", "area")
            .Choice("Just talking for a while.", "chat")
            .Choice("I brought you something.", "gift", when: Req.All(Req.HasAny(GiftItems), c => c.Trust < DialogueState.MaxTrust))
            .Choice("Back", "hub");
        AddArea(b, true, rumors);
        AddRumors(b, 1, 0, 1, false);
        AddAdvice(b);
        AddLore(b);
        b.Node("advice.own")
            .Say("Carry things you do not need and ask what I want. I always take what I can resell. A full pack of odds and ends is a better wallet than any coin.")
            .Say("Look at what I am asking for before you go out looting. Half my best customers shop on the way home, not on the way out.")
            .Choice("Anything else?", "advice")
            .Choice("Back", "hub");
        AddChat(b);
        AddGift(b);
        AddBye(b);
        return b.Build();
    }
}
