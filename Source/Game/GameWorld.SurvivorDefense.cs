namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, List<SurvivorActor>> zoneSurvivors = [];

    private readonly List<SurvivorActor> emptySurvivors = [];

    private readonly HashSet<int> wantedSurvivorZones = [];

    private readonly HashSet<int> shownSurvivorZones = [];

    private float survivorSnapshotTimer;

    /// <summary>Returns the waiting survivors in a zone that zombies may go after (host only): the ones a player has discovered.</summary>
    public IReadOnlyList<SurvivorActor> SurvivorsInZone(int zone)
        => zoneSurvivors.TryGetValue(zone, out List<SurvivorActor>? list) ? list : emptySurvivors;

    /// <summary>Applies a zombie's blow to a waiting survivor on the host.</summary>
    public void HurtSurvivor(SurvivorActor actor, float damage, float directionX)
    {
        if (!IsHost || !actor.Targetable)
        {
            return;
        }

        actor.Hurt(damage, directionX);
        BroadcastFx(actor.Zone, actor.Position + new Vector2(0f, -22f), FxKind.Blood);
        BroadcastSound("hurt", actor.Zone, actor.Position);
    }

    /// <summary>Resolves a swing of a waiting survivor on the host: the nearest zombie in front of them takes 7 to 12 damage.</summary>
    public void SurvivorStrike(SurvivorActor actor)
    {
        if (!IsHost || actor.Dead)
        {
            return;
        }

        float facing = actor.FacingRight ? 1f : -1f;
        foreach (ZombieActor zombie in ZombieList(actor.Zone).Where(z => z.Targetable && Zombies.ContainsKey(z.Id)).OrderBy(z => z.Position.DistanceTo(actor.Position)).ToList())
        {
            float dx = (zombie.Position.X - actor.Position.X) * facing;
            if (dx < -10f || dx > SurvivorDefenseRules.Reach + 8f || Math.Abs(zombie.Position.Y - actor.Position.Y) > 16f)
            {
                continue;
            }

            bool killed = zombie.TakeHit(SurvivorDefenseRules.Damage(spawnRandom.Float()), new Vector2(facing * 40f, 0f), -1);
            BroadcastFx(actor.Zone, zombie.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
            BroadcastSound("hit", actor.Zone, actor.Position);
            if (killed)
            {
                OnZombieKilled(zombie);
            }

            return;
        }
    }

    /// <summary>Records that a waiting survivor died, so they never come back, cannot be recruited and are no longer pointed to (host only).</summary>
    public void SurvivorDied(SurvivorActor actor)
    {
        if (!IsHost || !Survivors.Lose(actor.Encounter.Id))
        {
            return;
        }

        BroadcastSurvivors();
        BroadcastSound("die", actor.Zone, actor.Position);
    }

    /// <summary>Works out the zones that need figures of waiting survivors: the local one, and on the host every zone with a player and every zone with a discovered survivor.</summary>
    private void CollectSurvivorZones()
    {
        wantedSurvivorZones.Clear();
        wantedSurvivorZones.Add(Local.Zone);
        if (!IsHost)
        {
            return;
        }

        foreach (PlayerActor player in Players.Values)
        {
            wantedSurvivorZones.Add(player.Zone);
        }

        foreach (SurvivorActor actor in survivorActors.Values)
        {
            if (actor.Discovered && !actor.Dead)
            {
                wantedSurvivorZones.Add(actor.Zone);
            }
        }
    }

    /// <summary>Thinks for every waiting survivor on the host and sends their state to the other players.</summary>
    private void HostSurvivorFigureTick(float dt)
    {
        zoneSurvivors.Clear();
        foreach (SurvivorActor actor in survivorActors.Values.ToList())
        {
            actor.HostThink(dt);
            if (!actor.Targetable)
            {
                continue;
            }

            if (!zoneSurvivors.TryGetValue(actor.Zone, out List<SurvivorActor>? list))
            {
                list = [];
                zoneSurvivors[actor.Zone] = list;
            }

            list.Add(actor);
        }

        survivorSnapshotTimer -= dt;
        if (survivorSnapshotTimer <= 0f && HasPeers && survivorActors.Count > 0)
        {
            survivorSnapshotTimer = 0.1f;
            Rpc(nameof(RpcSurvivorFigures), EncodeSurvivorFigures());
        }
    }

    private byte[] EncodeSurvivorFigures()
    {
        List<SurvivorActor> live = survivorActors.Values.Where(a => !a.Dead).Take(byte.MaxValue).ToList();
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.Write((byte)live.Count);
        foreach (SurvivorActor actor in live)
        {
            writer.Write(actor.Encounter.Id);
            writer.Write(actor.Position.X);
            writer.Write(actor.Position.Y);
            writer.Write((byte)actor.WireClip);
            writer.Write(actor.FacingRight);
            writer.Write((byte)Math.Clamp((int)(actor.Health / SurvivorDefenseRules.MaxHealth * 255f), 0, 255));
            writer.Write(actor.Down);
            writer.Write((byte)Math.Clamp((int)actor.DownedFor, 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeSurvivorFigures(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadByte();
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            AnimClip clip = (AnimClip)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;
            bool down = reader.ReadBoolean();
            float downSeconds = reader.ReadByte();
            if (survivorActors.TryGetValue(id, out SurvivorActor? actor) && actor.IsPuppet)
            {
                actor.ApplySnapshot(position, clip, right, health, down, downSeconds);
            }
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcSurvivorFigures(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeSurvivorFigures(data);
        }
    }
}
