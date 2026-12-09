namespace Markwardt.ZombieSurvival;

/// <summary>The pure rule for the sound a melee blow makes on a body: it follows what is in the hand, so a knife slices, a pan or a pipe rings and a fist thuds.</summary>
public static class HitSoundRules
{
    /// <summary>Returns the sound of a blow that lands with a weapon style in the hand.</summary>
    public static string Hit(WeaponStyle style)
        => style switch
        {
            WeaponStyle.None => "thud",
            WeaponStyle.Knife or WeaponStyle.Machete or WeaponStyle.Cleaver => "slice",
            WeaponStyle.Pipe or WeaponStyle.Crowbar or WeaponStyle.FryingPan => "clank",
            _ => "hit",
        };

    /// <summary>Returns how loud a blow is: a fist and a slice are quieter than a swung bat or axe.</summary>
    public static float Volume(WeaponStyle style)
        => style switch
        {
            WeaponStyle.None => 0.55f,
            WeaponStyle.Knife or WeaponStyle.Machete or WeaponStyle.Cleaver => 0.7f,
            WeaponStyle.Pipe or WeaponStyle.Crowbar or WeaponStyle.FryingPan => 0.6f,
            _ => 1f,
        };
}
