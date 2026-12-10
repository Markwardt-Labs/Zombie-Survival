namespace Markwardt.ZombieSurvival;

/// <summary>Drawn over a door: on planks, grey arms reaching out between the boards while the dead press at the door (<see cref="BarricadeArmRules"/>), swaying a little, and cracks, splinters and hanging boards as the door loses health; on a bare shut door, splits, splinters and at last a punched hole in the leaf. All of it comes from the state of the door that every machine already has.</summary>
public sealed partial class BarricadeArms : Node2D
{
    private static readonly Color skin = new(0.5f, 0.58f, 0.46f);

    private static readonly Color skinDark = new(0.26f, 0.32f, 0.24f);

    private static readonly Color outline = new(0.1f, 0.07f, 0.06f);

    private static readonly Color wound = new(0.4f, 0.1f, 0.1f);

    private static readonly Color splinter = new(0.78f, 0.66f, 0.46f);

    private static readonly Color gap = new(0.05f, 0.04f, 0.05f);

    private readonly DoorState door;

    private readonly Func<int, List<(Vector2 From, Vector2 To)>> boards;

    private readonly bool sideOn;

    private readonly float outward;

    private readonly int seed;

    private readonly Rect2 leaf;

    private readonly Func<int, (Color Edge, Color Wood, float Width)>? lip;

    private readonly Sprite2D? bars;

    private bool drawnOpen;

    private int stage;

    private int drawnBarricade = -1;

    private bool reaching;

