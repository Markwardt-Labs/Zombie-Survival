namespace Markwardt.ZombieSurvival;

/// <summary>Character creation and customization: a live preview next to the choices of body, skin, hair, headwear and clothes.</summary>
public sealed partial class CharacterEditor : BoxContainer
{
    /// <summary>The content width below which the editor uses its smaller layout, which is a little less than the full layout needs.</summary>
    public static readonly float CompactBelow = 690f;

    /// <summary>The content width below which the smaller layout also stacks the preview above the choices.</summary>
    public static readonly float NarrowBelow = 460f;

    private readonly Action<SurvivorLook> changed;

    private readonly Action? done;

    private readonly string doneText;

    private readonly bool compact;

    private readonly VBoxContainer options = new();

    private readonly CharacterPreview preview;

    private SurvivorLook look;

    public CharacterEditor(SurvivorLook look, string? name, Action<SurvivorLook> changed, Action<string>? nameChanged = null, Action? done = null, string doneText = "Done", bool compact = false)
    {
        this.compact = compact;
        this.look = look;
        this.changed = changed;
        this.done = done;
        this.doneText = doneText;
        AddThemeConstantOverride("separation", 12);
        bool narrow = compact && MenuMetrics.Compact;
        Vertical = narrow;
        BoxContainer left = narrow ? new HBoxContainer() : new VBoxContainer();
        left.AddThemeConstantOverride("separation", 4);
        preview = new CharacterPreview(look, narrow ? 1.6f : compact ? 2.1f : 3.2f) { SizeFlagsVertical = narrow ? SizeFlags.ShrinkBegin : SizeFlags.ExpandFill };
        left.AddChild(preview);
        GridContainer motions = new() { Columns = narrow ? 2 : compact ? 3 : 6, SizeFlagsVertical = narrow ? SizeFlags.ShrinkCenter : SizeFlags.Fill };
        motions.AddThemeConstantOverride("h_separation", 3);
        motions.AddThemeConstantOverride("v_separation", 3);
        motions.AddChild(UiKit.Button("Idle", () => preview.Loop(AnimClip.Idle), 0, 22));
        motions.AddChild(UiKit.Button("Walk", () => preview.Loop(AnimClip.Walk), 0, 22));
        motions.AddChild(UiKit.Button("Sprint", () => preview.Loop(AnimClip.Run), 0, 22));
        motions.AddChild(UiKit.Button("Search", () => preview.Loop(AnimClip.Search), 0, 22));
        motions.AddChild(UiKit.Button("Swing", preview.Swing, 0, 22));
        motions.AddChild(UiKit.Button("Turn", () =>
        {
            preview.AutoTurn = false;
            preview.Turn();
        }, 0, 22));
        left.AddChild(motions);
        AddChild(left);
        options.AddThemeConstantOverride("separation", 3);
        options.CustomMinimumSize = new Vector2(compact ? 0 : 300, 0);
        VBoxContainer right = new();
        right.AddThemeConstantOverride("separation", 3);
        if (name != null && nameChanged != null)
        {
            HBoxContainer row = new();
            row.AddChild(Caption("Name"));
            LineEdit edit = new() { Text = name, CustomMinimumSize = new Vector2(220, 24), MaxLength = 24 };
            edit.TextChanged += nameChanged.Invoke;
            row.AddChild(edit);
            right.AddChild(row);
        }

        right.AddChild(options);
        AddChild(right);
        Rebuild();
    }

    /// <summary>Returns which layout fits a content width: the compact one (smaller preview and swatches) and, within it, the narrow one that stacks the preview above the choices.</summary>
    public static (bool Compact, bool Narrow) LayoutFor(float room)
        => (room < CompactBelow, room < NarrowBelow);

    /// <summary>Gets the look being edited.</summary>
    public SurvivorLook Look => look;

    /// <summary>Gets the preview.</summary>
    public CharacterPreview Preview => preview;

    /// <summary>Applies a change to the look, updating the preview, the choices and the owner.</summary>
    public void Apply(SurvivorLook newLook)
    {
        look = newLook.Normalized();
        preview.SetLook(look);
        changed(look);
        Rebuild();
    }

    private static Label Caption(string text, bool compact = false)
    {
        Label label = UiKit.Label(text, 13);
        label.CustomMinimumSize = new Vector2(compact ? 58 : 66, 0);
        return label;
    }

