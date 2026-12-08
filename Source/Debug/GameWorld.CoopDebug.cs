namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Adds a remote player figure without any networking, for looking at co-op visuals in automated runs. Its state is then driven with <see cref="PlayerActor.ApplyState"/>.</summary>
    public PlayerActor DebugAddRemotePlayer(int peer, string name, SurvivorLook look, int zone, Vector2 position, WeaponStyle weapon = WeaponStyle.None)
    {
        PlayerActor player = CreateRemotePlayer(peer, name, look);
        player.SetWeapon(weapon);
        player.ApplyState(zone, position, true, AnimClip.Idle, PlayerActor.MaxHealth);
        player.Position = position;
        if (player.GetParent() != EntityParent(zone))
        {
            player.GetParent()?.RemoveChild(player);
            EntityParent(zone).AddChild(player);
        }

        return player;
    }
}
