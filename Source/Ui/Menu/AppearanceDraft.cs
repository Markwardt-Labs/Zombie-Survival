namespace Markwardt.ZombieSurvival;

/// <summary>The look being edited in the menu: changes show in the preview but only reach the player when applied, and cancelling leaves the character alone.</summary>
public sealed class AppearanceDraft
{
    private readonly SurvivorLook original;

    /// <summary>Starts a draft from the look the character has now.</summary>
    public AppearanceDraft(SurvivorLook current)
    {
        original = Editable(current);
        Current = original;
    }

    /// <summary>Gets the look as edited so far.</summary>
    public SurvivorLook Current { get; private set; }

    /// <summary>Gets whether the draft differs from the character's look.</summary>
    public bool Dirty => Current.Encode() != original.Encode();

    /// <summary>Takes a new look from the editor.</summary>
    public void Set(SurvivorLook look)
        => Current = Editable(look);

    /// <summary>Goes back to the look the character has.</summary>
    public void Revert()
        => Current = original;

    /// <summary>Returns the look to give the character, or null when nothing changed. Worn armor is not part of the draft; the glasses or hat, the pack and the build are.</summary>
    public SurvivorLook? Result()
        => Dirty ? Current : null;

    private static SurvivorLook Editable(SurvivorLook look)
        => look.Normalized() with
        {
            // Glasses saved before eyewear had its own choice move to it, so the editor shows what is worn.
            Accessory = look.Accessory == SurvivorLook.GlassesAccessory ? 0 : SurvivorLook.ExtraChoices[SurvivorLook.ExtraIndex(look.Accessory)].Accessory,
            Eyewear = look.Accessory == SurvivorLook.GlassesAccessory && look.Eyewear == 0 ? 1 : look.Normalized().Eyewear,
            Helmet = 0,
            Vest = 0,
            Pack = SurvivorLook.PackChoices[SurvivorLook.PackIndex(look.Pack)].Pack,
            Build = SurvivorLook.BuildChoices[SurvivorLook.BuildIndex(look.Build)].Build,
        };
}
