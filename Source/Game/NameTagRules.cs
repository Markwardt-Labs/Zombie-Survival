namespace Markwardt.ZombieSurvival;

/// <summary>The pure rule that keeps the name plates of players who stand together from covering each other.</summary>
public static class NameTagRules
{
    /// <summary>The group the name plate sprites are in, so speech bubbles can keep clear of them.</summary>
    public static readonly string GroupName = "name_tags";

    /// <summary>Returns how many plates high the plate at an index sits: each plate, in the order given, takes the lowest row in which it overlaps no earlier plate. Each plate is its middle across the screen and its width.</summary>
    public static int Level(IReadOnlyList<(float X, float Width)> tags, int index)
    {
        int[] levels = new int[index + 1];
        for (int i = 0; i <= index; i++)
        {
            int level = 0;
            while (Enumerable.Range(0, i).Any(j => levels[j] == level && Math.Abs(tags[i].X - tags[j].X) < (tags[i].Width + tags[j].Width) / 2f))
            {
                level++;
            }

            levels[i] = level;
        }

        return levels[index];
    }
}
