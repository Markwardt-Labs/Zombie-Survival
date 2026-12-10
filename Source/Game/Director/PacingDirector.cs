namespace Markwardt.ZombieSurvival;

/// <summary>Decides when the streets are quiet, when small groups come, and when a scream calls a horde: how often, from when and for how long is set by the <see cref="HordeProfile"/> of the district tier the players are in. What the horde is made of is rolled by the world (<see cref="HordeSpecs"/>).</summary>
public sealed class PacingDirector
{
    private readonly SeededRandom random;

    private float timer;

    private float waveTimer;

    private float sinceHorde;

    private bool resume;

    public PacingDirector(int seed, float grace = 55f)
    {
        random = new SeededRandom(seed);
        timer = grace;
    }

    public DirectorPhase Phase { get; private set; } = DirectorPhase.Grace;

    public int Cycle { get; set; }

    public int HordesSurvived { get; set; }

    public float Elapsed { get; private set; }

    public float PhaseTime { get; private set; }

    /// <summary>Gets the seconds the phase has left at most.</summary>
    public float TimeLeft => Math.Max(0f, timer);

    public static float WarningSeconds { get; } = 7f;

    /// <summary>Advances the cycle and returns what should happen now. The profile (the first district's when null) says when hordes may come and how often; hordeAlive counts the active horde zombies alive and still to be put down.</summary>
    public List<DirectorEvent> Update(float delta, int hordeAlive, int playersOutdoors, HordeProfile? profile = null)
    {
        profile ??= HordeScaling.For(0, 1);
        List<DirectorEvent> events = [];
        timer -= delta;
        PhaseTime += delta;
        Elapsed += delta;
        sinceHorde += delta;
        switch (Phase)
        {
            case DirectorPhase.Grace:
                if (timer <= 0f)
                {
                    Enter(DirectorPhase.Quiet, random.Range(35f, 70f), events);
                }

                break;
            case DirectorPhase.Quiet:
                if (timer <= 0f)
                {
                    bool horde = resume || (Cycle >= profile.MinCycle && Elapsed >= profile.FirstHordeSeconds && (random.Chance(profile.ChancePerCycle) || sinceHorde > profile.ForceAfterSeconds));
                    if (horde)
                    {
                        resume = false;
                        Enter(DirectorPhase.Warning, WarningSeconds, events);
                        events.Add(new DirectorEvent(DirectorEventKind.Scream));
                    }
                    else
                    {
                        Enter(DirectorPhase.Skirmish, random.Range(35f, 70f), events);
                        waveTimer = 2f;
                    }
                }

                break;
            case DirectorPhase.Skirmish:
                waveTimer -= delta;
                if (waveTimer <= 0f)
                {
                    // The first small groups of a game find a player with bare hands, so they come in ones and twos with room between them.
                    bool opening = Cycle == 0;
                    waveTimer = opening ? random.Range(18f, 26f) : random.Range(8f, 14f);
                    if (playersOutdoors > 0)
                    {
                        int count = opening ? random.Int(1, 3) : random.Int(2, 4 + Math.Min(3, Cycle / 2) + 1);
                        events.Add(new DirectorEvent(DirectorEventKind.SpawnSkirmish, count));
                    }
                }

                if (timer <= 0f)
                {
                    Cycle++;
                    Enter(DirectorPhase.Quiet, random.Range(35f, 80f), events);
                }

                break;
            case DirectorPhase.Warning:
                if (timer <= 0f)
                {
                    events.Add(new DirectorEvent(DirectorEventKind.SpawnHorde));
                    Enter(DirectorPhase.Horde, profile.DurationMax, events);
                }

                break;
            case DirectorPhase.Horde:
                if (timer <= 0f || (PhaseTime > 25f && hordeAlive <= 3))
                {
                    HordesSurvived++;
                    Cycle++;
                    sinceHorde = 0;
                    events.Add(new DirectorEvent(DirectorEventKind.HordeEnded));
                    Enter(DirectorPhase.Quiet, random.Range(50f, 90f), events);
                }

                break;
        }

        return events;
    }

    /// <summary>Calls a horde again after a number of quiet seconds, for a game that was saved with one under way.</summary>
    public void Resume(float seconds)
    {
        resume = true;
        Enter(DirectorPhase.Quiet, seconds, []);
    }

    /// <summary>Sets how long the horde phase that has just begun lasts at most, from the horde that was rolled for it.</summary>
    public void SetHordeLength(float seconds)
    {
        if (Phase == DirectorPhase.Horde)
        {
            timer = seconds - PhaseTime;
        }
    }

    /// <summary>Forces a phase, for tests and debug.</summary>
    public void Force(DirectorPhase phase, float duration, List<DirectorEvent> events)
        => Enter(phase, duration, events);

    private void Enter(DirectorPhase phase, float duration, List<DirectorEvent> events)
    {
        Phase = phase;
        timer = duration;
        PhaseTime = 0;
        events.Add(new DirectorEvent(DirectorEventKind.PhaseChanged, (int)phase));
    }
}
