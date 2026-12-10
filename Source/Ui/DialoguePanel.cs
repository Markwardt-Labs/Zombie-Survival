namespace Markwardt.ZombieSurvival;

/// <summary>The conversation box in the lower part of the screen: a framed portrait of the speaker with a Leave button, a nameplate, the words typed out on a page, and numbered choices as a list with their costs shown as items; a long list scrolls. It exists only while a talk runs, sits in the interface layer so it scales with the interface size, slides and fades in, and leaves the world visible and running behind it. While a panel of the speaker is open over the talk the box hides and takes no keys.</summary>
public sealed partial class DialoguePanel : Control
{
    private static readonly float margin = 6f;

    private static readonly float widestText = 420f;

    private static readonly float narrowestText = 200f;

    private static readonly float slideStart = 10f;

    private static readonly int shownRows = 5;

    private static readonly float leastList = 48f;

    private readonly DialogueSession session;

    private readonly Action<int> choose;

    private readonly Action leave;

    private readonly PanelContainer frame = UiKit.Frame(8);

    private readonly Label text = UiKit.Label(string.Empty, 12, UiKit.Text);

    private readonly Label name;

    private readonly Label title;

    private readonly Button leaveButton;

    private readonly Control caret = new() { CustomMinimumSize = new Vector2(8f, 6f), MouseFilter = MouseFilterEnum.Ignore };

    private readonly PanelContainer speech = new() { MouseFilter = MouseFilterEnum.Ignore };

    private readonly HBoxContainer header = new() { MouseFilter = MouseFilterEnum.Ignore };

    private Label? hint;

    private float hintWidth;

    private readonly ScrollContainer list = new() { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };

    private readonly VBoxContainer options = new() { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill };

    private readonly List<(PickRow Row, HBoxContainer Line, Label Words)> rows = [];

    private Vector2? keyedMouse;

    private string shownText = string.Empty;

    private float typed;

    private float clock;

    private float slide = slideStart;

    private int highlight;

    private bool hidden;

    private bool covered;

    /// <summary>Creates the panel for a running conversation. The two actions are called with the index of a taken choice and when the player leaves.</summary>
    public DialoguePanel(DialogueSession session, DialogueSpeaker speaker, Action<int> choose, Action leave)
    {
        this.session = session;
        this.choose = choose;
        this.leave = leave;
        Name = "DialoguePanel";
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.TopLeft);
        AddChild(frame);
        frame.MouseFilter = MouseFilterEnum.Stop;
        HBoxContainer row = new() { MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        frame.AddChild(row);
        VBoxContainer side = new() { MouseFilter = MouseFilterEnum.Ignore };
        side.AddThemeConstantOverride("separation", 4);
        side.AddChild(new PanelPortrait(speaker.Look, new Vector2(NpcPanelLayout.PortraitWidth, 66f), 1.5f));
        side.AddChild(new Control { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore });
        leaveButton = UiKit.Button("Leave", () => this.leave(), (int)NpcPanelLayout.PortraitWidth, 20);
        UiKit.SetSize(leaveButton, 11);
        side.AddChild(leaveButton);
        row.AddChild(side);
        VBoxContainer column = new() { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 3);
        row.AddChild(column);
        header.AddThemeConstantOverride("separation", 6);
        name = UiKit.Label(speaker.Name, 14, UiKit.Accent, true);
        title = UiKit.Label(speaker.Title, 10, UiKit.Muted);
        header.AddChild(name);
        header.AddChild(title);
        string cue = PanelText.Cue(session.Visits, session.Trust);
        if (cue.Length > 0)
        {
            header.AddChild(UiKit.Label(cue, 9, MenuTheme.Faint));
        }

        if (GameSettings.Current.ShowKeyHints)
        {
            // The hint takes the spare room and is drawn whole or not at all (it keeps its place so the header never changes height) when the box is too narrow for it, so it never widens the box or shows half of itself.
            hint = UiKit.Label($"{KeyBindings.Label(GameInput.Interact)} next    1 to 9 choose    Esc leave", 10, MenuTheme.Faint, false, HorizontalAlignment.Right);
            hint.ClipText = true;
            hint.TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis;
            hint.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            hintWidth = hint.GetThemeFont("font").GetStringSize(hint.Text, HorizontalAlignment.Left, -1, hint.GetThemeFontSize("font_size")).X;
            header.AddChild(hint);

            // Keeps the end of the hint off the stitched edge of the frame.
            header.AddChild(new Control { CustomMinimumSize = new Vector2(1f, 0f), MouseFilter = MouseFilterEnum.Ignore });
        }

        column.AddChild(header);
        speech.AddThemeStyleboxOverride("panel", MenuTheme.PaperBox(6));
        text.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        text.CustomMinimumSize = new Vector2(widestText, 46);
        speech.AddChild(text);
        column.AddChild(speech);
        caret.Draw += () => caret.DrawColoredPolygon([new Vector2(0f, 0f), new Vector2(8f, 0f), new Vector2(4f, 6f)], MenuTheme.Brass);
        speech.AddChild(caret);
        caret.SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
        caret.SizeFlagsVertical = SizeFlags.ShrinkEnd;
        options.AddThemeConstantOverride("separation", 0);
        list.AddChild(options);
        column.AddChild(list);
        Refresh();
    }

