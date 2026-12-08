namespace Markwardt.ZombieSurvival;

/// <summary>The small sign over the target of the current interaction: one chip per action, each an icon with the key that does it, on a dark plate with a pointer toward the target. There is one marker; it moves from target to target.</summary>
public sealed partial class ActionMarker : Node2D
{
    private static readonly Color plateColor = new(0.04f, 0.035f, 0.05f, 0.84f);

    private static readonly Color borderColor = new(0.55f, 0.38f, 0.22f, 0.95f);

    private static readonly int baseFontSize = 9;

    private static readonly int labelPad = 3;

    private IReadOnlyList<ActionChip> chips = [];

    private ActionAnchor anchor;

    private Vector2 lastFoot;

    private string signature = string.Empty;

    private string[] labelLines = [];

    private Vector2 size;

    private float shownSeconds;

    private float time;

    public ActionMarker()
    {
        Name = "ActionMarker";
        AddToGroup(GroupName);
        ZAsRelative = false;
        ZIndex = 3500;
        LightMask = 2;
        TextureFilter = TextureFilterEnum.Nearest;
        Visible = false;
    }

    /// <summary>The group the marker is in, so speech bubbles can keep clear of it.</summary>
    public static readonly string GroupName = "action_marker";

    /// <summary>Gets the area the shown marker covers (plate, pointer and labels) in global coordinates, at its resting height with a pixel of margin for its bob, or an empty rectangle while it is hidden.</summary>
    public Rect2 Bounds
    {
        get
        {
            if (!Visible || chips.Count == 0)
            {
                return new Rect2();
            }

            Vector2 rest = GlobalPosition - new Vector2(0f, ActionMarkerLayout.Bob(time));
            return new Rect2(rest + new Vector2(-MathF.Floor(size.X / 2f), -size.Y - 1f), size + new Vector2(0f, 4f));
        }
    }

    /// <summary>Gets whether the marker is shown.</summary>
    public bool Shown => Visible;

    /// <summary>Gets what the marker shows, such as "Open[E] Barricade[R]", or an empty text while it is hidden.</summary>
    public string Summary
        => Visible ? string.Join(' ', chips.Select(c => $"{(c.Blocked ? "!" : string.Empty)}{c.Icon}{(c.Action == null ? string.Empty : $"[{KeyBindings.Label(c.Action)}]")}")) : string.Empty;

    /// <summary>Gets the labels shown above the chips when action labels are on.</summary>
    public IReadOnlyList<string> Labels => labelLines;

    /// <summary>Sets what the marker is for. Pass null to hide it. The marker fades in again when the actions change or the target is another one.</summary>
    public void SetTarget(Interaction? interaction, bool allowed)
    {
        if (interaction == null || !allowed)
        {
            Visible = false;
            signature = string.Empty;
            return;
        }

        IReadOnlyList<ActionChip> next = ActionChips.Build(interaction);
        GameSettings settings = GameSettings.Current;
        string key = string.Join('|', next.Select(c => $"{c.Icon}:{c.Action}:{c.Blocked}:{(settings.ActionLabels ? c.Label : string.Empty)}")) + $"#{KeyBindings.Revision}{settings.ShowKeyHints}{settings.ActionLabels}{settings.HighContrastPrompts}{settings.LargeText}";
        bool moved = lastFoot.DistanceTo(interaction.Anchor.Foot) > 40f;
        anchor = interaction.Anchor;
        lastFoot = anchor.Foot;
        if (key != signature)
        {
            signature = key;
            chips = next;
            Rebuild();
            shownSeconds = 0f;
        }
        else if (moved)
        {
            shownSeconds = 0f;
        }

        Visible = true;
    }

    /// <summary>Moves the marker over its target inside the view, fades it in and bobs it. The ambient color of the scene is undone so the marker stays as bright as the interface.</summary>
    public void Advance(float dt, Rect2 view, Color ambient)
    {
        if (!Visible)
        {
            return;
        }

        shownSeconds += dt;
        time += dt;
        Vector2 spot = ActionMarkerLayout.Place(anchor, size, view);
        Position = new Vector2(MathF.Round(spot.X), MathF.Round(spot.Y + ActionMarkerLayout.Bob(time)));
        Modulate = new Color(Boost(ambient.R), Boost(ambient.G), Boost(ambient.B), ActionMarkerLayout.Opacity(shownSeconds));
    }

