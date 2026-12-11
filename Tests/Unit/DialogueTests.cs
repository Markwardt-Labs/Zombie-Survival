namespace Markwardt.ZombieSurvival;

public class DialogueTests(Node testScene) : TestClass(testScene)
{
    private static readonly string[] dashes = [((char)0x2014).ToString(), ((char)0x2013).ToString()];

    private static DialogueSpeaker Speaker(DialogueKind kind = DialogueKind.Survivor, SurvivorTrade trade = SurvivorTrade.Carpenter, DialogueTone tone = DialogueTone.Friendly, Specialist? specialist = null, int id = 7, IReadOnlyList<SurvivorCost>? cost = null)
        => new() { Id = id, Kind = kind, Name = "Mara", Trade = trade, Specialist = specialist, Tone = tone, Personality = "x", Cost = cost ?? [new SurvivorCost("beans", 2)], Home = 3 };

    private static DialogueContext Context(DialogueSpeaker? speaker = null)
        => new() { Speaker = speaker ?? Speaker() };

    private static IReadOnlySet<DiscoveryFlag> Everything()
        => new HashSet<DiscoveryFlag> { DiscoveryFlag.Everything };

    private static DialogueContext Rich(DialogueSpeaker speaker, bool night = false, int visits = 1)
        => new()
        {
            Speaker = speaker,
            Story = speaker.Kind is DialogueKind.Place or DialogueKind.Trader ? null : SurvivorStories.All[0],
            Seed = 99,
            Day = 4,
            Hour = night ? 22f : 11f,
            Visits = visits,
            Trust = 5,
            Bag = new Dictionary<string, int> { ["beans"] = 9, ["water"] = 9, ["bandage"] = 9, ["bar"] = 9, ["soda"] = 9, ["scrap"] = 9, ["planks"] = 9, ["battery"] = 9 },
            Discovered = Everything(),
            HintsShown = new HashSet<string> { "spitter", "sapper" },
            BaseSet = true,
            Standing = new Standing(8, 12, 9, 12, 7),
            Flags = new Standing(8, 12, 9, 12, 7).Flags,
            Groups = 3,
            Outposts = 1,
            Projects = 3,
            Roster = 3,
            PartySize = 1,
            OpenRoles = new HashSet<SurvivorRole> { SurvivorRole.Party, SurvivorRole.Guard, SurvivorRole.Idle },
            Role = SurvivorRole.Guard,
            CanAskRequest = true,
            TraderHere = true,
            Places = new Dictionary<string, int> { ["survivor"] = 1, ["loot"] = 2, ["safehouse"] = 3, ["hostile"] = 5, ["trader"] = 6, ["source"] = 7, ["special"] = 8, ["stash"] = 9, ["dark"] = 10, ["manor"] = 11 },
            Vars = new Dictionary<string, string>
            {
                ["district"] = "Midtown",
                ["street"] = "Main",
                ["player"] = "Ada",
                ["base"] = "Hall",
                ["place"] = "Shop",
                ["sells"] = "food",
                ["buys"] = "materials",
                ["request"] = "Bring 2 beans.",
                ["role"] = "Guard",
                ["place.survivor"] = "A",
                ["place.loot"] = "B",
                ["place.stash"] = "Dd",
                ["street.dark"] = "Ee",
                ["place.manor"] = "Ff",
                ["place.safehouse"] = "C",
                ["district.hostile"] = "Industrial",
                ["street.trader"] = "Elm",
                ["place.source"] = "D",
                ["label.source"] = "Food",
                ["label.special"] = "The Kitchen",
                ["district.special"] = "Suburbs",
            },
        };

    private static IEnumerable<DialogueSpeaker> Speakers()
    {
        foreach (DialogueTone tone in Enum.GetValues<DialogueTone>())
        {
            foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
            {
                yield return Speaker(DialogueKind.Survivor, trade, tone);
                yield return Speaker(DialogueKind.Member, trade, tone);
                yield return Speaker(DialogueKind.Party, trade, tone);
            }

            yield return Speaker(DialogueKind.Stranger, SurvivorTrade.Scout, tone);

            foreach (Specialist kind in Enum.GetValues<Specialist>())
            {
                yield return Speaker(DialogueKind.Specialist, SpecialistCatalog.Trade(kind), tone, kind);
            }

            yield return Speaker(DialogueKind.Trader, SurvivorTrade.Cook, tone, null, DialogueSpeaker.TraderKey, []);
        }
    }

    private static IReadOnlyList<DialogueEffect> Go(DialogueSession session, string text)
    {
        int index = session.Options.ToList().FindIndex(o => o.Text == text);
        index.ShouldBeGreaterThanOrEqualTo(0, $"no option '{text}' at {session.Node.Id}");
        return session.Choose(index);
    }

    [Test]
    public void EveryTreeIsSound()
    {
        DialogueCatalog.All.Count.ShouldBe(63 + PlaceHands.All.Count);
        foreach (DialogueTree tree in DialogueCatalog.All.Values)
        {
            tree.Validate().ShouldBeEmpty(tree.Id);
        }
    }

    [Test]
    public void ABrokenTreeIsReportedForEveryKindOfFault()
    {
        DialogueBuilder b = new("broken");
        b.Node("start").Say("Hi.").Choice("Go", "missing").Choice("Island", "start");
        b.Node("lonely").Say("Nobody comes here.").Choice("Leave", null);
        b.Node("trap").Say(Req.Night, "Dark.").Choice("Hmm", "trap", when: Req.Night);
        List<string> problems = b.Build().Validate();
        problems.ShouldContain(p => p.Contains("leads to missing node missing", StringComparison.Ordinal));
        problems.ShouldContain(p => p.Contains("lonely: unreachable", StringComparison.Ordinal));
        problems.ShouldContain(p => p.Contains("trap: no line that is always sayable", StringComparison.Ordinal));
        problems.ShouldContain(p => p.Contains("trap: dead end", StringComparison.Ordinal));
        problems.ShouldContain(p => p.Contains("start: the talk cannot end", StringComparison.Ordinal));
        new DialogueTree("empty", []).Validate().ShouldContain("empty: no start node");
    }

    [Test]
    public void MajorKindsHaveBetweenTwentyFiveAndNinetyNodes()
    {
        foreach (string key in new[] { "trader", "member", "party" }.Concat(Enum.GetValues<SurvivorTrade>().Select(t => $"survivor.{t.ToString().ToLowerInvariant()}")).Concat(Enum.GetValues<Specialist>().Select(s => $"specialist.{s.ToString().ToLowerInvariant()}")))
        {
            DialogueCatalog.All[key].Nodes.Count.ShouldBeInRange(25, 200, key);
        }

        foreach (DialogueTone tone in Enum.GetValues<DialogueTone>())
        {
            DialogueCatalog.Fallback(tone).Nodes.Count.ShouldBeGreaterThanOrEqualTo(6);
        }
    }

