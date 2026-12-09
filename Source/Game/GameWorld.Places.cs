namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, SpecialActor> placeActors = [];

    private readonly Dictionary<int, SpecialActor> handActors = [];

    private readonly Dictionary<int, SpecialPlan> placeByBuilding = [];

    private readonly Dictionary<int, List<SpecialPlan>> placesByZone = [];

    private float placeTimer;

    private float placeBarkTimer;

    private int placeBarks;

    /// <summary>Gets the special locations of this world: where each stands and who is there. The plan comes from the seed, so every peer has the same one.</summary>
    public IReadOnlyList<SpecialPlan> Places { get; private set; } = [];

    /// <summary>Gets the strength the local player carries from a blessing or a hot meal.</summary>
    public PlaceBuffs Buffs { get; } = new();

    /// <summary>Returns whether a building holds a special location: no zombies are placed inside and it counts as cleared.</summary>
    public bool IsPlaceBuilding(int building)
        => placeByBuilding.ContainsKey(building);

    /// <summary>Returns whether a building is a special place whose front is fortified: someone lives there or did, so the boards and sandbags stay.</summary>
    public bool IsHomeFront(int building)
        => placeByBuilding.ContainsKey(building);

    /// <summary>Returns the plan of the special place in a building, or null.</summary>
    public SpecialPlan? PlaceOfBuilding(int building)
        => placeByBuilding.GetValueOrDefault(building);

    /// <summary>Returns whether a building is the sanctuary, which zombies never enter.</summary>
    public bool IsSanctuary(int building)
        => placeByBuilding.TryGetValue(building, out SpecialPlan? plan) && plan.Location.Service == SpecialService.Chaplain;

    /// <summary>Returns the plan of the special location with a number, or null.</summary>
    public SpecialPlan? PlanOf(int location)
        => Places.FirstOrDefault(p => p.Location.Id == location);

    /// <summary>Returns the speaker of the person of a special location.</summary>
    public static DialogueSpeaker SpeakerOf(SpecialPlan plan)
    {
        SpecialCharacter character = plan.Location.Character;
        return new DialogueSpeaker
        {
            Id = plan.Speaker,
            Kind = DialogueKind.Place,
            Name = character.Name,
            Personality = character.Personality,
            Tone = character.Tone,
            Look = character.Look,
            Home = plan.Building,
            Place = plan.Location,
            Cost = [],
        };
    }

    /// <summary>Returns the speaker of an extra resident of a special location.</summary>
    public static DialogueSpeaker SpeakerOf(SpecialPlan plan, PlaceHand hand)
        => new()
        {
            Id = hand.SpeakerId,
            Kind = DialogueKind.Place,
            Name = hand.Name,
            Personality = hand.Personality,
            Tone = hand.Tone,
            Look = hand.Look,
            Home = plan.Building,
            Place = plan.Location,
            Hand = hand,
            Cost = [],
        };

    /// <summary>Returns the journal line of a special location the local player knows: told about, found or met. It names the building but gives no more than that.</summary>
    public string PlaceLine(SpecialLocation location)
        => Rumors.Heard.FirstOrDefault(h => h.Key == location.RumorKey) is { } heard ? RumorText(heard) : string.Empty;

    /// <summary>Returns the special locations the local player knows of, in the order they were heard or found.</summary>
    public IEnumerable<(SpecialLocation Location, string Stage)> KnownPlaces()
    {
        foreach (HeardRumor heard in Rumors.Heard.Where(h => RumorCatalog.IsPlace(h.Key)))
        {
            yield return (SpecialCatalog.Find(heard.Key[RumorCatalog.PlacePrefix.Length..])!, heard.Label);
        }
    }

    private void InitPlaces()
    {
        HashSet<int> excluded = [.. Encounters.Select(e => e.Id), .. SpecialistEncounters.Select(e => e.Building), .. City.Sources.Values, .. Safehouses.Select(p => p.Building), .. Secrets.Select(s => s.Building)];
        using (StartupTrace.Begin("SpecialPlanner.Plan"))
        {
            Places = SpecialPlanner.Plan(City.Buildings, City.Zones, Seed, City.DistrictOf, excluded);
        }

        using (StartupTrace.Begin("PlaceDressing.Apply"))
        {
            PlaceDressing.Apply(Places, City.Zones, Seed);
        }

        foreach (SpecialPlan plan in Places)
        {
            placeByBuilding[plan.Building] = plan;
            if (!placesByZone.TryGetValue(plan.Zone, out List<SpecialPlan>? here))
            {
                here = [];
                placesByZone[plan.Zone] = here;
            }

            here.Add(plan);
        }
    }

    private void UpdatePlaces(float dt)
    {
        Buffs.Tick(dt);
        if (Local == null || Local.Dead)
        {
            Buffs.Clear();
            return;
        }

        if (Local.Health > MaxHealthNow)
        {
            Local.Health = MaxHealthNow;
        }

        ShowPlaceFigures();
        placeTimer -= dt;
        if (placeTimer <= 0f)
        {
            placeTimer = 0.5f;
            SeePlaces();
        }

        placeBarkTimer -= dt;
        if (placeBarkTimer <= 0f)
        {
            placeBarkTimer = 2f;
            BarkPlaces();
        }
    }

    // Keeps a figure in the room the local player is in, and removes it when they leave, as the trader's figure is.
    private void ShowPlaceFigures()
    {
        foreach (SpecialActor actor in placeActors.Values.Where(a => a.Plan.Zone != Local.Zone).ToList())
        {
            placeActors.Remove(actor.Plan.Location.Id);
            actor.GetParent()?.RemoveChild(actor);
            actor.QueueFree();
        }

        foreach (KeyValuePair<int, SpecialActor> pair in handActors.Where(p => p.Value.Plan.Zone != Local.Zone).ToList())
        {
            handActors.Remove(pair.Key);
            pair.Value.GetParent()?.RemoveChild(pair.Value);
            pair.Value.QueueFree();
        }

        if (!placesByZone.TryGetValue(Local.Zone, out List<SpecialPlan>? here))
        {
            return;
        }

        foreach (SpecialPlan plan in here.Where(p => !placeActors.ContainsKey(p.Location.Id)))
        {
            SpecialActor actor = new(this, plan);
            placeActors[plan.Location.Id] = actor;
            EntityParent(plan.Zone).AddChild(actor);
        }

        foreach (SpecialPlan plan in here)
        {
            foreach (HandPlan hand in plan.Hands.Where(h => !handActors.ContainsKey(h.Hand.NpcKey)))
            {
                SpecialActor actor = new(this, plan, hand);
                handActors[hand.Hand.NpcKey] = actor;
                EntityParent(plan.Zone).AddChild(actor);
            }
        }
    }

    // A place is found when the local player stands in its room and can see the person.
    private void SeePlaces()
    {
        if (!placesByZone.TryGetValue(Local.Zone, out List<SpecialPlan>? here))
        {
            return;
        }

        foreach (SpecialPlan plan in here.Where(p => PointSeen(p.Zone, p.Position) && Local.Position.DistanceTo(p.Position) < 420f))
        {
            MarkPlace(plan, RumorCatalog.Seen);
        }
    }

    // Moves a place up in the journal: told about, found, met. It never goes back down.
    private void MarkPlace(SpecialPlan plan, string stage)
    {
        LocationId id = LocationId.OfPlace(plan.Location.Id);
        if (!Locations.Has(id) && !Learn(id))
        {
            return;
        }

        NotePlace(plan, stage);
    }

    // Writes what is known of a place into the journal.
    private void NotePlace(SpecialPlan plan, string stage)
    {
        string key = plan.Location.RumorKey;
        HeardRumor? known = Rumors.Heard.FirstOrDefault(h => h.Key == key);
        bool changed = known == null ? Rumors.Add(key, plan.Building, stage) : RumorCatalog.Rank(stage) > RumorCatalog.Rank(known.Label) && Rumors.Relabel(key, stage);
        if (!changed)
        {
            return;
        }

        profileDirty = true;
        Discover(DiscoveryFlag.SpecialPlace);
        Discover(DiscoveryFlag.Notes);
        Hud.RefreshJournal();
    }

    private Interaction? PlaceInteraction(ZoneInfo zone, Vector2 position)
    {
        if (!placesByZone.TryGetValue(zone.Id, out List<SpecialPlan>? here))
        {
            return null;
        }

        foreach (SpecialPlan plan in here)
        {
            if (NpcDead(NpcKeys.Of(NpcKind.Resident, plan.Location.Id)))
            {
                continue;
            }

            placeActors.TryGetValue(plan.Location.Id, out SpecialActor? figure);
            Vector2 spot = figure?.Position ?? plan.Position;
            if (!PointSeen(zone.Id, spot) || Math.Abs(spot.X - position.X) > 36f || Math.Abs(spot.Y - position.Y) > 22f)
            {
                continue;
            }

            SpecialPlan chosen = plan;
            return new Interaction { Prompt = $"E  Talk to {plan.Location.Character.Name}", Primary = () => StartTalk(SpeakerOf(chosen), spot, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(spot) };
        }

        foreach (SpecialPlan plan in here)
        {
            foreach (HandPlan hand in plan.Hands)
            {
                if (NpcDead(hand.Hand.NpcKey))
                {
                    continue;
                }

                handActors.TryGetValue(hand.Hand.NpcKey, out SpecialActor? figure);
                Vector2 spot = figure?.Position ?? hand.Position;
                if (!PointSeen(zone.Id, spot) || Math.Abs(spot.X - position.X) > 36f || Math.Abs(spot.Y - position.Y) > 22f)
                {
                    continue;
                }

                SpecialPlan chosen = plan;
                PlaceHand person = hand.Hand;
                return new Interaction { Prompt = $"E  Talk to {person.Name}", Primary = () => StartTalk(SpeakerOf(chosen, person), spot, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(spot) };
            }
        }

        return null;
    }

    // A person at a counter says a line to nobody in particular now and then, when a player is in the room.
    private void BarkPlaces()
    {
        if (talk != null || !placesByZone.TryGetValue(Local.Zone, out List<SpecialPlan>? here))
        {
            return;
        }

        foreach (SpecialPlan plan in here)
        {
            if (!placeActors.TryGetValue(plan.Location.Id, out SpecialActor? figure) || Math.Abs(figure.Position.X - Local.Position.X) > 260f || !PointSeen(plan.Zone, plan.Position) || !Chance(0.12f))
            {
                continue;
            }

            if (!BarkPlan.MayShow(GameSettings.Current.Barks, bubbles.Count(b => GodotObject.IsInstanceValid(b) && !b.Done), playTime, barkReady.GetValueOrDefault(plan.Speaker)))
            {
                continue;
            }

            placeBarks++;
            string[] lines = plan.Location.Character.Voice.Barks;
            barkReady[plan.Speaker] = playTime + BarkPlan.Cooldown((plan.Speaker * 104729) + placeBarks);
            SpeechBubble bubble = new(lines[(int)((uint)DialogueText.Mix(plan.Speaker, placeBarks) % (uint)lines.Length)], bubbleHeight);
            figure.AddChild(bubble);
            bubbles.Add(bubble);
        }

        foreach (HandPlan hand in here.SelectMany(p => p.Hands))
        {
            if (NpcDead(hand.Hand.NpcKey) || !handActors.TryGetValue(hand.Hand.NpcKey, out SpecialActor? figure) || Math.Abs(figure.Position.X - Local.Position.X) > 260f || !PointSeen(figure.Plan.Zone, hand.Position) || !Chance(0.08f))
            {
                continue;
            }

            if (!BarkPlan.MayShow(GameSettings.Current.Barks, bubbles.Count(b => GodotObject.IsInstanceValid(b) && !b.Done), playTime, barkReady.GetValueOrDefault(hand.Hand.SpeakerId)))
            {
                continue;
            }

            placeBarks++;
            string[] lines = hand.Hand.Voice.Barks;
            barkReady[hand.Hand.SpeakerId] = playTime + BarkPlan.Cooldown((hand.Hand.SpeakerId * 104729) + placeBarks);
            SpeechBubble bubble = new(lines[(int)((uint)DialogueText.Mix(hand.Hand.SpeakerId, placeBarks) % (uint)lines.Length)], bubbleHeight);
            figure.AddChild(bubble);
            bubbles.Add(bubble);
        }
    }

    /// <summary>Gets the figure of a place the local player is in the room of, for automated runs.</summary>
    public SpecialActor? DebugPlaceFigure(int location)
        => placeActors.GetValueOrDefault(location);

    /// <summary>Gets the figure of an extra resident the local player is in the room of, for automated runs.</summary>
    public SpecialActor? DebugHandFigure(int npcKey)
        => handActors.GetValueOrDefault(npcKey);

    /// <summary>Returns how many zombies live in or stand in a building, for automated runs.</summary>
    public int DebugZombiesIn(int building)
        => Zombies.Values.Count(z => z.HomeBuilding == building || City.Buildings[building].Rooms.Contains(z.Zone));

    // The special location whose service a player stands in, or null.
    private SpecialPlan? PlaceOfPlayer(PlayerActor player)
        => City.Zones[player.Zone] is { IsRoom: true } room && placeByBuilding.TryGetValue(room.BuildingId, out SpecialPlan? plan) ? plan : null;

    private void ApplyRepair(int percent)
    {
        int slot = Local.Bag.HeldSlot;
        ItemStack? held = Local.Bag.Equipped;
        if (slot < 0 || held == null || !held.Def.IsWeapon)
        {
            return;
        }

        int max = ModRules.MaxDurability(held);
        if (max <= 0)
        {
            return;
        }

        Local.Bag.Slots[slot] = held with { Durability = PlaceRules.Repaired(held.Durability, max, percent) };
        PlaySound("hammer", Local.Position, Local.Zone);
        BagChanged();
    }

    private void ApplyMend(int percent)
    {
        bool mended = false;
        for (int i = 0; i < Local.Bag.Worn.Length; i++)
        {
            ItemStack? piece = Local.Bag.Worn[i];
            int max = piece == null ? 0 : ArmorRules.StartDurability(piece.Id);
            if (piece != null && max > 0)
            {
                Local.Bag.Worn[i] = piece with { Durability = PlaceRules.Repaired(piece.Durability, max, percent) };
                mended = true;
            }
        }

        if (mended)
        {
            PlaySound("equip", Local.Position, Local.Zone, 0.7f);
            BagChanged();
        }
    }

    private void ApplyMod(string modId)
    {
        WeaponMod? mod = ModRules.Find(modId);
        int slot = Local.Bag.HeldSlot;
        ItemStack? held = Local.Bag.Equipped;
        if (mod == null || slot < 0 || held == null || ModRules.Blocker(held, mod, _ => true, Local.Bag.CountOf) != null)
        {
            return;
        }

        foreach (KeyValuePair<string, int> cost in mod.Cost)
        {
            Local.Bag.Remove(cost.Key, cost.Value);
        }

        Local.Bag.Slots[slot] = ModRules.Apply(held, mod);
        PlaySound("hammer", Local.Position, Local.Zone);
        BagChanged();
    }

    private void ApplyRest()
    {
        Local.Health = MaxHealthNow;
        Local.Stamina = PlayerActor.MaxStamina;
        PlaySound("pickup", Local.Position, Local.Zone, 0.6f);
    }

    private void ApplyBuff(PlaceBuffKind kind)
    {
        Buffs.Start(kind, PlaceRules.BuffSeconds);
        if (kind == PlaceBuffKind.Steady)
        {
            Local.Heal(PlayerActor.MaxHealth * (PlaceRules.SteadyHealth - 1f));
        }

        PlaySound("pickup", Local.Position, Local.Zone, 0.5f);
    }

    private void ApplyWager(int speaker, string item, int count)
    {
        if (!ItemCatalog.Exists(item) || count is < 1 or > 5 || !Local.Bag.Remove(item, count))
        {
            return;
        }

        BagChanged();
        PlaySound("pickup", Local.Position, Local.Zone, 0.5f);
        int index = Math.Max(0, Dialogue.Used(PlaceRules.UseKey(speaker, "wager"), DayNumber) - 1);
        if (PlaceRules.WagerWon(Seed, speaker, DayNumber, index))
        {
            SendDialogueEffect(speaker, nameof(DialogueEffectKind.Give), new DialogueEffect(DialogueEffectKind.Give, item, count * 2).Encode());
        }
    }

    private void ApplyCare()
    {
        DogMember? dog = Dogs.Members.FirstOrDefault(m => !m.AtBase && m.Owner == Local.DisplayName);
        if (dog != null)
        {
            SendDogAction("care", dog.Id, string.Empty);
        }
    }
}
