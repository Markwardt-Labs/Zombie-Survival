namespace Markwardt.ZombieSurvival;

/// <summary>The in game interface: bars, hotbar, prompts, banners, notices and the modal panels.</summary>
public partial class GameHud : CanvasLayer
{
    private readonly GameWorld world;

    private readonly Control root = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly StatBar health = new(new Color(0.78f, 0.16f, 0.16f), new Vector2(104, 9));

    private readonly StatBar stamina = new(new Color(0.88f, 0.72f, 0.2f), new Vector2(104, 5));

    private readonly Label objective = UiKit.Label(string.Empty, 11, UiKit.Accent);

    private readonly Label phaseLabel = UiKit.Label(string.Empty, 11, UiKit.Muted, false, HorizontalAlignment.Center);

    private readonly Label locationLabel = UiKit.Label(string.Empty, 12, UiKit.Text, true, HorizontalAlignment.Center);

    private readonly Label bannerLabel = UiKit.Label(string.Empty, 22, UiKit.Danger, true, HorizontalAlignment.Center);

    private readonly Label bannerSub = UiKit.Label(string.Empty, 12, UiKit.Text, false, HorizontalAlignment.Center);

    private readonly Label promptLabel = UiKit.Label(string.Empty, 13, UiKit.Text, false, HorizontalAlignment.Center);

    private readonly Label promptSecondary = UiKit.Label(string.Empty, 11, UiKit.Muted, false, HorizontalAlignment.Center);

    private readonly VBoxContainer toasts = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly VBoxContainer roster = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly HBoxContainer hotbar = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly Control equipped = new() { MouseFilter = Control.MouseFilterEnum.Ignore, CustomMinimumSize = new Vector2(66, 34) };

