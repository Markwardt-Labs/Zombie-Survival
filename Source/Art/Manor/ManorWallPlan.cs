namespace Markwardt.ZombieSurvival;

/// <summary>What is on a wall of the manor over its damask and wainscot.</summary>
public enum ManorWallKind
{
    /// <summary>A framed portrait.</summary>
    Portrait,

    /// <summary>A framed landscape.</summary>
    Landscape,

    /// <summary>The unfaded square and the nail where a picture was taken down.</summary>
    Ghost,

    /// <summary>A brass wall light with a candle burnt low.</summary>
    Sconce,

    /// <summary>A drawing or a note pinned up.</summary>
    Drawing,

    /// <summary>Paper torn away and the plaster broken to the laths.</summary>
    PlasterHole,

    /// <summary>A hole papered over with whatever paper there was.</summary>
    PaperPatch,

    /// <summary>Boards nailed across a break.</summary>
    BoardedBreak,

    /// <summary>A long crack run full of pale filler.</summary>
    FilledCrack,

    /// <summary>A wainscot panel replaced with raw wood.</summary>
    NewPanel,

    /// <summary>A wainscot panel kicked in.</summary>
    SplitPanel,

    /// <summary>Days counted in chalk on the wainscot.</summary>
    Tally,
}

/// <summary>One thing on a wall of the manor.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Area">Where it hangs, in room coordinates.</param>
/// <param name="Look">Which of its pictures it is.</param>
public readonly record struct ManorWallPiece(ManorWallKind Kind, Rect2 Area, int Look);

/// <summary>The pure, seeded plan of the walls of the manor: portraits and wall lights, the marks of what has gone, and the damage and repairs of a house that is lived in as a base. Only paint, so every peer sees the same.</summary>
public static class ManorWallPlan
{
    /// <summary>The width of a panel of the wainscot.</summary>
    public static readonly int PanelWidth = 16;

    /// <summary>Returns the pieces on the back wall of one room.</summary>
    /// <param name="left">Left edge of the room, where its panels start.</param>
    /// <param name="right">Right edge of the room.</param>
    /// <param name="seed">The seed of the room.</param>
    /// <param name="taken">Windows, doors, stairs and the furniture and wall pieces the room was built with, which nothing is planned over.</param>
    public static IReadOnlyList<ManorWallPiece> Plan(float left, float right, int seed, IReadOnlyList<Rect2> taken)
    {
        List<ManorWallPiece> pieces = [];
        float width = right - left;
        if (width < 80f)
        {
            return pieces;
        }

        SeededRandom random = SeededRandom.From(seed, 9871);
        int rooms = Math.Max(1, (int)MathF.Round(width / 320f));

        void Add(ManorWallKind kind, int w, int h, int minY, int maxY, int look)
        {
            for (int attempt = 0; attempt < 24; attempt++)
            {
                float x = left + 18f + MathF.Floor(random.Float() * Math.Max(0f, width - 36f - w));
                Rect2 area = new(x, random.Int(minY, maxY + 1), w, h);
                if (!taken.Any(t => t.Grow(3f).Intersects(area)) && !pieces.Any(p => p.Area.Grow(7f).Intersects(area)))
                {
                    pieces.Add(new ManorWallPiece(kind, area, look));
                    return;
                }
            }
        }

        void Panel(ManorWallKind kind, int look)
        {
            int panels = (int)(width / PanelWidth);
            for (int attempt = 0; attempt < 24 && panels > 2; attempt++)
            {
                Rect2 area = new(left + (random.Int(1, panels - 1) * PanelWidth) + 2f, 69f, PanelWidth - 4, 20f);
                if (!taken.Any(t => t.Grow(2f).Intersects(area)) && !pieces.Any(p => p.Area.Grow(2f).Intersects(area)))
                {
                    pieces.Add(new ManorWallPiece(kind, area, look));
                    return;
                }
            }
        }

        for (int room = 0; room < rooms; room++)
        {
            // The wide things first, while there is wall for them.
            Add(ManorWallKind.Landscape, 40, 28, 18, 24, random.Int(0, 4));
            Add(ManorWallKind.Portrait, 24, 32, 16, 21, random.Int(0, 4));
            Add(ManorWallKind.Portrait, 24, 32, 16, 21, random.Int(0, 4));

            switch (random.Int(0, 3))
            {
                case 0:
                    Add(ManorWallKind.PlasterHole, random.Int(22, 34), random.Int(18, 28), 22, 30, random.Int(0, 1000));
                    break;
                case 1:
                    Add(ManorWallKind.BoardedBreak, 30, 24, 24, 32, random.Int(0, 1000));
                    break;
                default:
                    Add(ManorWallKind.PaperPatch, random.Int(20, 32), random.Int(20, 30), 20, 28, random.Int(0, 1000));
                    break;
            }

            Add(ManorWallKind.FilledCrack, random.Int(20, 30), random.Int(30, 46), 11, 13, random.Int(0, 1000));
            Add(ManorWallKind.Sconce, 10, 20, 26, 30, random.Int(0, 3));
            if (random.Chance(0.7f))
            {
                Add(ManorWallKind.Ghost, 22, 28, 18, 24, 0);
            }

            if (random.Chance(0.75f))
            {
                Add(ManorWallKind.Drawing, 14, 16, 34, 40, random.Int(0, 4));
            }

            Panel(ManorWallKind.NewPanel, random.Int(0, 1000));
            Panel(random.Chance(0.5f) ? ManorWallKind.SplitPanel : ManorWallKind.NewPanel, random.Int(0, 1000));
            if (random.Chance(0.6f))
            {
                Panel(ManorWallKind.Tally, random.Int(0, 1000));
            }
        }

        return pieces;
    }
}
