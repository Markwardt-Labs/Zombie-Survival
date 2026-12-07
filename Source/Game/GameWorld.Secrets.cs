namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color stashColor = new(0.95f, 0.85f, 0.45f);

    private readonly Dictionary<int, SecretPlan> secretsByZone = [];

    /// <summary>Gets every hidden stash of the city: about one ordinary building in fourteen hides one behind a piece of furniture of its ground floor. They are found by standing at the spot, never marked.</summary>
    public IReadOnlyList<SecretPlan> Secrets { get; private set; } = [];

    /// <summary>Returns whether the stash of a building has been found.</summary>
    public bool IsSecretFound(int building)
        => searchedSet.Contains(SecretRooms.Key(building));

    /// <summary>Returns the secret hidden by a prop of a room, or null.</summary>
    public SecretPlan? SecretOn(int zone, int propIndex)
        => secretsByZone.TryGetValue(zone, out SecretPlan? plan) && plan.PropIndex == propIndex ? plan : null;

    private void InitSecrets()
    {
        HashSet<int> excluded = [.. Encounters.Select(e => e.Id), .. SpecialistEncounters.Select(e => e.Building), .. City.Sources.Values, .. Safehouses.Select(p => p.Building)];
        Secrets = SecretRooms.Plan(City.Buildings, City.Zones, Seed, City.DistrictOf, excluded);
        foreach (SecretPlan plan in Secrets)
        {
            secretsByZone[plan.Zone] = plan;
        }
    }

    private Interaction? SecretInteraction(ZoneInfo zone, Vector2 position)
    {
        if (!zone.IsRoom || !secretsByZone.TryGetValue(zone.Id, out SecretPlan? plan) || IsSecretFound(plan.Building) || !SecretRooms.Reaches(plan, zone.Props[plan.PropIndex], position))
        {
            return null;
        }

        return new Interaction { Prompt = SecretRooms.VariantOf(plan.Kind).Prompt, Primary = () => BeginSecretSearch(plan) };
    }

    private void BeginSecretSearch(SecretPlan plan)
    {
        float seconds = SecretRooms.SearchSeconds * Campaign.SearchMultiplier * SkillRules.SearchTime(Skills.Level(SkillKind.Scavenging));
        BeginHold(() => FinishSecret(plan), seconds);
    }

    private void FinishSecret(SecretPlan plan)
    {
        if (IsSecretFound(plan.Building))
        {
            return;
        }

        PlaySound("unlock", Local.Position, Local.Zone, 0.8f);
        GrantXp(SkillKind.Scavenging, SkillRules.SearchXp);
        if (IsHost)
        {
            HostSecret(Local.PeerId, plan.Building);
        }
        else
        {
            RpcId(1, nameof(RpcSecret), plan.Building);
        }
    }

    /// <summary>Opens a hidden stash for the player who found it: a rich roll of its own loot, told to everyone as a change of the furniture (host only).</summary>
    private void HostSecret(int peer, int building)
    {
        SecretPlan? plan = Secrets.FirstOrDefault(s => s.Building == building);
        if (plan == null || !searchedSet.Add(SecretRooms.Key(building)))
        {
            return;
        }

        SecretVariant variant = SecretRooms.VariantOf(plan.Kind);
        SeededRandom random = SeededRandom.From(Seed, 940, building);
        List<(string Id, int Count)> loot = LootTable.Stash(random, plan.District, variant.Loot);
        SkillRules.ImproveLoot(loot, SkillsOf(peer).Level(SkillKind.Scavenging), random, () => LootTable.Roll(random, variant.Loot, BuildingType.Manor, plan.District)[0]);
        loot = Difficulty.Loot(loot, random);
        MarkSecret(building);
        if (HasPeers)
        {
            Rpc(nameof(RpcSecretFound), building);
        }

        SendLoot(peer, loot);
        if (peer == Multiplayer.GetUniqueId())
        {
            Hud.Banner("You found a hidden stash", stashColor, 3.5f);
        }
        else
        {
            RpcId(peer, nameof(RpcBanner), "You found a hidden stash", stashColor.R, stashColor.G, stashColor.B, 3.5f);
        }
    }

    private void MarkSecret(int building)
    {
        searchedSet.Add(SecretRooms.Key(building));
        SecretPlan? plan = Secrets.FirstOrDefault(s => s.Building == building);
        if (plan != null && views.TryGetValue(plan.Zone, out ZoneView? view))
        {
            view.RefreshSecret(plan.PropIndex);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSecret(int building)
    {
        if (IsHost && built)
        {
            HostSecret(Multiplayer.GetRemoteSenderId(), building);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSecretFound(int building)
    {
        if (built)
        {
            MarkSecret(building);
        }
    }
}
