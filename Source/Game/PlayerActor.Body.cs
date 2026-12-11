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

    private float bodyClock = bodyPause - bodyWait;

    private float bodyLeft;

    private int bodyTurn;

    private bool bodyPosed;

    /// <summary>Gets the pose the survivor's body has put them in now, or null.</summary>
    public AilmentStance? BodyStance { get; private set; }

    // A survivor standing idle shows hunger, thirst, tiredness, cold and illness with their whole body, one after another. Every machine plays it from the tells.
    private void UpdateBodyGestures(float dt)
    {
        bool calm = !Dead && !IsHiding && !moving && !Busy && !Working && !Sitting && !Throwing && handing == null && sprite.Clip == AnimClip.Idle;
        if (!calm || (!bodyPosed && !bodyMoments.Any(m => (conditionTells & m.Tell) != 0)))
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
        if (bodyClock < bodyPause)
        {
            return;
        }

        List<(FigureTell Tell, AilmentStance Stance, string? Sound, float Seconds)> due = [.. bodyMoments.Where(m => (conditionTells & m.Tell) != 0)];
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
            sprite.SetWork(frames, stance == AilmentStance.Huddle ? 6f : 3f);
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
