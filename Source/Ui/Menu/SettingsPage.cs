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
            actions.AddChild(UiKit.Button("Save game", World.SaveGame, 90, 24));
        }

        actions.AddChild(UiKit.Button("Leave to menu", () => World.LeaveToMenu(), 110, 24));
        if (!Context.Shell.Short)
        {
            actions.AddChild(UiKit.Label("The world keeps running while this menu is open.", 10, MenuTheme.Muted));
        }

        page.AddChild(actions);
        page.AddChild(SettingsForm.Build(true));
        return page;
    }
}
