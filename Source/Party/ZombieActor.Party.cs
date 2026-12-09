namespace Markwardt.ZombieSurvival;

public partial class ZombieActor : IThreatSource
{
    private static readonly List<TargetCandidate> noticedPlayers = [];

    private static readonly List<TargetCandidate> pickBuffer = [];

    private static readonly List<IZombieQuarry> quarryBuffer = [];

    private static readonly List<TargetCandidate> sightBuffer = [];

    private IZombieQuarry? partyTarget;

    private float retargetTimer;

    private int retargetRound;

    private int huntKey = NpcTargeting.None;

    private int chosenKey = NpcTargeting.None;

    private bool strikingQuarry;

    /// <summary>Gets how dangerous this zombie is to a waiting survivor, from its health and damage.</summary>
    public float Threat => SurvivorDefenseRules.ThreatOf(MaxHealth, Stats.Damage * damageFactor, Stats.Cooldown);

    /// <inheritdoc />
    bool IThreatSource.Present => Targetable && !InHiding && GodotObject.IsInstanceValid(this) && world.Zombies.ContainsKey(Id);

    /// <summary>Gets the hunt key (<see cref="NpcKeys"/>) of the human this zombie goes after, or <see cref="NpcTargeting.None"/>.</summary>
    public int HuntKey => huntKey;

    /// <summary>Starts the look at who the zombie has noticed: <see cref="AcquireTarget"/> lists the players it can sense, <see cref="ChooseHuman"/> adds everyone else.</summary>
    private void NotePlayer(PlayerActor player, float distance)
    {
        float dx = Math.Abs(player.Position.X - Position.X);
        float dy = Math.Abs(player.Position.Y - Position.Y);
        noticedPlayers.Add(new TargetCandidate(NpcKeys.OfPlayer(player.PeerId), distance * NpcTargeting.PlayerBias, dx <= Stats.Reach && dy <= 9f, 0));
    }

    /// <summary>Picks who to go after among every human it has noticed: the players found by <see cref="AcquireTarget"/>, party members, discovered survivors and the simulated people of the zone. The pick is repeated every half second to a second and stays with the same human while that one is still among the nearest, and a pack spreads over the humans near a player (<see cref="NpcTargeting.Pick"/>). Some zombies of a hunting horde choose among the others they can see and leave the players to the rest (<see cref="NpcTargeting.PassesPlayersBy"/>). A player in reach is always hit first.</summary>
    private void ChooseHuman()
    {
        if (Leaving || State is ZombieState.Hurt or ZombieState.Attack or ZombieState.Dead)
        {
            partyTarget = null;
            SyncHuntKey();
            return;
        }

        if (retargetTimer > 0f)
        {
            if (partyTarget != null && !HuntingParty())
            {
                partyTarget = null;
            }

            SyncHuntKey();
            return;
        }

        retargetTimer = NpcTargeting.RetargetDelay(Id, ++retargetRound);
        pickBuffer.Clear();
        quarryBuffer.Clear();
        pickBuffer.AddRange(noticedPlayers);
        int players = pickBuffer.Count;
        foreach (PartyActor member in world.PartyInZone(Zone))
        {
            Consider(member);
        }

        foreach (SurvivorActor survivor in world.SurvivorsInZone(Zone))
        {
            Consider(survivor);
        }

        foreach (NpcBody person in world.NpcsInZone(Zone))
        {
            Consider(person);
        }

        if (pickBuffer.Count == players)
        {
            chosenKey = NpcTargeting.None;
            partyTarget = null;
            SyncHuntKey();
            return;
        }

        if (pickBuffer.Count > 1)
        {
            for (int i = 0; i < pickBuffer.Count; i++)
            {
                TargetCandidate candidate = pickBuffer[i];
                pickBuffer[i] = candidate with { Hunters = world.CountHunters(Zone, candidate.Key, this) };
            }
        }

        int pick = NpcTargeting.Pick(Id, chosenKey, Choices(players));
        chosenKey = pick;
        partyTarget = null;
        foreach (IZombieQuarry quarry in quarryBuffer)
        {
            if (quarry.QuarryKey == pick)
            {
                partyTarget = quarry;
                break;
            }
        }

        if (partyTarget != null && State == ZombieState.Wander)
        {
            SetState(ZombieState.Chase);
        }

        SyncHuntKey();
    }