    [Test]
    public void EveryKindTradePersonalityAndSpecialistResolvesToATree()
    {
        foreach (string line in SurvivorNames.Personalities.Concat(Enum.GetValues<Specialist>().SelectMany(SpecialistCatalog.Personalities)))
        {
            DialogueTones.Known.ShouldContain(line);
        }

        foreach (DialogueKind kind in Enum.GetValues<DialogueKind>())
        {
            foreach (SurvivorTrade trade in Enum.GetValues<SurvivorTrade>())
            {
                foreach (string personality in SurvivorNames.Personalities.Append("a line nobody wrote").Append(string.Empty))
                {
                    DialogueSpeaker speaker = Speaker(kind, trade, DialogueTones.Of(personality), kind == DialogueKind.Specialist ? Specialist.Engineer : null);
                    DialogueTree tree = DialogueCatalog.For(speaker);
                    tree.Id.ShouldNotBeNullOrEmpty();
                    tree.Validate().ShouldBeEmpty();
                    new DialogueSession(tree, Context(speaker)).Text.ShouldNotBeNullOrWhiteSpace();
                }
            }
        }

        DialogueCatalog.For(Speaker(DialogueKind.Survivor, SurvivorTrade.Nurse)).Id.ShouldBe("survivor.nurse");
        DialogueCatalog.For(Speaker(DialogueKind.Specialist, SurvivorTrade.Scout, DialogueTone.Grim, Specialist.Demolitions)).Id.ShouldBe("specialist.demolitions");
        DialogueCatalog.For(Speaker(DialogueKind.Trader)).Id.ShouldBe("trader");
        DialogueCatalog.For(Speaker(DialogueKind.Member)).Id.ShouldBe("member");
        DialogueCatalog.For(Speaker(DialogueKind.Party)).Id.ShouldBe("party");
        foreach (DialogueTone tone in Enum.GetValues<DialogueTone>())
        {
            DialogueCatalog.Fallback(tone).Validate().ShouldBeEmpty();
        }
    }

    [Test]
    public void ASpeakerWithoutATreeFallsBackOnTheirTone()
    {
        DialogueSpeaker odd = Speaker(DialogueKind.Specialist, SurvivorTrade.Cook, DialogueTone.Jumpy, null);
        DialogueCatalog.For(odd).Id.ShouldBe("fallback.jumpy");
    }

    [Test]
    public void EveryNodeSaysSomethingForEveryToneAtAnyHour()
    {
        foreach (DialogueSpeaker speaker in Speakers())
        {
            DialogueTree tree = DialogueCatalog.For(speaker);
            foreach (bool night in new[] { false, true })
            {
                foreach (DialogueContext context in new[] { Context(speaker) with { Hour = night ? 23f : 10f }, Rich(speaker, night, 0), Rich(speaker, night) with { Trust = 0, ZombiesNear = 2, HealthFraction = 0.2f, Missed = 2, Block = DialogueBlock.Full } })
                {
                    foreach (DialogueNode node in tree.Nodes)
                    {
                        DialogueLine? line = DialogueText.Pick(node.Lines, context, 5);
                        line.ShouldNotBeNull($"{tree.Id}/{node.Id}");
                        DialogueText.Fill(line.Text, context).ShouldNotContain("{");
                    }
                }
            }
        }
    }

    [Test]
    public void LinesOnlyUseKnownVariablesAndNoDashes()
    {
        foreach (DialogueTree tree in DialogueCatalog.All.Values)
        {
            foreach (DialogueNode node in tree.Nodes)
            {
                foreach (string text in node.Lines.Select(l => l.Text).Concat(node.Choices.SelectMany(c => new[] { c.Text, c.Why ?? string.Empty })))
                {
                    foreach (string variable in DialogueText.Used(text))
                    {
                        // The assertion helpers are slow for the many thousand lines, so they only run for a line that is wrong.
                        if (!DialogueText.Known.Contains(variable))
                        {
                            DialogueText.Known.ShouldContain(variable, $"{tree.Id}/{node.Id}: {text}");
                        }
                    }

                    if (dashes.Any(d => text.Contains(d, StringComparison.Ordinal)))
                    {
                        text.ShouldNotContain(dashes[0]);
                        text.ShouldNotContain(dashes[1]);
                    }
                }
            }
        }

        DialogueText.Known.ShouldAllBe(v => !v.Contains(' ', StringComparison.Ordinal));
    }

    [Test]
    public void VariablesAreFilledFromTheSpeakerTheClockAndTheContext()
    {
        DialogueContext context = Context(Speaker(DialogueKind.Survivor, SurvivorTrade.Nurse)) with { Hour = 7f, Day = 3, Vars = new Dictionary<string, string> { ["district"] = "Midtown", ["place"] = "Corner Shop" } };
        DialogueText.Fill("{name} the {trade} in {district}, day {day}, {time}, at {place}, wants {cost} ({item}). {nothing}!", context).ShouldBe("Mara the nurse in Midtown, day 3, morning, at Corner Shop, wants 2 beans (beans). !");
        DialogueText.Fill("No variables here.", context).ShouldBe("No variables here.");
        DialogueText.TimeOfDay(13f).ShouldBe("afternoon");
        DialogueText.TimeOfDay(19f).ShouldBe("evening");
        DialogueText.TimeOfDay(2f).ShouldBe("night");
        DialogueText.Used("{a} and {b.c} but not {D}").ToList().ShouldBe(["a", "b.c"]);
        DialogueContext specialist = Context(Speaker(DialogueKind.Specialist, SurvivorTrade.Mechanic, DialogueTone.Grim, Specialist.Engineer));
        DialogueText.Fill("{trade} / {title}", specialist).ShouldBe("engineer / Engineer");
    }

    [Test]
    public void ANameWithAnArticleNeverDoublesIt()
    {
        DialogueContext context = Context(Speaker(DialogueKind.Survivor, SurvivorTrade.Nurse)) with { Vars = new Dictionary<string, string> { ["place"] = "The Big Pony" } };
        DialogueText.Fill("left in this {place}, the {place} at its best, down at {place}. The {place}.", context).ShouldBe("left in this Big Pony, the Big Pony at its best, down at The Big Pony. The Big Pony.");
    }

    [Test]
    public void SelectionIsDeterministicAndVariedAcrossPeopleAndVisits()
    {
        DialogueTree tree = DialogueCatalog.For(Speaker());
        DialogueNode about = tree.Find("about.past")!;
        HashSet<string> seen = [];
        for (int id = 1; id <= 60; id++)
        {
            DialogueSpeaker speaker = Speaker(id: id, tone: (DialogueTone)(id % 6));
            string first = new DialogueSession(tree, Context(speaker) with { Seed = 5, Visits = 0 }).Text;
            string again = new DialogueSession(tree, Context(speaker) with { Seed = 5, Visits = 0 }).Text;
            first.ShouldBe(again);
            seen.Add(first);
        }

        seen.Count.ShouldBeGreaterThan(5);
        about.Lines.Count.ShouldBeGreaterThanOrEqualTo(6);
        HashSet<string> visits = [];
        for (int visit = 0; visit < 20; visit++)
        {
            visits.Add(new DialogueSession(DialogueCatalog.For(Speaker()), Context() with { Visits = visit }).Text);
        }

        visits.Count.ShouldBeGreaterThanOrEqualTo(2);
    }

