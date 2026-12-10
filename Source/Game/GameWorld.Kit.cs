namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>The seconds the litter of a field dressing stays on the floor.</summary>
    private static readonly float dressingSeconds = 240f;

    /// <summary>The seconds a figure bends over the bed it rests on.</summary>
    private static readonly float restBendSeconds = 1.2f;

    /// <summary>The seconds a player patched up by the infirmary still wears the dressing.</summary>
    private static readonly float patchedSeconds = 90f;

    private readonly Dictionary<int, (int Zone, Vector2 Position)> fallenAt = [];

    private readonly List<(int Peer, int Zone, Vector2 Position, double Until)> dressings = [];

    private readonly Dictionary<int, FieldDressing> dressingNodes = [];

    private float patchedLeft;

    /// <summary>Gets the field dressings now on the floor of the local player's zone.</summary>
    public IReadOnlyCollection<FieldDressing> FieldDressings => dressingNodes.Values;

    /// <summary>Returns what the local player's figure wears for its numbers: the gear of the bag, the marks of the skills and of the researched serum.</summary>
    internal FigureKit LocalKit()
        => FigureKitRules.Gear(Local.Bag.CountOf, eventKind == WorldEventKind.ColdSnap && City.Zones[Local.Zone].IsOutdoors) | FigureKitRules.Skills(Skills.Level) | FigureKitRules.Serum(Campaign.Powers.Count) | LampKit() | FigureKitRules.Armor(Local.Bag.Worn);

    // The strong lamp shows, and throws its wider light, while it is the one the flashlight key works.
    private FigureKit LampKit()
        => FlashlightSlot() is int slot and >= 0 && Local.Bag.Slots[slot]!.Id == GearRules.TacticalLamp ? FigureKit.TacLamp : FigureKit.None;

    /// <summary>Returns how a recruit looks while with the base or a party, see <see cref="FigureKitRules.AtWork"/>.</summary>
    internal SurvivorLook WorkLook(SurvivorMember member)
        => FigureKitRules.AtWork(SurvivorLook.Decode(member.Look), member, Requests.Bonus(member.Id) > 0f);

    // Every machine watches the players fall and rise: one who gets up where they fell inside a base with an infirmary was patched up there, and the litter of it stays a while.
    private void UpdateFieldDressings(float dt)
    {
        patchedLeft = Math.Max(0f, patchedLeft - dt);
        foreach (PlayerActor player in Players.Values)
        {
            if (player.Dead)
            {
                fallenAt.TryAdd(player.PeerId, (player.Zone, player.Position));
            }
            else if (fallenAt.Remove(player.PeerId, out (int Zone, Vector2 Position) fell) && PatchedUp(player, fell.Zone, fell.Position))
            {
                dressings.RemoveAll(d => d.Peer == player.PeerId);
                dressings.Add((player.PeerId, fell.Zone, fell.Position, playTime + dressingSeconds));
                if (player.IsLocal)
                {
                    patchedLeft = patchedSeconds;
                }
            }
        }

        dressings.RemoveAll(d => d.Until <= playTime);
        foreach ((int peer, FieldDressing node) in dressingNodes.ToList())
        {
            if (!IsInstanceValid(node))
            {
                dressingNodes.Remove(peer);
            }
            else if (!dressings.Any(d => d.Peer == peer && d.Zone == Local.Zone && d.Position == node.Position))
            {
                node.GetParent()?.RemoveChild(node);
                node.QueueFree();
                dressingNodes.Remove(peer);
            }
        }

        foreach ((int peer, int zone, Vector2 position, double _) in dressings)
        {
            if (zone == Local.Zone && !dressingNodes.ContainsKey(peer))
            {
                FieldDressing node = new(peer) { Position = position };
                EntityParent(zone).AddChild(node);
                dressingNodes[peer] = node;
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDressing(int peer, int zone, Vector2 position, float left)
    {
        if (built && !IsHost && zone >= 0 && zone < City.Zones.Count && left > 0f)
        {
            dressings.RemoveAll(d => d.Peer == peer);
            dressings.Add((peer, zone, position, playTime + left));
        }
    }

    private bool PatchedUp(PlayerActor player, int zone, Vector2 position)
        => Campaign.Base >= 0 && Campaign.HasProject(BaseProjects.Infirmary) && City.Zones[zone].IsRoom && City.Zones[zone].BuildingId == Campaign.Base && player.Zone == zone && player.Position.DistanceTo(position) < 24f;
}