    /// <summary>Creates the overlay of a door: how its boards lie for a number of barricades, whether it is seen edge on (arms reach sideways), a seed for the look of the arms, whether they reach up instead of down (a door in the paving, with the dead standing above it on screen) the leaf that splits when a bare door is bashed (none for a gate that shows its damage itself), and what the arms come out from behind: the look of each board, which is drawn again over the shoulder, or the sprite of a barred gate, whose bars are drawn again over it.</summary>
    public BarricadeArms(DoorState door, Func<int, List<(Vector2 From, Vector2 To)>> boards, bool sideOn, int seed, bool upward = false, Rect2 leaf = default, Func<int, (Color Edge, Color Wood, float Width)>? lip = null, Sprite2D? bars = null)
    {
        this.leaf = leaf;
        this.lip = lip;
        this.bars = bars;
        this.door = door;
        this.boards = boards;
        this.sideOn = sideOn;
        outward = upward ? -1f : 1f;
        this.seed = seed;
        ZIndex = 1;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    /// <summary>Gets the door this overlay belongs to.</summary>
    internal DoorState Door => door;

    /// <summary>Gets whether arms are out now, for automated runs.</summary>
    public bool ReachingNow => reaching;

    /// <summary>Gets the damage stage of the planks drawn now, for automated runs.</summary>
    public int StageNow => stage;

    public override void _Process(double delta)
    {
        double now = Time.GetTicksMsec() / 1000.0;
        bool should = BarricadeArmRules.Reaching(door.Barricade, door.Broken, now, door.PressedAt);
        int wanted = !door.Broken && (door.Barricade > 0 || leaf.HasArea()) ? BarricadeArmRules.DamageStage(door.Health, door.MaxHealth) : 0;
        if (should || should != reaching || wanted != stage || door.Barricade != drawnBarricade || door.Open != drawnOpen)
        {
            drawnOpen = door.Open;
            reaching = should;
            stage = wanted;
            drawnBarricade = door.Barricade;
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        if (door.Broken || door.Open)
        {
            return;
        }

        if (door.Barricade <= 0)
        {
            if (stage > 0 && leaf.HasArea())
            {
                DrawBare();
            }

            return;
        }

        List<(Vector2 From, Vector2 To)> planks = boards(door.Barricade);
        if (stage > 0)
        {
            DrawWear(planks);
        }

        if (reaching)
        {
            DrawArms(planks);
        }
    }

    private void DrawWear(List<(Vector2 From, Vector2 To)> planks)
    {
        for (int i = 0; i < planks.Count; i++)
        {
            (Vector2 from, Vector2 to) = planks[i];
            Vector2 along = to - from;
            for (int crack = 0; crack < stage + 1; crack++)
            {
                float t = ((((seed * 7) + (i * 13) + (crack * 29)) % 80) + 10) / 100f;
                Vector2 at = from + (along * t);
                DrawLine(at + new Vector2(0f, -2f), at + new Vector2(1f, 2f), outline, 1f);
            }

            if (stage >= 2)
            {
                for (int s = 0; s < stage; s++)
                {
                    float t = ((((seed * 3) + (i * 17) + (s * 31)) % 70) + 15) / 100f;
                    Vector2 at = from + (along * t);
                    float up = s % 2 == 0 ? -1f : 1f;
                    DrawLine(at, at + new Vector2(2f, 4f * up), splinter, 1f);
                    DrawLine(at + new Vector2(2f, 0f), at + new Vector2(4f, 3f * up), splinter.Darkened(0.2f), 1f);
                }
            }

            if (stage >= 3 && i == planks.Count - 1)
            {
                Vector2 mid = from + (along * 0.5f);
                DrawRect(new Rect2(mid.X - 3f, mid.Y - 3f, 6f, 6f), gap);
                DrawLine(mid + new Vector2(-3f, 3f), mid + new Vector2(-6f, 7f), splinter, 2f);
                DrawLine(mid + new Vector2(3f, -3f), mid + new Vector2(6f, -7f), splinter, 2f);
            }
        }
    }

    // Splits run down the leaf, then pale wood shows where it splinters, and near the end a hole is punched through it.
    private void DrawBare()
    {
        int splits = BarricadeArmRules.Splits(stage);
        for (int i = 0; i < splits; i++)
        {
            Vector2[] split = BarricadeArmRules.Split(leaf, seed, i);
            DrawPolyline(split, outline, leaf.Size.X > 12f ? 2f : 1f);
            if (stage >= 2)
            {
                DrawLine(split[1] + new Vector2(1f, 0f), split[2] + new Vector2(1f, 0f), splinter, 1f);
                DrawLine(split[1], split[1] + new Vector2(i % 2 == 0 ? 3f : -3f, -3f), splinter, 1f);
            }
        }

        if (stage >= 3)
        {
            Rect2 hole = BarricadeArmRules.Hole(leaf, seed);
            Vector2 at = hole.GetCenter();
            Vector2 half = hole.Size / 2f;
            Vector2[] ragged = [at + new Vector2(-half.X, 0f), at + new Vector2(-half.X * 0.3f, -half.Y * 0.6f), at + new Vector2(half.X * 0.2f, -half.Y), at + new Vector2(half.X * 0.6f, -half.Y * 0.3f), at + new Vector2(half.X, half.Y * 0.2f), at + new Vector2(half.X * 0.2f, half.Y * 0.5f), at + new Vector2(0f, half.Y), at + new Vector2(-half.X * 0.5f, half.Y * 0.4f)];
            DrawColoredPolygon(ragged, gap);
            DrawPolyline([.. ragged, ragged[0]], splinter, 1f);
            DrawLine(ragged[2], ragged[2] + new Vector2(2f, -4f), splinter, 1f);
            DrawLine(ragged[6], ragged[6] + new Vector2(-2f, 4f), splinter, 1f);
        }
    }

    private void DrawArms(List<(Vector2 From, Vector2 To)> planks)
    {
        if (planks.Count == 0)
        {
            return;
        }

        float time = (float)(Time.GetTicksMsec() / 1000.0);
        int count = Math.Min(BarricadeArmRules.Arms(door.Presses), planks.Count * 2);
        bool behind = !sideOn && (lip != null || bars != null);
        for (int i = 0; i < count; i++)
        {
            (Vector2 from, Vector2 to) = planks[i % planks.Count];
            float t = (((seed + (i * 37)) % 60) + 20) / 100f;
            float phase = (i * 1.7f) + (seed % 5);
            float sway = MathF.Sin((time * 6f) + phase);
            Vector2 root = from + ((to - from) * t);
            if (!behind)
            {
                root.Y -= i < planks.Count ? 3f : -3f;
            }

            float side = i % 2 == 0 ? -1f : 1f;
            Vector2 direction = sideOn ? new Vector2(side, 0.15f * sway) : new Vector2(side * 0.45f * (0.6f + (0.4f * sway)), outward);
            float length = 7f + (i % 3 * 2f) + (sway * 1.5f) + (behind ? 2f : 0f);
            DrawArm(root, direction.Normalized(), length, behind ? 5f : 3f, i);
            if (behind)
            {
                DrawOver(root, (to - from).Normalized(), i % planks.Count);
            }
        }
    }

    // What the arm reaches through is drawn once more over its shoulder, so it comes from behind it instead of lying on top.
    private void DrawOver(Vector2 root, Vector2 along, int board)
    {
        if (bars != null)
        {
            if (bars.Texture is { } texture)
            {
                Rect2 cover = new((root + new Vector2(-6f, -4f)).Round(), new Vector2(12f, 8f));
                DrawTextureRectRegion(texture, cover, new Rect2(cover.Position - bars.Position, cover.Size));
            }

            return;
        }

        (Color edge, Color wood, float width) = lip!(board);
        DrawLine(root - (along * 5f), root + (along * 5f), edge, width);
        DrawLine(root - (along * 5f), root + (along * 5f), wood, width - 2f);
    }

    private void DrawArm(Vector2 root, Vector2 direction, float length, float sleeve, int index)
    {
        Vector2 wrist = root + (direction * length);
        DrawLine(root, wrist, outline, 4f);
        DrawLine(root, wrist, skin, 2f);
        DrawLine(root + (direction * sleeve), wrist, skinDark, 1f);
        Color cuff = index % 2 == 0 ? new Color(0.45f, 0.4f, 0.3f) : new Color(0.3f, 0.34f, 0.42f);
        DrawLine(root, root + (direction * sleeve), cuff, 3f);
        Vector2 across = new(-direction.Y, direction.X);
        for (int finger = -1; finger <= 1; finger++)
        {
            Vector2 tip = wrist + (direction * 4f) + (across * finger * 2.5f);
            DrawLine(wrist, tip, outline, 2f);
            DrawLine(wrist, tip, skin, 1f);
        }

        if (index % 3 == 0)
        {
            DrawRect(new Rect2(wrist.X - 1f, wrist.Y - 1f, 2f, 2f), wound);
        }
    }
}
