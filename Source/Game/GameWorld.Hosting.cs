namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>The most players who can join a host.</summary>
    public static readonly int MaxGuests = 7;

    /// <summary>Gets whether new players can join this game now.</summary>
    public bool AcceptingJoins => IsHost && Multiplayer.MultiplayerPeer is ENetMultiplayerPeer { RefuseNewConnections: false };

    /// <summary>Gets the port players join on, or zero while the game was never opened.</summary>
    public int HostPort { get; private set; }

    /// <summary>Opens the host's game to other players, at any time. A game that was opened before keeps its port. Returns false when the port cannot be used.</summary>
    public bool AllowJoining(int port)
    {
        if (!IsHost)
        {
            return false;
        }

        if (Multiplayer.MultiplayerPeer is ENetMultiplayerPeer open)
        {
            open.RefuseNewConnections = false;
            return true;
        }

        ENetMultiplayerPeer peer = new();
        if (peer.CreateServer(port, MaxGuests) != Error.Ok)
        {
            GD.PrintErr($"Could not host on port {port}");
            return false;
        }

        Multiplayer.MultiplayerPeer = peer;
        HostPort = port;
        return true;
    }

    /// <summary>Stops further players from joining; those already in the game stay.</summary>
    public void StopJoining()
    {
        if (IsHost && Multiplayer.MultiplayerPeer is ENetMultiplayerPeer open)
        {
            open.RefuseNewConnections = true;
        }
    }
}