    public override void _Ready()
        => UiKit.FadeIn(this);

    /// <summary>Gets whether the words are still being typed out.</summary>
    public bool Typing => Shown < text.Text.Length;

    /// <summary>Gets how many characters of the words show.</summary>
    public int Shown => DialogueRules.CharsShown(text.Text.Length, typed, GameSettings.Current.DialogueSpeed);

    /// <summary>Gets the frame, for audits.</summary>
    public Control Frame => frame;

    /// <summary>Gets the scrolling list of choices, for audits.</summary>
    public ScrollContainer Choices => list;

    /// <summary>Gets the choice the keys are on.</summary>
    public int Selected => highlight;

    /// <summary>Gets where the box is drawn on the screen, in base canvas units.</summary>
    public Rect2 ShownRect
    {
        get
        {
            Transform2D transform = frame.GetGlobalTransformWithCanvas();
            Vector2 a = transform * Vector2.Zero;
            Vector2 b = transform * frame.Size;
            return new Rect2(a, b - a);
        }
    }

    /// <summary>Hides the box while a panel of the speaker is open over the talk, or shows it again.</summary>
    public void Cover(bool on)
    {
        covered = on;
        Visible = !on;
        if (!on)
        {
            Refresh();
        }
    }

    /// <summary>Shows the node the session is at. The words start typing again when they changed.</summary>
    public void Refresh()
    {
        if (session.Text != shownText)
        {
            shownText = session.Text;
            typed = 0f;
            highlight = 0;
            list.ScrollVertical = 0;
        }

        text.Text = session.Text;
        highlight = Math.Clamp(highlight, 0, Math.Max(0, session.Options.Count - 1));
        BuildOptions();
        Apply();
    }

    /// <summary>Finishes typing the words at once.</summary>
    public void Skip()
    {
        typed = float.MaxValue / 2f;
        Apply();
    }

    /// <summary>Takes the choice at a position of the list, when the words are done and the choice can be taken.</summary>
    public void Pick(int index)
    {
        if (Typing)
        {
            Skip();
            return;
        }

        if (index >= 0 && index < session.Options.Count && session.Options[index].Enabled)
        {
            choose(index);
        }
    }