    private readonly ColorRect fade = new() { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect flash = new() { Color = new Color(1, 0, 0, 0), MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect vignette = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly GuideArrow guide = new();

    private readonly StatBar searchBar = new(UiKit.Accent, new Vector2(80, 6));

    private readonly Control death = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly Label deathCount = UiKit.Label(string.Empty, 14, UiKit.Text, false, HorizontalAlignment.Center);

    private readonly Control connecting = new();

    private readonly Label connectingLabel = UiKit.Label("Connecting...", 18, UiKit.Text, true, HorizontalAlignment.Center);

    private ShaderMaterial? vignetteMaterial;

    private float bannerTime;

    private float bannerSubTime;

    private float flashAlpha;

    private float tintStrength;

    private ModalPanel? openPanel;

    public GameHud(GameWorld world)
    {
        this.world = world;
        Layer = 10;
        AddChild(root);
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.Theme = UiKit.Theme;
        BuildVignette();
        BuildCorner();
        BuildCenter();
        BuildBottom();
        BuildOverlays();
    }

    /// <summary>Gets whether a modal panel is showing.</summary>
    public bool AnyPanelOpen => openPanel != null;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (bannerTime > 0f)
        {
            bannerTime -= dt;
            bannerLabel.Modulate = new Color(1, 1, 1, Math.Clamp(bannerTime, 0f, 1f));
            if (bannerTime <= 0f)
            {
                bannerLabel.Text = string.Empty;
            }
        }

        if (bannerSubTime > 0f)
        {
            bannerSubTime -= dt;
            bannerSub.Modulate = new Color(1, 1, 1, Math.Clamp(bannerSubTime, 0f, 1f));
            if (bannerSubTime <= 0f)
            {
                bannerSub.Text = string.Empty;
            }
        }

        if (flashAlpha > 0f)
        {
            flashAlpha = Math.Max(0f, flashAlpha - (dt * 1.4f));
            flash.Color = new Color(flash.Color.R, flash.Color.G, flash.Color.B, flashAlpha);
        }

        bool danger = world.Phase is DirectorPhase.Warning or DirectorPhase.Horde;
        tintStrength = Mathf.MoveToward(tintStrength, danger ? 0.55f + (0.15f * MathF.Sin((float)Time.GetTicksMsec() / 400f)) : 0f, dt * 0.8f);
        vignetteMaterial?.SetShaderParameter("tint_strength", tintStrength);
    }

    /// <summary>Shows the connecting screen.</summary>
    public void ShowConnecting(string text)
    {
        connectingLabel.Text = text;
        connecting.Visible = true;
    }

    /// <summary>Hides the connecting screen.</summary>
    public void HideConnecting()
        => connecting.Visible = false;

    /// <summary>Sets whether the player is inside, which darkens the edges.</summary>
    public void SetIndoors(bool indoors)
        => vignetteMaterial?.SetShaderParameter("darkness", indoors ? 0.8f : 0.45f);

    /// <summary>Sets the screen fade, from 0 clear to 1 black.</summary>
    public void SetFade(float amount)
        => fade.Color = new Color(0, 0, 0, amount);

    /// <summary>Updates the health and stamina bars.</summary>
    public void SetStats(float healthValue, float staminaValue)
    {
        health.SetFraction(healthValue / PlayerActor.MaxHealth);
        stamina.SetFraction(staminaValue / PlayerActor.MaxStamina);
    }

    /// <summary>Sets the objective line.</summary>
    public void SetObjective(string text)
        => objective.Text = text;

    /// <summary>Sets the place name shown at the top.</summary>
    public void SetLocation(string text)
        => locationLabel.Text = text;

    /// <summary>Shows the pacing phase.</summary>
    public void SetPhase(DirectorPhase phase, int hordeAlive)
    {
        (string text, Color color) = phase switch
        {
            DirectorPhase.Skirmish => ("Zombies about", new Color(0.95f, 0.7f, 0.3f)),
            DirectorPhase.Warning => ("A horde is coming", UiKit.Danger),
            DirectorPhase.Horde => ($"Horde  {hordeAlive} left", UiKit.Danger),
            DirectorPhase.Quiet => ("Quiet", new Color(0.55f, 0.75f, 0.6f)),
            _ => (string.Empty, UiKit.Muted),
        };
        phaseLabel.Text = text;
        phaseLabel.AddThemeColorOverride("font_color", color);
    }

    /// <summary>Shows the other players and their health.</summary>
    public void SetRoster(List<(string Name, float Health, bool Dead)> others)
    {
        while (roster.GetChildCount() > others.Count)
        {
            Node child = roster.GetChild(roster.GetChildCount() - 1);
            roster.RemoveChild(child);
            child.QueueFree();
        }

        while (roster.GetChildCount() < others.Count)
        {
            VBoxContainer row = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
            row.AddChild(UiKit.Label(string.Empty, 10, UiKit.Text, false, HorizontalAlignment.Right));
            row.AddChild(new StatBar(new Color(0.78f, 0.16f, 0.16f), new Vector2(70, 5)));
            roster.AddChild(row);
        }

        for (int i = 0; i < others.Count; i++)
        {
            VBoxContainer row = (VBoxContainer)roster.GetChild(i);
            ((Label)row.GetChild(0)).Text = others[i].Dead ? $"{others[i].Name} (down)" : others[i].Name;
            ((StatBar)row.GetChild(1)).SetFraction(others[i].Health / PlayerActor.MaxHealth);
        }
    }

    /// <summary>Points the guide arrow at something.</summary>
    public void SetGuide(Vector2? toward, string text)
        => guide.SetGuide(toward, text);

    /// <summary>Shows the interaction prompt.</summary>
    public void SetPrompt(string? text, string? secondary)
    {
        promptLabel.Text = text ?? string.Empty;
        promptSecondary.Text = secondary ?? string.Empty;
    }

    /// <summary>Shows search progress, or hides it with null.</summary>
    public void SetSearch(float? progress)
    {
        searchBar.Visible = progress != null;
        searchBar.SetFraction(progress ?? 0f);
    }

    /// <summary>Shows a short notice that fades away.</summary>
    public void Toast(string text)
    {
        Label label = UiKit.Label(text, 12, UiKit.Text);
        label.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.9f));
        label.AddThemeConstantOverride("outline_size", 3);
        toasts.AddChild(label);
        while (toasts.GetChildCount() > 5)
        {
            Node first = toasts.GetChild(0);
            toasts.RemoveChild(first);
            first.QueueFree();
        }

