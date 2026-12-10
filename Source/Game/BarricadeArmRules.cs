namespace Markwardt.ZombieSurvival;

/// <summary>The pure rules of the dead pressing at a barricaded door: when the arms reach through the planks, how many, how worn the planks look and where the boards lie in each kind of door.</summary>
public static class BarricadeArmRules
{
    /// <summary>How long arms stay out after the last blow on the door, in seconds.</summary>
    public static readonly float Hold = 1.8f;

    /// <summary>The most arms that reach through one door at once.</summary>
    public static readonly int MaxArms = 6;

    /// <summary>Returns whether arms reach through a door: it is barricaded and was struck within <see cref="Hold"/> seconds.</summary>
    public static bool Reaching(int barricade, bool broken, double now, double lastStruck)
        => barricade > 0 && !broken && now - lastStruck < Hold;

    /// <summary>Returns how many arms reach through after a number of blows since the dead began pressing: two at first, one more for every three blows.</summary>
    public static int Arms(int presses)
        => Math.Clamp(2 + (Math.Max(0, presses - 1) / 3), 2, MaxArms);

    /// <summary>Returns how worn the planks look from the health of the door: 0 whole, 1 cracked, 2 splintered, 3 hanging by their nails.</summary>
    public static int DamageStage(float health, float maxHealth)
    {
        float fraction = maxHealth <= 0f ? 0f : health / maxHealth;
        return fraction > 0.75f ? 0 : fraction > 0.5f ? 1 : fraction > 0.25f ? 2 : 3;
    }

    /// <summary>Returns how many splits run through a bare door at a damage stage.</summary>
    public static int Splits(int stage)
        => 2 * Math.Clamp(stage, 0, 3);

    /// <summary>Returns one split of a bare door leaf as a jagged line of four points that stays inside the leaf, the same for the same seed.</summary>
    public static Vector2[] Split(Rect2 leaf, int seed, int index)
    {
        int h = (int)(((uint)((seed * 31) + index + 7) * 2654435761u) >> 12);
        float x = leaf.Position.X + (leaf.Size.X * (0.18f + (0.64f * (((index * 41) + h) % 100 / 100f))));
        float top = leaf.Position.Y + (leaf.Size.Y * ((((index * 29) + (h >> 7)) % 55) / 100f));
        float length = leaf.Size.Y * 0.38f;
        float sway = Math.Max(1f, leaf.Size.X * 0.08f);
        Vector2[] points = new Vector2[4];
        for (int i = 0; i < points.Length; i++)
        {
            float at = Math.Clamp(x + (i % 2 == 0 ? -sway : sway), leaf.Position.X + 1f, leaf.End.X - 1f);
            points[i] = new Vector2(MathF.Round(at), MathF.Round(Math.Min(leaf.End.Y - 1f, top + (length * i / (points.Length - 1)))));
        }

        return points;
    }

    /// <summary>Returns where the hole of a nearly broken bare door is punched, inside the leaf.</summary>
    public static Rect2 Hole(Rect2 leaf, int seed)
    {
        Vector2 size = new(MathF.Max(4f, leaf.Size.X * 0.45f), MathF.Max(4f, leaf.Size.Y * 0.28f));
        Vector2 room = leaf.Size - size;
        int h = (int)(((uint)(seed + 3) * 2654435761u) >> 16);
        return new Rect2(leaf.Position + new Vector2(room.X * ((h % 70) + 15) / 100f, room.Y * (((h >> 5) % 40) + 25) / 100f), size);
    }

    /// <summary>Returns the boards of a door seen from the front over an opening: horizontal planks from the bottom up, as <see cref="GateVisual"/> nails them.</summary>
    public static List<(Vector2 From, Vector2 To)> FacadeBoards(Rect2 hole, int barricade)
    {
        List<(Vector2, Vector2)> boards = [];
        for (int i = 0; i < Math.Min(DoorState.MaxBarricade, barricade); i++)
        {
            float y = hole.End.Y - 10f - (i * Math.Max(7f, hole.Size.Y / 4f)) - ((i % 2) * 2f) + 3f;
            boards.Add((new Vector2(hole.Position.X - 4f, y), new Vector2(hole.End.X + 4f, y)));
        }

        return boards;
    }

    /// <summary>Returns the planks of a door drawn as a flat patch (the back door of a room wall or of the paving), where <see cref="GateVisual"/> nails them across the patch from its top down.</summary>
    public static List<(Vector2 From, Vector2 To)> PatchBoards(Rect2 hole, int barricade)
    {
        List<(Vector2, Vector2)> boards = [];
        for (int i = 0; i < Math.Min(DoorState.MaxBarricade, barricade); i++)
        {
            float y = hole.Position.Y + 2f + (i * Math.Max(3f, hole.Size.Y / 3f));
            boards.Add((new Vector2(hole.Position.X - 2f, y), new Vector2(hole.End.X + 2f, y)));
        }

        return boards;
    }

    /// <summary>Returns the rails the dead reach between on a manor gate seen from the front, from the foot of its sprite: three bars across the leaf, whatever its level.</summary>
    public static List<(Vector2 From, Vector2 To)> GateRails(float width, float height)
    {
        float margin = Math.Min(10f, width / 4f);
        List<(Vector2, Vector2)> rails = [];
        foreach (float share in new[] { 0.28f, 0.5f, 0.72f })
        {
            rails.Add((new Vector2((-width / 2f) + margin, -height * share), new Vector2((width / 2f) - margin, -height * share)));
        }

        return rails;
    }

    /// <summary>Returns the braces of a door in a low partition wall seen face on, as <see cref="CrossDoor"/> nails them.</summary>
    public static List<(Vector2 From, Vector2 To)> CrossBoards(float width, int barricade)
    {
        float low = -9f;
        float high = -CrossDoor.DoorHeight + 9f;
        List<(Vector2, Vector2)> boards = [];
        if (barricade >= 1)
        {
            boards.Add((new Vector2(-4f, low), new Vector2(width + 4f, high)));
        }

        if (barricade >= 2)
        {
            boards.Add((new Vector2(-4f, high), new Vector2(width + 4f, low)));
        }

        if (barricade >= 3)
        {
            boards.Add((new Vector2(-6f, -CrossDoor.DoorHeight / 2f), new Vector2(width + 6f, -CrossDoor.DoorHeight / 2f)));
        }

        return boards;
    }

    /// <summary>Returns the boards of a door in a wall seen edge on, as <see cref="DoorFace"/> nails them across the leaf.</summary>
    public static List<(Vector2 From, Vector2 To)> SideBoards(float depth, int barricade)
    {
        float reach = DoorFace.Half + 3f;
        float[] places = [0.2f, 0.5f, 0.8f];
        List<(Vector2, Vector2)> boards = [];
        for (int i = 0; i < Math.Min(3, barricade); i++)
        {
            float y = -depth + (depth * places[i]);
            int lean = i % 2 == 0 ? -1 : 1;
            boards.Add((new Vector2(-reach, y + (4f * lean)), new Vector2(reach, y - (4f * lean))));
        }

        return boards;
    }
}
