namespace Markwardt.ZombieSurvival;

/// <summary>The short conditions of the local player. It belongs to the machine of the player; nothing here is saved.</summary>
public sealed class VitalState
{
    private readonly float[] left = new float[Enum.GetValues<VitalKind>().Length];

    private float bleedRate;

    private float mendRate;

    /// <summary>Gets whether a condition is on.</summary>
    public bool Has(VitalKind kind)
        => left[(int)kind] > 0f;

    /// <summary>Gets the seconds left of a condition.</summary>
    public float Left(VitalKind kind)
        => left[(int)kind];

    /// <summary>Gets whether a wound is bleeding.</summary>
    public bool Bleeding => Has(VitalKind.Bleeding);

    /// <summary>Gets the factor on breath recovery.</summary>
    /// <summary>Gets or sets the factor on how long the drowsy crash after a jittery spell lasts: a scientist at the base shortens it.</summary>
    public float CrashScale { get; set; } = 1f;

    public float Stamina => (Has(VitalKind.Rested) ? VitalRules.RestedStamina : 1f) * (Has(VitalKind.Jittery) ? VitalRules.JitteryStamina : 1f) * (Has(VitalKind.Drowsy) ? VitalRules.DrowsyStamina : 1f);

    /// <summary>Gets the factor on the damage taken.</summary>
    public float Damage => VitalRules.DamageFactor(Has(VitalKind.Steady)) * (Has(VitalKind.Numb) ? 1f - VitalRules.NumbShare : 1f);

    /// <summary>Gets the factor on what a cold snap does to breath recovery.</summary>
    public float Cold => Has(VitalKind.Warm) ? VitalRules.WarmRelief : 1f;

    /// <summary>Starts a bleed; a clotted wound takes none. Returns whether it started.</summary>
    public bool Bleed(float rate, float seconds)
    {
        if (Has(VitalKind.Clotted) || seconds <= 0f)
        {
            return false;
        }

        left[(int)VitalKind.Bleeding] = Math.Max(left[(int)VitalKind.Bleeding], seconds);
        bleedRate = Math.Max(bleedRate, rate);
        return true;
    }

    /// <summary>Starts a condition from an item.</summary>
    public void Start(VitalEffect effect)
    {
        if (effect.Kind == VitalKind.Bleeding)
        {
            Bleed(effect.Rate, effect.Seconds);
            return;
        }

        left[(int)effect.Kind] = Math.Max(left[(int)effect.Kind], effect.Seconds);
        if (effect.Kind == VitalKind.Mending)
        {
            mendRate = Math.Max(mendRate, effect.Rate);
        }
    }

    /// <summary>Ends one condition early, such as smelling salts ending drowsiness.</summary>
    public void End(VitalKind kind)
        => left[(int)kind] = 0f;

    /// <summary>Stops a bleed. Returns false when nothing was bleeding.</summary>
    public bool Bind()
    {
        bool was = Bleeding;
        left[(int)VitalKind.Bleeding] = 0f;
        bleedRate = 0f;
        return was;
    }

    /// <summary>Ends every condition, as death does.</summary>
    public void Clear()
    {
        Array.Clear(left);
        bleedRate = 0f;
        mendRate = 0f;
    }

    /// <summary>Passes time and returns the health the conditions change by in it: negative for a bleed, positive for a mend.</summary>
    public float Tick(float seconds)
    {
        float change = 0f;
        if (Bleeding)
        {
            change -= bleedRate * Math.Min(seconds, left[(int)VitalKind.Bleeding]);
        }

        if (Has(VitalKind.Mending))
        {
            change += mendRate * Math.Min(seconds, left[(int)VitalKind.Mending]);
        }

        bool jittered = Has(VitalKind.Jittery);
        for (int i = 0; i < left.Length; i++)
        {
            left[i] = Math.Max(0f, left[i] - seconds);
        }

        if (jittered && !Has(VitalKind.Jittery))
        {
            left[(int)VitalKind.Drowsy] = Math.Max(left[(int)VitalKind.Drowsy], ItemCatalogSeventh.CrashSeconds * CrashScale);
        }

        if (!Bleeding)
        {
            bleedRate = 0f;
        }

        if (!Has(VitalKind.Mending))
        {
            mendRate = 0f;
        }

        return change;
    }

    /// <summary>Returns the words for the status line: the conditions that are on, bleeding first.</summary>
    public string Words()
    {
        List<string> words = [];
        foreach (VitalKind kind in Enum.GetValues<VitalKind>())
        {
            string word = VitalRules.Word(kind);
            if (word.Length > 0 && Has(kind))
            {
                words.Add(kind == VitalKind.Bleeding ? $"{word} {left[(int)kind]:0}s" : word);
            }
        }

        return string.Join("  ", words);
    }
}
