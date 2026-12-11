namespace Markwardt.ZombieSurvival;

/// <summary>The fight with a hooked catch. It rests and runs in turn: reeling brings a resting one in, reeling against a run strains the line until it snaps, and a fish that is never reeled while it rests shakes the hook out.</summary>
public sealed class FishFight
{
    /// <summary>The line out when the hook is set, where 0 is on the bank.</summary>
    public static readonly float StartLine = 0.8f;

    /// <summary>The line a fish can take before it is gone.</summary>
    public static readonly float MaxLine = 1.2f;

    private static readonly float slackSeconds = 3.2f;

    // The strain of a run builds at half pace for this long, the moment the splash gives to let go.
    private static readonly float warningSeconds = 0.3f;

    private readonly FightTemper temper;

    private readonly SeededRandom random;

    private readonly float size;

    private readonly float patience;

    private float left;

    private float ran;

    private float slack;

    private float heading = 1f;

    private int runs;

    public FishFight(CatchLook look, float size, int seed, int scavenging)
    {
        Look = look;
        this.size = Math.Clamp(size, 0f, 1f);
        temper = AnglingRules.TemperOf(look);
        random = SeededRandom.From(seed, 8600);
        patience = slackSeconds + (Math.Clamp(scavenging, 0, 10) * 0.15f);
        left = random.Range(temper.RestMin, temper.RestMax) * 0.5f;
    }

    /// <summary>Gets what is on the hook.</summary>
    public CatchLook Look { get; }

    /// <summary>Gets the line out, from 0 on the bank to <see cref="MaxLine"/>.</summary>
    public float Line { get; private set; } = StartLine;

    /// <summary>Gets the strain on the line, from 0 to 1 where it snaps.</summary>
    public float Strain { get; private set; }

    /// <summary>Gets whether the fish is running.</summary>
    public bool Running { get; private set; }

    /// <summary>Gets whether it is out of the water in a leap.</summary>
    public bool Leaping => Running && temper.Leaps && ran < 0.55f;

    /// <summary>Gets where it is across the water, from -1 to 1.</summary>
    public float Side { get; private set; }

    /// <summary>Gets how the fight stands.</summary>
    public FightOutcome Outcome { get; private set; }

    /// <summary>Moves the fight on by a step with the reel turning or still.</summary>
    public void Update(float dt, bool reeling)
    {
        if (Outcome != FightOutcome.Fighting)
        {
            return;
        }

        Turn(dt);
        if (Running)
        {
            ran += dt;
            Side = Math.Clamp(Side + (heading * dt * 1.5f), -1f, 1f);
            if (reeling)
            {
                slack = 0f;
                Strain += temper.Pull * (0.8f + (size * 0.45f)) * (ran < warningSeconds ? 0.5f : 1f) * dt;
            }
            else
            {
                Strain = Math.Max(0f, Strain - (1.4f * dt));
                Line += temper.Take * (0.8f + (size * 0.4f)) * dt;
            }
        }
        else if (reeling)
        {
            slack = 0f;
            Line -= temper.Reel * (1f - (size * 0.35f)) * dt;
            Strain = Strain > 0.35f ? Math.Max(0.35f, Strain - (0.5f * dt)) : Math.Min(0.35f, Strain + (0.4f * dt));
            Side *= Math.Max(0f, 1f - (dt * 0.8f));
        }
        else
        {
            Strain = Math.Max(0f, Strain - (1.4f * dt));
            if (temper.Runs)
            {
                slack += dt;
                Line += 0.02f * dt;
            }
        }

        if (Strain >= 1f)
        {
            Strain = 1f;
            Outcome = FightOutcome.Snapped;
        }
        else if (slack >= patience || Line >= MaxLine)
        {
            Outcome = FightOutcome.Slipped;
        }
        else if (Line <= 0f)
        {
            Line = 0f;
            Outcome = FightOutcome.Landed;
        }
    }

    private void Turn(float dt)
    {
        if (!temper.Runs)
        {
            return;
        }

        left -= dt;
        if (left > 0f)
        {
            return;
        }

        Running = !Running;
        ran = 0f;
        if (Running)
        {
            runs++;
            heading = random.Chance(0.5f) ? 1f : -1f;
            if (Math.Abs(Side) > 0.6f)
            {
                heading = -MathF.Sign(Side);
            }

            // It tires: every run is a little shorter than the one before.
            left = random.Range(temper.RunMin, temper.RunMax) * Math.Max(0.55f, 1f - ((runs - 1) * 0.1f));
        }
        else
        {
            left = random.Range(temper.RestMin, temper.RestMax);
        }
    }
}
