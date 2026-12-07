namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color sickColor = new(0.85f, 0.9f, 0.35f);

    /// <summary>Gets the water sickness of the local player. Each machine keeps its own player's illness.</summary>
    public IllnessState Illness { get; } = new();

    /// <summary>Gets the factor on stamina recovery from illness.</summary>
    public float IllnessStamina => Illness.StaminaFactor;

    /// <summary>Gets whether the base has safe water: the Water source is connected and the purifier is built.</summary>
    public bool SafeWater => IllnessRules.SafeWater(Campaign.IsConnected(SourceKind.Water), Campaign.HasProject(BaseProjects.Purifier));

    private void UpdateIllness(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (Local.Dead)
        {
            Illness.Load(0f);
        }
        else
        {
            Illness.Tick(dt);
        }

        Hud.SetStatus(Illness.Sick ? $"Sick {Illness.SickLeft:0}s" : string.Empty, sickColor);
    }

    /// <summary>Applies what eating or drinking an item does to the illness of the local player: cures of sickness and the chance of sickness from dirty water.</summary>
    private void ApplyUseEffects(string item)
    {
        if (IllnessRules.Cures(item) && Illness.Cure())
        {
            Hud.Banner2("You feel better", 3f);
        }

        if (ProgressRules.IsSafeDrink(item, SafeWater))
        {
            NoteProgress(ProgressEvent.SafeDrink);
        }

        float chance = Math.Max(IllnessRules.SicknessChance(item, SafeWater), ForageRules.SicknessChance(item));
        if (chance > 0f && GD.Randf() < chance && Illness.Sicken(IllnessRules.SickSeconds))
        {
            Hud.Banner2("The water made you sick", 3f);
        }
    }
}
