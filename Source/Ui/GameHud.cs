namespace Markwardt.ZombieSurvival;

/// <summary>The in game interface: hotbar, blood overlay and the modal panels.</summary>
public sealed partial class GameHud : InterfaceLayer
{
    private readonly GameWorld world;

    private readonly Control root;

    private readonly CanvasLayer pictureLayer = new() { Layer = 9 };

    private readonly Control picture = new() { MouseFilter = Control.MouseFilterEnum.Ignore, ClipContents = true };

    private readonly ColorRect[] bars = [new(), new(), new(), new()];

    private readonly DesignDock topLeft = new(DockAlign.Start, DockAlign.Start);

    private readonly DesignDock topCenter = new(DockAlign.Center, DockAlign.Start);

    private readonly DesignDock topRight = new(DockAlign.End, DockAlign.Start);

    private readonly DesignDock bottomCenter = new(DockAlign.Center, DockAlign.End);

    private Vector2 pictureWindow;

    private float pictureScale;

    private readonly VBoxContainer roster = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly HBoxContainer hotbar = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect fade = new() { Color = Colors.Black, MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect flash = new() { Color = new Color(1, 0, 0, 0), MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect vignette = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly ColorRect blood = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly StatBar searchBar = new(UiKit.Accent, new Vector2(80, 6));

    private readonly Control death = new() { MouseFilter = Control.MouseFilterEnum.Ignore };

    private readonly Label connectingLine = UiKit.Label(string.Empty, 12, UiKit.Muted, false, HorizontalAlignment.Center);

    private readonly Label deathLine = UiKit.Label(string.Empty, 13, UiKit.Muted, false, HorizontalAlignment.Center);

    private readonly Label deathCount = UiKit.Label(string.Empty, 14, UiKit.Text, false, HorizontalAlignment.Center);

    private Button? respawnButton;

    private readonly Control connecting = new();

    private readonly Label connectingLabel = UiKit.Label("Connecting...", 18, UiKit.Text, true, HorizontalAlignment.Center);

    private readonly ColorRect loadingTrack = new() { Color = new Color(0.12f, 0.11f, 0.15f), CustomMinimumSize = new Vector2(200, 4), SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter, Visible = false };

    private readonly ColorRect loadingFill = new() { Color = UiKit.Accent, Size = new Vector2(0, 4), Visible = false };

    private Tween? loadingFade;

    private ShaderMaterial? vignetteMaterial;

    private float baseDarkness = 0.45f;

    private bool indoorEdges;

    private float roomDaylight;

    private float conditionDark;

    private ShaderMaterial? bloodMaterial;

    private float bloodAmount;

    private float bloodTarget;

    private float tintAmount;

    private float tintTarget;

    private float flashAlpha;

    private ModalPanel? openPanel;

    private PauseMenu? pauseMenu;

    public GameHud(GameWorld world)
    {
        this.world = world;
        Layer = 10;
        root = Root;
        BuildPicture();
        root.AddChild(topLeft);
        root.AddChild(topCenter);
        root.AddChild(topRight);
        root.AddChild(bottomCenter);
        BuildVignette();
        BuildCorner();
        BuildBottom();
        BuildCompass();
        BuildStory();
        BuildNotices();
        BuildOverlays();
    }

    /// <summary>Gets whether a modal panel is showing.</summary>
    public bool AnyPanelOpen => openPanel != null || pauseMenu != null || menu != null || endingScreen != null || dialogue != null || npcPanel != null;

    public override void _Process(double delta)
    {
        base._Process(delta);
        float dt = (float)delta;
        FitPicture();
        UpdateNotices(dt);
        subtitles.Note = locationNotice.Visible ? locationNotice.GetGlobalRect() : default;
        if (bloodMaterial != null && !Mathf.IsEqualApprox(bloodAmount, bloodTarget))
        {
            bloodAmount = Mathf.MoveToward(bloodAmount, bloodTarget, dt * 0.6f);
            bloodMaterial.SetShaderParameter("amount", bloodAmount);
        }

        if (bloodMaterial != null && !Mathf.IsEqualApprox(tintAmount, tintTarget))
        {
            tintAmount = Mathf.MoveToward(tintAmount, tintTarget, dt * 0.6f);
            bloodMaterial.SetShaderParameter("tint", tintAmount);
        }

        if (flashAlpha > 0f)
        {
            flashAlpha = Math.Max(0f, flashAlpha - (dt * 1.4f));
            flash.Color = new Color(flash.Color.R, flash.Color.G, flash.Color.B, flashAlpha);
        }
    }

    /// <summary>Shows the connecting screen.</summary>
    public void ShowConnecting(string text)
    {
        connectingLabel.Text = text;
        ShowBackdrop();
        connecting.Visible = true;
    }

    /// <summary>Shows the loading screen with a message and a thin progress bar from 0 to 1.</summary>
    public void ShowLoading(string text, float progress)
    {
        loadingFade?.Kill();
        loadingFade = null;
        connecting.Modulate = Colors.White;
        connectingLabel.Text = text;
        ShowBackdrop();
        connecting.Visible = true;
        loadingTrack.Visible = true;
        loadingFill.Visible = true;
        loadingFill.Size = new Vector2(200f * Math.Clamp(progress, 0f, 1f), 4f);
    }

    /// <summary>Fades the loading screen out once the world behind it is ready.</summary>
    public void FinishLoading()
    {
        if (!connecting.Visible)
        {
            return;
        }

        loadingFade?.Kill();
        loadingFade = CreateTween();
        loadingFade.TweenProperty(connecting, "modulate:a", 0f, LoadingBackdrop.FadeSeconds(GameSettings.Current.ReduceFlashing));
        loadingFade.TweenCallback(Callable.From(() =>
        {
            DropBackdrop();
            connecting.Visible = false;
            loadingTrack.Visible = false;
            loadingFill.Visible = false;
            connecting.Modulate = Colors.White;
        }));
    }

    /// <summary>Sets whether the player is inside, which darkens the edges.</summary>
    public void SetIndoors(bool indoors)
    {
        indoorEdges = indoors;
        ApplyEdges();
    }

    /// <summary>Sets how much daylight reaches the room the player is in, from 0 at night or outside to 1 at noon: the edges of a room open up by day.</summary>
    public void SetDaylight(float daylight)
    {
        if (!Mathf.IsEqualApprox(daylight, roomDaylight))
        {
            roomDaylight = daylight;
            ApplyEdges();
        }
    }

    /// <summary>Returns how dark the screen edges are outside or inside with a share of daylight.</summary>
    public static float EdgeDarkness(bool indoors, float daylight)
        => indoors ? Mathf.Lerp(0.8f, 0.5f, Math.Clamp(daylight, 0f, 1f)) : 0.45f;

    private void ApplyEdges()
    {
        baseDarkness = EdgeDarkness(indoorEdges, roomDaylight);
        vignetteMaterial?.SetShaderParameter("darkness", baseDarkness + conditionDark);
    }

    /// <summary>Sets the tint and the extra darkness the conditions of the player put on the screen edges: a red pulse of a bleed, a green wash of sickness, a grey one of numbness, a slow dark blink of drowsiness.</summary>
    public void SetConditionScreen(Color tint, float strength, float extraDarkness)
    {
        conditionDark = extraDarkness;
        vignetteMaterial?.SetShaderParameter("tint", tint);
        vignetteMaterial?.SetShaderParameter("tint_strength", strength);
        vignetteMaterial?.SetShaderParameter("darkness", baseDarkness + conditionDark);
    }

    /// <summary>Sets the screen fade, from 0 clear to 1 black.</summary>
    public void SetFade(float amount)
        => fade.Color = new Color(0, 0, 0, amount);

    /// <summary>Returns the blood amount, from 0 to 1, for a fraction of full health: none above 90 percent, rising to full at 20 percent. The shader draws half as much blood as the amount first did.</summary>
    public static float BloodFor(float fraction)
        => Math.Clamp((0.9f - fraction) / 0.7f, 0f, 1f);

    /// <summary>Returns the strength of the red tint over the whole view for a fraction of full health: none at 25 percent or more, a slight tint just below that and a little stronger toward zero.</summary>
    public static float TintFor(float fraction)
        => fraction >= 0.25f ? 0f : Math.Clamp(0.6f + (0.4f * (0.25f - fraction) / 0.25f), 0f, 1f);

    /// <summary>Shows how hurt the player is as blood around the edges of the screen (none above 90 percent health, a little at 75, a decent amount at 50 and a lot at 25) and, below 25 percent, a slight red tint over the view.</summary>
    public void SetHealth(float healthValue)
    {
        float fraction = healthValue / world.MaxHealthNow;
        bloodTarget = BloodFor(fraction);
        tintTarget = TintFor(fraction);
    }

    /// <summary>Sets the blood amount and red tint at once, each from 0 to 1.</summary>
    public void SetBloodNow(float amount, float tint = 0f)
    {
        bloodTarget = amount;
        bloodAmount = amount;
        tintTarget = tint;
        tintAmount = tint;
        bloodMaterial?.SetShaderParameter("amount", amount);
        bloodMaterial?.SetShaderParameter("tint", tint);
    }

    /// <summary>Shows the other players and their health.</summary>
    public void SetRoster(List<(string Name, float Health, bool Dead)> others)
    {
        float partyHeight = partyBox.Visible && partyBox.GetChildCount() > 0 ? partyBox.GetCombinedMinimumSize().Y : 0f;
        HudLayout.RowPlan plan = HudLayout.PlanRows(others.Count, partyHeight > 0f ? ColumnBudget(roster) * 0.6f : ColumnBudget(roster), rowFull, rowCompact, rowMore);
        ShapeRows(roster, plan, new Color(0.78f, 0.16f, 0.16f));
        for (int i = 0; i < plan.Shown; i++)
        {
            VBoxContainer row = (VBoxContainer)roster.GetChild(i);
            ((Label)row.GetChild(0)).Text = others[i].Dead ? $"{others[i].Name} (down)" : others[i].Name;
            ((StatBar)row.GetChild(1)).SetFraction(others[i].Health / world.MaxHealthNow);
        }

        StackRightColumn();
    }

    /// <summary>Shows search progress, or hides it with null.</summary>
    public void SetSearch(float? progress)
    {
        searchBar.Visible = progress != null;
        searchBar.SetFraction(progress ?? 0f);
    }

    /// <summary>Flashes the screen a color.</summary>
    public void Flash(Color color)
    {
        color = Accessibility.Flash(color, GameSettings.Current.ReduceFlashing);
        flash.Color = color;
        flashAlpha = color.A;
    }

    /// <summary>Shows or hides the death screen. The respawn button stays disabled until the death has had a moment to sink in.</summary>
    public void ShowDeath(bool visible, bool ready)
    {
        if (visible && !death.Visible)
        {
            // The picture goes dark slowly, like losing consciousness, with one quiet line.
            deathLine.Text = DeathLines.Pick(System.Environment.TickCount);
            death.Modulate = new Color(1, 1, 1, 0);
            CreateTween().TweenProperty(death, "modulate:a", 1f, GameSettings.Current.ReduceFlashing ? 2.4 : 1.4);
        }

        death.Visible = visible;
        if (visible)
        {
            CloseMenu();
        }

        deathCount.Text = !ready ? string.Empty : GameSettings.Current.ShowKeyHints ? $"Press {KeyBindings.Label(GameInput.Interact)} or click Respawn" : "Click Respawn";
        if (respawnButton != null)
        {
            bool wasDisabled = respawnButton.Disabled;
            respawnButton.Disabled = !ready;
            if (ready && wasDisabled && visible)
            {
                // The keys and a gamepad reach the button once it can be used.
                respawnButton.GrabFocus();
            }
        }
    }

    /// <summary>Redraws the hotbar and the open inventory.</summary>
    public void RefreshBag(Inventory bag)
    {
        RefreshHotbar(bag);
        openPanel?.Refresh();
        if (npcPanel != null)
        {
            world.RefreshService();
            npcPanel.Refresh();
        }

        RefreshMenuForBag();
    }

    /// <summary>Redraws manor panels.</summary>
    public void RefreshManor()
    {
        openPanel?.Refresh();
        menu?.RefreshIf(MenuTab.Base);
    }

    private void BuildVignette()
    {
        vignette.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        vignetteMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/Vignette.gdshader") };
        vignette.Material = vignetteMaterial;
        picture.AddChild(vignette);
        blood.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        bloodMaterial = new ShaderMaterial { Shader = GD.Load<Shader>("res://Shaders/Blood.gdshader") };
        blood.Material = bloodMaterial;
        picture.AddChild(blood);
    }

    private void BuildCorner()
    {
        roster.Position = new Vector2(560, 6);
        roster.CustomMinimumSize = new Vector2(76, 0);
        topRight.AddChild(roster);
    }

    private void BuildBottom()
    {
        searchBar.Position = new Vector2(280, 282);
        searchBar.Visible = false;
        bottomCenter.AddChild(searchBar);
        HBoxContainer top = new() { MouseFilter = Control.MouseFilterEnum.Ignore, Position = new Vector2(0, 4), Alignment = BoxContainer.AlignmentMode.Center };
        top.CustomMinimumSize = new Vector2(640, 24);
        top.AddThemeConstantOverride("separation", 5);
        hotbar.AddThemeConstantOverride("separation", 1);
        top.AddChild(hotbar);
        topCenter.AddChild(top);
    }

    private void BuildOverlays()
    {
        flash.SetAnchorsPreset(Control.LayoutPreset.TopLeft);
        root.AddChild(flash);
        death.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        death.Visible = false;
        ColorRect dim = new() { Color = new Color(0.03f, 0f, 0.02f, 0.78f), MouseFilter = Control.MouseFilterEnum.Ignore };
        dim.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        death.AddChild(dim);
        TextureRect vignette = new() { Texture = HudVignette.Texture(), StretchMode = TextureRect.StretchModeEnum.Scale, ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, MouseFilter = Control.MouseFilterEnum.Ignore };
        vignette.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        death.AddChild(vignette);
        DesignDock deathStage = new(DockAlign.Center, DockAlign.Center);
        death.AddChild(deathStage);
        PixelCanvas deathWord = TitleArt.PaintWord("YOU DIED", 4, new Color(0.72f, 0.14f, 0.12f), 11);
        TextureRect title = new()
        {
            Texture = deathWord.ToTexture(),
            Position = new Vector2((640f - deathWord.Width) / 2f, 100f),
            Size = new Vector2(deathWord.Width, deathWord.Height),
            StretchMode = TextureRect.StretchModeEnum.Scale,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore,
            TooltipText = "You died",
        };
        deathStage.AddChild(title);
        deathLine.Position = new Vector2(80, 152);
        deathLine.Size = new Vector2(480, 24);
        deathStage.AddChild(deathLine);
        deathCount.Position = new Vector2(0, 182);
        deathCount.Size = new Vector2(640, 20);
        deathStage.AddChild(deathCount);
        respawnButton = UiKit.Button("Respawn", world.RespawnLocal, 140, 30);
        respawnButton.FocusMode = Control.FocusModeEnum.All;
        respawnButton.Position = new Vector2(250, 214);
        respawnButton.Size = new Vector2(140, 30);
        deathStage.AddChild(respawnButton);
        root.AddChild(death);
        fade.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        fade.Color = new Color(0, 0, 0, 0);
        root.AddChild(fade);
        connecting.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        connecting.Visible = false;
        ColorRect back = new() { Color = new Color(0.03f, 0.03f, 0.04f) };
        back.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        connecting.AddChild(back);
        // The words sit on the bottom edge of the window whatever its shape and interface size, over the painted picture.
        VBoxContainer words = new() { MouseFilter = Control.MouseFilterEnum.Ignore, GrowVertical = Control.GrowDirection.Begin };
        words.SetAnchorsPreset(Control.LayoutPreset.BottomWide);
        words.OffsetLeft = 16f;
        words.OffsetRight = -16f;
        words.OffsetBottom = -12f;
        words.AddThemeConstantOverride("separation", 6);
        connecting.AddChild(words);
        connectingLine.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        connectingLine.Text = LoadingLines.Pick(System.Environment.TickCount);
        Outline(connectingLabel);
        Outline(connectingLine);
        words.AddChild(connectingLabel);
        loadingTrack.AddChild(loadingFill);
        words.AddChild(loadingTrack);
        words.AddChild(connectingLine);
        root.AddChild(connecting);
    }

    private void BuildPicture()
    {
        AddChild(pictureLayer);
        pictureLayer.AddChild(picture);
        Color clear = RenderingServer.GetDefaultClearColor();
        foreach (ColorRect bar in bars)
        {
            bar.Color = clear;
            bar.MouseFilter = Control.MouseFilterEnum.Ignore;
            pictureLayer.AddChild(bar);
        }
    }

    /// <summary>Adds a control that belongs to the picture, such as rain, under the vignette and filling the 640x360 picture area of the view.</summary>
    internal void AddToPicture(Control overlay)
    {
        picture.AddChild(overlay);
        picture.MoveChild(overlay, 0);
    }

    /// <summary>Keeps the picture area, the letterbox bars over the extra world view and the screen flash on the 640x360 picture, wherever the window is wider or taller than 16 to 9. The world is stretched to fill the whole window, so the bars hide what was never meant to be seen.</summary>
    private void FitPicture()
    {
        Window window = GetWindow();
        Vector2 size = new(window.Size.X, window.Size.Y);
        if (size == pictureWindow && Mathf.IsEqualApprox(PixelScale, pictureScale))
        {
            return;
        }

        pictureWindow = size;
        pictureScale = PixelScale;
        Vector2 baseSize = UiMetrics.BaseSize;
        float stretch = UiMetrics.Stretch(size, baseSize);
        Vector2 visible = UiMetrics.Visible(size, stretch);
        Rect2 area = UiMetrics.Picture(visible, baseSize);
        picture.Position = area.Position;
        picture.Size = area.Size;
        bars[0].Position = Vector2.Zero;
        bars[0].Size = new Vector2(area.Position.X, visible.Y);
        bars[1].Position = new Vector2(area.End.X, 0f);
        bars[1].Size = new Vector2(Math.Max(0f, visible.X - area.End.X), visible.Y);
        bars[2].Position = new Vector2(area.Position.X, 0f);
        bars[2].Size = new Vector2(area.Size.X, area.Position.Y);
        bars[3].Position = new Vector2(area.Position.X, area.End.Y);
        bars[3].Size = new Vector2(area.Size.X, Math.Max(0f, visible.Y - area.End.Y));
        Rect2 shown = UiMetrics.PictureLogical(size, baseSize, PixelScale);
        flash.Position = shown.Position;
        flash.Size = shown.Size;
    }

    private void RefreshHotbar(Inventory bag)
    {
        foreach (Node child in hotbar.GetChildren())
        {
            hotbar.RemoveChild(child);
            child.QueueFree();
        }

        // Only filled slots show, and the row is centred, so three items sit with the middle one at the centre of the screen.
        for (int i = 0; i < Inventory.SlotCount; i++)
        {
            ItemStack? stack = bag.Slots[i];
            if (stack != null)
            {
                string key = i < 8 ? (i + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) : string.Empty;
                hotbar.AddChild(SlotWidget(stack, key, i == bag.HeldSlot));
            }
        }
    }

    private Control SlotWidget(ItemStack stack, string key, bool held)
    {
        Control slot = new() { CustomMinimumSize = new Vector2(24, 24), Size = new Vector2(24, 24), MouseFilter = Control.MouseFilterEnum.Ignore };
        Panel back = new() { MouseFilter = Control.MouseFilterEnum.Ignore };
        back.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.07f, 0.06f, 0.08f, 0.8f), held ? UiKit.Accent : new Color(0.38f, 0.27f, 0.18f), 1, 0, 2));
        back.Size = slot.Size;
        slot.AddChild(back);
        TextureRect icon = new() { ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize, StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered, Texture = ArtLibrary.ItemIcon(stack), Position = new Vector2(4, 4), Size = new Vector2(16, 16), MouseFilter = Control.MouseFilterEnum.Ignore, TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
        slot.AddChild(icon);
        if (stack.Count > 1 || RangedRules.IsRanged(stack.Id))
        {
            Label count = UiKit.Label((RangedRules.IsRanged(stack.Id) ? stack.Loaded : stack.Count).ToString(System.Globalization.CultureInfo.InvariantCulture), 8, UiKit.Text, false, HorizontalAlignment.Right);
            count.Position = new Vector2(2, 14);
            count.Size = new Vector2(20, 10);
            count.AddThemeConstantOverride("outline_size", 3);
            count.AddThemeColorOverride("font_outline_color", Colors.Black);
            slot.AddChild(count);
        }

        if ((stack.Def.IsWeapon || stack.Def.IsTool) && stack.Def.Durability > 0)
        {
            StatBar durability = new(stack.Def.IsTool ? new Color(0.95f, 0.85f, 0.4f) : new Color(0.6f, 0.75f, 0.9f), new Vector2(16, 2)) { Position = new Vector2(4, 20) };
            durability.SetFraction(stack.Durability / (float)stack.Def.Durability);
            slot.AddChild(durability);
        }

        if (key.Length > 0)
        {
            Label hint = UiKit.Label(key, 7, UiKit.Muted);
            hint.Position = new Vector2(2, -1);
            hint.AddThemeConstantOverride("outline_size", 3);
            hint.AddThemeColorOverride("font_outline_color", Colors.Black);
            slot.AddChild(hint);
        }

        return slot;
    }
}
