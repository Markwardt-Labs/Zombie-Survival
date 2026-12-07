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

        SaveStore.Write(slot, BuildSave());
    }

    private SaveData BuildSave()
    {
        Dictionary<string, PlayerSave> players = new(savedPlayers);
        foreach (PlayerActor player in Players.Values)
        {
            InventoryData bag = player.IsLocal ? Local.Bag.ToData() : remoteBags.GetValueOrDefault(player.PeerId) ?? new InventoryData();
            Vector2 where = player.Zone == 0 ? player.Position : City.Buildings[player.Zone - 1].DoorPosition + new Vector2(0, 12);
            players[player.DisplayName] = new PlayerSave { Inventory = bag, Health = Math.Max(40f, player.Health), X = where.X, Y = where.Y };
        }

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
            Doors = doors.ToDictionary(d => d.Key, d => d.Value.ToSave()),
            GateHealth = Manor.GateHealth,
            DirectorCycle = director.Cycle,
            HordesSurvived = director.HordesSurvived,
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
            if (Enum.TryParse(name, out ManorUpgrade upgrade))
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

        Manor.GateHealth = save.GateHealth >= 0 ? save.GateHealth : Manor.MaxGateHealth;
        foreach (string key in save.Searched)
        {
            searchedSet.Add(key);
        }

        foreach (int id in save.Cleared)
        {
            clearedBuildings.Add(id);
        }

        foreach (KeyValuePair<int, DoorSave> door in save.Doors)
        {
            if (door.Key >= 0 && door.Key < City.Buildings.Count)
            {
                Door(door.Key).Load(door.Value);
            }
        }

        foreach (KeyValuePair<string, PlayerSave> player in save.Players)
        {
            savedPlayers[player.Key] = player.Value;
        }

        RefreshManorVisuals();
    }
}
