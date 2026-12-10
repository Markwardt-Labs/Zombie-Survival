namespace Markwardt.ZombieSurvival;

public partial class PlayerActor
{
    /// <summary>Gets the held weapon's firearm numbers, or null when the player holds nothing or a melee weapon.</summary>
    public RangedSpec? HeldRanged => Bag.Equipped is { } held ? RangedRules.Of(held.Id) : null;

    private void StartShot(RangedSpec spec)
    {
        ItemStack held = Bag.Equipped!;
        if (world.Reloading)
        {
            return;
        }

        if (held.Loaded <= 0)
        {
            attackCooldown = 0.4f;
            world.OnDryFire(this, spec);
            return;
        }

        attackCooldown = spec.Cooldown;
        sprite.AttackDuration = Math.Clamp(spec.Cooldown * 0.9f, 0.1f, 0.5f);
        swing = FigureSwing.None;
        sprite.Play(AnimClip.Attack, true);
        world.FireHeld(this, spec);
    }
}