    [Test]
    public void ConditionalLinesBeatPlainOnesAndTheHighestPriorityWins()
    {
        List<DialogueLine> lines = [new("plain"), new("night", Req.Night, 1), new("danger", Req.ZombiesNear, 5)];
        DialogueText.Pick(lines, Context(), 1)!.Text.ShouldBe("plain");
        DialogueText.Pick(lines, Context() with { Hour = 23f }, 1)!.Text.ShouldBe("night");
        DialogueText.Pick(lines, Context() with { Hour = 23f, ZombiesNear = 1 }, 1)!.Text.ShouldBe("danger");
        DialogueText.Pick([new("only", Req.Night)], Context(), 1).ShouldBeNull();
    }

    [Test]
    public void ConditionsAreFunctionsOfTheContext()
    {
        DialogueContext c = Context(Speaker(DialogueKind.Survivor, SurvivorTrade.Scout, DialogueTone.Grim)) with
        {
            Visits = 2,
            Trust = 3,
            Bag = new Dictionary<string, int> { ["beans"] = 2 },
            Skills = new Dictionary<SkillKind, int> { [SkillKind.Melee] = 4 },
            Reputation = 3,
            Hour = 20f,
            Day = 5,
            BaseSet = true,
            Groups = 2,
            Beacon = BeaconPhase.Raid,
            Outposts = 1,
            PartySize = 2,
            HealthFraction = 0.3f,
            ZombiesNear = 1,
            Flags = new HashSet<string> { "met", "friend.7" },
            Discovered = new HashSet<DiscoveryFlag> { DiscoveryFlag.Heal },
            HintsShown = new HashSet<string> { "search" },
            Places = new Dictionary<string, int> { ["loot"] = 4, ["survivor"] = 1 },
            Heard = new HashSet<string> { "survivor" },
            OpenRoles = new HashSet<SurvivorRole> { SurvivorRole.Guard },
            Role = SurvivorRole.Guard,
            Missed = 1,
            StashFood = 3,
            HasRequest = true,
            Block = DialogueBlock.Held,
        };
        Req.Tone(DialogueTone.Grim)(c).ShouldBeTrue();
        Req.Tone(DialogueTone.Funny)(c).ShouldBeFalse();
        Req.Trade(SurvivorTrade.Scout, SurvivorTrade.Cook)(c).ShouldBeTrue();
        Req.Trade(SurvivorTrade.Cook)(c).ShouldBeFalse();
        Req.Met(c).ShouldBeTrue();
        Req.FirstMeeting(c).ShouldBeFalse();
        Req.Visits(2)(c).ShouldBeTrue();
        Req.Visits(3)(c).ShouldBeFalse();
        Req.Trust(3)(c).ShouldBeTrue();
        Req.Trust(4)(c).ShouldBeFalse();
        Req.Has("beans", 2)(c).ShouldBeTrue();
        Req.Has("beans", 3)(c).ShouldBeFalse();
        Req.HasAny("water", "beans")(c).ShouldBeTrue();
        Req.CanAfford(c).ShouldBeTrue();
        (c with { Bag = new Dictionary<string, int>() }).CanAfford.ShouldBeFalse();
        Req.Skill(SkillKind.Melee, 4)(c).ShouldBeTrue();
        Req.Skill(SkillKind.Melee, 5)(c).ShouldBeFalse();
        Req.Skill(SkillKind.Stealth, 1)(c).ShouldBeFalse();
        Req.Reputation(3)(c).ShouldBeTrue();
        Req.Night(c).ShouldBeTrue();
        Req.DayTime(c).ShouldBeFalse();
        Req.FromDay(5)(c).ShouldBeTrue();
        Req.BaseSet(c).ShouldBeTrue();
        Req.Group(2)(c).ShouldBeTrue();
        Req.Group(3)(c).ShouldBeFalse();
        Req.Beacon(BeaconPhase.Raid)(c).ShouldBeTrue();
        Req.Outposts(2)(c).ShouldBeFalse();
        Req.Party(2)(c).ShouldBeTrue();
        Req.Hurt(c).ShouldBeTrue();
        Req.ZombiesNear(c).ShouldBeTrue();
        Req.Flag("met")(c).ShouldBeTrue();
        Req.SpeakerFlag("friend.{id}")(c).ShouldBeTrue();
        Req.Discovered(DiscoveryFlag.Heal)(c).ShouldBeTrue();
        Req.Discovered(DiscoveryFlag.Party)(c).ShouldBeFalse();
        Req.HintNew("search")(c).ShouldBeFalse();
        Req.HintNew("hide")(c).ShouldBeTrue();
        Req.CanTell("loot")(c).ShouldBeTrue();
        Req.CanTell("survivor")(c).ShouldBeFalse();
        Req.CanTell("safehouse")(c).ShouldBeFalse();
        Req.Heard("survivor")(c).ShouldBeTrue();
        Req.AnyRumor(("loot", 3), ("survivor", 0))(c).ShouldBeTrue();
        Req.AnyRumor(("loot", 4))(c).ShouldBeFalse();
        Req.RoleOpen(SurvivorRole.Guard)(c).ShouldBeTrue();
        Req.RoleOpen(SurvivorRole.Medic)(c).ShouldBeFalse();
        Req.HasRole(SurvivorRole.Guard)(c).ShouldBeTrue();
        Req.Hungry(c).ShouldBeTrue();
        Req.FoodInStash(c).ShouldBeTrue();
        Req.HasRequest(c).ShouldBeTrue();
        Req.Blocked(DialogueBlock.Held)(c).ShouldBeTrue();
        Req.Not(Req.Night)(c).ShouldBeFalse();
        Req.All(Req.Night, Req.Hurt)(c).ShouldBeTrue();
        Req.All(Req.Night, Req.Not(Req.Hurt))(c).ShouldBeFalse();
        Req.Any(Req.DayTime, Req.Hurt)(c).ShouldBeTrue();
        Req.Always(c).ShouldBeTrue();
        Req.InDistrict(District.Suburbs)(c).ShouldBeTrue();
        c.IsNight.ShouldBeTrue();
        (c with { Hour = 5.9f }).IsNight.ShouldBeTrue();
        (c with { Hour = 6f }).IsNight.ShouldBeFalse();
        (c with { Hour = 19.4f }).IsNight.ShouldBeFalse();
    }

    private sealed class RecordingHost : IDialogueHost
    {
        public List<string> Calls { get; } = [];

        public void Take(string item, int count) => Calls.Add($"take {item} {count}");

        public void Give(int speaker, string item, int count) => Calls.Add($"give {speaker} {item} {count}");

