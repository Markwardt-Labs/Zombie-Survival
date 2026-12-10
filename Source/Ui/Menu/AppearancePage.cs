namespace Markwardt.ZombieSurvival;

/// <summary>The appearance editor inside the menu: the character editor with a live preview, and Apply and Cancel. Nothing reaches the character until Apply; then the sprite changes at once, the game's save keeps the choice and the other players are told.</summary>
public sealed class AppearancePage(MenuContext context, Action done) : MenuPage(context)
{
    private readonly AppearanceDraft draft = new(context.World.Local.Look);

    private Button? apply;

    private CharacterEditor? editor;

    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Character;

    /// <inheritdoc/>
    public override bool OwnScroll => true;

    /// <summary>Gets the draft being edited.</summary>
    public AppearanceDraft Draft => draft;

    /// <summary>Gets the editor, for automated runs.</summary>
    public CharacterEditor? Editor => editor;

    /// <summary>Gives the draft to the character and goes back to the character sheet. Nothing happens when nothing changed.</summary>
    public void Apply()
    {
        if (draft.Result() is { } look)
        {
            World.ChangeLook(look);
        }

        done();
    }

    /// <summary>Drops the draft and goes back to the character sheet.</summary>
    public void Cancel()
        => done();

    /// <inheritdoc/>
    public override Control Build()
    {
        // A small page has no room for the heading, the note or a button row of their own, so the buttons stand under the figure.
        bool tight = Context.Shell.Short || CharacterEditor.TightIn(MenuMetrics.PageWidth);
        VBoxContainer page = Stack(6);
        HBoxContainer buttons = Row(tight ? 3 : 8);
        apply = UiKit.Button("Apply", Apply, tight ? 42 : 64, 24);
        apply.Disabled = !draft.Dirty;
        if (!tight)
        {
            page.AddChild(MenuTheme.SectionHeader("Change appearance"));
            buttons.Alignment = BoxContainer.AlignmentMode.End;
            Label note = MenuTheme.Paragraph("Worn armor and the weapon stay as they are.", 10, MenuTheme.Muted);
            note.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
            buttons.AddChild(note);
        }

        buttons.AddChild(apply);
        buttons.AddChild(UiKit.Button("Cancel", Cancel, tight ? 42 : 64, 24));
        editor = new CharacterEditor(draft.Current, look =>
        {
            draft.Set(look);
            if (apply != null && GodotObject.IsInstanceValid(apply))
            {
                apply.Disabled = !draft.Dirty;
            }
        }, tight: tight, actions: tight ? buttons : null);
        editor.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        page.AddChild(editor);
        if (!tight)
        {
            page.AddChild(buttons);
        }

        page.SizeFlagsVertical = Control.SizeFlags.ExpandFill;
        return page;
    }
}
