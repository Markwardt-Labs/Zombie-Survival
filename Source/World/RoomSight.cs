namespace Markwardt.ZombieSurvival;

/// <summary>The rule for which rooms of a floor the local player sees: the room they stand in and every room joined to it through a doorway whose door is open or broken. Standing in the gap of a doorway whose door is open, broken or missing counts as standing in both rooms; a shut, barricaded or braced door keeps a viewer in the room on their side of the wall, even pressed flush against it. It is pure (no nodes) and allocation free once built, so it can run every frame.</summary>
public sealed class RoomSight
{
    /// <summary>How far past the footprint of a door a point still counts as standing in the gap.</summary>
    public static readonly float GapMargin = 3f;

    private static readonly float probe = 2f;

    private readonly RoomSection[] sections;

    private readonly Doorway[] doorways;

    private readonly int[] sideA;

    private readonly int[] sideB;

    private readonly bool[] current;

    /// <summary>Builds the rule for a floor from its rooms and doorways. Each doorway is matched to the two rooms it joins.</summary>
    public RoomSight(IReadOnlyList<RoomSection> sections, IReadOnlyList<Doorway> doorways)
    {
        this.sections = [.. sections];
        this.doorways = [.. doorways];
        sideA = new int[this.doorways.Length];
        sideB = new int[this.doorways.Length];
        current = new bool[this.sections.Length];
        for (int i = 0; i < this.doorways.Length; i++)
        {
            Doorway doorway = this.doorways[i];
            if (doorway.Horizontal)
            {
                sideA[i] = Containing(doorway.X, doorway.Y - probe);
                sideB[i] = Containing(doorway.X, doorway.Y + probe);
            }
            else
            {
                sideA[i] = Containing(doorway.X - probe, doorway.Y);
                sideB[i] = Containing(doorway.X + probe, doorway.Y);
            }
        }
    }

    /// <summary>Gets how many rooms the floor has.</summary>
    public int SectionCount => sections.Length;

    /// <summary>Gets how many doorways the floor has.</summary>
    public int DoorwayCount => doorways.Length;

    /// <summary>Gets the doorway at an index.</summary>
    public Doorway DoorwayAt(int index)
        => doorways[index];

    /// <summary>Gets the room on the left (or back) side of a doorway, or minus one when the doorway joins no room.</summary>
    public int FirstSide(int doorway)
        => sideA[doorway];

    /// <summary>Gets the room on the right (or front) side of a doorway, or minus one when the doorway joins no room.</summary>
    public int SecondSide(int doorway)
        => sideB[doorway];

    /// <summary>Returns the room that holds a point: the one that covers it, or for a point in a wall or outside the floor the nearest one. It is minus one only for a floor without rooms.</summary>
    public int SectionAt(float x, float y)
    {
        int found = Containing(x, y);
        if (found >= 0)
        {
            return found;
        }

        int best = -1;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < sections.Length; i++)
        {
            RoomSection section = sections[i];
            float dx = x < section.X0 ? section.X0 - x : x > section.X1 ? x - section.X1 : 0f;
            float dy = y < section.Y0 ? section.Y0 - y : y > section.Y1 ? y - section.Y1 : 0f;
            float distance = (dx * dx) + (dy * dy);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = i;
            }
        }

        return best;
    }

    /// <summary>Returns whether a point stands in the footprint of a doorway (grown by <see cref="GapMargin"/>). It only counts as being in both rooms the doorway joins while the door lets sight through, see <see cref="Opens"/>.</summary>
    public bool InGap(int doorway, Vector2 point)
        => doorways[doorway].Block.Grow(GapMargin).HasPoint(point);

    /// <summary>Returns whether a doorway lets sight through: it has no door, or the door is open or broken. The predicate takes a door id and answers whether that door is passable.</summary>
    public bool Opens(int doorway, Func<int, bool> passable)
        => doorways[doorway].DoorId < 0 || passable(doorways[doorway].DoorId);

    /// <summary>Returns whether something on a doorway (a wall piece, a door) is seen: it is when either room beside it is.</summary>
    public bool DoorwaySeen(int doorway, bool[] visible)
        => (sideA[doorway] >= 0 && visible[sideA[doorway]]) || (sideB[doorway] >= 0 && visible[sideB[doorway]]);

    /// <summary>Fills <paramref name="visible"/> (one flag per room) for a viewer standing at a point. A floor with a single room, or without any, always shows everything.</summary>
    public void Compute(Vector2 viewer, Func<int, bool> passable, bool[] visible)
    {
        if (sections.Length <= 1)
        {
            Array.Fill(visible, true, 0, sections.Length);
            return;
        }

        Array.Clear(current);
        Array.Clear(visible, 0, sections.Length);
        int home = SectionAt(viewer.X, viewer.Y);
        if (home >= 0)
        {
            current[home] = true;
        }

        for (int i = 0; i < doorways.Length; i++)
        {
            if (Opens(i, passable) && InGap(i, viewer))
            {
                MarkCurrent(sideA[i]);
                MarkCurrent(sideB[i]);
            }
        }

        for (int i = 0; i < doorways.Length; i++)
        {
            int a = sideA[i];
            int b = sideB[i];
            if (a < 0 || b < 0 || !Opens(i, passable))
            {
                continue;
            }

            visible[a] |= current[b];
            visible[b] |= current[a];
        }

        for (int i = 0; i < sections.Length; i++)
        {
            visible[i] |= current[i];
        }
    }

    private void MarkCurrent(int section)
    {
        if (section >= 0)
        {
            current[section] = true;
        }
    }

    private int Containing(float x, float y)
    {
        for (int i = 0; i < sections.Length; i++)
        {
            RoomSection section = sections[i];
            if (x >= section.X0 && x < section.X1 && y >= section.Y0 && y < section.Y1)
            {
                return i;
            }
        }

        return -1;
    }
}
