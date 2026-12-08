namespace Markwardt.ZombieSurvival;

/// <summary>The controls list of the settings: every rebindable action with its two keys, a button per key that waits for the next key press, and a reset button. Changes apply to the input map and are saved at once.</summary>
public sealed partial class KeyBindingsForm : VBoxContainer
{
    private readonly Dictionary<(string Action, int Slot), Button> slots = [];

    private readonly Dictionary<string, Button> clears = [];

    private readonly Label message = UiKit.Label(string.Empty, 11, UiKit.Muted);

    private readonly Dictionary<string, Control> rows = [];

    private Label? fixedNote;

    private (string Action, int Slot)? listening;

    /// <summary>Creates the list.</summary>
    public KeyBindingsForm()
    {
        AddThemeConstantOverride("separation", 3);
        SetProcessInput(false);
        message.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        message.CustomMinimumSize = new Vector2(300, 0);
        message.Visible = false;
        AddChild(message);
        string? group = null;
        foreach (KeyAction action in KeyBindings.Catalog.Where(a => !a.Locked))
        {
            if (action.Group != group)
            {
                group = action.Group;
                Label heading = UiKit.Label(group, 11, UiKit.Muted);
                heading.CustomMinimumSize = new Vector2(0, 14);
                AddChild(heading);
            }

            AddChild(BuildRow(action));
        }

        fixedNote = UiKit.Label("Fixed: Esc pauses, 1 to 8 pick items. Gamepad buttons cannot be changed here.", 11, UiKit.Muted);
        AddChild(fixedNote);
        AddChild(UiKit.Button("Reset to defaults", ResetAll, 150, 24));
        Refresh();
    }

    /// <summary>Gets whether the form is waiting for a key.</summary>
    public bool IsListening => listening != null;

    /// <summary>Gets the last message about a change.</summary>
    public string Message => message.Text;

    /// <summary>Returns the button of one key slot of an action.</summary>
    public Button SlotButton(string action, int slot)
        => slots[(action, slot)];

    /// <summary>Starts waiting for a key for one slot of an action, as a click on its button does.</summary>
    public void BeginRebind(string action, int slot)
    {
        listening = (action, slot);
        SetProcessInput(true);
        string title = KeyBindings.Catalog.First(a => a.Name == action).Title;
        ShowMessage($"Press a key for {title}. Esc cancels.", UiKit.Accent, action);
        Refresh();
    }

    /// <summary>Stops waiting for a key.</summary>
    public void CancelRebind()
    {
        listening = null;
        SetProcessInput(false);
        Refresh();
    }

    public override void _Input(InputEvent @event)
    {
        if (listening == null || @event is not InputEventKey key)
        {
            return;
        }

        GetViewport().SetInputAsHandled();
        if (!key.Pressed || key.Echo)
        {
            return;
        }

        (string action, int slot) = listening.Value;
        Key pressed = key.PhysicalKeycode != Key.None ? key.PhysicalKeycode : key.Keycode;
        if (pressed == Key.Escape)
        {
            ShowMessage("Cancelled.", UiKit.Muted, action);
            CancelRebind();
            return;
        }

        RebindResult result = KeyBindings.Table.Rebind(action, slot, pressed);
        if (result.Applied)
        {
            KeyBindings.Save();
        }

        ShowMessage(result.Message, result.Applied ? UiKit.Accent : UiKit.Danger, action);
        CancelRebind();
    }

    private HBoxContainer BuildRow(KeyAction action)
    {
        HBoxContainer row = new();
        rows[action.Name] = row;
        row.AddThemeConstantOverride("separation", 4);
        Label title = UiKit.Label(action.Title, 12);
        title.CustomMinimumSize = new Vector2(150, 0);
        row.AddChild(title);
        for (int slot = 0; slot < BindingTable.Slots; slot++)
        {
            int index = slot;
            Button button = UiKit.Button(string.Empty, () => BeginRebind(action.Name, index), 64, 22);
            button.TooltipText = "Click, then press a key";
            slots[(action.Name, slot)] = button;
            row.AddChild(button);
        }

        Button clear = UiKit.Button("x", () =>
        {
            if (KeyBindings.Table.Clear(action.Name, 1))
            {
                KeyBindings.Save();
                ShowMessage($"Removed the second key of {action.Title}.", UiKit.Muted, action.Name);
                Refresh();
            }
        }, 22, 22);
        clear.TooltipText = "Remove the second key";
        clears[action.Name] = clear;
        row.AddChild(clear);
        return row;
    }

    private void ResetAll()
    {
        KeyBindings.ResetAll();
        ShowMessage("All keys are back to their defaults.", UiKit.Accent, null);
        CancelRebind();
    }

    /// <summary>Shows the note right under the row it is about, or above the fixed keys note when it is about the whole list, so it is in view where the player just clicked however far the long list is scrolled.</summary>
    private void ShowMessage(string text, Color color, string? action)
    {
        message.Text = text;
        message.AddThemeColorOverride("font_color", color);
        message.Visible = text.Length > 0;
        RemoveChild(message);
        AddChild(message);
        int index = action != null && rows.TryGetValue(action, out Control? row) ? row.GetIndex() + 1 : fixedNote?.GetIndex() ?? 0;
        MoveChild(message, index);
    }

    private void Refresh()
    {
        foreach (((string action, int slot), Button button) in slots)
        {
            bool waiting = listening == (action, slot);
            button.Text = waiting ? "Press..." : KeyBindings.KeyName(KeyBindings.Table.Get(action, slot));
            button.AddThemeColorOverride("font_color", waiting ? UiKit.Accent : KeyBindings.Table.Get(action, slot) == Key.None ? UiKit.Muted : UiKit.Text);
        }

        foreach ((string action, Button clear) in clears)
        {
            clear.Disabled = KeyBindings.Table.Get(action, 1) == Key.None;
        }
    }
}
