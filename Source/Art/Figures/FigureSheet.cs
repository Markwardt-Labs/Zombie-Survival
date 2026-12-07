namespace Markwardt.ZombieSurvival;

/// <summary>All animation frames of one figure, drawn facing right in 64 by 64 cells.</summary>
public sealed class FigureSheet
{
    public static readonly Vector2I CellSize = new(64, 64);

    public static readonly Vector2 Feet = new(32, 61);

    private FigureSheet(Texture2D[] idle, Texture2D[] walk, Texture2D[] attack, Texture2D[] hurt, Texture2D[] die, Texture2D[] sprint, Texture2D[] search)
    {
        Sprint = sprint;
        Search = search;
        Idle = idle;
        Walk = walk;
        Attack = attack;
        Hurt = hurt;
        Die = die;
    }

    /// <summary>Gets the index in <see cref="Attack"/> where the blow lands.</summary>
    public static int AttackHitFrame => 3;

    public Texture2D[] Idle { get; }

    public Texture2D[] Walk { get; }

    public Texture2D[] Attack { get; }

    public Texture2D[] Hurt { get; }

    public Texture2D[] Die { get; }

    /// <summary>Gets the sprint frames, which are the walk for kinds that only walk.</summary>
    public Texture2D[] Sprint { get; }

    /// <summary>Gets the search frames, which are the idle for kinds that never search.</summary>
    public Texture2D[] Search { get; }

    private static FigureBuffer Settled(FigureRenderer renderer, FigurePose pose, FigurePose? previous, bool exact)
    {
        FigureBuffer buffer = renderer.Render(pose, previous);
        for (int i = 0; i < 3; i++)
        {
            int delta = buffer.BottomRow() - 62;
            if (delta == 0 || (delta < 0 && !exact))
            {
                break;
            }

            Vector2 shift = new(0f, -delta);
            FigurePose moved = pose with
            {
                HipY = pose.HipY + shift.Y,
                FootN = pose.FootN + shift,
                FootF = pose.FootF + shift,
                WeaponPos = pose.WeaponPos + shift,
            };
            pose = moved;
            buffer = renderer.Render(pose, previous);
        }

        return buffer;
    }

    public static FigureSheet Build(FigureLook look, FigureWeapon weapon)
    {
        FigureRenderer renderer = new(look, weapon);
        FigureWeapon held = look.Kind == FigureKind.Survivor ? weapon : FigureWeapon.None;
        Texture2D[] Frames(FigurePose[] poses, bool swoosh = false, int settle = -1)
            => poses.Select((pose, i) => (Texture2D)Settled(renderer, pose, swoosh && i is 2 or 3 or 4 ? poses[i - 1] : null, settle >= 0 && i >= settle).ToTexture()).ToArray();
        FigurePose[] attack = FigureAnimator.Attack(look.Kind, held);
        Texture2D[] idle = Frames(FigureAnimator.Idle(look.Kind, held));
        Texture2D[] walk = Frames(FigureAnimator.Walk(look.Kind, held));
        bool survivor = look.Kind == FigureKind.Survivor;
        return new FigureSheet(
            idle,
            walk,
            Frames(attack, true),
            Frames(FigureAnimator.Hurt(look.Kind, held)),
            Frames(FigureAnimator.Die(look.Kind, held), false, 4),
            survivor ? Frames(FigureAnimator.Sprint(look.Kind, held)) : walk,
            survivor ? Frames(FigureAnimator.Search(look.Kind, held)) : idle);
    }
}
