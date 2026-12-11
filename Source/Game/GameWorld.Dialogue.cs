namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly SurvivorRole[] orderedRoles = [SurvivorRole.Party, SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer, SurvivorRole.Engineer, SurvivorRole.Idle];

    private static readonly string[] foodItems = ["beans", "bar", "soda", "water"];

    private WorldDialogueHost? dialogueHost;

    private DialogueSession? talk;

    private DialogueSpeaker? talkSpeaker;

    private Node2D? talkFigure;

    private Action? afterTalk;

    private int talkVisits;

    private int talkZone;

    private Vector2 talkSpot;

    private float talkHealth;

    /// <summary>Gets what the host remembers of the talks: how often each person was talked to, their trust and the flags set.</summary>
    public DialogueState Dialogue { get; } = new();

    /// <summary>Gets the rumours the local player heard.</summary>
    public RumorBook Rumors { get; } = new();

    /// <summary>Gets whether the local player is in a conversation.</summary>
    public bool Talking => talk != null;

    /// <summary>Gets whether the local player is busy with something done standing or sitting upright (talking, reloading, resting by a fire), not bent over a search.</summary>
    public bool BusyUpright => talk != null || reloading || sitting || angling != null;

    /// <summary>Gets the running conversation, or null.</summary>
    public DialogueSession? Conversation => talk;

    /// <summary>Returns the speaker of a waiting survivor or specialist.</summary>
    public DialogueSpeaker SpeakerOf(SurvivorEncounter encounter)
        => new()
        {
            Id = encounter.Id,
            Kind = encounter.Specialist != null ? DialogueKind.Specialist : DialogueKind.Survivor,
            Name = encounter.Name,
            Trade = encounter.Trade,
            Specialist = encounter.Specialist,
            Personality = encounter.Personality,
            Tone = DialogueTones.Of(encounter.Personality),
            Look = encounter.Look,
            Home = encounter.Home,
            Cost = RecruitCost(encounter),
        };

    /// <summary>Returns the speaker of a recruited survivor.</summary>
    public DialogueSpeaker SpeakerOf(SurvivorMember member, bool party)
        => new()
        {
            Id = member.Id,
            Kind = party ? DialogueKind.Party : DialogueKind.Member,
            Name = member.Name,
            Trade = member.Trade,
            Specialist = member.Specialist,
            Personality = member.Personality,
            Tone = DialogueTones.Of(member.Personality),
            Look = SurvivorLook.Decode(member.Look),
        };

    /// <summary>Returns the speaker of the wandering trader.</summary>
    public static DialogueSpeaker SpeakerOf(TradeVisit visit)
        => new()
        {
            Id = DialogueSpeaker.TraderKey,
            Kind = DialogueKind.Trader,
            Name = visit.Name,
            Tone = (DialogueTone)(Math.Abs(DialogueText.Hash(visit.Name) % Enum.GetValues<DialogueTone>().Length)),
            Look = visit.Look,
        };

    /// <summary>Starts a conversation with a person who stands at a place, ignored while one is running or a panel is open. The camera stays, the world runs on and the player is held still by the panel.</summary>
    public void StartTalk(DialogueSpeaker speaker, Vector2 spot, Node2D? figure)
    {
        if (talk != null || Local.Dead || Hud.AnyPanelOpen || transitioning)
        {
            return;
        }

        talkSpeaker = speaker;
        talkSpot = spot;
        talkFigure = figure;
        Local.FaceRight(spot.X >= Local.Position.X);
        talkZone = Local.Zone;
        talkHealth = Local.Health;
        talkVisits = Dialogue.Talked(speaker.Id);
        SendDialogueEffect(speaker.Id, "talk", string.Empty);
        Discover(DiscoveryFlag.People);
        if (speaker.Place != null && speaker.Hand == null && PlanOf(speaker.Place.Id) is { } plan)
        {
            MarkPlace(plan, RumorCatalog.Met);
        }

        talk = new DialogueSession(DialogueCatalog.For(speaker), BuildDialogueContext(speaker));
        Local.Busy = true;
        RunDialogueEffects(talk.Begin());
        talk.Refresh(BuildDialogueContext(speaker));
        CountNamed();
        Hud.ShowDialogue(talk, speaker, ChooseDialogue, () => EndTalk(null));
    }

    /// <summary>Takes a choice of the conversation: runs its effects, then shows the next node or ends the talk.</summary>
    public void ChooseDialogue(int index)
    {
        if (talk == null || talkSpeaker == null)
        {
            return;
        }

        IReadOnlyList<DialogueEffect> effects = talk.Choose(index);
        CountNamed();
        bool closes = RunDialogueEffects(effects);
        if (talk.Ended || closes)
        {
            EndTalk(null);
            return;
        }

        talk.Refresh(BuildDialogueContext(talkSpeaker));
        CountNamed();
        Hud.RefreshDialogue();
    }

    // Every place the speaker's words name counts against the few they know.
    private void CountNamed()
    {
        foreach (string place in talk?.Naming ?? [])
        {
            CountTold(place);
        }
    }

    private void CountTold(string place)
    {
        if (talkSpeaker == null || !Dialogue.Tell(talkSpeaker.Teller, place))
        {
            return;
        }

        if (IsHost)
        {
            BroadcastDialogue();
        }
        else
        {
            SendDialogueEffect(0, "told", $"{talkSpeaker.Teller}|{place}");
        }
    }

    /// <summary>Ends the conversation. A line is shown over the speaker when speech bubbles are on, as when a zombie breaks the talk off.</summary>
    public void EndTalk(string? line)
    {
        if (talk == null)
        {
            return;
        }

        talk.End();
        talk = null;
        serviceBoard = null;
        serviceReply = string.Empty;
        Local.Busy = false;
        Hud.CloseDialogue();
        if (line != null && talkFigure != null && GodotObject.IsInstanceValid(talkFigure) && GameSettings.Current.Barks)
        {
            SpeechBubble bubble = new(line, bubbleHeight);
            talkFigure.AddChild(bubble);
            bubbles.Add(bubble);
        }

        talkFigure = null;
        Action? later = afterTalk;
        afterTalk = null;
        later?.Invoke();
    }

    /// <summary>Returns the interaction of a recruited survivor close to the local player, in the base or in the party, or null.</summary>
    private Interaction? MemberInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (PartyActor actor in partyActors.Values.Where(a => a.Zone == zone.Id && !a.Down && a.Targetable))
        {
            if (Survivors.Find(actor.Id) is { } member && Math.Abs(actor.Position.X - position.X) <= 34f && Math.Abs(actor.Position.Y - position.Y) <= 22f)
            {
                PartyActor figure = actor;
                return new Interaction { Prompt = $"E  Talk to {member.Name}", Primary = () => StartTalk(SpeakerOf(member, true), figure.Position, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(actor.Position) };
            }
        }

        return CrewInteraction(position, crewActors.Values.Where(c => c.Zone == zone.Id));
    }

    // The people of the base working in the open (the yard, the roof, an outpost post) are open ground targets. Party members are not: they follow at the player's side and would take every prompt.
    private Interaction? OpenCrewInteraction(ZoneInfo zone, Vector2 position)
        => zone.IsRoom ? null : CrewInteraction(position, crewActors.Values.Where(c => c.Zone == zone.Id));

    private Interaction? CrewInteraction(Vector2 position, IEnumerable<CrewActor> crews)
    {
        foreach (CrewActor crew in crews)
        {
            Vector2 spot = crew.FigureSpot;
            if (!NpcDead(NpcKeys.Of(NpcKind.Crew, crew.MemberId)) && !NpcDown(NpcKeys.Of(NpcKind.Crew, crew.MemberId)) && Survivors.Find(crew.MemberId) is { } member && Math.Abs(spot.X - position.X) <= 34f && Math.Abs(spot.Y - position.Y) <= 22f)
            {
                CrewActor figure = crew;
                return new Interaction { Prompt = $"E  Talk to {member.Name}", Primary = () => StartTalk(SpeakerOf(member, false), spot, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(spot) };
            }
        }

        return null;
    }

    /// <summary>Runs the effects of a choice on this machine. Returns whether the talk ends because of one of them.</summary>
    private bool RunDialogueEffects(IReadOnlyList<DialogueEffect> effects)
    {
        if (talkSpeaker == null)
        {
            return false;
        }

        dialogueHost ??= new WorldDialogueHost(this);
        bool closes = false;
        foreach (DialogueEffect effect in effects)
        {
            closes |= DialogueEffects.Apply(effect, talkSpeaker.Id, dialogueHost);
        }

        return closes;
    }

    // Keeps the conversation honest every frame: ends it when the player is hurt or chased, dies, walks away, or the speaker is gone.
    private void UpdateDialogue()
    {
        if (talk == null || talkSpeaker == null)
        {
            return;
        }

        if (talkFigure != null && GodotObject.IsInstanceValid(talkFigure))
        {
            talkSpot = talkFigure.Position;
            if (talkFigure is PartyActor party)
            {
                party.FaceToward(Local.Position.X);
            }
        }

        if (Local.Dead || SpeakerGone())
        {
            EndTalk(null);
            return;
        }

        talkHealth = Math.Max(talkHealth, Local.Health);
        float? chaser = null;
        foreach (ZombieActor zombie in ZombiesInZone(Local.Zone))
        {
            if (zombie.Alive && zombie.State is ZombieState.Chase or ZombieState.Attack && (zombie.TargetPeer < 0 || zombie.TargetPeer == Local.PeerId))
            {
                float distance = zombie.Position.DistanceTo(Local.Position);
                chaser = chaser == null ? distance : Math.Min(chaser.Value, distance);
            }
        }

        if (DialogueRules.Interrupted(talkHealth, Local.Health, chaser))
        {
            EndTalk(DialogueRules.Warning);
        }
        else if (!DialogueRules.InReach(Local.Zone == talkZone, Local.Position.DistanceTo(talkSpot)))
        {
            EndTalk(null);
        }
    }

    private bool SpeakerGone()
        => talkSpeaker!.Kind switch
        {
            DialogueKind.Trader => trader == null,
            DialogueKind.Place => false,
            DialogueKind.Stranger => strangers.All(s => s.Spot.Id != talkSpeaker.Id),
            DialogueKind.Survivor or DialogueKind.Specialist => Survivors.IsLost(talkSpeaker.Id) || talkFigure is SurvivorActor { Dead: true } or SurvivorActor { Down: true },
            _ => Survivors.Find(talkSpeaker.Id) == null,
        };

    /// <summary>Builds the snapshot of everything a conversation can ask about, from the state of the world on this machine.</summary>
    private DialogueContext BuildDialogueContext(DialogueSpeaker speaker)
    {
        SurvivorEncounter? encounter = speaker.Kind is DialogueKind.Survivor or DialogueKind.Specialist ? Encounters.Concat(SpecialistEncounters).FirstOrDefault(e => e.Id == speaker.Id) : null;
        SurvivorMember? member = speaker.Kind is DialogueKind.Member or DialogueKind.Party ? Survivors.Find(speaker.Id) : null;
        ZoneInfo zone = City.Zones[Local.Zone];
        Dictionary<string, int> bag = [];
        foreach (ItemStack? stack in Local.Bag.Slots.Where(s => s != null))
        {
            bag[stack!.Id] = bag.GetValueOrDefault(stack.Id) + stack.Count;
        }

        (Dictionary<string, int> places, Dictionary<string, string> vars) = RumorPlaces(speaker);
        vars["district"] = City.Info(zone.District)?.Name ?? zone.District.ToString();
        vars["street"] = City.Zones[City.OuterStreet(Local.Zone)].Name;
        vars["player"] = Local.DisplayName;
        vars["base"] = Campaign.Base >= 0 ? City.Buildings[Campaign.Base].Name : "the base";
        vars["place"] = speaker.Home >= 0 && speaker.Home < City.Buildings.Count ? City.Buildings[speaker.Home].Name : "place";
        vars["role"] = member?.Role.ToString() ?? string.Empty;
        TradeVisit? visit = trader;
        District sold = visit?.District ?? zone.District;
        vars["sells"] = sold <= District.Midtown ? "food, medicine and building materials" : "the goods of this district, with some heavy gear";
        vars["buys"] = sold <= District.Midtown ? "materials, food and medicine" : "materials";
        ItemStack?[] worn = [.. Local.Bag.Worn.Where(w => w != null && ArmorRules.StartDurability(w.Id) > 0)];
        DogMember? dog = Dogs.Members.FirstOrDefault(m => !m.AtBase && m.Owner == Local.DisplayName);
        vars["weapon"] = Local.Bag.Equipped is { } weapon ? weapon.Def.Name : "weapon";
        SurvivorRequest? request = member == null ? null : Requests.Active.FirstOrDefault(r => r.Member == member.Id);
        vars["request"] = request == null ? string.Empty : $"{RequestRules.Reason(request)} {RequestRules.Text(request, RequestPlace(request))}";
        bool storied = speaker.Kind is DialogueKind.Survivor or DialogueKind.Specialist or DialogueKind.Member or DialogueKind.Party or DialogueKind.Stranger;
        PartyActor? partyFigure = member != null ? partyActors.GetValueOrDefault(member.Id) : null;
        List<(string Name, float Fraction, bool Down, bool Holding)> localParty = LocalParty();
        HashSet<SurvivorRole> open = [];
        if (member != null && member.Specialist == null)
        {
            foreach (SurvivorRole role in orderedRoles.Where(r => Survivors.RoleBlocker(r, member, Local.DisplayName) == null))
            {
                open.Add(role);
            }
        }

        int stashFood = foodItems.Sum(id => Manor.Stash.GetValueOrDefault(id));
        return new DialogueContext
        {
            Speaker = storied && FavourDone(speaker.Id) ? speaker with { Cost = [] } : speaker,
            Story = storied ? StoryOf(speaker.Id, speaker.Trade) : null,
            Seed = Seed,
            District = zone.District,
            Day = DayNumber,
            Hour = lighting.Cycle.Hour,
            Visits = talkVisits,
            Trust = Dialogue.Trust(speaker.Id),
            Bag = bag,
            Skills = Enum.GetValues<SkillKind>().ToDictionary(k => k, k => Skills.Level(k)),
            Reputation = Contracts.Level,
            ActiveJobs = Contracts.Active.Count,
            BaseSet = Campaign.Base >= 0,
            Beacon = Campaign.Beacon,
            Groups = Campaign.RevealedGroups(),
            Outposts = Campaign.Outposts.Count,
            Projects = Campaign.Projects.Count,
            SpecialistsKnown = Campaign.SpecialistsKnown(),
            Roster = Survivors.Count,
            Capacity = Survivors.Capacity,
            RegularCount = Survivors.RegularCount,
            PartySize = Survivors.PartyOf(Local.DisplayName).Count(),
            GuardStrength = Survivors.GuardStrength,
            StashFood = stashFood,
            OpenRoles = open,
            Block = encounter != null ? RecruitBlock(encounter) : DialogueBlock.None,
            Role = member?.Role ?? SurvivorRole.Idle,
            Missed = member?.Missed ?? 0,
            MemberSick = member is { Missed: > 0, Sick: true },
            Loyalty = member != null ? Requests.Loyalty(member.Id) : 0,
            HasRequest = request != null,
            CanAskRequest = member != null && request == null && !Requests.Full,
            PartyHolding = localParty.Any(p => p.Holding),
            HealthFraction = Local.Health / MaxHealthNow,
            MemberHealth = partyFigure != null ? partyFigure.Health / PartyRules.MaxHealth : 1f,
            ZombiesNear = ZombiesInZone(Local.Zone).Count(z => z.Alive && z.State is not (ZombieState.Dormant or ZombieState.Rising) && z.Position.DistanceTo(Local.Position) < 500f),
            TraderHere = trader != null,
            Flags = Dialogue.Flags.Union(CurrentStanding.Flags).ToHashSet(),
            Standing = CurrentStanding,
            Discovered = Discoveries.Flags,
            HintsShown = Progress.HintsShown,
            Heard = Rumors.Keys,
            Told = Dialogue.Told(speaker.Teller),
            Places = places,
            Vars = vars,
            Held = Local.Bag.Equipped,
            ArmorWorn = worn.Length,
            ArmorWear = worn.Length == 0 ? 0f : worn.Average(w => PlaceRules.Wear(w!.Durability, ArmorRules.StartDurability(w.Id))),
            Sick = Illness.Sick || Survival.FeverLeft > 0f || Survival.FesterLeft > 0f,
            HasDog = dog != null,
            DogNeedsCare = dog != null && (dog.Health < DogRules.MaxHealth - 1f || dog.Hungry),
            Buffed = Buffs.Active,
            Uses = Dialogue.UsesOn(speaker.Id, DayNumber),
        };
    }

    // Works out where each rumour points right now, from the real data of this world, and the variables that name those places.
    private (Dictionary<string, int> Places, Dictionary<string, string> Vars) RumorPlaces(DialogueSpeaker speaker)
    {
        Dictionary<string, int> places = [];
        Dictionary<string, string> vars = [];
        int survivor = NearestBuilding(Encounters.Where(e => !Survivors.IsGone(e.Id) && e.Id != speaker.Id).Select(e => e.Home));
        if (survivor >= 0)
        {
            places["survivor"] = survivor;
            vars["place.survivor"] = PlaceName(survivor);
        }

        int street = City.OuterStreet(Local.Zone);
        List<MapCandidate> candidates = [];
        foreach (BuildingInfo building in City.Buildings.Where(b => !b.IsManor && b.Rooms.Count > 0 && b.Id != speaker.Home))
        {
            int unsearched = building.Rooms.Sum(room => City.Zones[room].Containers.Count(c => !searchedSet.Contains(ContainerKey(room, c.Id))));
            int hops = City.Distance(street, building.Street);
            float sideways = building.Street == street ? Math.Abs(building.CenterX - Local.Position.X) : 0f;
            candidates.Add(new MapCandidate(building.Id, unsearched, ((hops < 0 ? 99 : hops) * 10000f) + sideways));
        }

        int loot = GadgetRules.NearestRich(candidates);
        if (loot >= 0)
        {
            places["loot"] = loot;
            vars["place.loot"] = PlaceName(loot);
        }

        int safe = NearestBuilding(Safehouses.Select(s => s.Building));
        if (safe >= 0)
        {
            places["safehouse"] = safe;
            vars["place.safehouse"] = PlaceName(safe);
        }

        foreach (District district in HostilePlan.HeldDistricts.Where(d => City.Info(d) != null && HostileCamps.Control(d)))
        {
            places["hostile"] = (int)district;
            vars["district.hostile"] = City.Info(district)!.Name;
            break;
        }

        int stash = NearestBuilding(Secrets.Where(s => !IsSecretFound(s.Building)).Select(s => s.Building));
        if (stash >= 0)
        {
            places["stash"] = stash;
            vars["place.stash"] = PlaceName(stash);
        }

        ZoneInfo? dark = City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Tunnel && z.Access == AccessType.Subway);
        if (dark != null)
        {
            places["dark"] = dark.Id;
            vars["street.dark"] = dark.Name;
        }

        BuildingInfo? manor = City.Buildings.FirstOrDefault(b => b.IsManor);
        if (manor != null)
        {
            places["manor"] = manor.Id;
            vars["place.manor"] = PlaceName(manor.Id);
        }

        if (trader != null)
        {
            places["trader"] = trader.Zone;
            vars["street.trader"] = City.Zones[trader.Zone].Name;
        }

        // A rumour of a source names one the player has not found and the tier allows, drawn with the weights of a search; it is one more way to learn it, never the only one.
        List<LocationInfo> unfound = LocationDiscoveryRules.Pool(LocationIndex, Locations.Has, LocationTier).Where(l => l.Id.Kind == LocationKind.Source).ToList();
        if (unfound.Count > 0)
        {
            LocationInfo told = InformationRules.Pick(SeededRandom.From(Seed, 8802, speaker.Id), unfound, City.Zones[Local.Zone].District);
            places["source"] = told.Building;
            vars["place.source"] = PlaceName(told.Building);
            vars["label.source"] = told.Name;
        }

        if (NextPlaceToTellOf(speaker) is { } next)
        {
            places["special"] = next.Building;
            string noun = next.Location.Noun;
            vars["label.special"] = $"{(noun[0] is 'a' or 'e' or 'i' or 'o' or 'u' ? "an" : "a")} {noun} called {next.Location.Name}";
            vars["district.special"] = City.Info(next.Location.District)?.Name ?? next.Location.District.ToString();
        }

        return (places, vars);
    }

    // The next special location a rumour can name: one the local player has not heard of or found, in a district they have reached or the one after, nearest to the start first. A person never tells about their own place.
    private SpecialPlan? NextPlaceToTellOf(DialogueSpeaker speaker)
    {
        return Places.Where(p => p.Speaker != speaker.Id && !Rumors.Has(p.Location.RumorKey) && LocationIndex.Find(LocationId.OfPlace(p.Location.Id)) is { } info && LocationDiscoveryRules.IsEligible(info, LocationTier)).OrderBy(p => p.Location.District).ThenBy(p => p.Location.Id).Cast<SpecialPlan?>().FirstOrDefault();
    }

    private int NearestBuilding(IEnumerable<int> buildings)
    {
        int street = City.OuterStreet(Local.Zone);
        int best = -1;
        float bestScore = float.MaxValue;
        foreach (int id in buildings.Where(id => id >= 0 && id < City.Buildings.Count && !City.Buildings[id].IsManor))
        {
            BuildingInfo building = City.Buildings[id];
            int hops = City.Distance(street, building.Street);
            float sideways = building.Street == street ? Math.Abs(building.CenterX - Local.Position.X) : 0f;
            float score = ((hops < 0 ? 99 : hops) * 10000f) + sideways;
            if (score < bestScore)
            {
                bestScore = score;
                best = id;
            }
        }

        return best;
    }

    private void SendDialogueEffect(int npc, string effect, string argument)
    {
        if (IsHost)
        {
            HostDialogueEffect(Local.PeerId, npc, effect, argument);
        }
        else
        {
            RpcId(1, nameof(RpcDialogueEffect), npc, effect, argument);
        }
    }

    // Applies an effect on the host, which owns trust, flags, reputation, requests and the items a person gives.
    private void HostDialogueEffect(int peer, int npc, string effect, string argument)
    {
        if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead)
        {
            return;
        }

        if (effect == "talk")
        {
            if (StrangerPlan.IsStranger(npc) && Dialogue.Talked(npc) == 0)
            {
                CountLiving("strangers");
            }

            Dialogue.Talk(npc);
            BroadcastDialogue();
            return;
        }

        if (effect == "told")
        {
            if (argument.Split('|') is [{ Length: <= 60 } person, { Length: <= 30 } place] && Dialogue.Tell(person, place))
            {
                BroadcastDialogue();
            }

            return;
        }

        if (DialogueEffect.Decode(effect, argument) is not { } parsed)
        {
            return;
        }

        switch (parsed.Kind)
        {
            case DialogueEffectKind.Give:
            case DialogueEffectKind.Swap:
                string item = parsed.Kind == DialogueEffectKind.Swap ? parsed.Arg2 : parsed.Arg;
                int count = parsed.Kind == DialogueEffectKind.Swap ? parsed.Amount2 : parsed.Amount;
                if (ItemCatalog.Exists(item) && count is > 0 and <= 10)
                {
                    SendGrant(peer, item, count);
                }

                break;
            case DialogueEffectKind.Trust:
                if (Dialogue.AddTrust(npc, Math.Clamp(parsed.Amount, -2, 2)))
                {
                    BroadcastDialogue();
                }

                break;
            case DialogueEffectKind.Flag:
                if (parsed.Arg.Length <= 40 && Dialogue.SetFlag(parsed.Arg))
                {
                    BroadcastDialogue();
                }

                break;
            case DialogueEffectKind.Reputation:
                Contracts.AddReputation(Math.Clamp(parsed.Amount, 0, 3));
                BroadcastContracts();
                break;
            case DialogueEffectKind.AskRequest:
                HostAskRequest(npc);
                break;
            case DialogueEffectKind.Use:
                if (SpecialCatalog.OfSpeaker(npc) != null && parsed.Arg.Length is > 0 and <= 20 && Dialogue.Use(PlaceRules.UseKey(npc, parsed.Arg), DayNumber) > 0)
                {
                    BroadcastDialogue();
                }

                break;
        }
    }

    private void HostAskRequest(int npc)
    {
        SurvivorMember? member = Survivors.Find(npc);
        if (member == null || Requests.Full || Requests.Active.Any(r => r.Member == npc))
        {
            return;
        }

        SeededRandom random = SeededRandom.From(Seed, 9101, (int)playTime, Requests.NextId);
        Requests.Add(RequestPlan.Create(random, Requests.TakeId(), member.Id, member.Name, RequestContextNow(random)));
        Requests.Next = Math.Max(Requests.Next, RequestPlan.NextDelay(random));
        BroadcastRequests();
        BroadcastCue("ping");
    }

    private void BroadcastDialogue()
    {
        Hud.RefreshJournal();
        if (HasPeers)
        {
            Rpc(nameof(RpcDialogueState), JsonSerializer.Serialize(Dialogue.ToData()));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDialogueEffect(int npc, string effect, string argument)
    {
        if (IsHost && built)
        {
            HostDialogueEffect(Multiplayer.GetRemoteSenderId(), npc, effect, argument);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDialogueState(string json)
    {
        DialogueData? data = JsonSerializer.Deserialize<DialogueData>(json);
        if (data != null && built)
        {
            Dialogue.Load(data);
        }
    }

    // The local player turns to whoever they are talking with and holds the thing out, or takes it from them.
    private void HandToSpeaker(string item, bool receive = false)
    {
        if (talkSpeaker != null)
        {
            Local.FaceRight(talkSpot.X >= Local.Position.X);
        }

        Local.HandOver(item, receive);
    }

    /// <summary>The dialogue effects as the game runs them: local things on this machine, shared things through the host paths that recruit, trade and requests already use.</summary>
    private sealed class WorldDialogueHost(GameWorld world) : IDialogueHost
    {
        public void Take(string item, int count)
        {
            world.Local.Bag.Remove(item, count);
            world.BagChanged();
            world.PlayOwn("pickup", 0.6f);
            world.HandToSpeaker(item);
        }

        public void Give(int speaker, string item, int count)
        {
            world.HandToSpeaker(item, true);
            world.SendDialogueEffect(speaker, nameof(DialogueEffectKind.Give), new DialogueEffect(DialogueEffectKind.Give, item, count).Encode());
        }

        public void Xp(SkillKind kind, int amount)
            => world.GrantXp(kind, amount);

        public void Heal(float amount)
            => world.Local.Heal(amount);

        public void Trust(int speaker, int amount)
        {
            if (!world.IsHost)
            {
                world.Dialogue.AddTrust(speaker, amount);
            }

            world.SendDialogueEffect(speaker, nameof(DialogueEffectKind.Trust), new DialogueEffect(DialogueEffectKind.Trust, string.Empty, amount).Encode());
        }

        public void Reputation(int amount)
            => world.SendDialogueEffect(0, nameof(DialogueEffectKind.Reputation), new DialogueEffect(DialogueEffectKind.Reputation, string.Empty, amount).Encode());

        public void SetFlag(string flag)
        {
            if (!world.IsHost)
            {
                world.Dialogue.SetFlag(flag);
            }

            world.SendDialogueEffect(0, nameof(DialogueEffectKind.Flag), new DialogueEffect(DialogueEffectKind.Flag, flag).Encode());
        }

        public void Recruit(int speaker)
        {
            if (world.Encounters.Concat(world.SpecialistEncounters).FirstOrDefault(e => e.Id == speaker) is { } encounter)
            {
                world.Recruit(encounter);
            }
        }

        public void OpenTrade()
            => world.OpenTradePanel();

        public void OpenPanel(PanelKind kind, IReadOnlyList<string> nodes)
            => world.OpenServicePanel(kind, nodes);

        public void OpenBoard()
            => world.afterTalk = world.Hud.OpenContracts;

        public void AskRequest(int speaker)
            => world.SendDialogueEffect(speaker, nameof(DialogueEffectKind.AskRequest), new DialogueEffect(DialogueEffectKind.AskRequest).Encode());

        public void Reveal(string rumor)
            => world.RevealRumor(rumor);

        public void ShowHint(string id)
        {
            if (HintPlan.Find(id) != null && world.Progress.ShowHint(id))
            {
                world.Discover(DiscoveryFlag.Hints);
                world.Hud.RefreshJournal();
            }
        }

        public void SetRole(int speaker, SurvivorRole role)
            => world.SetSurvivorRole(speaker, role);

        public void SetHold(bool hold)
            => world.SetPartyHold(hold);

        public void Use(int speaker, string key)
        {
            if (PlaceRules.Serving(key) is { } serving)
            {
                world.ServeAtCounter(serving);
            }

            if (key == "bowl")
            {
                world.PlayCue("ladlestir", 0.7f);
            }

            if (!world.IsHost)
            {
                world.Dialogue.Use(PlaceRules.UseKey(speaker, key), world.DayNumber);
            }

            world.SendDialogueEffect(speaker, nameof(DialogueEffectKind.Use), new DialogueEffect(DialogueEffectKind.Use, key).Encode());
        }

        public void Cure()
        {
            world.Illness.Cure();
            world.Survival.Treat("antibiotics");
        }

        public void Repair(int percent)
            => world.ApplyRepair(percent);

        public void Mend(int percent)
            => world.ApplyMend(percent);

        public void FitMod(string mod)
            => world.ApplyMod(mod);

        public void Rest()
            => world.ApplyRest();

        public void Buff(PlaceBuffKind kind)
            => world.ApplyBuff(kind);

        public void Wager(int speaker, string item, int count)
            => world.ApplyWager(speaker, item, count);

        public void CareForDog()
            => world.ApplyCare();
    }

    private void RevealRumor(string key)
    {
        if (talkSpeaker == null)
        {
            return;
        }

        if (key == "special")
        {
            string teller = talkSpeaker.Teller;
            if (NextPlaceToTellOf(talkSpeaker) is { } told && CanTellOf(teller, RumorCatalog.PlaceKey(key, told.Building)))
            {
                CountTold(RumorCatalog.PlaceKey(key, told.Building));
                MarkPlace(told, RumorCatalog.Told);
                PlaySound("rustle", Local.Position, Local.Zone, 0.7f);
            }

            return;
        }

        (Dictionary<string, int> places, Dictionary<string, string> vars) = RumorPlaces(talkSpeaker);
        if (!places.TryGetValue(key, out int place) || !CanTellOf(talkSpeaker.Teller, RumorCatalog.PlaceKey(key, place)) || !Rumors.Add(key, place, vars.GetValueOrDefault("label.source") is { } label && key == "source" ? label : string.Empty))
        {
            return;
        }

        CountTold(RumorCatalog.PlaceKey(key, place));
        profileDirty = true;
        Discover(DiscoveryFlag.Notes);
        Hud.RefreshJournal();
        PlaySound("rustle", Local.Position, Local.Zone, 0.7f);
        if (key == "source" && LocationIndex.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Source && l.Building == place) is { } source)
        {
            Learn(source.Id);
        }
        else if (key == "survivor" && LocationIndex.All.FirstOrDefault(l => l.Id.Kind == LocationKind.Survivor && l.Building == place) is { } survivor)
        {
            Learn(survivor.Id);
        }
    }

    private bool CanTellOf(string teller, string place)
        => Dialogue.Told(teller) is { } told && (told.Count < RumorCatalog.PlacesPerPerson || told.Contains(place));

    /// <summary>Returns the journal line of a heard rumour with the name of its place.</summary>
    public string RumorText(HeardRumor heard)
    {
        Rumor? rumor = RumorCatalog.Find(heard.Key);
        string place = RumorCatalog.IsPlace(heard.Key) ? PlaceWithDistrict(heard.Place) : rumor?.Kind switch
        {
            RumorPlace.District => City.Info((District)heard.Place)?.Name ?? "the far districts",
            RumorPlace.Street => heard.Place >= 0 && heard.Place < City.Zones.Count ? City.Zones[heard.Place].Name : "a street",
            _ => PlaceName(heard.Place),
        };
        return RumorCatalog.Entry(heard, place);
    }

    private string PlaceWithDistrict(int building)
        => building >= 0 && building < City.Buildings.Count ? $"{PlaceName(building)} ({City.Info(City.DistrictOf(City.Buildings[building].Street))?.Name ?? "the city"})" : "an unknown place";
}