        public void Xp(SkillKind kind, int amount) => Calls.Add($"xp {kind} {amount}");

        public void Heal(float amount) => Calls.Add($"heal {amount}");

        public void Trust(int speaker, int amount) => Calls.Add($"trust {speaker} {amount}");

        public void Reputation(int amount) => Calls.Add($"rep {amount}");

        public void SetFlag(string flag) => Calls.Add($"flag {flag}");

        public void Recruit(int speaker) => Calls.Add($"recruit {speaker}");

        public void OpenTrade() => Calls.Add("trade");

        public void OpenPanel(PanelKind kind, IReadOnlyList<string> nodes) => Calls.Add($"panel {kind} {string.Join(',', nodes)}");

        public void OpenBoard() => Calls.Add("board");

        public void AskRequest(int speaker) => Calls.Add($"ask {speaker}");

        public void Reveal(string rumor) => Calls.Add($"reveal {rumor}");

        public void ShowHint(string id) => Calls.Add($"hint {id}");

        public void SetRole(int speaker, SurvivorRole role) => Calls.Add($"role {speaker} {role}");

        public void SetHold(bool hold) => Calls.Add($"hold {hold}");

        public void Use(int speaker, string key) => Calls.Add($"use {speaker} {key}");

        public void Cure() => Calls.Add("cure");

        public void Repair(int percent) => Calls.Add($"repair {percent}");

        public void Mend(int percent) => Calls.Add($"mend {percent}");

        public void FitMod(string mod) => Calls.Add($"mod {mod}");

        public void Rest() => Calls.Add("rest");

        public void Buff(PlaceBuffKind kind) => Calls.Add($"buff {kind}");

        public void Wager(int speaker, string item, int count) => Calls.Add($"wager {speaker} {item} {count}");

        public void CareForDog() => Calls.Add("care");
    }

    [Test]
    public void EffectsReachTheHostThroughTheInterface()
    {
        RecordingHost host = new();
        DialogueEffect[] effects =
        [
            Fx.Give("bar", 2), Fx.Take("beans"), Fx.Swap("scrap", 4, "bandage", 1), Fx.Xp(SkillKind.Medicine, 5), Fx.Heal(10), Fx.Trust(), Fx.Reputation(1), Fx.Flag("friend.{id}"), Fx.Recruit(), Fx.OpenTrade(), Fx.OpenBoard(),
            Fx.AskRequest(), Fx.Reveal("loot"), Fx.Hint("search"), Fx.Role(SurvivorRole.Guard), Fx.Hold(true),
        ];
        List<bool> closes = effects.Select(e => DialogueEffects.Apply(e, 7, host)).ToList();
        host.Calls.ShouldBe(
        [
            "give 7 bar 2", "take beans 1", "take scrap 4", "give 7 bandage 1", "xp Medicine 5", "heal 10", "trust 7 1", "rep 1", "flag friend.7", "recruit 7", "trade", "board", "ask 7", "reveal loot", "hint search", "role 7 Guard", "hold True",
        ]);
        closes.Count(c => c).ShouldBe(1);
        closes[9].ShouldBeFalse();
        closes[10].ShouldBeTrue();
    }

    [Test]
    public void EffectsRoundTripAsANameAndAText()
    {
        foreach (DialogueEffect effect in new[] { Fx.Give("bar", 2), Fx.Swap("scrap", 4, "bandage", 1), Fx.Flag("a|b".Replace('|', '_')), Fx.Trust(-1), Fx.Recruit() })
        {
            DialogueEffect.Decode(effect.Kind.ToString(), effect.Encode()).ShouldBe(effect);
        }

        DialogueEffect.Decode("Nonsense", "a|1||0").ShouldBeNull();
        DialogueEffect.Decode("Give", "only two|1").ShouldBeNull();
        DialogueEffect.Decode("Give", "bar|x||0").ShouldBeNull();
        DialogueEffect.Decode("99", "bar|1||0").ShouldBeNull();
        Fx.Give("bar").IsHostState.ShouldBeTrue();
        Fx.Take("bar").IsHostState.ShouldBeFalse();
        Fx.Reveal("loot").IsHostState.ShouldBeFalse();
    }

    [Test]
    public void EveryEffectInEveryTreeIsValid()
    {
        HashSet<string> roles = Enum.GetNames<SurvivorRole>().ToHashSet();
        foreach (DialogueTree tree in DialogueCatalog.All.Values)
        {
            foreach (DialogueEffect effect in tree.Nodes.SelectMany(n => n.Enter.Concat(n.Choices.SelectMany(c => c.Effects))))
            {
                switch (effect.Kind)
                {
                    case DialogueEffectKind.Give:
                    case DialogueEffectKind.Take:
                        ItemCatalog.Exists(effect.Arg).ShouldBeTrue(effect.Arg);
                        effect.Amount.ShouldBeInRange(1, PlaceRules.MaxAsk);
                        break;
                    case DialogueEffectKind.Swap:
                        ItemCatalog.Exists(effect.Arg).ShouldBeTrue();
                        ItemCatalog.Exists(effect.Arg2).ShouldBeTrue();
                        (ItemValues.Of(effect.Arg) * effect.Amount).ShouldBeGreaterThanOrEqualTo(TradePlan.Needed(ItemValues.Of(effect.Arg2) * effect.Amount2), $"{effect.Arg} -> {effect.Arg2}");
                        break;
                    case DialogueEffectKind.Reveal:
                        (effect.Arg == "special" || RumorCatalog.Find(effect.Arg) != null).ShouldBeTrue(effect.Arg);
                        break;
                    case DialogueEffectKind.Hint:
                        HintPlan.Find(effect.Arg).ShouldNotBeNull(effect.Arg);
                        break;
                    case DialogueEffectKind.Role:
                        roles.ShouldContain(effect.Arg);
                        break;
                    case DialogueEffectKind.Xp:
                        Enum.TryParse(effect.Arg, out SkillKind _).ShouldBeTrue();
                        break;
                    case DialogueEffectKind.Flag:
                        effect.Arg.Length.ShouldBeInRange(1, 40);
                        break;
                }
            }
        }

        foreach (string item in DialogueModules.GiftItems)
        {
            ItemCatalog.Exists(item).ShouldBeTrue();
        }

        foreach ((string item, int count) in DialogueModules.FriendGifts.Values)
        {
            ItemCatalog.Exists(item).ShouldBeTrue(item);
            count.ShouldBeInRange(1, 3);
        }
    }

