namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly HashSet<int> clearedRubble = [];

    /// <summary>Gets the numbers of the rubble heaps cleared so far.</summary>
    public IReadOnlyCollection<int> ClearedRubble => clearedRubble;

    /// <summary>Returns whether a heap of rubble has been cleared.</summary>
    public bool RubbleCleared(int id)
        => clearedRubble.Contains(id);

    /// <summary>Returns why a gate cannot be used now, or null when it can: the sewer boat has not been built or no scout has found the catacomb entrance. Only the way in from the street is held back.</summary>
    public string? AccessBlocker(GateInfo gate)
    {
        if (City.Zones[gate.ZoneId].Kind != ZoneKind.Street)
        {
            return null;
        }

        return gate.Kind switch
        {
            GateKind.LargeSewer when !Campaign.HasProject(BaseProjects.Boatyard) => "A sewer boat is needed",
            GateKind.Catacomb when !HasSpecialist(Specialist.Scout) => "There is nothing here",
            _ => null,
        };
    }

    /// <summary>Returns whether a gate is hidden: the catacomb entrance on a street cannot be seen until a scout has found it.</summary>
    public bool GateHidden(GateInfo gate)
        => gate.Kind == GateKind.Catacomb && City.Zones[gate.ZoneId].Kind == ZoneKind.Street && !HasSpecialist(Specialist.Scout);

    private Interaction? RubbleInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (RubbleSite site in City.Rubble)
        {
            if (site.Zone != zone.Id || clearedRubble.Contains(site.Id) || Math.Abs(position.X - site.X) > (site.Block.Size.X / 2f) + 34f)
            {
                continue;
            }

            int id = site.Id;
            return HasSpecialist(Specialist.Demolitions)
                ? new Interaction { Prompt = "E  Clear the rubble", Primary = () => RequestClearRubble(id), Icon = ActionIcon.Smash, Anchor = new ActionAnchor(new Vector2(site.X, position.Y), 30f) }
                : Interaction.Refused("A demolitions specialist is needed", ActionIcon.Smash, new ActionAnchor(new Vector2(site.X, position.Y), 30f));
        }

        return null;
    }

    private void RequestClearRubble(int id)
    {
        if (InputBlocked || Local.Busy || searching)
        {
            return;
        }

        Local.StartWork(CrewTool.Shovel, 1.2f);
        if (IsHost)
        {
            HostClearRubble(id);
        }
        else
        {
            RpcId(1, nameof(RpcClearRubble), id);
        }
    }

    private void HostClearRubble(int id)
    {
        if (id < 0 || id >= City.Rubble.Count || clearedRubble.Contains(id) || !HasSpecialist(Specialist.Demolitions))
        {
            return;
        }

        ApplyRubbleCleared(id);
        if (HasPeers)
        {
            Rpc(nameof(RpcRubbleCleared), id);
        }
    }

    private void ApplyRubbleCleared(int id)
    {
        if (id < 0 || id >= City.Rubble.Count || !clearedRubble.Add(id))
        {
            return;
        }

        RubbleSite site = City.Rubble[id];
        City.Zones[site.Zone].Blockers.Remove(site.Block);
        City.ResetNavigation(site.Zone);
        if (views.TryGetValue(site.Zone, out ZoneView? view))
        {
            view.RemoveRubble(id);
        }

        PlaySound("rubble", new Vector2(site.X, CityMap.LaneY), site.Zone, 1f);
        if (Local != null && Local.Zone == site.Zone)
        {
            Shake(3f, 0.4f);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcClearRubble(int id)
    {
        if (IsHost && built)
        {
            HostClearRubble(id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRubbleCleared(int id)
    {
        if (built)
        {
            ApplyRubbleCleared(id);
        }
    }

    private void LoadClearedRubble(IEnumerable<int> ids)
    {
        foreach (int id in ids)
        {
            ApplyRubbleCleared(id);
        }
    }
}
