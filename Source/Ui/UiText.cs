namespace Markwardt.ZombieSurvival;

/// <summary>The one source of the small text and compact sizes of the tab pages of the game menu. Builders ask for the design sizes they always did; while a tab page is built (<see cref="Begin"/>) <see cref="UiKit.SetSize"/> and <see cref="UiKit.Button"/> pass them through here, so every page shrinks together and nothing else (dialogue, action marker, toolbar, NPC panels, modal boards) changes. Sizes are whole pixels of the interface layer, so the font stays crisp at every interface size.</summary>
public static class UiText
{
    /// <summary>The share of a design font size a tab page uses.</summary>
    public static readonly float FontFactor = 0.75f;

    /// <summary>The smallest font size of a tab page, in interface pixels. At the 100 percent setting the interface is drawn at twice the canvas, so this is 16 window pixels at 1280x720 and still readable at 640x360.</summary>
    public static readonly int MinimumFont = 8;

    /// <summary>The share of a design button height a tab page uses.</summary>
    public static readonly float HeightFactor = 0.75f;

    /// <summary>The share of a design button width a tab page uses; the text shrinks more than the plate around it.</summary>
    public static readonly float WidthFactor = 0.8f;

    /// <summary>The smallest height of a button of a tab page.</summary>
    public static readonly int MinimumButton = 15;

    /// <summary>The share of a design gap between rows a tab page uses.</summary>
    public static readonly float GapFactor = 0.65f;

    /// <summary>The height of one row of a compact list, such as a location.</summary>
    public static readonly int ListRow = 16;

    /// <summary>Returns what the radio page says before anything was heard; a player who has a base is not told to pick one.</summary>
    public static string RadioSilence(bool baseSet)
        => baseSet ? "Nothing on the air yet. Keep listening: a voice on the old emergency band speaks up when things change." : "Nothing on the air yet. Pick a base and a voice on the old emergency band will start to talk.";

    private static int depth;

    /// <summary>Gets whether a tab page is being built, so sizes come out small.</summary>
    public static bool InPage => depth > 0;

    /// <summary>Starts building a tab page; dispose the result when the page is built.</summary>
    public static IDisposable Begin()
    {
        depth++;
        return new Scope();
    }

    /// <summary>Returns the font size of a tab page for a design size: the share of it, rounded to whole pixels and never under <see cref="MinimumFont"/>, and a size that is small already stays.</summary>
    public static int Page(int design)
        => design <= MinimumFont ? design : Math.Max(MinimumFont, (int)MathF.Floor((design * FontFactor) + 0.5f));

    /// <summary>Returns the font size to use for a design size now: the small one while a tab page is built.</summary>
    public static int Font(int design)
        => InPage ? Page(design) : design;

    /// <summary>Returns the height of a button for a design height now: the small one while a tab page is built.</summary>
    public static int ButtonHeight(int design)
        => InPage && design > 0 ? Math.Max(MinimumButton, (int)MathF.Floor((design * HeightFactor) + 0.5f)) : design;

    /// <summary>Returns the width of a button for a design width now. Zero stays zero: the button is as wide as its text.</summary>
    public static int ButtonWidth(int design)
        => InPage && design > 0 ? (int)MathF.Floor((design * WidthFactor) + 0.5f) : design;

    /// <summary>Returns the gap between the rows of a stack for a design gap: the share of it, never under two pixels, and a gap of two or less (or a negative overlap) stays.</summary>
    public static int Gap(int design)
        => design <= 2 ? design : Math.Max(2, (int)MathF.Floor((design * GapFactor) + 0.5f));

    /// <summary>Tightens the gaps of every box, flow and grid container under a freshly built page with <see cref="Gap"/>. Builders keep writing the gaps they always did.</summary>
    public static void Tighten(Node root)
    {
        switch (root)
        {
            case BoxContainer or FlowContainer or GridContainer:
                Control container = (Control)root;
                foreach (string name in root is GridContainer or FlowContainer ? new[] { "h_separation", "v_separation" } : new[] { "separation" })
                {
                    int gap = container.GetThemeConstant(name);
                    if (gap > 2)
                    {
                        container.AddThemeConstantOverride(name, Gap(gap));
                    }
                }

                break;
        }

        foreach (Node child in root.GetChildren())
        {
            Tighten(child);
        }
    }

    private sealed class Scope : IDisposable
    {
        private bool done;

        public void Dispose()
        {
            if (!done)
            {
                done = true;
                depth--;
            }
        }
    }
}