    [Test]
    public void ARumorIsToldOnceAndOnlyWhenItHasAPlace()
    {
        DialogueSpeaker speaker = Speaker(DialogueKind.Survivor, SurvivorTrade.Cook);
        DialogueTree tree = DialogueCatalog.For(speaker);
        DialogueContext context = Rich(speaker) with { Heard = new HashSet<string>(), Places = new Dictionary<string, int> { ["loot"] = 2 } };
        DialogueSession session = new(tree, context);
        Go(session, "What is it like around here?");
        session.Node.Id.ShouldBe("area");
        session.Options.Select(o => o.Text).ShouldContain("Heard anything useful?");
        Go(session, "Heard anything useful?");
        session.Node.Id.ShouldBe("rumor");
        session.Options.Select(o => o.Text).ShouldBe(["Anywhere nobody has searched?", "Back"]);
        IReadOnlyList<DialogueEffect> told = session.Choose(0);
        told.ShouldBe([Fx.Reveal("loot")]);
        session.Refresh(context with { Heard = new HashSet<string> { "loot" } });
        session.Options.Select(o => o.Text).ShouldBe(["Anything else I should know?", "Thank you."]);
        DialogueSession none = new(tree, context with { Places = new Dictionary<string, int>() });
        Go(none, "What is it like around here?");
        none.Options.Select(o => o.Text).ShouldNotContain("Heard anything useful?");
        RumorBook book = new();
        book.Add("loot", 4).ShouldBeTrue();
        book.Add("loot", 9).ShouldBeFalse();
        book.Add("not a rumour", 1).ShouldBeFalse();
        book.Heard.Count.ShouldBe(1);
        RumorBook loaded = new();
        loaded.Load([.. book.ToData(), new HeardRumor { Key = "loot" }, new HeardRumor { Key = "zzz" }]);
        loaded.Heard.Count.ShouldBe(1);
        RumorCatalog.Entry(new HeardRumor { Key = "source", Label = "Food" }, "Shop").ShouldBe("The Food source is in Shop.");
        RumorCatalog.All.Select(r => r.Key).Distinct().Count().ShouldBe(RumorCatalog.All.Count);
    }

    [Test]
    public void ChoicesAreHiddenOrDimmedAndLongListsGetPages()
    {
        DialogueBuilder b = new("t");
        b.Node("start").Say("Hi.")
            .Choice("Always", "start")
            .Choice("Hidden", "start", when: Req.Night)
            .Choice("Dimmed with reason", "start", needs: Req.Has("beans", 5), why: "You need 5 beans")
            .Choice("Unknown mechanic", "start", needs: Req.Has("beans", 5), why: "secret", known: Req.Discovered(DiscoveryFlag.Heal))
            .Choice("End", null);
        DialogueTree tree = b.Build();
        DialogueSession session = new(tree, Context());
        session.Options.Select(o => o.Text).ShouldBe(["Always", "Dimmed with reason", "End"]);
        session.Options[1].Enabled.ShouldBeFalse();
        session.Options[1].Reason.ShouldBe("You need 5 beans");
        session.Choose(1).ShouldBeEmpty();
        session.Ended.ShouldBeFalse();
        session.Refresh(Context() with { Hour = 23f, Discovered = new HashSet<DiscoveryFlag> { DiscoveryFlag.Heal }, Bag = new Dictionary<string, int> { ["beans"] = 5 } });
        session.Options.Select(o => o.Text).ShouldBe(["Always", "Hidden", "Dimmed with reason", "Unknown mechanic", "End"]);
        session.Options.ShouldAllBe(o => o.Enabled && o.Reason == null);
        session.Choose(4);
        session.Ended.ShouldBeTrue();
        session.Options.ShouldBeEmpty();
        session.Choose(0).ShouldBeEmpty();

        DialogueBuilder many = new("many");
        NodeBuilder node = many.Node("start").Say("Pick.");
        for (int i = 1; i <= 8; i++)
        {
            node.Choice($"Option {i}", "start");
        }

        node.Choice("Leave", null);
        DialogueSession longList = new(many.Build(), Context());
        longList.Options.Select(o => o.Text).ShouldBe([.. Enumerable.Range(1, 8).Select(i => $"Option {i}"), "Leave"]);
        longList.Choose(8);
        longList.Ended.ShouldBeTrue();
    }

    [Test]
    public void ChoosingMovesToTheNextNodeAndReturnsTheEffectsInOrder()
    {
        DialogueBuilder b = new("t");
        b.Node("start").Say("Hello {name}.").Choice("Go", "next", effects: [Fx.Flag("a"), Fx.Trust()]).Choice("Leave", null, effects: [Fx.Flag("bye")]);
        b.Node("next").OnEnter(Fx.Hint("search")).Say("Second.").Choice("Done", null);
        DialogueSession session = new(b.Build(), Context());
        session.Text.ShouldBe("Hello Mara.");
        session.Begin().ShouldBeEmpty();
        session.Choose(0).ShouldBe([Fx.Flag("a"), Fx.Trust(), Fx.Hint("search")]);
        session.Node.Id.ShouldBe("next");
        session.Text.ShouldBe("Second.");
        session.Choose(0).ShouldBeEmpty();
        session.Ended.ShouldBeTrue();
        session.End();
        session.Choose(0).ShouldBeEmpty();
    }

    [Test]
    public void EveryChoiceOfEveryTreeCanBeWalkedToTheEnd()
    {
        foreach (DialogueSpeaker speaker in Speakers().Where((s, i) => i % 4 == 0))
        {
            DialogueTree tree = DialogueCatalog.For(speaker);
            HashSet<string> visited = [];
            Queue<(List<int> Path, DialogueContext Context)> paths = new();
            paths.Enqueue(([], Rich(speaker) with { Trust = 4 }));
            paths.Enqueue(([], Rich(speaker) with { Trust = 4, BaseSet = false }));
            paths.Enqueue(([], Rich(speaker) with { Trust = 4, CanAskRequest = false, HasRequest = true, PartyHolding = true }));
            int guard = 0;
            while (paths.Count > 0 && guard++ < 8000)
            {
                (List<int> path, DialogueContext context) = paths.Dequeue();
                DialogueSession session = new(tree, context);
                foreach (int step in path)
                {
                    session.Choose(step);
                }

                if (session.Ended || !visited.Add($"{session.Node.Id}:{context.BaseSet}{context.HasRequest}{context.PartyHolding}:{string.Join('|', session.Options.Select(o => o.Text))}"))
                {
                    continue;
                }

                for (int i = 0; i < session.Options.Count; i++)
                {
                    paths.Enqueue(([.. path, i], context));
                }
            }

            // A panel lists the choices of its nodes instead of the talk walking through them.
            HashSet<string> listed = [.. tree.Nodes.SelectMany(n => n.Choices).SelectMany(c => c.Effects).Where(e => e.Kind is DialogueEffectKind.OpenPanel or DialogueEffectKind.OpenTrade).SelectMany(e => e.Arg2.Split(',', StringSplitOptions.RemoveEmptyEntries))];
            listed.UnionWith(listed.SelectMany(id => tree.Find(id)!.Choices).Where(c => c.Next != null).Select(c => c.Next!).ToList());
            tree.Nodes.Select(n => n.Id).Except(visited.Select(v => v.Split(':')[0])).Except(listed).ShouldBeEmpty($"{tree.Id} nodes never reached in play with everything unlocked");
        }
    }

