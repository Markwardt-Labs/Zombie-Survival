namespace Markwardt.ZombieSurvival;

/// <summary>Character creation and customization in one compact block: the figure standing still next to a Head and a Clothes list of choices and the color swatches that go with the list shown.</summary>
public sealed partial class CharacterEditor : BoxContainer
{
    /// <summary>The content width under which the color swatches go below the other choices instead of beside them.</summary>
    public static readonly float FullWidth = 450f;

    private static readonly int swatchesPerRow = 12;

    private static readonly float paletteWidth = 189f;

    private readonly Action<SurvivorLook> changed;

    private readonly VBoxContainer choices = new();

    private readonly VBoxContainer colors = new();

    private readonly CharacterPreview preview;

    private SurvivorLook look;

    private bool clothes;

    /// <summary>Creates the editor. With a name and <paramref name="nameChanged"/> it also holds the name field; <paramref name="stacked"/> puts the colors under the choices for a narrow page.</summary>
    public CharacterEditor(SurvivorLook look, Action<SurvivorLook> changed, string? name = null, Action<string>? nameChanged = null, bool stacked = false)
    {
        this.look = look;
        this.changed = changed;
        AddThemeConstantOverride("separation", 8);
        VBoxContainer figure = new();
        figure.AddThemeConstantOverride("separation", 4);
        preview = new CharacterPreview(look, 1.4f) { AutoTurn = false, SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
        figure.AddChild(preview);
        if (name != null && nameChanged != null)
        {
            figure.AddChild(UiKit.Label("Name", 10, UiKit.Muted, false, HorizontalAlignment.Center));
            LineEdit edit = new() { Text = name, CustomMinimumSize = new Vector2(84, 22), MaxLength = 24, Alignment = HorizontalAlignment.Center };
            edit.AddThemeFontSizeOverride("font_size", 12);
            edit.TextChanged += nameChanged.Invoke;
            figure.AddChild(edit);
        }

        figure.AddChild(UiKit.Button("Randomize", () => Apply(SurvivorLook.RandomOutfit(new SeededRandom((int)(Time.GetTicksUsec() & 0x7FFFFFFF)))), 84, 22));
        AddChild(figure);
        BoxContainer rest = stacked ? new VBoxContainer() : new HBoxContainer();
        rest.AddThemeConstantOverride("separation", stacked ? 4 : 8);
        choices.AddThemeConstantOverride("separation", 2);
        colors.AddThemeConstantOverride("separation", 6);
        choices.CustomMinimumSize = new Vector2(0, 152);
        colors.CustomMinimumSize = new Vector2(paletteWidth, 0);
        rest.AddChild(choices);
        rest.AddChild(colors);
        AddChild(rest);
        Rebuild();
    }

    /// <summary>Returns whether a content width is too narrow for the colors beside the choices; zero means the width is not limited.</summary>
    public static bool StacksIn(float room)
        => room > 0f && room < FullWidth;

    /// <summary>Gets the look being edited.</summary>
    public SurvivorLook Look => look;

    /// <summary>Gets the preview.</summary>
    public CharacterPreview Preview => preview;

    /// <summary>Gets whether the clothes choices are shown instead of the head and body ones.</summary>
    public bool ShowingClothes => clothes;

    /// <summary>Switches between the head and body choices and the clothes, so neither list needs scrolling.</summary>
    public void ShowClothes(bool show)
    {
        clothes = show;
        Rebuild();
    }

    /// <summary>Applies a change to the look, updating the preview, the choices and the owner. Garments are dropped, since in the game the body slot shows the worn armor.</summary>
    public void Apply(SurvivorLook newLook)
    {
        look = newLook.Normalized() with { Helmet = 0, Vest = 0 };
        preview.SetLook(look);
        changed(look);
        Rebuild();
    }

    private static Label Caption(string text, float width)
    {
        Label label = UiKit.Label(text, 12);
        label.CustomMinimumSize = new Vector2(width, 0);
        return label;
    }

    private static void Empty(Node box)
    {
        foreach (Node child in box.GetChildren())
        {
            box.RemoveChild(child);
            child.QueueFree();
        }
    }

    private void Rebuild()
    {
        Empty(choices);
        Empty(colors);
        HBoxContainer tabs = new();
        tabs.AddThemeConstantOverride("separation", 3);
        tabs.AddChild(Choice("Head", !clothes, () => ShowClothes(false), 85));
        tabs.AddChild(Choice("Clothes", clothes, () => ShowClothes(true), 85));
        choices.AddChild(tabs);
        if (clothes)
        {
            choices.AddChild(Stepper("Top", SurvivorLook.TopNames, look.Top, i => Apply(look with { Top = i })));
            choices.AddChild(Stepper("Legs", SurvivorLook.LegsNames, look.Legs, i => Apply(look with { Legs = i })));
            choices.AddChild(Stepper("Shoes", SurvivorLook.ShoeNames, look.Shoes, i => Apply(look with { Shoes = i })));
            choices.AddChild(Stepper("Neck", SurvivorLook.NeckNames, look.Neck, i => Apply(look with { Neck = i })));
            choices.AddChild(Stepper("Pack", SurvivorLook.PackChoices.Select(c => c.Name).ToArray(), SurvivorLook.PackIndex(look.Pack), i => Apply(look with { Pack = SurvivorLook.PackChoices[i].Pack })));
            colors.AddChild(Swatches("Shirt", SurvivorLook.Shirts, look.Shirt, i => Apply(look with { Shirt = i })));
            colors.AddChild(Swatches("Pants", SurvivorLook.Pants, look.Pant, i => Apply(look with { Pant = i })));
            colors.AddChild(Swatches("Shoes", SurvivorLook.ShoeColors, look.ShoeColor, i => Apply(look with { ShoeColor = i })));
            return;
        }

        HBoxContainer body = new();
        body.AddThemeConstantOverride("separation", 3);
        body.AddChild(Caption("Body", 52));
        body.AddChild(Choice("Male", !look.Female, () => Apply(look with { Female = false })));
        body.AddChild(Choice("Female", look.Female, () => Apply(look with { Female = true })));
        choices.AddChild(body);
        choices.AddChild(Stepper("Build", SurvivorLook.BuildChoices.Select(c => c.Name).ToArray(), SurvivorLook.BuildIndex(look.Build), i => Apply(look with { Build = SurvivorLook.BuildChoices[i].Build })));
        choices.AddChild(Stepper("Hair", SurvivorLook.HairStyleNames, look.HairStyle, i => Apply(look with { HairStyle = i })));
        choices.AddChild(Stepper("Beard", SurvivorLook.BeardNames, look.Beard, i => Apply(look with { Beard = i })));
        choices.AddChild(Stepper("Hat", SurvivorLook.HatChoices.Select(c => c.Name).ToArray(), SurvivorLook.HatIndex(look), i => Apply(look.WithHat(i))));
        choices.AddChild(Stepper("Eyes", SurvivorLook.EyewearNames, look.Eyewear, i => Apply(look with { Eyewear = i })));
        colors.AddChild(Swatches("Skin", SurvivorLook.Skins, look.Skin, i => Apply(look with { Skin = i })));
        colors.AddChild(Swatches("Hair", SurvivorLook.HairColors, look.HairColor, i => Apply(look with { HairColor = i })));
    }

    private static Button Choice(string text, bool selected, Action action, int width = 56)
        => MenuTheme.Selected(UiKit.Button(text, action, width, 20), selected);

    private HBoxContainer Swatches(string label, Color[] palette, int selected, Action<int> pick)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 3);
        Label caption = Caption(label, 32);
        caption.SizeFlagsVertical = SizeFlags.ShrinkBegin;
        row.AddChild(caption);
        // A fixed number to a row, since there are more than twenty of some colors.
        GridContainer grid = new() { Columns = swatchesPerRow };
        grid.AddThemeConstantOverride("h_separation", 2);
        grid.AddThemeConstantOverride("v_separation", 2);
        row.AddChild(grid);
        for (int i = 0; i < palette.Length; i++)
        {
            int index = i;
            bool on = i == selected;
            Button swatch = new() { CustomMinimumSize = new Vector2(11, 13), FocusMode = UiKit.PageFocus(), TooltipText = label };
            swatch.AddThemeStyleboxOverride("normal", UiKit.Box(palette[i], on ? UiKit.Accent : MenuTheme.Ink, on ? 2 : 1, 0, 0));
            swatch.AddThemeStyleboxOverride("hover", UiKit.Box(palette[i], UiKit.Accent, 2, 0, 0));
            swatch.AddThemeStyleboxOverride("pressed", UiKit.Box(palette[i], UiKit.Accent, 2, 0, 0));
            swatch.Pressed += () => pick(index);
            grid.AddChild(swatch);
        }

        return row;
    }

    private HBoxContainer Stepper(string label, string[] names, int selected, Action<int> pick)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 3);
        row.AddChild(Caption(label, 52));
        row.AddChild(UiKit.Button("<", () => pick((selected + names.Length - 1) % names.Length), 18, 20));
        Label value = UiKit.Label(names[selected], 12, UiKit.Accent, false, HorizontalAlignment.Center);
        value.CustomMinimumSize = new Vector2(74, 0);
        row.AddChild(value);
        row.AddChild(UiKit.Button(">", () => pick((selected + 1) % names.Length), 18, 20));
        return row;
    }
}
