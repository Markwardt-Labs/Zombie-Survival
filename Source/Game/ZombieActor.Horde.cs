namespace Markwardt.ZombieSurvival;

public partial class ZombieActor
{
    /// <summary>Gets or sets how far this zombie hunts while it is an active member of a horde (<see cref="Horde"/>); ordinary zombies ignore it.</summary>
    public HordeAggression Aggression { get; set; }

    /// <summary>Gets or sets whether this zombie leads its horde: when it dies the horde breaks up.</summary>
    public bool HordeLeader { get; set; }

    /// <summary>Gets whether this zombie hunts players who hide and never gives up a chase for lack of sight: an active horde zombie of <see cref="HordeAggression.AnyFloor"/> or more, while its horde lasts.</summary>
    private bool SeeksHidden => Horde && Aggro && HordeAggressionRules.SeeksHidden(Aggression);

    /// <summary>Returns whether this zombie may go after a player: always, unless it is an active horde zombie, which only hunts where its aggression reaches (<see cref="HordeAggressionRules.CanHunt(HordeAggression, ZoneKind, int, bool, bool)"/>). A player it is already chasing counts as spotted, which is how a chase follows through a door.</summary>
    private bool MayHunt(PlayerActor player)
    {
        if (!Horde)
        {
            return true;
        }

        ZoneInfo zone = world.City.Zones[player.Zone];
        bool spotted = player.PeerId == targetPeer && State is ZombieState.Chase or ZombieState.Attack;
        return HordeAggressionRules.CanHunt(Aggression, zone.Kind, zone.Level, player.IsHiding, spotted);
    }
}
