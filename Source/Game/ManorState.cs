namespace Markwardt.ZombieSurvival;

/// <summary>The shared state of the manor: the stash, the upgrades built and the health of the gate.</summary>
public sealed class ManorState
{
    private static readonly float[] gateHealth = [220, 480, 950];

    public static IReadOnlyList<ManorUpgradeInfo> Catalog { get; } =
    [
        new() { Upgrade = ManorUpgrade.GateReinforced, Name = "Reinforced Gate", Description = "Gate holds 480.", Cost = new() { ["planks"] = 6, ["scrap"] = 4, ["nails"] = 8 } },
        new() { Upgrade = ManorUpgrade.GateFortified, Name = "Fortified Gate", Description = "Gate holds 950.", Cost = new() { ["planks"] = 8, ["scrap"] = 10, ["nails"] = 14 }, Requires = ManorUpgrade.GateReinforced },
        new() { Upgrade = ManorUpgrade.WallSpiked, Name = "Spiked Wall", Description = "Zombies at the gate take damage.", Cost = new() { ["scrap"] = 6, ["nails"] = 10, ["planks"] = 4 } },
        new() { Upgrade = ManorUpgrade.WallBarricaded, Name = "Barricaded Wall", Description = "The gate takes less damage.", Cost = new() { ["planks"] = 12, ["scrap"] = 8, ["nails"] = 14, ["cloth"] = 4 }, Requires = ManorUpgrade.WallSpiked },
        new() { Upgrade = ManorUpgrade.Watchtower, Name = "Watchtower", Description = "A sentry shoots zombies near the walls.", Cost = new() { ["planks"] = 12, ["scrap"] = 8, ["nails"] = 12, ["cloth"] = 3 } },
        new() { Upgrade = ManorUpgrade.Workshop, Name = "Workshop", Description = "Weapons can be repaired at the workbench.", Cost = new() { ["planks"] = 8, ["scrap"] = 8, ["nails"] = 8 } },
        new() { Upgrade = ManorUpgrade.Garden, Name = "Garden", Description = "Grows beans for the base storage.", Cost = new() { ["planks"] = 6, ["cloth"] = 4, ["nails"] = 4 } },
        new() { Upgrade = ManorUpgrade.Braziers, Name = "Fire Braziers", Description = "Burning braziers light the yard, and zombies in the glare lose track of survivors.", Cost = new() { ["scrap"] = 8, ["nails"] = 6, ["cloth"] = 6 } },
    ];

    public HashSet<ManorUpgrade> Upgrades { get; } = [];

    public Dictionary<string, int> Stash { get; } = [];

    public bool Reached { get; set; }

    public float GateHealth { get; set; } = gateHealth[0];

    public int GateLevel => Upgrades.Contains(ManorUpgrade.GateFortified) ? 2 : Upgrades.Contains(ManorUpgrade.GateReinforced) ? 1 : 0;

    public int WallLevel => Upgrades.Contains(ManorUpgrade.WallBarricaded) ? 2 : Upgrades.Contains(ManorUpgrade.WallSpiked) ? 1 : 0;

    public float MaxGateHealth => gateHealth[GateLevel];

    public bool GateBroken => GateHealth <= 0f;

    /// <summary>Returns whether the cost of an upgrade is in the stash and its requirement is built.</summary>
    public bool CanBuy(ManorUpgradeInfo info)
        => !Upgrades.Contains(info.Upgrade)
            && (info.Requires == null || Upgrades.Contains(info.Requires.Value))
            && info.Cost.All(c => Stash.GetValueOrDefault(c.Key) >= c.Value);

    /// <summary>Spends the cost and builds the upgrade; returns false if not affordable.</summary>
    public bool Buy(ManorUpgradeInfo info)
    {
        if (!CanBuy(info))
        {
            return false;
        }

        foreach (KeyValuePair<string, int> cost in info.Cost)
        {
            Stash[cost.Key] -= cost.Value;
        }

        Upgrades.Add(info.Upgrade);
        if (info.Upgrade is ManorUpgrade.GateReinforced or ManorUpgrade.GateFortified)
        {
            GateHealth = MaxGateHealth;
        }

        return true;
    }

    /// <summary>Applies damage to the gate (reduced by the wall level); returns true if it just broke.</summary>
    public bool HitGate(float damage)
    {
        if (GateBroken)
        {
            return false;
        }

        GateHealth = Math.Max(0f, GateHealth - (damage * (1f - (WallLevel * 0.22f))));
        return GateHealth <= 0f;
    }

    /// <summary>Adds items to the stash.</summary>
    public void Deposit(string id, int count)
        => Stash[id] = Stash.GetValueOrDefault(id) + count;

    /// <summary>Takes items from the stash; returns how many were taken.</summary>
    public int Take(string id, int count)
    {
        int taken = Math.Min(count, Stash.GetValueOrDefault(id));
        Stash[id] = Stash.GetValueOrDefault(id) - taken;
        return taken;
    }

    /// <summary>Serializes the shared state for sending to other players.</summary>
    public string Serialize()
        => JsonSerializer.Serialize(new ManorWire
        {
            Upgrades = Upgrades.Select(u => u.ToString()).ToList(),
            Stash = Stash.Where(s => s.Value > 0).ToDictionary(s => s.Key, s => s.Value),
            Reached = Reached,
            Gate = GateHealth,
        });

    /// <summary>Replaces the shared state from <see cref="Serialize"/> output.</summary>
    public void Apply(string json)
    {
        ManorWire? wire = JsonSerializer.Deserialize<ManorWire>(json);
        if (wire == null)
        {
            return;
        }

        Upgrades.Clear();
        foreach (string name in wire.Upgrades)
        {
            if (Enum.TryParse(name == "Floodlights" ? nameof(ManorUpgrade.Braziers) : name, out ManorUpgrade upgrade))
            {
                Upgrades.Add(upgrade);
            }
        }

        Stash.Clear();
        foreach (KeyValuePair<string, int> pair in wire.Stash)
        {
            if (ItemCatalog.Exists(pair.Key))
            {
                Stash[pair.Key] = pair.Value;
            }
        }

        Reached = wire.Reached;
        GateHealth = wire.Gate;
    }

    private sealed class ManorWire
    {
        public List<string> Upgrades { get; init; } = [];

        public Dictionary<string, int> Stash { get; init; } = [];

        public bool Reached { get; init; }

        public float Gate { get; init; }
    }
}
