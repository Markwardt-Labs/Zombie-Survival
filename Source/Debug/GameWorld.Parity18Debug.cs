namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Gets the contract board standing in the room of the local player, or null, for automated runs.</summary>
    public ContractBoardView? DebugBoardView => boardView != null && IsInstanceValid(boardView) ? boardView : null;

    /// <summary>Gets the campfires this machine draws, for automated runs.</summary>
    public int DebugCampfireActors => campfireActors.Count;

    /// <summary>Lights a campfire at a point of a zone without a kit, for automated runs on the host.</summary>
    public void DebugCampfire(int zone, Vector2 point)
        => HostAddCampfire(zone, point);

    /// <summary>Searches a container of a room the way the end of a hold does: the host does it, a client asks the host, for automated runs.</summary>
    public void DebugRequestSearch(int zone, int container)
    {
        if (IsHost)
        {
            HostSearch(Local.PeerId, zone, container);
        }
        else
        {
            RpcId(1, nameof(RpcSearch), zone, container);
        }
    }

    /// <summary>Returns the base room a survivor is spending this hour in, or -1, for automated runs.</summary>
    public int DebugCrewRoom(int member)
        => Campaign.Base < 0 ? -1 : City.Buildings[Campaign.Base].Rooms.Where(r => CrewWanted(City.Zones[r]).Any(m => m.Id == member)).DefaultIfEmpty(-1).First();

    /// <summary>Gets the stand-in door the arms through the manor gate follow, for automated runs.</summary>
    public DoorState DebugGatePress => gatePress;

    /// <summary>Opens a supply crate or locked cargo of a world event the way the end of a hold does, for automated runs.</summary>
    public void DebugRequestOpenSite(int id)
        => RequestOpenSite(id);

    /// <summary>Takes a step at an encounter the way the end of a hold does, on the host or through the host, without payment, for automated runs.</summary>
    public void DebugEncounterStep(EncounterPlan plan, string step)
    {
        if (IsHost)
        {
            HostEncounterAct(Local.PeerId, plan.Key, step, string.Empty, 0);
        }
        else
        {
            RpcId(1, nameof(RpcEncounterAct), plan.Key, step, string.Empty, 0);
        }
    }

    /// <summary>Puts the next broadcast of the radio story on the air on the host and the peers, for automated runs.</summary>
    public void DebugStoryBeat()
    {
        if (!IsHost || StoryCatalog.All.FirstOrDefault(b => !storyDone.Contains(b.Id)) is not { } beat)
        {
            return;
        }

        storyDone.Add(beat.Id);
        PlayBroadcast(beat);
        if (HasPeers)
        {
            Rpc(nameof(RpcStoryBeat), beat.Id);
        }
    }

    /// <summary>Returns the pictures of the foraging places of the local street with the state each shows, for automated runs.</summary>
    public string DebugForageNodes()
        => string.Join(" ", forageNodes.Values.Where(n => n.Site.Zone == Local.Zone).OrderBy(n => n.Site.Id).Select(n => $"{n.Site.Kind}{n.Site.Id}:{DebugArtHash(n)}"));

    /// <summary>Returns whether the plant or barrel picture of a site of the local street has hands in it, for automated runs.</summary>
    public bool DebugForageHandled(int site)
        => forageNodes.TryGetValue(site, out ForageNode? node) && node.Handled;

    /// <summary>Returns one number for the still pictures under a node, so two machines can compare what they draw.</summary>
    public static int DebugArtHash(Node node)
    {
        int hash = 17;
        if (node is Sprite2D { Texture: { } texture } sprite && sprite.Visible)
        {
            byte[] data = texture.GetImage().GetData();
            for (int i = 0; i < data.Length; i += 7)
            {
                hash = unchecked((hash * 31) + data[i]);
            }
        }

        foreach (Node child in node.GetChildren())
        {
            hash = unchecked((hash * 31) + DebugArtHash(child));
        }

        return hash;
    }
}
