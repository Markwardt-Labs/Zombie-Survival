namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly SkillSet noSkills = new();

    private readonly Dictionary<int, SkillSet> remoteSkills = [];

    private readonly Dictionary<int, List<NoteRead>> remoteNotes = [];

    private readonly Dictionary<int, List<HeardRumor>> remoteHeard = [];

    private float profileTimer;

    private bool profileDirty;

    // What of the client's own state the host was last told, as a signature, so only a change is sent again.
    private int personalSent;

    private float sneakCheck;

    private float sneakTime;

    /// <summary>Gets the skills of the local player.</summary>
    public SkillSet Skills { get; } = new();

    /// <summary>Gets the multiplier on damage over time, such as gas, fire and poison, that the medicine skill gives the local player.</summary>
    public float SkillDamageOverTime => SkillRules.DamageOverTime(Skills.Level(SkillKind.Medicine));

    /// <summary>Gets the multiplier on the noise the local player makes while moving, from the stealth skill.</summary>
    public float SkillNoise => SkillRules.Noise(Skills.Level(SkillKind.Stealth)) * GearRules.Noise(Local.Bag.CountOf) * ClothingRules.NoiseFactor(Local.Bag.Worn);

    /// <summary>Gets the multiplier on how long a search takes from the scavenging skill and the gloves in the bag.</summary>
    public float SearchTimeFactor => SkillRules.SearchTime(Skills.Level(SkillKind.Scavenging)) * GearRules.SearchTime(Local.Bag.CountOf);

    /// <summary>Gets the multiplier on the time one swing of the local player takes.</summary>
    public float SkillSwing => SkillRules.SwingTime(Skills.Level(SkillKind.Melee));

    /// <summary>Returns the skills of a player by network id: the local ones, or what the host knows of a remote player. Unknown players have none.</summary>
    public SkillSet SkillsOf(int peer)
        => peer == Local.PeerId ? Skills : remoteSkills.GetValueOrDefault(peer) ?? noSkills;

    /// <summary>Returns the multiplier on the noise a remote player makes while moving, from their stealth skill and what they carry and wear.</summary>
    public float NoiseSkillOf(PlayerActor player)
    {
        float skill = SkillRules.Noise(SkillsOf(player.PeerId).Level(SkillKind.Stealth));
        return remoteBags.TryGetValue(player.PeerId, out InventoryData? bag) ? skill * GearRules.Noise(id => bag.Slots.Count(s => s?.Id == id)) * ClothingRules.NoiseFactor(bag.Worn) : skill;
    }

    /// <summary>Returns the weapon a remote player holds, from the bag their machine last sent; a client's weapons are not in the actor's own bag on the host.</summary>
    private ItemStack? HeldBy(PlayerActor player)
        => remoteBags.TryGetValue(player.PeerId, out InventoryData? bag) ? (bag.Held >= 0 && bag.Held < bag.Slots.Count ? bag.Slots[bag.Held] : null) : player.Bag.Equipped;

    /// <summary>Returns the multiplier the ground under a player puts on the noise of their steps: soft ground hushes them and metal, gravel and water carry.</summary>
    public float GroundNoise(PlayerActor player)
    {
        ZoneInfo zone = City.Zones[player.Zone];
        return AccentPlan.StepLoudness(AccentPlan.Step(zone.Kind, zone.Access, zone.District, zone.IsRoom ? zone.RoomType : null, eventKind));
    }

    /// <summary>Adds experience to a skill of the local player, announcing a new level.</summary>
    public void GrantXp(SkillKind kind, int amount)
    {
        float scaled = amount * ProjectGoods.SkillXp(Campaign.HasProject(BaseProjects.TrainingDummy));
        int level = Skills.Add(kind, (int)scaled + (GD.Randf() < scaled - (int)scaled ? 1 : 0));
        profileDirty = true;
        Discover(DiscoveryFlag.Skills);
        Hud.RefreshSkills();
        if (level > 0)
        {
            PlayCue("levelup", 0.8f);
        }
    }

    /// <summary>Gives experience to the skill of whoever the peer is, on the host: at once for the host's own player, over the network for a client. The host keeps its copy of a client's skills up to date so it can apply them.</summary>
    private void HostGrantXp(int peer, SkillKind kind, int amount)
    {
        if (peer == Local.PeerId)
        {
            GrantXp(kind, amount);
            return;
        }

        if (remoteSkills.TryGetValue(peer, out SkillSet? set))
        {
            set.Add(kind, amount);
            RpcId(peer, nameof(RpcSkillXp), (int)kind, amount);
        }
    }

    private void LoadProfile(PlayerSave? saved)
    {
        Skills.Load(saved?.Skills);
        Journal.Load(saved?.Notes);
        Rumors.Load(saved?.Heard);
        LoadLocations(saved);
        TrackedErrand = saved?.Errand ?? 0;
        profileDirty = false;
    }

    private void HostProfileJoined(int peer, PlayerSave? saved)
    {
        SkillSet set = new();
        set.Load(saved?.Skills);
        remoteSkills[peer] = set;
        remoteNotes[peer] = saved?.Notes.ToList() ?? [];
        remoteHeard[peer] = saved?.Heard.ToList() ?? [];
        HostLocationsJoined(peer, saved);
    }

    private Dictionary<string, int> SavedSkills(PlayerActor player)
        => player.IsLocal ? Skills.ToData() : remoteSkills.TryGetValue(player.PeerId, out SkillSet? set) ? set.ToData() : savedPlayers.GetValueOrDefault(player.DisplayName)?.Skills ?? [];

    private List<HeardRumor> SavedHeard(PlayerActor player)
        => player.IsLocal ? Rumors.ToData() : remoteHeard.GetValueOrDefault(player.PeerId) ?? savedPlayers.GetValueOrDefault(player.DisplayName)?.Heard ?? [];

    private List<NoteRead> SavedNotes(PlayerActor player)
        => player.IsLocal ? Journal.ToData() : remoteNotes.GetValueOrDefault(player.PeerId) ?? savedPlayers.GetValueOrDefault(player.DisplayName)?.Notes ?? [];

    private void UpdateSkills(float dt)
    {
        sneakCheck -= dt;
        if (sneakCheck <= 0f)
        {
            sneakCheck = 0.5f;
            SneakTick(0.5f);
        }

        profileTimer -= dt;
        if (!IsHost && built && Local != null && profileTimer <= 0f)
        {
            profileTimer = 3f;
            DiscoveryData found = Discoveries.ToData();
            // Sickness and the needs run down every frame, so they only count as changed in steps.
            int body = HashCode.Combine((int)(Survival.Food / 5f), (int)(Survival.Water / 5f), (int)(Survival.Rest / 5f), (int)(Survival.Temperature / 10f), (int)(Survival.Wetness / 10f), (int)MathF.Ceiling(Survival.FeverLeft / 5f), (int)MathF.Ceiling(Survival.FesterLeft / 5f));
            int personal = HashCode.Combine(found.Flags.Count, found.Items.Count, Barter.Total, (int)MathF.Ceiling(Illness.SickLeft / 5f), body);
            if (profileDirty || personal != personalSent)
            {
                personalSent = personal;
                profileDirty = false;
                RpcId(1, nameof(RpcProfile), JsonSerializer.Serialize(new ProfileData { Skills = Skills.ToData(), Notes = Journal.ToData(), Heard = Rumors.ToData(), Locations = Locations.ToData(), Errand = TrackedErrand, Sick = Illness.SickLeft, Survival = Survival.ToData(), Barter = Barter.ToData(), Discovery = found }));
            }
        }
    }

    private void SneakTick(float seconds)
    {
        if (Local.Dead || Local.IsHiding || Local.Clip is not (AnimClip.Walk or AnimClip.Run))
        {
            return;
        }

        foreach (ZombieActor zombie in ZombiesInZone(Local.Zone))
        {
            if (zombie.State == ZombieState.Wander && zombie.Position.DistanceTo(Local.Position) < SkillRules.SneakRange)
            {
                sneakTime += seconds;
                break;
            }
        }

        if (sneakTime >= SkillRules.SneakInterval)
        {
            sneakTime -= SkillRules.SneakInterval;
            GrantXp(SkillKind.Stealth, SkillRules.SneakXp);
        }
    }

    /// <summary>Applies the scavenging skill of the searcher to what a container holds and hides the keepsake of a recovery request in the container it was meant for (host only).</summary>
    private List<(string Id, int Count)> HostSearchExtras(int peer, ZoneInfo zone, ContainerInfo container, BuildingInfo building, SeededRandom random, List<(string Id, int Count)> loot)
    {
        SkillRules.ImproveLoot(loot, SkillsOf(peer).Level(SkillKind.Scavenging), random, () => LootTable.Roll(random, VendingRules.LootKind(zone, container), building.Type, zone.District)[0]);
        if (Requests.Active.Any(r => r.Kind == RequestKind.Recover && r.Zone == zone.Id && r.Container == container.Id))
        {
            loot.Add((ItemCatalogNotes.Keepsake, 1));
        }

        return loot;
    }

    /// <summary>Makes a recipe like <see cref="Craft"/> and lets the crafting skill keep one of each material now and then, then trains it.</summary>
    public void CraftSkilled(string recipeId)
    {
        Recipe? recipe = Recipes.Find(recipeId);
        if (recipe == null || Local.Dead || CraftBlocker(recipe) != null)
        {
            return;
        }

        Dictionary<string, int> before = recipe.Inputs.Keys.ToDictionary(k => k, k => Local.Bag.CountOf(k));
        Craft(recipeId);
        if (ItemCatalogNinth.DishIds.Contains(recipe.Output))
        {
            NoteFeat(FeatShareRules.Cooked);
        }

        if (recipe.Station is { } station && (station == BaseProjects.Forge || station == BaseProjects.Loom))
        {
            PlayOwn(station == BaseProjects.Forge ? "anvil" : "loomclack", 0.8f);
        }

        int level = Skills.Level(SkillKind.Crafting);
        if (GD.Randf() < SkillRules.SaveChance(level) + ProjectGoods.ToolWallSave(Campaign.HasProject(BaseProjects.ToolWall)) + GearRules.CraftSave(Local.Bag.CountOf))
        {
            string? kept = null;
            List<(string Id, int Count)> over = [];
            foreach (string input in before.Keys.Where(k => Local.Bag.CountOf(k) < before[k]))
            {
                if (Local.Bag.Add(input, 1) == 0)
                {
                    kept = input;
                }
                else
                {
                    over.Add((input, 1));
                }
            }

            if (kept != null)
            {
                BagChanged();
                if (recipe.Station != null)
                {
                    ShowCraftSpare(kept);
                }
            }

            if (over.Count > 0)
            {
                NoteBagFull("The rest lies at your feet");
                SettleLoot(0, SpillState.Stacks(over));
            }
        }

        GrantXp(SkillKind.Crafting, SkillRules.CraftXp);
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcProfile(string json)
    {
        if (!IsHost || !built)
        {
            return;
        }

        int peer = Multiplayer.GetRemoteSenderId();
        ProfileData? data = JsonSerializer.Deserialize<ProfileData>(json);
        if (data == null)
        {
            return;
        }

        SkillSet set = new();
        set.Load(data.Skills);
        remoteSkills[peer] = set;
        remoteNotes[peer] = data.Notes;
        remoteHeard[peer] = data.Heard;
        BookOf(peer).Merge(data.Locations);
        if (Players.TryGetValue(peer, out PlayerActor? player))
        {
            // Only their machine knows these, so the kept profile takes them as they arrive and every save reads them from there.
            savedPlayers[player.DisplayName] = (savedPlayers.GetValueOrDefault(player.DisplayName) ?? new PlayerSave()) with { Errand = data.Errand, Sick = data.Sick, Survival = data.Survival, Barter = data.Barter, Discovery = data.Discovery };
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSkillXp(int kind, int amount)
    {
        if (built && Enum.IsDefined((SkillKind)kind))
        {
            GrantXp((SkillKind)kind, amount);
        }
    }

    private sealed class ProfileData
    {
        public Dictionary<string, int> Skills { get; init; } = [];

        public List<NoteRead> Notes { get; init; } = [];

        public List<HeardRumor> Heard { get; init; } = [];

        public LocationData? Locations { get; init; }

        public int Errand { get; init; }

        public float Sick { get; init; }

        public SurvivalData? Survival { get; init; }

        public BarterData? Barter { get; init; }

        public DiscoveryData? Discovery { get; init; }
    }
}
