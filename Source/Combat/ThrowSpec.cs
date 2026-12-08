namespace Markwardt.ZombieSurvival;

/// <summary>The numbers of one thrown weapon.</summary>
/// <param name="Id">The item id.</param>
/// <param name="Damage">The damage of a hit.</param>
/// <param name="Range">How far it flies along the lane, in pixels.</param>
/// <param name="Pierce">How many more targets it goes through after the first.</param>
/// <param name="Effect">The cut or stagger it leaves.</param>
/// <param name="RootSeconds">How long it ties a target down.</param>
public sealed record ThrowSpec(string Id, float Damage, float Range, int Pierce, MeleeEffect Effect, float RootSeconds)
{
    /// <summary>Returns the ranged spec the host uses to find what the throw hits.</summary>
    public RangedSpec AsRanged()
        => new() { Id = Id, Ammo = Id, Damage = Damage, Range = Range, Cooldown = ThrowRules.Cooldown, Magazine = 1, Reload = 0f, Noise = 0f, Sound = "swing", Pierce = Pierce };
}
