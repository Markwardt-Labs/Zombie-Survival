namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    // How far past the rim of a leak a foot still catches, and how far clear of it one who jumps out lands.
    private static readonly float fireReach = 5f;

    private static readonly float fireClear = 10f;

    /// <summary>Returns whether a spot stands in burning fuel. Every machine knows which leaks burn, so each can draw the flames on whoever stands in one.</summary>
    public bool InBurningFuel(int zone, Vector2 position)
        => StreetHazards.Burning.Count > 0 && HazardPlan.Spills.Any(s => s.Zone == zone && StreetHazards.Burning.ContainsKey(s.Id) && StreetHazardRules.InSpill(s.Position, s.Radius, position, fireReach));

    /// <summary>Returns where somebody standing in burning fuel jumps to, the nearest clear ground they can stand on, or null when they are not in it.</summary>
    public Vector2? FireEscape(int zone, Vector2 position)
    {
        if (!InBurningFuel(zone, position))
        {
            return null;
        }

        FuelSpill spill = HazardPlan.Spills.First(s => s.Zone == zone && StreetHazards.Burning.ContainsKey(s.Id) && StreetHazardRules.InSpill(s.Position, s.Radius, position, fireReach));
        Vector2[] ways = StreetHazardRules.WaysOut(spill.Position, spill.Radius, position, fireClear);
        foreach (Vector2 way in ways)
        {
            if (City.Zones[zone].CanStandBody(way) && !InBurningFuel(zone, way))
            {
                return way;
            }
        }

        return ways[0];
    }

    /// <summary>Returns whether somebody can take a step of their own: the ground allows it and it does not carry them from clear ground into burning fuel.</summary>
    public bool CanWalkLiving(int zone, Vector2 from, Vector2 to, bool zombieBlockers)
        => CanMove(zone, from, to, zombieBlockers) && (!InBurningFuel(zone, to) || InBurningFuel(zone, from));

    // Everyone alive who is not a player or one of the dead: party, raiders, waiting survivors, other people and tame dogs (host only).
    private void ScorchLiving(FuelSpill spill)
    {
        bool Caught(int zone, Vector2 position)
            => zone == spill.Zone && StreetHazardRules.InSpill(spill.Position, spill.Radius, position, fireReach);

        float damage = StreetHazardRules.BurnPlayerDamage;
        foreach (PartyActor member in PartyInZone(spill.Zone).ToList())
        {
            // One who lies downed cannot get out and is spared, or one burning leak would lose them for good.
            if (!member.Down && !member.Dead && Caught(member.Zone, member.Position))
            {
                bool downed = member.Scorch(damage);
                BroadcastSound(downed ? "call" : "hurt", member.Zone, member.Position);
            }
        }

        foreach (HostileActor hostile in HostilesInZone(spill.Zone).ToList())
        {
            if (hostile.Alive && Hostiles.ContainsKey(hostile.Id) && Caught(hostile.Zone, hostile.Position))
            {
                BroadcastSound("hurt", hostile.Zone, hostile.Position);
                if (hostile.Scorch(damage))
                {
                    OnHostileKilled(hostile, igniters.GetValueOrDefault(spill.Id, -1));
                }
            }
        }

        foreach (SurvivorActor survivor in survivorActors.Values.ToList())
        {
            if (!survivor.Dead && !survivor.Down && !survivor.Retired && Caught(survivor.Zone, survivor.Position))
            {
                BroadcastSound("hurt", survivor.Zone, survivor.Position);
                survivor.Scorch(damage);
            }
        }

        foreach (NpcBody body in NpcsInZone(spill.Zone).ToList())
        {
            if (body.Targetable && Caught(body.Zone, body.Position))
            {
                BroadcastSound("hurt", body.Zone, body.Position);
                if (body.Scorch(damage))
                {
                    NpcDied(body);
                }
            }
        }

        foreach (DogActor dog in dogActors.Values)
        {
            if (!dog.Down && Caught(dog.Zone, dog.Position))
            {
                dog.Scorch(damage);
                DogHurtSound(dog);
            }
        }
    }
}