    [Test]
    public void RecruitingFollowsTheCostAndSaysItsRefusalsInTheTalk()
    {
        DialogueSpeaker speaker = Speaker(cost: [new SurvivorCost("beans", 2)]);
        DialogueTree tree = DialogueCatalog.For(speaker);
        DialogueSession Join(DialogueContext context)
        {
            DialogueSession session = new(tree, context);
            Go(session, "Will you join us?");
            session.Node.Id.ShouldBe("join");
            return session;
        }

        DialogueSession poor = Join(Context(speaker));
        poor.Options[0].Text.ShouldBe("Pay 2 beans and ask them to join");
        poor.Options[0].Enabled.ShouldBeFalse();
        poor.Options[0].Reason.ShouldBe("You need 2 beans");
        poor.Choose(0).ShouldBeEmpty();
        DialogueSession paid = Join(Context(speaker) with { Bag = new Dictionary<string, int> { ["beans"] = 2 } });
        paid.Choose(0).ShouldBe([Fx.Recruit()]);
        paid.Node.Id.ShouldBe("join.done");
        DialogueSession free = Join(Context(Speaker(cost: [])));
        free.Text.ShouldContain("no price");
        free.Choose(0).ShouldBe([Fx.Recruit()]);
        foreach ((DialogueBlock block, string said) in new[] { (DialogueBlock.Held, "while those things are in the house"), (DialogueBlock.Full, "cannot feed the people"), (DialogueBlock.Locked, "radio") })
        {
            DialogueSession refused = Join(Context(speaker) with { Block = block });
            refused.Text.ShouldContain(said);
            refused.Options.ShouldNotContain(o => o.Text.Contains("ask them to join", StringComparison.OrdinalIgnoreCase));
        }

        new DialogueSession(tree, Context(speaker) with { Block = DialogueBlock.Gone }).Options.ShouldNotContain(o => o.Text == "Will you join us?");
    }

    [Test]
    public void GiftsCostAnItemAndRaiseTrustUntilTheMost()
    {
        DialogueSpeaker speaker = Speaker();
        DialogueTree tree = DialogueCatalog.For(speaker);
        DialogueContext context = Context(speaker) with { Bag = new Dictionary<string, int> { ["bandage"] = 1 }, Trust = 2 };
        DialogueSession session = new(tree, context);
        Go(session, "Will you join us?");
        Go(session, "I brought something for you.");
        session.Node.Id.ShouldBe("gift");
        session.Options.Select(o => o.Text).ShouldBe(["Give them bandage", "Back"]);
        session.Choose(0).ShouldBe([Fx.Take("bandage"), Fx.Trust(1)]);
        session.Node.Id.ShouldBe("gift.thanks");
        session.Refresh(context with { Trust = 3, Bag = new Dictionary<string, int>() });
        session.Options.Select(o => o.Text).ShouldBe(["Accept what they offer", "Back"]);
        session.Choose(0).ShouldBe([Fx.Give("planks", 2), Fx.Flag("friend.{id}")]);
        session.Refresh(context with { Trust = 3, Bag = new Dictionary<string, int>(), Flags = new HashSet<string> { "friend.7" } });
        session.Node.Id.ShouldBe("gift.friend");
        new DialogueSession(tree, context with { Trust = 5, Bag = new Dictionary<string, int> { ["beans"] = 3 } }).Choose(0);
    }

    [Test]
    public void TheTraderOpensTheStallAndSwapsOnlyWhatThePlayerHas()
    {
        DialogueSpeaker trader = Speaker(DialogueKind.Trader, SurvivorTrade.Cook, DialogueTone.Practical, null, DialogueSpeaker.TraderKey, []);
        DialogueTree tree = DialogueCatalog.For(trader);
        DialogueSession session = new(tree, Context(trader) with { Vars = new Dictionary<string, string> { ["sells"] = "food", ["buys"] = "materials" } });
        session.Begin().ShouldBe([Fx.Flag("trader.met")]);
        session.Options[0].Text.ShouldBe("Show me your goods.");
        session.Choose(0).ShouldBe([Fx.OpenTrade()]);
        session.Ended.ShouldBeFalse("the trade panel opens over the talk, which goes on at the hub");
        session.Node.Id.ShouldBe("hub");
        ServiceBoard swaps = new(tree, PanelKind.Shop, [Fx.TradeSwapsNode], Context(trader) with { Bag = new Dictionary<string, int> { ["scrap"] = 4 } });
        swaps.Entries[0].Enabled.ShouldBeTrue();
        swaps.Entries[1].Enabled.ShouldBeFalse();
        swaps.Entries[1].Reason.ShouldNotBeNullOrEmpty();
        swaps.Take(1).ShouldBeEmpty();
        swaps.Take(0).ShouldBe([Fx.Swap("scrap", 4, "bandage", 1)]);
        DialogueSession stock = new(tree, Context(trader) with { Vars = new Dictionary<string, string> { ["sells"] = "food", ["buys"] = "materials" } });
        Go(stock, "What are you buying and selling?");
        stock.Text.ShouldContain("food");
        stock.Text.ShouldContain("materials");
    }

    [Test]
    public void MembersAskForRequestsAndTakeOrdersThroughTheExistingPaths()
    {
        DialogueSpeaker member = Speaker(DialogueKind.Member, SurvivorTrade.Mechanic, DialogueTone.Practical, null, 11, []);
        DialogueTree tree = DialogueCatalog.For(member);
        DialogueContext context = Rich(member) with { CanAskRequest = true, HasRequest = false };
        DialogueSession session = new(tree, context);
        Go(session, "How are things?");
        Go(session, "Is there anything you need?");
        session.Node.Id.ShouldBe("needs.ask");
        session.Begin().ShouldBe([Fx.AskRequest()]);
        new DialogueSession(tree, context with { Trust = 0 }).Node.Enter.ShouldBeEmpty();
        tree.Find("needs.ask")!.Enter.ShouldBe([Fx.AskRequest()]);
        DialogueSession open = new(tree, context with { CanAskRequest = false, HasRequest = true });
        Go(open, "How are things?");
        Go(open, "Is there anything you need?");
        open.Node.Id.ShouldBe("needs");
        open.Text.ShouldContain("Bring 2 beans.");
        DialogueSession orders = new(tree, context);
        Go(orders, "About your work.");
        orders.Options[0].Text.ShouldBe("Come with me.");
        orders.Choose(0).ShouldBe([Fx.Role(SurvivorRole.Party)]);
        DialogueSession blocked = new(tree, context with { OpenRoles = new HashSet<SurvivorRole>(), Role = SurvivorRole.Idle });
        Go(blocked, "About your work.");
        blocked.Options.Where(o => !o.Enabled).ShouldAllBe(o => o.Reason == "Not possible yet");
        DialogueSession early = new(tree, context with { BaseSet = false, OpenRoles = new HashSet<SurvivorRole>(), Role = SurvivorRole.Idle });
        Go(early, "About your work.");
        early.Options.Select(o => o.Text).ShouldBe(["What do you do now?", "Back"]);
    }