    public override void _Process(double delta)
    {
        if (covered)
        {
            return;
        }

        clock += (float)delta;
        if (Typing)
        {
            typed += (float)delta;
            Apply();
        }

        caret.Modulate = new Color(1f, 1f, 1f, Typing ? 0f : 0.5f + (0.5f * MathF.Sin(clock * 5f)));
        Control? parent = GetParentOrNull<Control>();
        if (parent == null || parent.Size.X <= 0f)
        {
            return;
        }

        Vector2 screen = parent.Size;
        SizeList(screen.Y);
        Vector2 size = frame.GetCombinedMinimumSize();
        float width = DialogueLayout.TextWidth(screen.X - (margin * 2f), size.X - text.CustomMinimumSize.X, widestText, narrowestText);
        if (!Mathf.IsEqualApprox(width, text.CustomMinimumSize.X))
        {
            // Narrow interfaces wrap the words in a narrower column instead of shrinking the box, so the text stays at whole pixels.
            text.CustomMinimumSize = new Vector2(width, text.CustomMinimumSize.Y);
            frame.ResetSize();
            size = frame.GetCombinedMinimumSize();
        }

        if (hint != null)
        {
            float spare = text.CustomMinimumSize.X - name.GetMinimumSize().X - title.GetMinimumSize().X - 31f;
            hint.Modulate = new Color(1f, 1f, 1f, spare >= hintWidth + 4f ? 1f : 0f);
        }

        float scale = DialogueLayout.BoxScale(screen, size, margin);
        slide = Mathf.MoveToward(slide, 0f, (float)delta * 90f);
        frame.Size = size;
        frame.Scale = new Vector2(scale, scale);
        frame.Position = DialogueLayout.BoxPosition(screen, size * scale, margin) + new Vector2(0f, MathF.Round(slide));
    }

    public override void _Input(InputEvent @event)
    {
        // Taken before anything runs: leaving or taking a row can remove the panel from the tree, which then has no viewport.
        Viewport viewport = GetViewport();
        if (covered)
        {
            return;
        }

        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click && Typing && ShownRect.HasPoint(click.GlobalPosition))
        {
            Skip();
            viewport.SetInputAsHandled();
            return;
        }

        if (@event is not InputEventKey { Pressed: true, Echo: false } key)
        {
            return;
        }

        if (@event.IsActionPressed(GameInput.Pause))
        {
            leave();
        }
        else if (key.PhysicalKeycode is >= Key.Key1 and <= Key.Key9)
        {
            Pick((int)key.PhysicalKeycode - (int)Key.Key1);
        }
        else if (@event.IsActionPressed(GameInput.Interact) || key.PhysicalKeycode is Key.Space or Key.Enter or Key.KpEnter)
        {
            Pick(highlight);
        }
        else if (@event.IsActionPressed(GameInput.Up) || @event.IsActionPressed(GameInput.Down))
        {
            int step = @event.IsActionPressed(GameInput.Down) ? 1 : -1;
            int count = session.Options.Count;
            if (count > 0 && !Typing)
            {
                Highlight((highlight + step + count) % count);
                keyedMouse = GetGlobalMousePosition();
                list.EnsureControlVisible(rows[highlight].Row);
            }
        }
        else if (@event.IsActionPressed(GameInput.Menu) || @event.IsActionPressed(GameInput.Inventory) || @event.IsActionPressed(GameInput.Journal))
        {
            // The game menu does not open over a talk.
        }
        else
        {
            return;
        }