        Tween tween = label.CreateTween();
        tween.TweenInterval(3.2);
        tween.TweenProperty(label, "modulate:a", 0f, 0.6);
        tween.TweenCallback(Callable.From(label.QueueFree));
    }

    /// <summary>Shows a big message at the top.</summary>
    public void Banner(string text, Color color, float seconds)
    {
        bannerLabel.Text = text;
        bannerLabel.AddThemeColorOverride("font_color", color);
        bannerLabel.Modulate = Colors.White;
        bannerTime = seconds;
    }

    /// <summary>Shows a smaller line under the banner.</summary>
    public void Banner2(string text, float seconds)
    {
        bannerSub.Text = text;
        bannerSub.Modulate = Colors.White;
        bannerSubTime = seconds;
    }

    /// <summary>Flashes the screen a color.</summary>
    public void Flash(Color color)
    {
        flash.Color = color;
        flashAlpha = color.A;
    }

    /// <summary>Shows or hides the death screen.</summary>
    public void ShowDeath(bool visible, float seconds)
    {
        death.Visible = visible;
        deathCount.Text = $"Back on your feet in {Math.Ceiling(seconds):0}";
    }

    /// <summary>Redraws the hotbar and the open inventory.</summary>
    public void RefreshBag(Inventory bag)
    {
        RefreshHotbar(bag);
        openPanel?.Refresh();
    }

    /// <summary>Redraws manor panels.</summary>
    public void RefreshManor()
        => openPanel?.Refresh();

    private void BuildVignette()
    {
        vignette.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        vignetteMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/Vignette.gdshader") };
        vignette.Material = vignetteMaterial;
        root.AddChild(vignette);
    }

    private void BuildCorner()
    {
        VBoxContainer corner = new() { MouseFilter = Control.MouseFilterEnum.Ignore, Position = new Vector2(8, 6) };
        corner.AddThemeConstantOverride("separation", 2);
        corner.AddChild(health);
        corner.AddChild(stamina);
        corner.AddChild(objective);
        root.AddChild(corner);
        roster.Position = new Vector2(560, 6);
        roster.CustomMinimumSize = new Vector2(76, 0);
        root.AddChild(roster);
        toasts.Position = new Vector2(8, 232);
        toasts.CustomMinimumSize = new Vector2(220, 0);
        root.AddChild(toasts);
    }

    private void BuildCenter()
    {
        phaseLabel.Position = new Vector2(220, 4);
        phaseLabel.Size = new Vector2(200, 14);
        root.AddChild(phaseLabel);
        locationLabel.Position = new Vector2(170, 16);
        locationLabel.Size = new Vector2(300, 16);
        root.AddChild(locationLabel);
        bannerLabel.Position = new Vector2(20, 50);
        bannerLabel.Size = new Vector2(600, 30);
        root.AddChild(bannerLabel);
        bannerSub.Position = new Vector2(20, 80);
        bannerSub.Size = new Vector2(600, 18);
        root.AddChild(bannerSub);
        guide.Visible = true;
        root.AddChild(guide);
    }

    private void BuildBottom()
    {
        promptLabel.Position = new Vector2(120, 296);
        promptLabel.Size = new Vector2(400, 18);
        promptLabel.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.9f));
        promptLabel.AddThemeConstantOverride("outline_size", 4);
        root.AddChild(promptLabel);
        promptSecondary.Position = new Vector2(120, 312);
        promptSecondary.Size = new Vector2(400, 14);
        promptSecondary.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.9f));
        promptSecondary.AddThemeConstantOverride("outline_size", 3);
        root.AddChild(promptSecondary);
        searchBar.Position = new Vector2(280, 282);
        searchBar.Visible = false;
        root.AddChild(searchBar);
        HBoxContainer bottom = new() { MouseFilter = Control.MouseFilterEnum.Ignore, Position = new Vector2(112, 326), Alignment = BoxContainer.AlignmentMode.Center };
        bottom.CustomMinimumSize = new Vector2(416, 32);
        bottom.AddThemeConstantOverride("separation", 6);
        bottom.AddChild(equipped);
        hotbar.AddThemeConstantOverride("separation", 2);
        bottom.AddChild(hotbar);
        root.AddChild(bottom);
    }

    private void BuildOverlays()
    {
        flash.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        root.AddChild(flash);
        death.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        death.Visible = false;
        ColorRect dim = new() { Color = new Color(0.2f, 0f, 0f, 0.5f), MouseFilter = Control.MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        death.AddChild(dim);
        Label title = UiKit.Label("YOU DIED", 34, UiKit.Danger, true, HorizontalAlignment.Center);
        title.Position = new Vector2(0, 130);
        title.Size = new Vector2(640, 44);
        death.AddChild(title);
        deathCount.Position = new Vector2(0, 182);
        deathCount.Size = new Vector2(640, 20);
        death.AddChild(deathCount);
        root.AddChild(death);
        fade.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        fade.Color = new Color(0, 0, 0, 0);
        root.AddChild(fade);
        connecting.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        connecting.Visible = false;
        ColorRect back = new() { Color = new Color(0.03f, 0.03f, 0.04f) };
        back.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        connecting.AddChild(back);
        connectingLabel.Position = new Vector2(0, 160);
        connectingLabel.Size = new Vector2(640, 30);
        connecting.AddChild(connectingLabel);
        root.AddChild(connecting);
    }

    private void RefreshHotbar(Inventory bag)
    {
        foreach (Node child in hotbar.GetChildren())
        {
            hotbar.RemoveChild(child);
            child.QueueFree();
        }

        foreach (Node child in equipped.GetChildren())
        {
            equipped.RemoveChild(child);
            child.QueueFree();
        }

        equipped.AddChild(SlotWidget(bag.Equipped, "Wpn", true));
        for (int i = 0; i < 8; i++)
        {
            hotbar.AddChild(SlotWidget(bag.Slots[i], (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), false));
        }
    }

    private Control SlotWidget(ItemStack? stack, string key, bool weapon)
    {
        Control slot = new() { CustomMinimumSize = new Vector2(weapon ? 64 : 32, 32), Size = new Vector2(weapon ? 64 : 32, 32), MouseFilter = Control.MouseFilterEnum.Ignore };
        Panel back = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        back.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.07f, 0.06f, 0.08f, 0.8f), weapon ? UiKit.Accent : new Color(0.38f, 0.27f, 0.18f), 1, 0, 2));
        back.Size = slot.Size;
        slot.AddChild(back);
        if (stack != null)
        {
            TextureRect icon = new() { Texture = ArtLibrary.ItemIcon(stack.Id), Position = new Vector2(weapon ? 20 : 4, 4), Size = new Vector2(24, 24), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            slot.AddChild(icon);
            if (stack.Count > 1)
            {
                Label count = UiKit.Label(stack.Count.ToString(System.Globalization.CultureInfo.InvariantCulture), 10, UiKit.Text, false, HorizontalAlignment.Right);
                count.Position = new Vector2(weapon ? 38 : 2, 20);
                count.Size = new Vector2(28, 12);
                count.AddThemeConstantOverride("outline_size", 3);
                count.AddThemeColorOverride("font_outline_color", Colors.Black);
                slot.AddChild(count);
            }

            if (weapon && stack.Def.Durability > 0)
            {
                StatBar durability = new(new Color(0.6f, 0.75f, 0.9f), new Vector2(56, 3)) { Position = new Vector2(4, 27) };
                durability.SetFraction(stack.Durability / (float)stack.Def.Durability);
                slot.AddChild(durability);
            }
        }

        Label hint = UiKit.Label(key, 9, UiKit.Muted);
        hint.Position = new Vector2(3, 0);
        hint.AddThemeConstantOverride("outline_size", 3);
        hint.AddThemeColorOverride("font_outline_color", Colors.Black);
        slot.AddChild(hint);
        return slot;
    }
}