    private void Rebuild()
    {
        foreach (Node child in options.GetChildren())
        {
            options.RemoveChild(child);
            child.QueueFree();
        }

        HBoxContainer body = new();
        body.AddThemeConstantOverride("separation", 4);
        body.AddChild(Caption("Body", compact));
        body.AddChild(Choice("Male", !look.Female, () => Apply(look with { Female = false })));
        body.AddChild(Choice("Female", look.Female, () => Apply(look with { Female = true })));
        options.AddChild(body);
        options.AddChild(Swatches("Skin", SurvivorLook.Skins, look.Skin, i => Apply(look with { Skin = i })));
        options.AddChild(Stepper("Hair", SurvivorLook.HairStyleNames, look.HairStyle, i => Apply(look with { HairStyle = i })));
        options.AddChild(Swatches("Hair color", SurvivorLook.HairColors, look.HairColor, i => Apply(look with { HairColor = i })));
        options.AddChild(Stepper("Beard", SurvivorLook.BeardNames, look.Beard, i => Apply(look with { Beard = i })));
        options.AddChild(Stepper("Headwear", SurvivorLook.HeadwearNames, look.Headwear, i => Apply(look with { Headwear = i, Accessory = i == 0 || look.Accessory == 0 || look.Accessory == SurvivorLook.GlassesAccessory ? look.Accessory : 0 })));
        options.AddChild(Stepper("Extra", SurvivorLook.ExtraChoices.Select(c => c.Name).ToArray(), SurvivorLook.ExtraIndex(look.Accessory), i =>
        {
            int accessory = SurvivorLook.ExtraChoices[i].Accessory;
            Apply(look with { Accessory = accessory, Headwear = accessory == 0 || accessory == SurvivorLook.GlassesAccessory ? look.Headwear : 0 });
        }));
        options.AddChild(Stepper("Pack", SurvivorLook.PackChoices.Select(c => c.Name).ToArray(), SurvivorLook.PackIndex(look.Pack), i => Apply(look with { Pack = SurvivorLook.PackChoices[i].Pack })));
        options.AddChild(Stepper("Build", SurvivorLook.BuildChoices.Select(c => c.Name).ToArray(), SurvivorLook.BuildIndex(look.Build), i => Apply(look with { Build = SurvivorLook.BuildChoices[i].Build })));
        options.AddChild(Swatches("Shirt", SurvivorLook.Shirts, look.Shirt, i => Apply(look with { Shirt = i })));
        options.AddChild(Swatches("Pants", SurvivorLook.Pants, look.Pant, i => Apply(look with { Pant = i })));
        HBoxContainer buttons = new();
        buttons.AddThemeConstantOverride("separation", 6);
        Button randomize = UiKit.Button("Randomize", () => Apply(SurvivorLook.Random(new SeededRandom((int)(Time.GetTicksUsec() & 0x7FFFFFFF)))), 0, 24);
        randomize.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        buttons.AddChild(randomize);
        if (done != null)
        {
            Button finish = UiKit.Button(doneText, done, 0, 24);
            finish.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            buttons.AddChild(finish);
        }

        options.AddChild(buttons);
    }

    private static Button Choice(string text, bool selected, Action action)
    {
        return MenuTheme.Selected(UiKit.Button(text, action, 70, 22), selected);
    }

    private HBoxContainer Swatches(string label, Color[] colors, int selected, Action<int> pick)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 3);
        row.AddChild(Caption(label, compact));
        // The colours wrap onto more lines instead of widening the editor, since there are more than twenty of some.
        HFlowContainer flow = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        flow.AddThemeConstantOverride("h_separation", 3);
        flow.AddThemeConstantOverride("v_separation", 3);
        row.AddChild(flow);
        for (int i = 0; i < colors.Length; i++)
        {
            int index = i;
            bool on = i == selected;
            Button swatch = new() { CustomMinimumSize = new Vector2(compact ? 18 : 20, compact ? 18 : 20), FocusMode = FocusModeEnum.None, TooltipText = label };
            swatch.AddThemeStyleboxOverride("normal", UiKit.Box(colors[i], on ? UiKit.Accent : MenuTheme.Ink, on ? 2 : 1, 0, 0));
            swatch.AddThemeStyleboxOverride("hover", UiKit.Box(colors[i], UiKit.Accent, 2, 0, 0));
            swatch.AddThemeStyleboxOverride("pressed", UiKit.Box(colors[i], UiKit.Accent, 2, 0, 0));
            swatch.Pressed += () => pick(index);
            flow.AddChild(swatch);
        }

        return row;
    }

    private HBoxContainer Stepper(string label, string[] names, int selected, Action<int> pick)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 4);
        row.AddChild(Caption(label, compact));
        row.AddChild(UiKit.Button("<", () => pick((selected + names.Length - 1) % names.Length), 24, 22));
        Label value = UiKit.Label(names[selected], 13, UiKit.Accent, false, HorizontalAlignment.Center);
        value.CustomMinimumSize = new Vector2(compact ? 74 : 90, 0);
        row.AddChild(value);
        row.AddChild(UiKit.Button(">", () => pick((selected + 1) % names.Length), 24, 22));
        return row;
    }
}
