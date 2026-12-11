namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    // The seconds a survivor stands still before the body shows what it wants, and between one such moment and the next.
    private static readonly float bodyWait = 2.5f;

    private static readonly float bodyPause = 6f;

    // The most telling first. The cold keeps its hold on a figure standing still; everything else comes and goes.
    private static readonly (FigureTell Tell, AilmentStance Stance, string? Sound, float Seconds)[] bodyMoments =
    [
        (FigureTell.Freezing, AilmentStance.Huddle, "chatter", 4f),
        (FigureTell.BadWound, AilmentStance.Nurse, "wince", 2.2f),
        (FigureTell.Fever, AilmentStance.Huddle, "cough", 2.4f),
        (FigureTell.Overheated, AilmentStance.Wipe, null, 2.2f),
        (FigureTell.Thirsty, AilmentStance.Parched, null, 2.2f),
        (FigureTell.Hungry, AilmentStance.Clutch, "bellygrowl", 2.4f),
        (FigureTell.Tired, AilmentStance.Yawn, "yawn", 1.8f),
    ];

    // How long the hands stay out to a fire, and the rest before they go out again.
    private static readonly float warmSeconds = 4f;

    private static readonly float warmRest = 3f;

    private static readonly float napSeconds = 3.5f;

    private float heatCheck;

    private float satClock;

    private bool satWarming;

    private float napLeft;

    private float bodyClock = bodyPause - bodyWait;

    private float bodyLeft;

    private int bodyTurn;

    private bool bodyPosed;

    /// <summary>Gets the pose the survivor's body has put them in now, or null.</summary>
    public AilmentStance? BodyStance { get; private set; }

    /// <summary>Gets whether something that warms burns close by, which this machine works out for every player.</summary>
    public bool AtFire { get; private set; }

    /// <summary>Gets whether the survivor lies resting after using a bed, a cot or a bedroll.</summary>
    public bool Napping => napLeft > 0f;

    private Vector2? fireSpot;

    // Hands go out to a fire unless the survivor is already too hot.
    private bool WarmsHands => AtFire && (conditionTells & (FigureTell.Sweat | FigureTell.Overheated)) == 0;

    private void UpdateHeat(float dt)
    {
        heatCheck -= dt;
        if (heatCheck > 0f)
        {
            return;
        }

        heatCheck = 0.25f;
        fireSpot = Dead || IsHiding ? null : world.HeatSpot(Zone, Position);
        AtFire = fireSpot != null;
    }

    // Lies down under a blanket for a moment; walking off, a blow or death ends it.
    private void StartNap()
    {
        ReleaseBody();
        StopWork();
        napLeft = napSeconds;
    }

    private bool UpdateNap(float dt)
    {
        if (napLeft <= 0f)
        {
            return false;
        }

        napLeft -= dt;
        if (Dead || IsHiding || moving || sprite.Clip != AnimClip.Idle)
        {
            napLeft = 0f;
        }

        if (napLeft <= 0f)
        {
            sprite.SetPose(null);
            return false;
        }

        // The pose is painted in the background the first time, so ask until it is there.
        if (IdleArt.Frames(ShownLook, NpcIdlePose.Sleep) is { } frames)
        {
            sprite.SetPose(frames, NpcIdleRules.Rate(NpcIdlePose.Sleep));
        }

        return true;
    }

    // By a campfire the sitter takes turns between resting the hands on the knees and holding them to the flames.
    private void UpdateSatWarming(float dt)
    {
        bool sat = Sitting && WarmsHands && sprite.Clip == AnimClip.Idle && handing == null && WorkTool == CrewTool.None;
        satClock = sat ? satClock + dt : 0f;
        bool warm = sat && satClock % (warmSeconds + warmRest) < warmSeconds;
        if (warm && sprite.Person is { } person && GestureArt.Ailment(person, AilmentStance.WarmingSat) is { } frames)
        {
            sprite.SetWork(frames, 5f);
            satWarming = true;
            BodyStance = AilmentStance.WarmingSat;
        }
        else if (!warm && satWarming)
        {
            satWarming = false;
            sprite.SetWork(null, 0f);
            BodyStance = null;
        }
    }

    // A survivor standing idle shows hunger, thirst, tiredness, cold and illness with their whole body, one after another. Every machine plays it from the tells.
    private void UpdateBodyGestures(float dt)
    {
        UpdateHeat(dt);
        if (UpdateNap(dt))
        {
            return;
        }

        UpdateSatWarming(dt);
        if (satWarming)
        {
            return;
        }

        bool calm = !Dead && !IsHiding && !moving && !Busy && !Working && !Sitting && !Throwing && handing == null && WorkTool == CrewTool.None && sprite.Clip == AnimClip.Idle;
        if (!calm || (!bodyPosed && !WarmsHands && !bodyMoments.Any(m => (conditionTells & m.Tell) != 0)) || (BodyStance == AilmentStance.Warming && !AtFire))
        {
            ReleaseBody();
            bodyClock = bodyPause - bodyWait;
            return;
        }

        if (bodyLeft > 0f)
        {
            bodyLeft -= dt;
            if (bodyLeft <= 0f)
            {
                ReleaseBody();
                bodyClock = 0f;
                return;
            }

            ShowBody();
            return;
        }

        bodyClock += dt;
        // A fire close by is the first thing a standing survivor turns to, sooner than any complaint comes round.
        if (WarmsHands && bodyClock >= (bodyTurn % 2 == 0 ? bodyPause - warmRest : bodyPause))
        {
            if (!bodyMoments.Any(m => m.Tell != FigureTell.Freezing && (conditionTells & m.Tell) != 0) || bodyTurn % 2 == 0)
            {
                bodyTurn++;
                BodyStance = AilmentStance.Warming;
                bodyLeft = warmSeconds;
                bodyClock = 0f;
                if (IsLocal && fireSpot is { } spot && Math.Abs(spot.X - Position.X) > 4f)
                {
                    FaceRight(spot.X > Position.X);
                }

                ShowBody();
                return;
            }
        }

        if (bodyClock < bodyPause)
        {
            return;
        }

        // Hugging the arms against the cold gives way to the hands at the fire.
        List<(FigureTell Tell, AilmentStance Stance, string? Sound, float Seconds)> due = [.. bodyMoments.Where(m => (conditionTells & m.Tell) != 0 && !(WarmsHands && m.Tell == FigureTell.Freezing))];
        if (due.Count == 0)
        {
            return;
        }

        (FigureTell tell, AilmentStance stance, string? sound, float seconds) = due[bodyTurn++ % due.Count];
        BodyStance = stance;
        bodyLeft = seconds;
        bodyClock = tell == FigureTell.Freezing ? bodyPause - 1f : 0f;
        if (sound != null)
        {
            world.PlaySound(sound, Position, Zone, 0.5f);
        }

        ShowBody();
    }

    // The frames are painted in the background the first time, so ask until they are there.
    private void ShowBody()
    {
        if (BodyStance is { } stance && sprite.Person is { } person && GestureArt.Ailment(person, stance) is { } frames)
        {
            sprite.SetWork(frames, stance == AilmentStance.Huddle ? 6f : stance == AilmentStance.Warming ? 5f : 3f);
            bodyPosed = true;
        }
    }

    private void ReleaseBody()
    {
        BodyStance = null;
        bodyLeft = 0f;
        if (bodyPosed)
        {
            bodyPosed = false;
            sprite.SetWork(null, 0f);
        }
    }
}