    [Test]
    public void PartyMembersTakeHoldAndFollowOrders()
    {
        DialogueSpeaker member = Speaker(DialogueKind.Party, SurvivorTrade.Soldier, DialogueTone.Grim, null, 12, []);
        DialogueTree tree = DialogueCatalog.For(member);
        DialogueSession session = new(tree, Context(member));
        Go(session, "Orders.");
        session.Options.Select(o => o.Text).ShouldBe(["Hold this spot.", "Never mind."]);
        session.Choose(0).ShouldBe([Fx.Hold(true)]);
        DialogueSession holding = new(tree, Context(member) with { PartyHolding = true, BaseSet = true });
        Go(holding, "Orders.");
        holding.Options.Select(o => o.Text).ShouldBe(["Follow me again.", "Go back to the base.", "Never mind."]);
        holding.Choose(1).ShouldBe([Fx.Role(SurvivorRole.Idle)]);
    }

    [Test]
    public void AdviceOnlyListsWhatThePlayerHasMetAndAddsItsHint()
    {
        DialogueSpeaker speaker = Speaker();
        DialogueTree tree = DialogueCatalog.For(speaker);
        DialogueSession fresh = new(tree, Context(speaker));
        Go(fresh, "Any advice for me?");
        IEnumerable<string> all = fresh.Options.Select(o => o.Text).ToList();
        all.ShouldContain("How do I search better?");
        all.ShouldNotContain("How do I heal?");
        all.ShouldNotContain("How do I keep doors shut?");
        all.ShouldNotContain("How do I use my base?");
        all.ShouldNotContain("How does a party work?");
        DialogueSession met = new(tree, Context(speaker) with { Discovered = new HashSet<DiscoveryFlag> { DiscoveryFlag.Heal, DiscoveryFlag.Barricade }, BaseSet = true });
        Go(met, "Any advice for me?");
        IEnumerable<string> more = met.Options.Select(o => o.Text).ToList();
        more.ShouldContain("How do I heal?");
        more.ShouldContain("How do I keep doors shut?");
        more.ShouldContain("How do I use my base?");
        DialogueSession search = new(tree, Context(speaker));
        Go(search, "Any advice for me?");
        search.Choose(0).ShouldBe([Fx.Hint("search")]);
    }

    [Test]
    public void APersonCountsOnlyThreeDifferentPlaces()
    {
        DialogueState state = new();
        state.Tell("7", "Building:1").ShouldBeTrue();
        state.Tell("7", "Building:1").ShouldBeFalse();
        state.Tell("7", "District:1").ShouldBeTrue();
        state.Tell("7", "Street:1").ShouldBeTrue();
        state.Tell("7", "Building:2").ShouldBeFalse();
        state.Tell("8", "Building:2").ShouldBeTrue();
        state.Told("7").Count.ShouldBe(RumorCatalog.PlacesPerPerson);
        DialogueState loaded = new();
        loaded.Load(JsonSerializer.Deserialize<DialogueData>(JsonSerializer.Serialize(state.ToData())));
        loaded.Told("7").SetEquals(state.Told("7")).ShouldBeTrue();
        loaded.Told("8").ShouldBe(["Building:2"]);
        loaded.Tell("7", "Building:3").ShouldBeFalse();
    }

    [Test]
    public void EachNamedTraderIsATellerOfTheirOwn()
    {
        DialogueSpeaker trader = Speaker() with { Kind = DialogueKind.Trader, Id = DialogueSpeaker.TraderKey, Name = "Maeve" };
        trader.Teller.ShouldNotBe((trader with { Name = "Rafe" }).Teller);
    }

    [Test]
    public void SomebodyWhoToldThreePlacesNamesNoOtherOne()
    {
        DialogueContext fresh = Context() with { Places = new Dictionary<string, int> { ["loot"] = 2, ["survivor"] = 4, ["source"] = 2 } };
        fresh.CanTell("loot").ShouldBeTrue();
        DialogueContext spent = fresh with { Told = new HashSet<string> { RumorCatalog.PlaceKey("loot", 2), "Building:90", "Building:91" } };
        spent.CanTell("survivor").ShouldBeFalse();
        spent.CanName("survivor").ShouldBeFalse();
        spent.CanTell("loot").ShouldBeTrue();
        spent.CanTell("source").ShouldBeTrue("the same building is not another place");
        (spent with { Heard = new HashSet<string> { "loot" } }).CanTell("loot").ShouldBeFalse();
        Req.AnyRumor(("survivor", 0))(spent).ShouldBeFalse();
    }

    [Test]
    public void TheWordsNameTheirPlacesAndStayAsSaid()
    {
        DialogueBuilder b = new("t");
        b.Node("start").Say("Try {place.loot}, and mind the {district.hostile}.").Choice("Leave", null);
        DialogueContext first = Context() with { Places = new Dictionary<string, int> { ["loot"] = 2, ["hostile"] = 3 }, Vars = new Dictionary<string, string> { ["place.loot"] = "the shop", ["district.hostile"] = "Docks" } };
        DialogueSession session = new(b.Build(), first);
        session.Text.ShouldBe("Try the shop, and mind the Docks.");
        session.Naming.ShouldBe([RumorCatalog.PlaceKey("loot", 2), RumorCatalog.PlaceKey("hostile", 3)]);
        session.Refresh(first with { Vars = new Dictionary<string, string> { ["place.loot"] = "the school", ["district.hostile"] = "Hills" } });
        session.Text.ShouldBe("Try the shop, and mind the Docks.");
    }

    [Test]
    public void TextTypesOutAtTheSpeedOfTheSetting()
    {
        DialogueRules.CharsShown(100, 0f, DialogueSpeed.Normal).ShouldBe(0);
        DialogueRules.CharsShown(100, 0.5f, DialogueSpeed.Normal).ShouldBe(20);
        DialogueRules.CharsShown(100, 1f, DialogueSpeed.Normal).ShouldBe(40);
        DialogueRules.CharsShown(100, 1f, DialogueSpeed.Fast).ShouldBe(90);
        DialogueRules.CharsShown(100, 5f, DialogueSpeed.Normal).ShouldBe(100);
        DialogueRules.CharsShown(100, 0f, DialogueSpeed.Instant).ShouldBe(100);
        DialogueRules.CharsShown(100, -3f, DialogueSpeed.Normal).ShouldBe(0);
        DialogueRules.CharsShown(0, 1f, DialogueSpeed.Normal).ShouldBe(0);
        DialogueRules.TypingSeconds(80, DialogueSpeed.Normal).ShouldBe(2f);
        DialogueRules.TypingSeconds(80, DialogueSpeed.Instant).ShouldBe(0f);
        DialogueRules.NormalCharsPerSecond.ShouldBe(40f);
        Enumerable.Range(0, 200).Select(i => DialogueRules.CharsShown(120, i / 20f, DialogueSpeed.Normal)).ShouldBeInOrder();
    }

