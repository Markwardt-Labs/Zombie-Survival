namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Starts a ground patch (fire or smoke) at a point of a zone the way a thrown gadget does and tells the peers, for automated runs.</summary>
    public void DebugStartPatch(int zone, Vector2 point, int kind)
        => HostStartPatch(zone, point, kind);

    /// <summary>Sends the state of a door to the peers, for automated runs.</summary>
    public void DebugBroadcastDoor(int doorId)
        => BroadcastDoor(doorId);
}
