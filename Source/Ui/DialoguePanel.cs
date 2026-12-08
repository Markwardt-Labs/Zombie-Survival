namespace Markwardt.ZombieSurvival;

/// <summary>The conversation box in the lower part of the screen: a portrait of the speaker, their name and role, the words typed out, and numbered choices. It exists only while a talk runs, sits in the interface layer so it scales with the interface size, and leaves the world visible and running behind it.</summary>
public sealed partial class DialoguePanel : Control
{
    private static readonly float margin = 6f;

    private static readonly float widestText = 430f;

    private static readonly float narrowestText = 200f;

    private readonly DialogueSession session;

    private readonly Action<int> choose;

    private readonly Action leave;

    private readonly PanelContainer frame = UiKit.Frame(8);

    private readonly Label text = UiKit.Label(string.Empty, 12, UiKit.Text);

    private readonly Label name;

    private readonly Label title;

    private readonly Button leaveButton;

    private Label? hint;

    private float hintWidth;

    private readonly VBoxContainer options = new() { MouseFilter = MouseFilterEnum.Ignore };

    private string shownText = string.Empty;

    private float typed;

    private int highlight;

    private bool hidden;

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
        row.AddThemeConstantOverride("separation", 10);
        frame.AddChild(row);
        VBoxContainer portrait = new() { MouseFilter = MouseFilterEnum.Ignore };
        portrait.AddChild(new CharacterPreview(speaker.Look, 1f));
        row.AddChild(portrait);
        VBoxContainer column = new() { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 3);
        row.AddChild(column);
        HBoxContainer header = new() { MouseFilter = MouseFilterEnum.Ignore };
        header.AddThemeConstantOverride("separation", 6);
        name = UiKit.Label(speaker.Name, 14, UiKit.Accent, true);
        title = UiKit.Label(speaker.Title, 11, UiKit.Muted);
        header.AddChild(name);
        header.AddChild(title);
        if (GameSettings.Current.ShowKeyHints)
        {
            // The hint takes the spare room and is drawn whole or not at all (it keeps its place so the Leave button stays at the right) when the box is too narrow for it, so it never widens the box or shows half of itself.
            hint = UiKit.Label($"{KeyBindings.Label(GameInput.Interact)} next    1 to 5 choose    Esc leave", 10, MenuTheme.Faint, false, HorizontalAlignment.Right);
            hint.ClipText = true;
            hint.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            hintWidth = hint.GetThemeFont("font").GetStringSize(hint.Text, HorizontalAlignment.Left, -1, hint.GetThemeFontSize("font_size")).X;
            header.AddChild(hint);
        }
        else
        {
            header.AddChild(new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore });
        }

        leaveButton = UiKit.Button("Leave", () => this.leave(), 48, 18);
        header.AddChild(leaveButton);
        column.AddChild(header);
        text.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        text.CustomMinimumSize = new Vector2(widestText, 46);
        column.AddChild(text);
        options.AddThemeConstantOverride("separation", 0);
        column.AddChild(options);
        Refresh();
    }

    public override void _Ready()
        => UiKit.FadeIn(this);

    /// <summary>Gets whether the words are still being typed out.</summary>
    public bool Typing => Shown < text.Text.Length;

    /// <summary>Gets how many characters of the words show.</summary>
    public int Shown => DialogueRules.CharsShown(text.Text.Length, typed, GameSettings.Current.DialogueSpeed);

    /// <summary>Gets the index of the highlighted choice.</summary>
    public int Highlight => highlight;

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

    /// <summary>Shows the node the session is at. The words start typing again when they changed.</summary>
    public void Refresh()
    {
        if (session.Text != shownText)
        {
            shownText = session.Text;
            typed = 0f;
            highlight = 0;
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
        if (Typing)
        {
            typed += (float)delta;
            Apply();
        }

        Control? parent = GetParentOrNull<Control>();
        if (parent == null || parent.Size.X <= 0f)
        {
            return;
        }

        Vector2 screen = parent.Size;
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
            float spare = text.CustomMinimumSize.X - name.GetMinimumSize().X - title.GetMinimumSize().X - leaveButton.GetCombinedMinimumSize().X - 18f;
            hint.Modulate = new Color(1f, 1f, 1f, spare >= hintWidth + 4f ? 1f : 0f);
        }

        float scale = Math.Clamp(Math.Min((screen.X - (margin * 2f)) / size.X, screen.Y * 0.66f / size.Y), 0.5f, 1f);
        frame.Size = size;
        frame.Scale = new Vector2(scale, scale);
        frame.Position = new Vector2(MathF.Round((screen.X - (size.X * scale)) / 2f), MathF.Round(screen.Y - (size.Y * scale) - margin));
    }

    public override void _Input(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } click && Typing && ShownRect.HasPoint(click.GlobalPosition))
        {
            Skip();
            GetViewport().SetInputAsHandled();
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
                highlight = (highlight + step + count) % count;
                BuildOptions();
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

        GetViewport().SetInputAsHandled();
    }

    private void Apply()
    {
        text.VisibleCharacters = Shown;
        bool wait = Typing;
        if (wait != hidden)
        {
            hidden = wait;
            options.Modulate = new Color(1, 1, 1, wait ? 0f : 1f);
            BuildOptions();
        }
    }

    private void BuildOptions()
    {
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

    private Button OptionRow(int index, DialogueOption option)
    {
        string label = option.IsMore ? $"{index + 1}  More..." : $"{index + 1}  {option.Text}";
        if (option.Reason != null)
        {
            label += $"  ({option.Reason})";
        }

        Button row = new()
        {
            Text = label,
            Flat = true,
            Alignment = HorizontalAlignment.Left,
            FocusMode = FocusModeEnum.None,
            Disabled = !option.Enabled,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
            CustomMinimumSize = new Vector2(0, 15),
            MouseFilter = hidden ? MouseFilterEnum.Ignore : MouseFilterEnum.Stop,
            MouseDefaultCursorShape = CursorShape.PointingHand,
        };
        UiKit.SetSize(row, 12);
        bool lit = index == highlight && !hidden;
        row.AddThemeColorOverride("font_color", lit ? UiKit.Accent : UiKit.Text);
        row.AddThemeColorOverride("font_hover_color", UiKit.Accent);
        row.AddThemeColorOverride("font_pressed_color", UiKit.Accent);
        row.AddThemeColorOverride("font_disabled_color", MenuTheme.Faint);
        StyleBoxFlat shade = UiKit.Box(new Color(0.95f, 0.76f, 0.43f, 0.14f), new Color(0, 0, 0, 0), 0, 2, 2);
        StyleBoxEmpty none = new();
        row.AddThemeStyleboxOverride("normal", lit ? shade : none);
        row.AddThemeStyleboxOverride("hover", shade);
        row.AddThemeStyleboxOverride("pressed", shade);
        row.AddThemeStyleboxOverride("disabled", none);
        row.AddThemeStyleboxOverride("focus", none);
        int position = index;
        row.Pressed += () => Pick(position);
        row.MouseEntered += () =>
        {
            if (highlight != position && !Typing)
            {
                highlight = position;
                BuildOptions();
            }
        };
        return row;
    }
}
