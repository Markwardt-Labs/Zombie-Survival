namespace Markwardt.ZombieSurvival;

/// <summary>One selectable row of the conversation or of a panel. It shows a plain, lit (selected or under the mouse) or dimmed look, and tells the owner when the mouse enters it or clicks it. What a click does is up to the owner, so a row with its own button can ignore it.</summary>
public sealed partial class PickRow : PanelContainer
{
    private static readonly Color litFill = new(0.95f, 0.76f, 0.43f, 0.15f);

    private static readonly Color restFill = new(0f, 0f, 0f, 0f);

    private static readonly Color cardFill = new(0.105f, 0.093f, 0.082f, 0.85f);

    private readonly bool card;

    private bool lit;

    /// <summary>Creates a row. A card row has a fill and a rim of its own, a plain row is only tinted when lit.</summary>
    public PickRow(bool card = false, int margin = 2)
    {
        this.card = card;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = CursorShape.Arrow;
        SizeFlagsHorizontal = SizeFlags.ExpandFill;
        Style(margin);
    }

    /// <summary>Gets or sets what happens when the row is clicked while it is enabled.</summary>
    public Action? Clicked { get; set; }

    /// <summary>Gets or sets what the keys do to the row when it is selected and enabled: the same as its button.</summary>
    public Action? Use { get; set; }

    /// <summary>Gets or sets what happens when the mouse moves onto the row.</summary>
    public Action? Hovered { get; set; }

    /// <summary>Gets or sets whether the row can be taken. A dimmed row does not react to clicks.</summary>
    public bool Enabled { get; set; } = true;

    /// <summary>Gets or sets whether the row is the selected one.</summary>
    public bool Lit
    {
        get => lit;
        set
        {
            if (lit != value)
            {
                lit = value;
                Style(margin);
            }
        }
    }

    private int margin = 2;

    /// <summary>Dims or restores the whole row.</summary>
    public void Dim(bool dimmed)
        => Modulate = dimmed ? new Color(1f, 1f, 1f, 0.55f) : Colors.White;

    public override void _Ready()
        => MouseEntered += () => Hovered?.Invoke();

    public override void _GuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } && Enabled && Clicked != null)
        {
            Clicked();
            AcceptEvent();
        }
    }

    private void Style(int content)
    {
        margin = content;
        Color rim = lit ? MenuTheme.Brass : MenuTheme.Rust.Darkened(0.35f);
        StyleBoxFlat box = card
            ? UiKit.Box(lit ? new Color(0.17f, 0.15f, 0.115f, 0.95f) : cardFill, rim, 1, content, 1)
            : UiKit.Box(lit ? litFill : restFill, lit ? MenuTheme.Brass : restFill, 0, content, 1);
        if (!card && lit)
        {
            box.BorderWidthLeft = 2;
        }

        AddThemeStyleboxOverride("panel", box);
        MouseDefaultCursorShape = Enabled && Clicked != null ? CursorShape.PointingHand : CursorShape.Arrow;
    }
}
