namespace Markwardt.ZombieSurvival;

/// <summary>The settings page: the buttons that belong to the run (resume, save, leave) above the settings and key bindings form.</summary>
public sealed class SettingsPage(MenuContext context) : MenuPage(context)
{
    /// <inheritdoc/>
    public override MenuTab Tab => MenuTab.Settings;

    /// <inheritdoc/>
    public override bool OwnScroll => true;

    /// <inheritdoc/>
    public override Control Build()
    {
        VBoxContainer page = Stack(6);
        HFlowContainer actions = new();
        actions.AddThemeConstantOverride("h_separation", 6);
        actions.AddThemeConstantOverride("v_separation", 4);
        actions.AddChild(UiKit.Button("Resume", Hud.CloseMenu, 80, 24));
        if (World.IsHost)
        {
            Button save = UiKit.Button(PauseLayout.SaveLabel(false), () => { }, 90, 24);
            save.Pressed += () =>
            {
                World.SaveGame();
                save.Text = PauseLayout.SaveLabel(true);
                save.GetTree().CreateTimer(2.0).Timeout += () =>
                {
                    if (GodotObject.IsInstanceValid(save))
                    {
                        save.Text = PauseLayout.SaveLabel(false);
                    }
                };
            };
            actions.AddChild(save);
        }

        actions.AddChild(UiKit.ConfirmButton("Leave to menu", "Leave? Press again", () => World.LeaveToMenu(), 110, 24));
        if (!Context.Shell.Short)
        {
            actions.AddChild(UiKit.Label("The world keeps running while this menu is open.", 10, MenuTheme.Muted));
        }

        page.AddChild(actions);
        page.AddChild(SettingsForm.Build(true));
        return page;
    }
}
