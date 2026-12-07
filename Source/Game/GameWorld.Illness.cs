namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color infectedColor = new(0.55f, 0.95f, 0.4f);

    private static readonly Color sickColor = new(0.85f, 0.9f, 0.35f);

    /// <summary>Gets the infection and water sickness of the local player. Each machine keeps its own player's illness.</summary>
    public IllnessState Illness { get; } = new();

    /// <summary>Gets the factor on stamina recovery from illness.</summary>
    public float IllnessStamina => Illness.StaminaFactor;

    /// <summary>Gets whether the base has safe water: the Water source is connected and the purifier is built.</summary>
    public bool SafeWater => IllnessRules.SafeWater(Campaign.IsConnected(SourceKind.Water), Campaign.HasProject(BaseProjects.Purifier));

    /// <summary>Infects the local player.</summary>
    public void Infect()
    {
        if (!Local.Dead && Illness.Infect())
        {
            Hud.Banner2("You are infected. Antiseptic, antibiotics or a medkit cure it.", 4f);
            Hud.Flash(new Color(0.3f, 0.7f, 0.1f, 0.25f));
        }
    }

    private void UpdateIllness(float dt)
    {
        if (Local == null)
        {
            return;
        }

        if (Local.Dead)
        {
            Illness.Load(false, 0f);
        }
        else
        {
            float taken = Illness.Tick(dt, Local.Health);
            if (taken > 0f)
            {
                Local.Damage(taken);
            }
        }

        Hud.SetStatus(Illness.Infected ? "Infected" : Illness.Sick ? $"Sick {Illness.SickLeft:0}s" : string.Empty, Illness.Infected ? infectedColor : sickColor);
    }

    /// <summary>Applies what eating or drinking an item does to the illness of the local player: cures and the chance of sickness from dirty water.</summary>
    private void ApplyUseEffects(string item)
    {
        if (IllnessRules.Cures(item) && Illness.Cure())
        {
            Hud.Banner2("Infection cured", 3f);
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

    /// <summary>Rolls the infection of a hit by a zombie (host), on the machine of the player.</summary>
    private void RollInfection(PlayerActor player, ZombieKind kind)
    {
        if (GD.Randf() >= Difficulty.Infection(IllnessRules.InfectionChance(kind)))
        {
            return;
        }

        if (player.IsLocal)
        {
            Infect();
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcInfect));
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcInfect()
        => Infect();
}
