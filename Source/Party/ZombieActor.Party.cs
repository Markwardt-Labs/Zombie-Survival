namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    private PartyActor? partyTarget;

    /// <summary>Looks for a party member to go after. Only a zombie with no player to chase does so, so a player in range always comes first.</summary>
    private void AcquirePartyTarget()
    {
        if (targetPeer >= 0 || Leaving || State is ZombieState.Hurt or ZombieState.Attack or ZombieState.Dead)
        {
            partyTarget = null;
            return;
        }

        PartyActor? best = null;
        float bestDistance = float.MaxValue;
        foreach (PartyActor member in world.PartyInZone(Zone))
        {
            if (!member.Targetable)
            {
                continue;
            }

            Vector2 delta = member.Position - Position;
            float distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 5.5f));
            float noise = Math.Clamp(member.Noise / 70f, 0.55f, 2.8f);
            float range = Stats.Detect * noise * (world.City.Zones[Zone].IsOutdoors ? 1f : 0.8f) * world.Campaign.DetectMultiplier;
            if (member == partyTarget)
            {
                range *= 1.7f;
            }

            if ((Aggro || distance <= range) && distance < bestDistance)
            {
                best = member;
                bestDistance = distance;
            }
        }

        partyTarget = best;
        if (best != null && State == ZombieState.Wander)
        {
            SetState(ZombieState.Chase);
        }
    }

    /// <summary>Returns whether the zombie is going after a party member now.</summary>
    private bool HuntingParty()
    {
        if (partyTarget == null)
        {
            return false;
        }

        if (!partyTarget.Targetable || partyTarget.Zone != Zone || Position.DistanceTo(partyTarget.Position) > Stats.Detect * 2.5f)
        {
            partyTarget = null;
            return false;
        }

        return true;
    }

    private void ChasePartyMember(float dt)
    {
        PartyActor member = partyTarget!;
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

    private void HitParty(float damage)
    {
        PartyActor? member = partyTarget;
        if (member != null && member.Targetable && member.Zone == Zone && Math.Abs(member.Position.X - Position.X) < Stats.Reach + 12f && Math.Abs(member.Position.Y - Position.Y) < 16f)
        {
            world.HurtParty(member, damage, member.Position.X > Position.X ? 1f : -1f);
        }
    }
}
