namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Runs the music and menus review (`--part=table|menus|character|icons|game`, all by default): prints the table of game state to music layers and synthesizes every layer once to check it, then shoots the menu pictures, the character editor with its new options, a sheet of every achievement icon, and in a game the loading screen, the death screen, the awards page and the four endings. `--uiscale=100|125|150` sets the interface size.</summary>
    private async Task MusicMenus()
    {
        string part = arguments.GetValueOrDefault("part", "all");
        bool all = part == "all";
        string saved = FileAccess.FileExists(UserFiles.Settings) ? FileAccess.GetFileAsString(UserFiles.Settings) : string.Empty;
        try
        {
            if (all || part == "table")
            {
                MusicTable();
            }

            if (all || part == "menus")
            {
                await MenuPictures();
            }

            if (all || part == "character")
            {
                boot.ReopenMenu(null);
                await Wait(0.6);
                MainMenu menu = boot.GetChildren().OfType<MainMenu>().First();
                menu.DebugOpenCharacter();
                await Wait(0.8);
                Shot("mm_character");
                CharacterEditor? editor = Find<CharacterEditor>(menu, _ => true);
                if (editor != null)
                {
                    editor.Apply(editor.Look with { Accessory = 23, Headwear = 0, Pack = 4, Build = 2, Female = false, Beard = 6, Eyewear = 5, Top = 2, Legs = 1, Shoes = 3, ShoeColor = 3, Neck = 1 });
                    await Wait(0.5);
                    Shot("mm_character_options");
                    editor.ShowClothes(true);
                    await Wait(0.5);
                    Shot("mm_character_clothes");
                }
            }

            if (all || part == "icons")
            {
                IconSheet();
            }

            if (all || part == "game")
            {
                await GamePictures();
            }
        }
        finally
        {
            MenuBackdrop.SceneOverride = null;
            if (saved.Length > 0)
            {
                using FileAccess file = FileAccess.Open(UserFiles.Settings, FileAccess.ModeFlags.Write);
                file.StoreString(saved);
            }
            else
            {
                DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(UserFiles.Settings));
            }
        }
    }

    private static void MusicTable()
    {
        MusicScene calm = new(0f, DirectorPhase.Quiet, RaidStage.Quiet, false, 12f, District.Suburbs, ZoneKind.Street, false, 1f, 0, false);
        (string Name, MusicScene Scene)[] states =
        [
            ("quiet day street", calm),
            ("quiet night street", calm with { Hour = 23f }),
            ("hunted by three", calm with { Tension = MusicPlan.Tension([120f, 200f, 340f]) }),
            ("horde warning", calm with { Phase = DirectorPhase.Warning }),
            ("horde", calm with { Phase = DirectorPhase.Horde, Tension = 0.9f }),
            ("raid", calm with { Raid = RaidStage.Raid, AtBase = true }),
            ("low health", calm with { Health = 0.12f }),
            ("hiding from a hunt", calm with { Hiding = true, Tension = 0.6f }),
            ("base at night", calm with { Hour = 23f, Kind = ZoneKind.Room, AtBase = true }),
            ("dead growing quiet", calm with { ThinOutStage = 2 }),
            ("indoors, industrial", calm with { Kind = ZoneKind.Room, District = District.Industrial }),
            ("ending", calm with { Ending = true }),
        ];
        float[] current = new float[MusicPlan.LayerCount];
        float[] targets = new float[MusicPlan.LayerCount];
        foreach ((string name, MusicScene scene) in states)
        {
            MusicPlan.Targets(scene, 5.0, 3, current, targets);
            GD.Print($"MUSIC {name,-22} {MusicPlan.Describe(targets)}");
        }

        foreach (MusicLayer layer in Enum.GetValues<MusicLayer>())
        {
            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            float[] data = MusicBank.Render(layer, District.Waterfront, 12345);
            GD.Print($"MUSIC layer {layer,-7} {MusicBank.Seconds(layer),5:0.0} s peak {data.Max(Math.Abs):0.00} synth {watch.ElapsedMilliseconds} ms gain {MusicPlan.Gain(layer):0.00} fade {MusicPlan.FadeSeconds(layer, true):0.0}/{MusicPlan.FadeSeconds(layer, false):0.0} s");
        }
    }

    private async Task MenuPictures()
    {
        foreach (SceneKind kind in MenuScenes.Menu)
        {
            MenuBackdrop.SceneOverride = kind;
            MenuBackdrop.HourOverride = kind switch { SceneKind.BaseNight => 22f, SceneKind.Rooftop => 18f, SceneKind.Harbour => 6.5f, SceneKind.Rain => 10f, SceneKind.Park => 7f, SceneKind.LitWindow => 22f, SceneKind.Subway => 22f, _ => 18f };
            boot.ReopenMenu(null);
            await Wait(2.2);
            Shot($"mm_menu_{kind}");
        }

        MenuBackdrop.SceneOverride = null;
        MenuBackdrop.HourOverride = null;
        int[] counts = new int[MenuScenes.Menu.Length];
        for (int hour = 0; hour < 24; hour++)
        {
            for (int seed = 0; seed < 200; seed++)
            {
                counts[Array.IndexOf(MenuScenes.Menu, MenuScenes.Pick(hour, seed))]++;
            }
        }

        GD.Print($"MENU picks over a day: {string.Join(' ', MenuScenes.Menu.Select((k, i) => $"{k}={counts[i]}"))}");
    }

    private void IconSheet()
    {
        int count = AchievementCatalog.All.Count;
        int columns = 24;
        int rows = (count + columns - 1) / columns;
        Image sheet = Image.CreateEmpty(columns * 26, (rows + 1) * 26, false, Image.Format.Rgba8);
        sheet.Fill(new Color(0.08f, 0.07f, 0.1f));
        HashSet<AchievementIcon> seen = [];
        for (int i = 0; i < count; i++)
        {
            AchievementIcon icon = AchievementIcons.Spec(AchievementCatalog.All[i].Id);
            seen.Add(icon with { Pips = 0 });
            Image image = AchievementIcons.Paint(icon).Image;
            sheet.BlendRect(image, new Rect2I(0, 0, 20, 20), new Vector2I((i % columns) * 26 + 3, (i / columns) * 26 + 3));
        }

        sheet.BlendRect(AchievementIcons.Paint(new AchievementIcon(-1, 0, 0, 0)).Image, new Rect2I(0, 0, 20, 20), new Vector2I(3, rows * 26 + 3));
        sheet.Resize(sheet.GetWidth() * 2, sheet.GetHeight() * 2, Image.Interpolation.Nearest);
        sheet.SavePng($"{output}/mm_icons.png");
        GD.Print($"ICONS {count} achievements, {seen.Count} distinct icons");
    }

    private async Task GamePictures()
    {
        boot.ShowMenu(null);
        await Wait(0.3);
        GameWorld world = boot.StartGame(new GameSession { Mode = SessionMode.Host, PlayerName = "Tester", Seed = 12345, Look = new SurvivorLook { Female = true, HairStyle = 2, Shirt = 9 } });
        await Frames(6);
        Shot("mm_loading");
        while (!world.IsReady)
        {
            await Frames(5);
        }

        await Wait(2.0);
        GD.Print($"MUSIC in game: scene {world.ScoreScene} audible {world.Score?.Audible} playing {world.Score?.Playing}");
        world.Hud.ShowDeath(true, true);
        await Wait(2.2);
        Shot("mm_death");
        world.Hud.ShowDeath(false, true);
        world.DebugFillProgress();
        await Wait(3.0);
        world.DebugSomeAchievements(14);
        world.Hud.OpenJournalTab(3);
        await Wait(0.8);
        Shot("mm_awards_some");
        world.DebugFillProgress();
        await Wait(0.4);
        world.Hud.OpenJournalTab(3);
        await Wait(0.5);
        Shot("mm_awards");
        world.Hud.ToggleJournal();
        Epilogue epilogue = world.EpilogueNow();
        foreach (SceneKind kind in MenuScenes.Endings)
        {
            world.Hud.ShowEnding(epilogue with { Scene = kind }, () => world.Hud.CloseEnding(), () => { });
            await Wait(2.4);
            world.Hud.DebugEndingScroll(0.02f);
            await Wait(0.4);
            Shot($"mm_ending_{kind}");
            world.Hud.CloseEnding();
        }

        GD.Print($"ENDING picked for this game: {epilogue.Scene}");
    }
}