        viewport.SetInputAsHandled();
    }

    private void Apply()
    {
        text.VisibleCharacters = Shown;
        bool wait = Typing;
        if (wait != hidden)
        {
            hidden = wait;
            list.Modulate = new Color(1, 1, 1, wait ? 0f : 1f);
            BuildOptions();
        }
    }

    private void BuildOptions()
    {
        rows.Clear();
        foreach (Node child in options.GetChildren())
        {
            options.RemoveChild(child);
            child.QueueFree();
        }

        for (int i = 0; i < session.Options.Count; i++)
        {
            options.AddChild(OptionRow(i, session.Options[i]));
        }
    }

    private PickRow OptionRow(int index, DialogueOption option)
    {
        bool lit = index == highlight && !hidden;
        int position = index;
        PickRow row = new(false, 2)
        {
            Enabled = option.Enabled && !hidden,
            Lit = lit,
            Clicked = () => Pick(position),
            Use = () => Pick(position),
            MouseFilter = hidden ? MouseFilterEnum.Ignore : MouseFilterEnum.Stop,
            Hovered = () =>
            {
                // A row the keys scrolled under a resting mouse does not take the selection back.
                if (highlight != position && !Typing && GetGlobalMousePosition() != keyedMouse)
                {
                    Highlight(position);
                }
            },
        };
        HBoxContainer line = new() { MouseFilter = MouseFilterEnum.Ignore };
        line.AddThemeConstantOverride("separation", 5);
        row.AddChild(line);
        line.AddChild(PanelParts.Badge(index + 1, lit, option.Enabled));
        // A wrapping label measures its height at the width it has, which for a new one is its least width: it is given about the width it will get, or the box jumps for the frame before the containers lay it out.
        float wide = Math.Max(40f, text.CustomMinimumSize.X - 60f - (option.Price.Count * 48f));
        VBoxContainer words = new() { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsHorizontal = SizeFlags.ExpandFill, CustomMinimumSize = new Vector2(wide, 0f) };
        words.AddThemeConstantOverride("separation", 0);
        Label choice = UiKit.Label(option.Display, 12, WordColor(option.Enabled, lit));
        choice.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        choice.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        choice.CustomMinimumSize = new Vector2(wide, 0f);
        words.AddChild(choice);
        if (option.Reason != null && !option.Enabled)
        {
            Label reason = UiKit.Label(option.Reason, 9, MenuTheme.Faint);
            reason.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            reason.CustomMinimumSize = new Vector2(wide, 0f);
            words.AddChild(reason);
        }

        line.AddChild(words);
        if (option.Price.Count > 0)
        {
            HBoxContainer chips = new() { MouseFilter = MouseFilterEnum.Ignore, SizeFlagsVertical = SizeFlags.ShrinkCenter };
            chips.AddThemeConstantOverride("separation", 4);
            foreach (ItemAmount cost in option.Price)
            {
                chips.AddChild(PanelParts.Chip(cost.Item, cost.Count, session.Count(cost.Item), true));
            }

            line.AddChild(chips);
        }

        rows.Add((row, line, choice));
        return row;
    }

    private static Color WordColor(bool enabled, bool lit)
        => !enabled ? MenuTheme.Faint : lit ? UiKit.Accent : UiKit.Text;

    // Restyles the two rows in place: rebuilt rows have no position until the next layout, so the list could not scroll to them.
    private void Highlight(int index)
    {
        int old = highlight;
        highlight = index;
        Restyle(old);
        Restyle(index);
    }

    private void Restyle(int index)
    {
        if (index < 0 || index >= rows.Count)
        {
            return;
        }

        (PickRow row, HBoxContainer line, Label words) = rows[index];
        DialogueOption option = session.Options[index];
        bool lit = index == highlight && !hidden;
        row.Lit = lit;
        words.AddThemeColorOverride("font_color", WordColor(option.Enabled, lit));
        Node badge = line.GetChild(0);
        line.RemoveChild(badge);
        badge.QueueFree();
        Control fresh = PanelParts.Badge(index + 1, lit, option.Enabled);
        line.AddChild(fresh);
        line.MoveChild(fresh, 0);
    }

    // The list is as tall as its first rows, less when the screen is too low for that; the rest scrolls.
    private void SizeList(float screenHeight)
    {
        float chrome = header.GetCombinedMinimumSize().Y + speech.GetCombinedMinimumSize().Y + 6f + frame.GetThemeStylebox("panel").GetMinimumSize().Y;
        float room = (screenHeight * 0.66f) - chrome;
        float leading = DialogueLayout.WholeRows([.. rows.Select(r => r.Row.GetCombinedMinimumSize().Y)], shownRows, room);
        float height = DialogueLayout.ListHeight(options.GetCombinedMinimumSize().Y, leading, room, leastList);
        if (!Mathf.IsEqualApprox(height, list.CustomMinimumSize.Y))
        {
            list.CustomMinimumSize = new Vector2(0f, height);
            frame.ResetSize();
        }
    }
}
