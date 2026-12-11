namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, FishingRig> peerRigs = [];

    private readonly Dictionary<int, (FishLine Line, ulong At)> peerLines = [];

    private readonly HashSet<int> luredPeers = [];

    // What the host has put on each fisher's line, kept until it is landed or lost.
    private readonly Dictionary<int, (int Site, FishCatch Catch, float Size, double At, float Wait)> hooks = [];

    private Angling? angling;

    private int hostCasts;

    // Counts the local casts, so a late answer about an earlier one is not taken for this one.
    private int castNumber;

    /// <summary>Gets how many other players' fishing lines lie in the water of the shown zone, for tests and automated runs.</summary>
    public int PeerFishingLines => peerRigs.Count;

    /// <summary>Gets what the local player's own line is doing, <see cref="FishPhase.None"/> when not fishing.</summary>
    public FishPhase OwnLine => angling == null ? FishPhase.None : angling.Rig.Line.Phase;

    /// <summary>Gets the strain on the local player's line.</summary>
    public float OwnStrain => angling?.Fight?.Strain ?? 0f;

    private bool HasBait(out string bait)
    {
        bait = AnglingRules.Baits.FirstOrDefault(b => Local.Bag.CountOf(b) > 0) ?? string.Empty;
        return bait.Length > 0;
    }

    private Interaction PondInteraction(ForageSite site)
    {
        ActionAnchor anchor = new(site.Position, 6f);
        if (Local.Bag.CountOf(ItemCatalogForage.Rod) == 0)
        {
            return new Interaction { Prompt = "Still water. A fishing rod would catch something", Primary = () => PlaySound("click", Local.Position, Local.Zone, 0.5f), Icon = ActionIcon.Take, Anchor = anchor, IsRefused = true };
        }

        Interaction cast = new() { Prompt = "E  Cast a line", Primary = () => BeginFishing(site), Icon = ActionIcon.Take, Anchor = anchor };
        if (!HasBait(out string bait) || Forage.Chum(site.Id, PlayedSeconds).Length > 0)
        {
            return cast;
        }

        return cast with { SecondaryPrompt = $"R  Throw {ItemCatalog.Get(bait).Name.ToLowerInvariant()} on the water", Secondary = () => ThrowBait(site, bait), SecondaryIcon = ActionIcon.Take };
    }

    private void ThrowBait(ForageSite site, string bait)
    {
        if (Local.Busy || !Local.Bag.Remove(bait, 1))
        {
            return;
        }

        BagChanged();
        PlayOwn("splash", 0.4f);
        Local.HandOver(bait);
        SendForage("chum", site.Id, new Vector2(AnglingRules.Baits.ToList().IndexOf(bait), 0f));
    }

    private void BeginFishing(ForageSite site)
    {
        // The rod needs both hands: get up from the fire first, and not in the middle of a reload.
        if (sitting)
        {
            StandUp();
        }

        if (Local.Busy)
        {
            return;
        }

        bool lure = Local.Bag.CountOf(ItemCatalogHarvest.Lure) > 0;
        float x = Math.Clamp(Local.Position.X + (Local.FacingRight ? 46f : -46f), site.Position.X - 30f, site.Position.X + 30f);
        FishingRig rig = new(new Vector2(x, site.Position.Y - 8f), lure);
        EntityParent(Local.Zone).AddChild(rig);
        angling = new Angling { Site = site, Rig = rig, Start = Local.Position, Number = ++castNumber };
        Local.Busy = true;
        Local.StartWork(CrewTool.Rod, 0.6f, false);
        rig.RodTip = Local.RodTip;
        PlayOwn("splash", 0.5f);
        SendForage("cast", site.Id, new Vector2(lure ? 1f : 0f, castNumber));
    }

    // Takes the line out of the water, however the cast ended.
    private void EndFishing(bool lost)
    {
        if (angling is not { } cast)
        {
            return;
        }

        angling = null;
        if (GodotObject.IsInstanceValid(cast.Rig))
        {
            cast.Rig.QueueFree();
        }

        Local.Busy = false;
        Local.RodBend = 0f;
        Local.StopWork();
        Hud.SetSearch(null);
        SendLine(default);
        if (lost)
        {
            SendForage("lost", cast.Site.Id, Vector2.Zero);
        }
    }

    // Whether the hands are free to use an item from the bag. A waiting line is pulled in for it; a fish on the line is not let go for a stray number key.
    private bool PutRodAwayFor(ItemDef def)
    {
        if (angling == null || def.IsTool)
        {
            return true;
        }

        if (angling.Fight != null)
        {
            return false;
        }

        EndFishing(true);
        current = null;
        return true;
    }

    // Forgets what a player who left had in the water.
    private void DropAngler(int peer)
    {
        hooks.Remove(peer);
        peerLines.Remove(peer);
        luredPeers.Remove(peer);
    }

    // Runs the local player's cast: the wait, the strike and the fight. Returns whether the player is fishing, which leaves no other action.
    private bool UpdateAngling(float dt)
    {
        if (angling is not { } cast)
        {
            return false;
        }

        bool moved = Input.GetVector(GameInput.Left, GameInput.Right, GameInput.Up, GameInput.Down).LengthSquared() > 0.04f || Local.Zone != cast.Site.Zone || Local.Position.DistanceTo(cast.Start) > 3f;
        if (moved || Local.Dead || Local.Protected || Hud.AnyPanelOpen || transitioning || !GodotObject.IsInstanceValid(cast.Rig))
        {
            EndFishing(true);
            current = null;
            return true;
        }

        Local.Busy = true;
        Local.StartWork(CrewTool.Rod, 0.6f, false);
        cast.Rig.RodTip = Local.RodTip;
        bool pressed = Input.IsActionJustPressed(GameInput.Interact);
        if (cast.Fight != null)
        {
            FightLine(cast, dt);
        }
        else if (cast.Wait > 0f)
        {
            cast.Time += dt;
            if (cast.Time >= cast.Wait + AnglingRules.StrikeSeconds(Skills.Level(SkillKind.Scavenging)))
            {
                // Too slow: the bait is gone.
                PlayOwn("splash", 0.3f);
                EndFishing(true);
                current = null;
                return true;
            }

            bool biting = cast.Time >= cast.Wait;
            if (biting && cast.Rig.Line.Phase != FishPhase.Biting)
            {
                PlayOwn("splash", 0.9f);
                cast.Rig.Line = cast.Rig.Line with { Phase = FishPhase.Biting };
            }

            if (pressed && biting)
            {
                cast.Fight = new FishFight(cast.Look, cast.Size, cast.Seed, Skills.Level(SkillKind.Scavenging));
                PlayOwn("splash", 1f);
                FightLine(cast, 0f);
            }
            else if (pressed)
            {
                EndFishing(true);
                current = null;
                return true;
            }
        }
        else if (pressed)
        {
            EndFishing(true);
            current = null;
            return true;
        }

        if (angling == null)
        {
            current = null;
            return true;
        }

        cast.SendTimer -= dt;
        if (cast.SendTimer <= 0f || cast.Sent != cast.Rig.Line.Phase)
        {
            cast.SendTimer = 0.1f;
            cast.Sent = cast.Rig.Line.Phase;
            SendLine(cast.Rig.Line);
        }

        current = AnglingPrompt(cast);
        return true;
    }

    private Interaction AnglingPrompt(Angling cast)
    {
        FishPhase phase = cast.Rig.Line.Phase;
        bool running = phase is FishPhase.Running or FishPhase.Leaping;
        string prompt = phase switch
        {
            FishPhase.Biting => "E  Strike!",
            FishPhase.Resting => "Hold E  Reel it in",
            FishPhase.Running or FishPhase.Leaping => "It runs. Let go of E",
            _ => "E  Reel in the line",
        };
        return new Interaction { Prompt = prompt, Primary = () => { }, Icon = phase == FishPhase.Biting ? ActionIcon.Smash : ActionIcon.Take, Anchor = SelfAnchor, IsRefused = running };
    }

    private void FightLine(Angling cast, float dt)
    {
        FishFight fight = cast.Fight!;
        bool reeling = Input.IsActionPressed(GameInput.Interact);
        bool ran = fight.Running;
        fight.Update(dt, reeling);
        if (fight.Outcome == FightOutcome.Landed)
        {
            LandCatch(cast);
            return;
        }

        if (fight.Outcome != FightOutcome.Fighting)
        {
            PlayOwn(fight.Outcome == FightOutcome.Snapped ? "twang" : "splash", fight.Outcome == FightOutcome.Snapped ? 1f : 0.6f);
            EndFishing(true);
            return;
        }

        cast.SoundTimer -= dt;
        if (fight.Running && !ran)
        {
            PlayOwn("splash", 0.8f);
        }

        if (cast.SoundTimer <= 0f && fight.Strain > 0.6f)
        {
            cast.SoundTimer = 0.45f;
            PlayOwn("rope_creak", fight.Strain);
        }
        else if (cast.SoundTimer <= 0f && reeling && !fight.Running)
        {
            cast.SoundTimer = 0.14f;
            PlayOwn("click", 0.35f);
        }

        // The line runs out toward the far bank and comes back toward the angler.
        float reach = Math.Clamp(fight.Line / FishFight.StartLine, 0f, 1f);
        float x = Math.Clamp(fight.Side * 26f, cast.Site.Position.X - 32f - cast.Rig.Position.X, cast.Site.Position.X + 32f - cast.Rig.Position.X);
        Vector2 offset = new(x * (0.4f + (reach * 0.6f)), 2f - (reach * 13f));
        FishPhase phase = fight.Leaping ? FishPhase.Leaping : fight.Running ? FishPhase.Running : FishPhase.Resting;
        cast.Rig.Line = new FishLine(phase, cast.Look, SizeClass(cast.Size), offset, fight.Strain);
        Local.RodBend = Math.Clamp(0.2f + (fight.Strain * 0.8f), 0f, 1f);
        Hud.SetSearch(1f - reach);
    }

    private static int SizeClass(float size)
        => size >= AnglingRules.BigSize ? 2 : size >= 0.3f ? 1 : 0;

    private void LandCatch(Angling cast)
    {
        PlayOwn("splash", 0.8f);
        GrantXp(SkillKind.Scavenging, AnglingRules.IsFish(cast.Look) ? 6 + (SizeClass(cast.Size) * 3) : 3);
        SendForage("fish", cast.Site.Id, Vector2.Zero);
        EndFishing(false);
    }

    // The host decides what bites as the line goes in, so the fight can be that fish's own.
    private void HostCast(int peer, ForageSite site, bool lure, int number)
    {
        BroadcastLure(peer, lure);
        SeededRandom random = SeededRandom.From(Seed, 8400 + site.Id, hostCasts++);
        string bait = Forage.Chum(site.Id, PlayedSeconds);
        bool rain = WorldEventPlan.Rains(ActiveEvent);
        int scavenging = SkillsOf(peer).Level(SkillKind.Scavenging);
        FishCatch caught = ForageRules.RollCatch(random, site.District, scavenging, IsNightNow, rain, lure, site.Flooded, bait);
        float size = caught.IsFish ? AnglingRules.RollSize(random, scavenging) : 0f;
        float wait = ForageRules.BiteWait(random, rain, lure, bait.Length > 0);
        int seed = random.Int(1, int.MaxValue - 1);
        hooks[peer] = (site.Id, caught, size, PlayedSeconds, wait);
        if (peer == Local.PeerId)
        {
            Hooked(number, caught.Look, size, wait, seed);
        }
        else
        {
            RpcId(peer, nameof(RpcFishHooked), number, (int)caught.Look, size, wait, seed);
        }
    }

    private void Hooked(int number, CatchLook look, float size, float wait, int seed)
    {
        if (angling is { Wait: 0f } cast && cast.Number == number && Enum.IsDefined(look))
        {
            cast.Look = look;
            cast.Size = size;
            cast.Wait = wait;
            cast.Seed = seed;
        }
    }

    private void HostLand(int peer, ForageSite site, PlayerActor player)
    {
        if (!hooks.Remove(peer, out (int Site, FishCatch Catch, float Size, double At, float Wait) hook) || hook.Site != site.Id || PlayedSeconds - hook.At < hook.Wait)
        {
            return;
        }

        int grams = AnglingRules.Grams(hook.Catch.Look, hook.Size);
        if (hook.Catch.IsFish)
        {
            Forage.Fish++;
            Forage.Record(hook.Catch.Look, grams, player.DisplayName);
        }

        BroadcastCatch(site.Id, hook.Catch.Look, player.Position.X + (player.FacingRight ? 26f : -26f), hook.Catch.IsFish && hook.Size >= AnglingRules.BigSize);
        SendLoot(peer, [(hook.Catch.Item, AnglingRules.Portions(hook.Catch, hook.Size))]);
        BroadcastForage();
    }

    private void SendLine(FishLine line)
    {
        if (!HasPeers)
        {
            return;
        }

        if (IsHost)
        {
            Rpc(nameof(RpcFishLineShow), Local.PeerId, (int)line.Phase, (int)line.Look, line.Size, line.Offset, line.Strain);
        }
        else
        {
            RpcId(1, nameof(RpcFishLine), (int)line.Phase, (int)line.Look, line.Size, line.Offset, line.Strain);
        }
    }

    private void SetPeerLine(int peer, int phase, int look, int size, Vector2 offset, float strain)
    {
        FishPhase now = (FishPhase)phase;
        CatchLook on = (CatchLook)look;
        if (!built || !Enum.IsDefined(now) || !Enum.IsDefined(on))
        {
            peerLines.Remove(peer);
            return;
        }

        FishPhase before = peerLines.TryGetValue(peer, out (FishLine Line, ulong At) last) ? last.Line.Phase : FishPhase.None;
        peerLines[peer] = (new FishLine(now, on, Math.Clamp(size, 0, 2), offset, Math.Clamp(strain, 0f, 1f)), Time.GetTicksMsec());
        if (before != now && now is FishPhase.Biting or FishPhase.Running && GetPlayer(peer) is { } player)
        {
            PlaySound("splash", player.Position, player.Zone, 0.7f);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered)]
    private void RpcFishLine(int phase, int look, int size, Vector2 offset, float strain)
    {
        if (!IsHost || !built)
        {
            return;
        }

        int peer = Multiplayer.GetRemoteSenderId();
        SetPeerLine(peer, phase, look, size, offset, strain);
        Rpc(nameof(RpcFishLineShow), peer, phase, look, size, offset, strain);
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered)]
    private void RpcFishLineShow(int peer, int phase, int look, int size, Vector2 offset, float strain)
    {
        if (!IsHost && built && peer != Local.PeerId)
        {
            SetPeerLine(peer, phase, look, size, offset, strain);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFishHooked(int number, int look, float size, float wait, int seed)
    {
        if (built && !IsHost)
        {
            Hooked(number, (CatchLook)look, size, wait, seed);
        }
    }

    // The others see a fisher's line too: a player of this zone who holds out a rod beside a pond has a line in the water in front of them.
    private void TendPeerRigs()
    {
        List<int> fishing = [];
        foreach (PlayerActor player in Players.Values)
        {
            if (player.IsLocal)
            {
                continue;
            }

            ForageSite? pond = player.Zone != Local.Zone || player.Dead || player.WorkTool != CrewTool.Rod ? null : SitesIn(player.Zone).FirstOrDefault(s => s.Kind == ForageKind.Pond && NearSite(s, player));
            if (pond == null)
            {
                player.RodBend = 0f;
                continue;
            }

            bool heard = peerLines.TryGetValue(player.PeerId, out (FishLine Line, ulong At) seen) && Time.GetTicksMsec() - seen.At < 700;

            // The rod is still in hand for a moment after the line is out of the water.
            if (heard && seen.Line.Phase == FishPhase.None)
            {
                player.RodBend = 0f;
                continue;
            }

            fishing.Add(player.PeerId);
            if (!peerRigs.TryGetValue(player.PeerId, out FishingRig? rig) || !GodotObject.IsInstanceValid(rig))
            {
                float x = Math.Clamp(player.Position.X + (player.FacingRight ? 46f : -46f), pond.Position.X - 30f, pond.Position.X + 30f);
                rig = new FishingRig(new Vector2(x, pond.Position.Y - 8f)) { Name = $"FishingRig{player.PeerId}" };
                peerRigs[player.PeerId] = rig;
                EntityParent(player.Zone).AddChild(rig);
            }

            rig.Line = heard ? seen.Line : new FishLine(FishPhase.Waiting, CatchLook.Perch, 0, Vector2.Zero, 0f);
            player.RodBend = rig.Line.Phase >= FishPhase.Resting ? 0.2f + (rig.Line.Strain * 0.8f) : 0f;
            rig.RodTip = player.RodTip;
            rig.Lured = luredPeers.Contains(player.PeerId);
        }

        foreach (int peer in peerRigs.Keys.Except(fishing).ToList())
        {
            if (GodotObject.IsInstanceValid(peerRigs[peer]))
            {
                peerRigs[peer].QueueFree();
            }

            peerRigs.Remove(peer);
        }
    }

    // The local player's cast from the line going in to the end of the fight.
    private sealed class Angling
    {
        public required ForageSite Site { get; init; }

        public required FishingRig Rig { get; init; }

        public required Vector2 Start { get; init; }

        public required int Number { get; init; }

        public CatchLook Look { get; set; }

        public float Size { get; set; }

        public float Wait { get; set; }

        public int Seed { get; set; }

        public float Time { get; set; }

        public FishFight? Fight { get; set; }

        public float SendTimer { get; set; }

        public FishPhase Sent { get; set; }

        public float SoundTimer { get; set; }
    }
}
