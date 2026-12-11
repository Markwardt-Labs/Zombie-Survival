namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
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

        UpdateVitals(dt);
        UpdateSurvival(dt);
        UpdateConditionTells(dt);
    }

    /// <summary>Returns the tells of the local player's conditions, the weather it is dressed for, which show on the figure and at the screen edges.</summary>
    public FigureTell ConditionTells()
    {
        if (Local == null || Local.Dead)
        {
            return FigureTell.None;
        }

        FigureTell tells = FigureTell.None;
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            tells |= Vitals.Has(kind) ? FigureTellRules.ForVital(kind) : FigureTell.None;
        }

        tells |= poisoned.ContainsKey(Local.PeerId) ? FigureTell.Poisoned : FigureTell.None;
        tells |= Illness.Sick ? FigureTell.Sick : FigureTell.None;
        tells |= filterLeft > 0f ? FigureTell.Filtered : FigureTell.None;
        tells |= Buffs.Active ? FigureTellRules.ForBuff(Buffs.Kind) : FigureTell.None;
        // A medic at the base keeps the wounds of anyone hurt in the house dressed.
        tells |= TendedByMedic || patchedLeft > 0f ? FigureTell.Clotted : FigureTell.None;
        tells |= FigureTellRules.ForSigns(Survival.Signs);
        tells |= NeedGear();
        return tells | WeatherTells();
    }

    // What the bag holds against the cold or the heat the body feels is put on, whatever the weather.
    private FigureTell NeedGear()
    {
        SurvivalSigns signs = Survival.Signs;
        FigureTell tells = FigureTell.None;
        if (signs.HasFlag(SurvivalSigns.Cold))
        {
            tells |= Local.Bag.CountOf("wintercoat") > 0 ? FigureTell.Greatcoat : FigureTell.None;
            tells |= Local.Bag.CountOf("thermos") > 0 ? FigureTell.Flask : FigureTell.None;
        }

        tells |= signs.HasFlag(SurvivalSigns.Hot) && Local.Bag.CountOf("canteen") > 0 ? FigureTell.Canteen : FigureTell.None;
        return tells;
    }

    private FigureTell WeatherTells()
    {
        if (eventKind == WorldEventKind.None || !City.Zones[Local.Zone].IsOutdoors)
        {
            return FigureTell.None;
        }

        IEnumerable<ItemStack?> worn = Local.Bag.Worn;
        FigureTell tells = FigureTellRules.WeatherGear(eventKind, Local.Bag.CountOf);
        if (eventKind == WorldEventKind.ColdSnap)
        {
            tells |= FigureTell.ColdBreath;
            tells |= !tells.HasFlag(FigureTell.Greatcoat) && ClothingRules.WeatherFactor(eventKind, worn, Local.Bag.CountOf) < 1.3f ? FigureTell.Shiver : FigureTell.None;
        }
        else if (eventKind == WorldEventKind.Heatwave)
        {
            tells |= FigureTell.Sweat;
        }

        return tells;
    }

    /// <summary>Gets whether a medic of the base is looking after the local player: hurt, inside the base building, with a medic on the roster.</summary>
    private bool TendedByMedic
        => Campaign.Base >= 0 && CurrentBuilding == Campaign.Base && Local.Health < MaxHealthNow && Survivors.MedicHealing > 0f;

    private float tellClock;

    private float rattleTimer;

    private void UpdateConditionTells(float dt)
    {
        tellClock += dt;
        filterLeft = Math.Max(0f, filterLeft - dt);
        FigureTell tells = ConditionTells();
        Local.SetConditionTells(tells);
        foreach (PlayerActor other in Players.Values)
        {
            if (!other.IsLocal && IsHost)
            {
                other.SetConditionTells(poisoned.ContainsKey(other.PeerId) ? other.ConditionTells | FigureTell.Poisoned : other.ConditionTells);
            }
        }

        (Color tint, float strength, float dark) = FigureTellRules.ScreenTint(tells, tellClock, GameSettings.Current.ReduceFlashing);
        if (Local.IsHiding)
        {
            dark = Math.Max(dark, 0.25f);
        }

        Hud.SetConditionScreen(tint, strength, dark);
        rattleTimer -= dt;
        if (Local.Moving && !Local.Crouched && !Local.Dead && rattleTimer <= 0f && ClothingRules.NoiseFactor(Local.Bag.Worn) >= 1.15f)
        {
            rattleTimer = 0.42f;
            Local.Pulse(TellPulse.Rattle);
        }
    }

    /// <summary>Applies what eating or drinking an item does to the illness of the local player: cures of sickness and the chance of sickness from dirty water.</summary>
    private void ApplyUseEffects(string item)
    {
        if (IllnessRules.Cures(item))
        {
            Illness.Cure();
        }

        ApplyVitalUse(item);
        ApplyNourishment(item);

        if (ProgressRules.IsSafeDrink(item, SafeWater))
        {
            NoteProgress(ProgressEvent.SafeDrink);
        }

        float chance = Math.Max(IllnessRules.SicknessChance(item, SafeWater), ForageRules.SicknessChance(item)) * SkillRules.SicknessFactor(Skills.Level(SkillKind.Medicine));
        if (chance > 0f && GD.Randf() < chance)
        {
            Illness.Sicken(IllnessRules.SickSeconds);
        }
    }
}