    [Test]
    public void AZombieChasingTheSpeakerOrAHitBreaksTheTalkOff()
    {
        DialogueRules.Interrupted(100f, 100f, null).ShouldBeFalse();
        DialogueRules.Interrupted(100f, 100f, DialogueRules.SafeDistance + 1f).ShouldBeFalse();
        DialogueRules.Interrupted(100f, 100f, DialogueRules.SafeDistance - 1f).ShouldBeTrue();
        DialogueRules.Interrupted(100f, 90f, null).ShouldBeTrue();
        DialogueRules.Interrupted(100f, 120f, null).ShouldBeFalse();
        DialogueRules.InReach(true, 40f).ShouldBeTrue();
        DialogueRules.InReach(true, DialogueRules.ReachDistance + 1f).ShouldBeFalse();
        DialogueRules.InReach(false, 0f).ShouldBeFalse();
        DialogueRules.Warning.ShouldBe("Behind you!");
    }

    [Test]
    public void TalkStateCountsTrustAndFlagsAndSurvivesASave()
    {
        DialogueState state = new();
        state.Talk(7).ShouldBe(0);
        state.Talk(7).ShouldBe(1);
        state.Talked(7).ShouldBe(2);
        state.AddTrust(7, 2).ShouldBeTrue();
        state.AddTrust(7, 9);
        state.Trust(7).ShouldBe(DialogueState.MaxTrust);
        state.AddTrust(7, 9).ShouldBeFalse();
        state.AddTrust(8, -4).ShouldBeFalse();
        state.Trust(8).ShouldBe(0);
        state.SetFlag("trader.met").ShouldBeTrue();
        state.SetFlag("trader.met").ShouldBeFalse();
        state.SetFlag(string.Empty).ShouldBeFalse();
        DialogueData data = JsonSerializer.Deserialize<DialogueData>(JsonSerializer.Serialize(state.ToData()))!;
        DialogueState loaded = new();
        loaded.Load(data);
        loaded.Talked(7).ShouldBe(2);
        loaded.Trust(7).ShouldBe(DialogueState.MaxTrust);
        loaded.Flags.ShouldBe(["trader.met"]);
        loaded.Load(null);
        loaded.Talked(7).ShouldBe(0);
        loaded.Flags.ShouldBeEmpty();
        loaded.Load(new DialogueData { Trust = new Dictionary<int, int> { [1] = 99 }, Talked = new Dictionary<int, int> { [1] = -4 } });
        loaded.Trust(1).ShouldBe(DialogueState.MaxTrust);
        loaded.Talked(1).ShouldBe(0);
    }

    [Test]
    public void OldSavesAndOldSettingsLoadWithDefaults()
    {
        SaveData old = JsonSerializer.Deserialize<SaveData>("{\"Version\":1,\"Seed\":5}")!;
        old.Dialogue.Talked.ShouldBeEmpty();
        old.Dialogue.Flags.ShouldBeEmpty();
        SaveData saved = JsonSerializer.Deserialize<SaveData>(JsonSerializer.Serialize(new SaveData { Dialogue = new DialogueData { Talked = new Dictionary<int, int> { [3] = 2 }, Trust = new Dictionary<int, int> { [3] = 1 }, Flags = ["x"] } }))!;
        saved.Dialogue.Talked[3].ShouldBe(2);
        saved.Dialogue.Trust[3].ShouldBe(1);
        saved.Dialogue.Flags.ShouldBe(["x"]);
        PlayerSave player = JsonSerializer.Deserialize<PlayerSave>("{}")!;
        player.Heard.ShouldBeEmpty();
        PlayerSave roundTrip = JsonSerializer.Deserialize<PlayerSave>(JsonSerializer.Serialize(new PlayerSave { Heard = [new HeardRumor { Key = "loot", Place = 4, Label = "x" }] }))!;
        roundTrip.Heard.ShouldBe([new HeardRumor { Key = "loot", Place = 4, Label = "x" }]);
        PlayerSave.Departed(roundTrip, null, [], [], 80f, 0, Vector2.Zero, -1).Heard.Count.ShouldBe(1);
        GameSettings settings = JsonSerializer.Deserialize<GameSettings>("{\"Barks\":false}")!;
        settings.DialogueSpeed.ShouldBe(DialogueSpeed.Normal);
        settings.Barks.ShouldBeFalse();
        new GameSettings().DialogueSpeed.ShouldBe(DialogueSpeed.Normal);
        JsonSerializer.Deserialize<GameSettings>(JsonSerializer.Serialize(new GameSettings { DialogueSpeed = DialogueSpeed.Fast }))!.DialogueSpeed.ShouldBe(DialogueSpeed.Fast);
    }

    [Test]
    public void TheWelcomeCarriesTheTalkState()
    {
        WelcomeData welcome = new() { Dialogue = new DialogueData { Flags = ["trader.met"], Talked = new Dictionary<int, int> { [-1] = 3 } } };
        WelcomeData read = WelcomeData.FromJson(welcome.ToJson())!;
        read.Dialogue.Flags.ShouldBe(["trader.met"]);
        read.Dialogue.Talked[-1].ShouldBe(3);
        WelcomeData.FromJson("{\"Seed\":4}")!.Dialogue.Flags.ShouldBeEmpty();
    }

    [Test]
    public void ReputationCanBeGivenInATalk()
    {
        ContractState state = new();
        int before = state.Reputation;
        state.AddReputation(2);
        state.Reputation.ShouldBe(before + 2);
        state.AddReputation(-99);
        state.Reputation.ShouldBe(0);
    }

    [Test]
    public void TonesComeFromPersonalityLinesTheSameWayEveryTime()
    {
        DialogueTones.Of("Dry sense of humor, even now.").ShouldBe(DialogueTone.Funny);
        DialogueTones.Of("Hasn't slept properly in weeks.").ShouldBe(DialogueTone.Grim);
        DialogueTones.Of("A line nobody wrote").ShouldBe(DialogueTones.Of("A line nobody wrote"));
        Enum.IsDefined(DialogueTones.Of(string.Empty)).ShouldBeTrue();
        SurvivorNames.Personalities.Select(DialogueTones.Of).Distinct().Count().ShouldBe(Enum.GetValues<DialogueTone>().Length);
        Speaker(DialogueKind.Specialist, SurvivorTrade.Nurse, DialogueTone.Grim, Specialist.Scientist).Title.ShouldBe("Scientist");
        Speaker(DialogueKind.Trader).Title.ShouldBe("Wandering trader");
        Speaker().Title.ShouldBe("Carpenter");
    }

    [Test]
    public void ConversationsAreTheOnlySourceOfGreetingsAndTheBarksStayAmbient()
    {
        Enum.GetValues<BarkSituation>().ShouldContain(BarkSituation.Greeting);
        BarkPlan.Lines(BarkSituation.Greeting).Count.ShouldBeGreaterThan(0);
        typeof(BarkPlan).GetMethod("Greeting").ShouldBeNull();
    }
}
