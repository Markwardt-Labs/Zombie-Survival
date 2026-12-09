namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private WorldStatus status = WorldStatus.None;

    private float statusTimer;

    private float statusSent;

    private byte[] statusBytes = [];

    private BaseDayKind baseDayKind;

    private int baseDayKindDay = -1;

    /// <summary>Gets the facts of the world every machine draws from: live on the host, as last sent by the host elsewhere.</summary>
    public WorldStatus Status => status;

    /// <summary>Gets the kind of day the base has today, as rolled at dawn and sent to every machine.</summary>
    public BaseDayKind BaseDayToday => status.Day;

    // Works the status out on the host once a second and sends it when it changed or now and then, so clients can show a quiet day, a raid type, a rank or the smoke of an aftermath raid.
    private void HostStatusTick(float dt)
    {
        statusTimer -= dt;
        statusSent += dt;
        if (statusTimer > 0f)
        {
            return;
        }

        statusTimer = 1f;
        BaseDayKind day = baseDayKindDay == DayNumber ? baseDayKind : BaseDayKind.Ordinary;
        status = new WorldStatus(day, raidType, RaidActive, EscalationRules.Tier(DayNumber), TraderRank, WardenRank, AshenRank, AftermathRules.SmokeOn(Campaign.Beacon, RaidActive, raidTimer), HostileCamps.Camps.Select(c => c.District).Distinct().Count(HostileCamps.IsFreed), CurrentRaidStage);
        byte[] bytes = status.Encode();
        if (HasPeers && (!bytes.AsSpan().SequenceEqual(statusBytes) || statusSent >= WorldStatus.RefreshSeconds))
        {
            statusSent = 0f;
            Rpc(nameof(RpcStatus), bytes);
        }

        statusBytes = bytes;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStatus(byte[] data)
    {
        if (built && !IsHost && WorldStatus.Decode(data) is { } received)
        {
            status = received;
        }
    }
}