    // Whom to pick among: everyone noticed, or, for a horde zombie that passes the players by, the others in its sight with no shut door between, when there are any.
    private List<TargetCandidate> Choices(int players)
    {
        if (!Horde || !Aggro || !NpcTargeting.PassesPlayersBy(Id))
        {
            return pickBuffer;
        }

        sightBuffer.Clear();
        for (int i = 0; i < quarryBuffer.Count; i++)
        {
            Vector2 at = quarryBuffer[i].Position;
            if (Math.Abs(at.X - Position.X) <= NpcTargeting.SightDistance && world.ShutDoorBetween(Zone, Position, at) < 0)
            {
                sightBuffer.Add(pickBuffer[players + i]);
            }
        }

        return sightBuffer.Count > 0 ? sightBuffer : pickBuffer;
    }

    private void SyncHuntKey()
        => huntKey = partyTarget?.QuarryKey ?? (targetPeer >= 0 ? NpcKeys.OfPlayer(targetPeer) : NpcTargeting.None);

    private void Consider(IZombieQuarry member)
    {
        if (!member.Targetable)
        {
            return;
        }

        Vector2 delta = member.Position - Position;
        float distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 5.5f));
        float noise = Math.Clamp(member.Noise / 70f, 0.55f, 2.8f);
        float range = Stats.Detect * noise * (world.City.Zones[Zone].IsOutdoors ? 1f : 0.8f) * world.Campaign.DetectMultiplier;
        if (member == partyTarget)
        {
            range *= 1.7f;
        }

        if (Aggro || distance <= range)
        {
            pickBuffer.Add(new TargetCandidate(member.QuarryKey, distance, Math.Abs(delta.X) <= Stats.Reach && Math.Abs(delta.Y) <= 9f, 0));
            quarryBuffer.Add(member);
        }
    }

    /// <summary>Returns whether the zombie is going after a human other than a player now.</summary>
    private bool HuntingParty()
    {
        ForgetRemoved();
        if (partyTarget == null)
        {
            return false;
        }

        if (!partyTarget.Targetable || partyTarget.Zone != Zone || (!Aggro && Position.DistanceTo(partyTarget.Position) > Stats.Detect * 2.5f))
        {
            partyTarget = null;
            return false;
        }

        return true;
    }

    private void ChasePartyMember(float dt)
    {
        IZombieQuarry member = partyTarget!;
        Vector2 goal = member.Position;
        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        if (dx <= Stats.Reach && dy <= 9f)
        {
            Face(goal.X - Position.X);
            if (attackTimer <= 0f)
            {
                pendingBash = -1;
                attackTimer = Stats.Cooldown;
                strikingQuarry = true;
                SetState(ZombieState.Attack);
            }
            else
            {
                sprite.Play(AnimClip.Idle);
            }

            return;
        }

        if (world.ShutDoorBetween(Zone, Position, goal) >= 0)
        {
            partyTarget = null;
            return;
        }

        WalkTo(goal, dt, 1f);
    }

    // A hunted figure can leave the world between two looks (a party member sent home or lost), and its freed node must not be read.
    private void ForgetRemoved()
    {
        if (partyTarget is Node node && (!GodotObject.IsInstanceValid(node) || node.IsQueuedForDeletion()))
        {
            partyTarget = null;
        }
    }

    private void HitParty(float damage)
    {
        ForgetRemoved();
        IZombieQuarry? member = partyTarget;
        if (member != null && member.Targetable && member.Zone == Zone && Math.Abs(member.Position.X - Position.X) < Stats.Reach + 12f && Math.Abs(member.Position.Y - Position.Y) < 16f)
        {
            float direction = member.Position.X > Position.X ? 1f : -1f;
            switch (member)
            {
                case PartyActor party:
                    world.HurtParty(party, damage, direction);
                    break;
                case SurvivorActor survivor:
                    world.HurtSurvivor(survivor, damage, direction);
                    break;
                case NpcBody person:
                    world.HurtNpc(person, damage, direction);
                    break;
            }
        }
    }
}
