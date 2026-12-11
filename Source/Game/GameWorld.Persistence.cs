namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private string slot = string.Empty;

    private double basePlayTime;

    /// <summary>Writes the game to its save slot (host only).</summary>
    public void SaveGame()
    {
        if (!IsHost || !built)
        {
            return;
        }

        if (slot.Length == 0)
        {
            slot = session.SlotName.Length > 0 ? session.SlotName : SaveStore.NewSlot();
        }

        LandFlyingWeapons();
        using (StartupTrace.Begin("save game"))
        {
            SaveStore.Write(slot, BuildSave());
        }
    }

    private SaveData BuildSave()
    {
        Dictionary<string, PlayerSave> players = new(savedPlayers);
        SpillState lying = new();
        lying.Load(spills.ToData(), City.Zones.Count);
        foreach (PlayerActor player in Players.Values)
        {
            // A save made while loot is on its way to a client holds it in their bag, or in a bundle when it will not fit.
            (InventoryData bag, List<ItemStack> over) = player.IsLocal ? (Local.Bag.ToData(), []) : HostBag(player.PeerId);
            lying.Drop(player.Zone, player.Position, over);
            (int zone, Vector2 where) = SavedSpot(player);
            players[player.DisplayName] = new PlayerSave { Locations = SavedLocations(player), Errand = player.IsLocal ? TrackedErrand : savedPlayers.GetValueOrDefault(player.DisplayName)?.Errand ?? 0, Inventory = bag, Skills = SavedSkills(player), Notes = SavedNotes(player), Health = Math.Max(40f, player.Health), Sick = player.IsLocal ? Illness.SickLeft : savedPlayers.GetValueOrDefault(player.DisplayName)?.Sick ?? 0f, Survival = player.IsLocal ? Survival.ToData() : savedPlayers.GetValueOrDefault(player.DisplayName)?.Survival, Zone = zone, X = where.X, Y = where.Y, Fuel = SavedFuel(player), BedrollWait = SavedBedrollWait(player), Respawn = SavedRespawn(player), Bedroll = BedrollRules.ToSave(traps.BedrollOf(player.PeerId)), Barter = player.IsLocal ? Barter.ToData() : savedPlayers.GetValueOrDefault(player.DisplayName)?.Barter, Heard = SavedHeard(player), Discovery = player.IsLocal ? Discoveries.ToData() : savedPlayers.GetValueOrDefault(player.DisplayName)?.Discovery, Look = SavedLook(player) };
        }

        SaveThrown(lying);
        return new SaveData
        {
            Name = session.PlayerName,
            Seed = Seed,
            PlayTime = basePlayTime + playTime,
            SavedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            ManorReached = Manor.Reached,
            Upgrades = Manor.Upgrades.Select(u => u.ToString()).ToList(),
            Stash = Manor.Stash.Where(s => s.Value > 0).ToDictionary(s => s.Key, s => s.Value),
            Searched = searchedSet.ToList(),
            Cleared = clearedBuildings.ToList(),
            ClearedRubble = clearedRubble.Order().ToList(),
            Doors = doors.ToDictionary(d => d.Key, d => d.Value.ToSave()),
            Campaign = Campaign.ToData(),
            Survivors = Survivors.ToData(),
            Hostiles = HostileCamps.ToData(),
            Elites = Elites.ToData(),
            Events = EventsToData(),
            Requests = Requests.ToData(),
            Contracts = Contracts.ToData(),
            Dialogue = Dialogue.ToData(),
            GateHealth = Manor.GateHealth,
            DirectorCycle = director.Cycle,
            HordesSurvived = director.HordesSurvived,
            Hour = lighting.Cycle.Hour,
            Difficulty = Difficulty.Level,
            Progress = ProgressSave(),
            Living = ToLivingData(),
            Achievements = achievements.Order().ToList(),
            StoryDone = storyDone.Order().ToList(),
            EndingSeen = endingSeen,
            Dogs = Dogs.ToData(),
            Pets = Pets.ToData(),
            Forage = Forage.ToData(),
            WaterDrawn = waterDrawn.Count > 0 ? waterDrawn.ToDictionary() : null,
            TippedCans = tippedCans.Count > 0 ? tippedCans.Order().ToList() : null,
            Garden = Garden.ToData(),
            Haul = Haul.ToData(),
            OutpostWorks = OutpostWorks.ToData(),
            StreetHazards = StreetHazards.ToSave(),
            IndoorHazards = IndoorHazards.ToSave(),
            Ferals = FeralsToSave(),
            Signal = SignalToData(),
            Lying = LyingToData(),
            Dressing = DressingToData(),
            Corpses = CorpsesToSave(),
            Ground = GroundToData(),
            Spills = lying.ToData(),
            Players = players,
        };
    }

    private void ApplySave(SaveData save)
    {
        slot = session.SlotName;
        basePlayTime = save.PlayTime;
        Manor.Reached = save.ManorReached;
        foreach (string name in save.Upgrades)
        {
            if (Enum.TryParse(name == "Floodlights" ? nameof(ManorUpgrade.Braziers) : name, out ManorUpgrade upgrade))
            {
                Manor.Upgrades.Add(upgrade);
            }
        }

        foreach (KeyValuePair<string, int> pair in save.Stash)
        {
            if (ItemCatalog.Exists(pair.Key))
            {
                Manor.Stash[pair.Key] = pair.Value;
            }
        }

        Campaign.Load(save.Campaign, City.Buildings.Count);
        // Before anyone is put down where they were saved: a cleared away scene of the base must not count as in their way.
        StowRoomScenes();
        Survivors.Load(save.Survivors);
        HostileCamps.Load(save.Hostiles);
        Elites.Load(save.Elites);
        Dogs.Load(save.Dogs);
        Pets.Load(save.Pets);
        Forage.Load(save.Forage);
        LoadWater(save.WaterDrawn);
        LoadTippedCans(save.TippedCans);
        Garden.Load(save.Garden, City.Zones.Count);
        Haul.Load(save.Haul, City.Zones.Count);
        OutpostWorks.Load(save.OutpostWorks);
        StreetHazards.Load(save.StreetHazards);
        IndoorHazards.Load(save.IndoorHazards);
        LoadFerals(save.Ferals);
        LoadSignal(save.Signal);
        LoadEvents(save.Events);
        Requests.Load(save.Requests);
        Contracts.Load(save.Contracts);
        Dialogue.Load(save.Dialogue);
        LoadProgressSave(save);
        LoadLiving(save.Living);
        LoadStorySave(save);
        Manor.GateHealth = save.GateHealth >= 0 ? save.GateHealth : Manor.MaxGateHealth;
        foreach (string key in save.Searched)
        {
            searchedSet.Add(key);
        }

        foreach (int id in save.Cleared)
        {
            clearedBuildings.Add(id);
        }

        LoadClearedRubble(save.ClearedRubble);
        LoadLying(save.Lying);
        LoadDressing(save.Dressing);
        LoadRemains(save.Corpses, save.Ground);
        spills.Load(save.Spills, City.Zones.Count);

        foreach (KeyValuePair<int, DoorSave> door in save.Doors)
        {
            if (City.HasDoor(door.Key))
            {
                Door(door.Key).Load(door.Value);
                SyncBrace(door.Key);
            }
        }

        foreach (KeyValuePair<string, PlayerSave> player in save.Players)
        {
            savedPlayers[player.Key] = player.Value;
        }

        RefreshManorVisuals();
    }
}
