namespace Markwardt.ZombieSurvival;

/// <summary>Decides when the streets are quiet, when small groups come, and when a scream calls a horde.</summary>
public sealed class PacingDirector
{
    private readonly SeededRandom random;

    private float timer;

    private float waveTimer;

    private float sinceHorde;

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

    public static float WarningSeconds { get; } = 7f;

    /// <summary>Advances the cycle and returns what should happen now.</summary>
    public List<DirectorEvent> Update(float delta, int hordeAlive, int playersOutdoors, int playerCount)
    {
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
                    bool horde = Cycle >= 2 && (random.Chance(0.3f) || sinceHorde > 400f);
                    if (horde)
                    {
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
                    waveTimer = random.Range(8f, 14f);
                    if (playersOutdoors > 0)
                    {
                        int count = random.Int(2, 4 + Math.Min(3, Cycle / 2) + 1);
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
                    int count = 22 + (Math.Min(Cycle, 6) * 4) + (Math.Max(0, playerCount - 1) * 6);
                    events.Add(new DirectorEvent(DirectorEventKind.SpawnHorde, count));
                    Enter(DirectorPhase.Horde, 175f, events);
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