    public override void _Draw()
    {
        if (chips.Count == 0)
        {
            return;
        }

        GameSettings settings = GameSettings.Current;
        int plateWidth = ActionMarkerLayout.PlateWidth(chips.Select(ChipWidth).ToList());
        int plateHeight = ActionMarkerLayout.PlateHeight;
        int left = -(plateWidth / 2);
        int top = -plateHeight;
        DrawPlate(new Rect2I(left, top, plateWidth, plateHeight), settings.HighContrastPrompts);
        int x = left + ActionMarkerLayout.Pad;
        int y = top + ActionMarkerLayout.Pad;
        foreach (ActionChip chip in chips)
        {
            DrawTexture(ArtLibrary.ActionGlyph(chip.Icon, chip.Blocked), new Vector2(x, y));
            x += ActionIconArt.Size;
            if (KeyShown(chip))
            {
                Texture2D cap = ArtLibrary.Keycap(KeyBindings.Label(chip.Action!));
                x += ActionMarkerLayout.KeyGap;
                DrawTexture(cap, new Vector2(x, y + ((ActionIconArt.Size - KeycapArt.Height) / 2)));
                x += cap.GetWidth();
            }

            x += ActionMarkerLayout.ChipGap;
        }

        if (labelLines.Length > 0)
        {
            DrawLabels(top);
        }
    }

    private static float Boost(float channel)
        => Math.Clamp(1f / Math.Max(0.25f, channel), 1f, 3f);

    private static bool KeyShown(ActionChip chip)
        => chip.Action != null && !chip.Blocked && GameSettings.Current.ShowKeyHints;

    private int ChipWidth(ActionChip chip)
        => ActionMarkerLayout.ChipWidth(KeyShown(chip) ? KeycapArt.Width(KeyBindings.Label(chip.Action!)) : 0);

    private void Rebuild()
    {
        GameSettings settings = GameSettings.Current;
        int plateWidth = ActionMarkerLayout.PlateWidth(chips.Select(ChipWidth).ToList());
        float width = plateWidth;
        float height = ActionMarkerLayout.PlateHeight;
        labelLines = [];
        if (settings.ActionLabels)
        {
            List<string> lines = [];
            string primary = chips[0].Label;
            if (primary.Length > 0)
            {
                lines.Add(primary);
            }

            string rest = string.Join("   ", chips.Skip(1).Where(c => c.Label.Length > 0).Select(c => KeyShown(c) ? $"{KeyBindings.Label(c.Action!)} {c.Label}" : c.Label));
            if (rest.Length > 0)
            {
                lines.Add(rest);
            }

            labelLines = [.. lines];
            Font font = UiKit.BodyFont;
            int fontSize = Accessibility.FontSize(baseFontSize, settings.LargeText);
            foreach (string line in labelLines)
            {
                width = Math.Max(width, font.GetStringSize(line, HorizontalAlignment.Left, -1f, fontSize).X + (2 * labelPad));
            }

            height += LabelHeight();
        }

        size = new Vector2(width, height);
        QueueRedraw();
    }

    private float LabelHeight()
    {
        int fontSize = Accessibility.FontSize(baseFontSize, GameSettings.Current.LargeText);
        return (labelLines.Length * (UiKit.BodyFont.GetHeight(fontSize) + 1f)) + (2 * labelPad) + 1f;
    }

    private void DrawPlate(Rect2I rect, bool border)
    {
        Color outer = border ? borderColor : plateColor;
        DrawRect(new Rect2(rect.Position.X + 1, rect.Position.Y, rect.Size.X - 2, rect.Size.Y), outer);
        DrawRect(new Rect2(rect.Position.X, rect.Position.Y + 1, rect.Size.X, rect.Size.Y - 2), outer);
        if (border)
        {
            Color fill = new(0.04f, 0.035f, 0.05f, 0.96f);
            DrawRect(new Rect2(rect.Position.X + 1, rect.Position.Y + 1, rect.Size.X - 2, rect.Size.Y - 2), fill);
        }

        Color tail = border ? borderColor : plateColor;
        DrawRect(new Rect2(-2, 0, 5, 1), tail);
        DrawRect(new Rect2(-1, 1, 3, 1), tail);
        DrawRect(new Rect2(0, 2, 1, 1), tail);
    }

    private void DrawLabels(int plateTop)
    {
        Font font = UiKit.BodyFont;
        int fontSize = Accessibility.FontSize(baseFontSize, GameSettings.Current.LargeText);
        float height = LabelHeight();
        float width = size.X;
        Rect2 box = new(-MathF.Floor(width / 2f), plateTop - height - 1f, width, height);
        Color fill = new(0.04f, 0.035f, 0.05f, 0.84f);
        DrawRect(new Rect2(box.Position.X + 1, box.Position.Y, box.Size.X - 2, box.Size.Y), fill);
        DrawRect(new Rect2(box.Position.X, box.Position.Y + 1, box.Size.X, box.Size.Y - 2), fill);
        float baseline = box.Position.Y + labelPad + font.GetAscent(fontSize);
        for (int i = 0; i < labelLines.Length; i++)
        {
            Color color = i == 0 ? UiKit.Text : UiKit.Muted;
            float lineWidth = font.GetStringSize(labelLines[i], HorizontalAlignment.Left, -1f, fontSize).X;
            DrawString(font, new Vector2(MathF.Round(box.Position.X + ((box.Size.X - lineWidth) / 2f)), MathF.Round(baseline)), labelLines[i], HorizontalAlignment.Left, -1f, fontSize, color);
            baseline += font.GetHeight(fontSize) + 1f;
        }
    }
}
