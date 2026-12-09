namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Plays through the menus as a player does (`newgame_*.png`): a game begun from the start panel with a chosen character, opened to others from the pause screen (with `--guest` a second process must join it), left and continued, then a second game with another character. Prints `NEWGAME FAIL` lines then `newgame: ok`.</summary>
    private async Task NewGameFlow()
    {
        int fails = 0;
        void Check(bool good, string what)
        {
            GD.Print($"NEWGAME {(good ? "good" : "FAIL")} {what}");
            fails += good ? 0 : 1;
        }

        GameSettings.Current.Port = int.Parse(arguments.GetValueOrDefault("port", "7794"), System.Globalization.CultureInfo.InvariantCulture);
        HashSet<string> before = [.. SaveStore.List().Select(s => s.Slot)];
        try
        {
            SurvivorLook first = new() { Female = true, HairStyle = 3, HairColor = 4, Shirt = 8, Pant = 3, Skin = 5, Beard = 0 };
            GameWorld world = await NewGameBegin("Ada", first);
            Check(world.Local.DisplayName == "Ada" && world.Local.Look.Encode() == first.Encode(), $"the new game has the character from the start panel ({world.Local.DisplayName} {world.Local.Look.Encode()})");
            Check(world.Seed != 0 && !world.AcceptingJoins, $"the seed is rolled ({world.Seed}) and the game starts closed");

            world.Hud.TogglePause();
            await Wait(0.4);
            world.Hud.Pause!.ShowHosting();
            await Wait(0.3);
            await Click(world.Hud.Pause!.Buttons.First(b => b.Text == "Open to others"));
            await Wait(0.3);
            Check(world.AcceptingJoins, "the pause screen opens the game");
            if (arguments.ContainsKey("guest"))
            {
                GD.Print("NEWGAME waiting for a guest");
                for (int i = 0; i < 600 && world.Players.Count < 2; i++)
                {
                    await Wait(0.1);
                }

                await Wait(3.0);
                Check(world.Players.Count == 2, $"a player joins the game opened mid play ({world.Players.Count} players)");
                Shot("newgame_guest");
            }

            world.SaveGame();
            world.LeaveToMenu();
            await Wait(1.5);
            MainMenu menu = boot.GetChildren().OfType<MainMenu>().Last();
            Button resume = Find<Button>(menu, b => b.Text == "Continue")!;
            for (int i = 0; i < 100 && resume.Disabled; i++)
            {
                await Wait(0.1);
            }

            await Click(resume);
            world = await NewGameReady();
            Check(world.Local.DisplayName == "Ada" && world.Local.Look.Encode() == first.Encode(), $"continuing brings back that game's character ({world.Local.DisplayName} {world.Local.Look.Encode()})");
            world.LeaveToMenu();
            await Wait(1.5);

            SurvivorLook second = new() { Female = false, HairStyle = 1, HairColor = 0, Shirt = 2, Pant = 1, Skin = 1, Beard = 4 };
            await Wait(1.1);
            world = await NewGameBegin("Bram", second);
            Check(world.Local.DisplayName == "Bram" && world.Local.Look.Encode() == second.Encode(), "a second game has its own character");
            world.SaveGame();
            world.LeaveToMenu();
            await Wait(1.0);

            List<(string Slot, SaveData Data)> made = SaveStore.List().Where(s => !before.Contains(s.Slot)).ToList();
            string? Kept(string name) => made.Select(s => s.Data).FirstOrDefault(d => d.Name == name)?.Players.GetValueOrDefault(name)?.Look;
            Check(made.Count == 2 && Kept("Ada") == first.Encode() && Kept("Bram") == second.Encode(), $"each of the {made.Count} saves keeps its own character");
            if (arguments.ContainsKey("guest"))
            {
                SaveData? ada = made.Select(s => s.Data).FirstOrDefault(d => d.Name == "Ada");
                Check(ada != null && ada.Players.Count == 2 && ada.Players.Values.All(p => p.Look != null), "the first game also keeps the guest's character");
            }
        }
        finally
        {
            foreach ((string slot, SaveData _) in SaveStore.List().Where(s => !before.Contains(s.Slot)))
            {
                SaveStore.Delete(slot);
            }
        }

        GD.Print(fails == 0 ? "newgame: ok" : $"newgame: {fails} FAIL");
    }

    private async Task<GameWorld> NewGameBegin(string name, SurvivorLook look)
    {
        boot.ShowMenu(null);
        await Wait(1.0);
        MainMenu menu = boot.GetChildren().OfType<MainMenu>().Last();
        await Click(Find<Button>(menu, b => b.Text == "Start")!);
        await Wait(0.5);
        CharacterEditor editor = Find<CharacterEditor>(menu, _ => true)!;
        editor.Apply(look);
        LineEdit field = Find<LineEdit>(editor, _ => true)!;
        field.Text = name;
        field.EmitSignal(LineEdit.SignalName.TextChanged, name);
        await Wait(0.8);
        Shot($"newgame_start_{name}");
        await Click(Find<Button>(menu, b => b.Text == "Begin")!);
        return await NewGameReady();
    }

    private async Task<GameWorld> NewGameReady()
    {
        for (int i = 0; i < 900; i++)
        {
            GameWorld? world = boot.GetChildren().OfType<GameWorld>().FirstOrDefault(w => !w.IsQueuedForDeletion());
            if (world is { IsReady: true })
            {
                await Wait(1.5);
                return world;
            }

            await Wait(0.1);
        }

        throw new InvalidOperationException("the game did not load");
    }
}
