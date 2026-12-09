namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int thinOutFails;

    private void ThinOutCheck(bool ok, string text)
    {
        if (!ok)
        {
            thinOutFails++;
            GD.Print($"THINOUT FAIL {text}");
        }
    }

    /// <summary>Chases the player with 24 zombies on a street, hides them in place and runs 480 seconds of game time at once. Prints the crowd at 0, 60, 120, 180, 300, 420 and 480 seconds, and `THINOUT FAIL` lines when the crowd does not follow the curve, falls below it, loses a zombie in view, counts a kill or gives a note twice or not at all. Shoots the two notes (`thinout_quieter.png`, `thinout_quiet.png`).</summary>
    private async Task ThinOutTour(GameWorld world)
    {
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(14f);
        world.DebugMuteStory();
        CityMap city = world.City;
        int zone = -1;
        Vector2 at = Vector2.Zero;
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Width >= 2600f && z.Id != city.Manor.StreetZone).OrderBy(z => z.Id))
        {
            zone = street.Id;
            at = new Vector2(street.Width / 2f, CityMap.LaneY);
            world.DebugRemoveZombies(zone);
            world.DebugTeleport(zone, at);
            await Wait(0.8);
            world.DebugRefreshNpcs();
            if (world.DebugNpcBodies.All(b => b.Zone != zone) && !world.PartyInZone(zone).Any() && !world.SurvivorsInZone(zone).Any())
            {
                break;
            }

            zone = -1;
        }

        ThinOutCheck(zone >= 0, "no street without people to run on");
        if (zone < 0)
        {
            return;
        }

        world.DebugRemoveZombies(zone);
        world.DebugSpawnAt(zone, at + new Vector2(430f, 0f), 12);
        world.DebugSpawnAt(zone, at + new Vector2(-690f, 0f), 12);
        for (int i = 0; i < 15; i++)
        {
            world.DebugThinStep(0.1f);
        }

        PlayerActor player = world.Local;
        int chasing = world.Zombies.Values.Count(z => z.Pursuing);
        ThinOutCheck(chasing >= 20, $"only {chasing} zombies chase before the hide");
        world.DebugHeal();
        player.SetHidden(true);
        world.DebugThinStep(0.5f);
        ThinOutState? state = world.ThinOutOf(player.PeerId);
        ThinOutCheck(state is { CrowdSize: 24 }, $"the crowd counted {state?.CrowdSize}, not 24");
        if (state == null)
        {
            GD.Print("thinout: FAIL");
            return;
        }

        int killsBefore = world.DebugKills;
        int[] marks = [0, 60, 120, 180, 300, 420, 480];
        int next = 0;
        int lastStage = 0;
        List<int> stages = [];
        float simulated = 0f;
        while (simulated < 481f)
        {
            if (next < marks.Length && simulated >= marks[next])
            {
                ReportThinOut(world, state, marks[next]);
                next++;
            }

            List<(int Id, Vector2 Position)> gone = world.DebugThinStep(0.1f);
            simulated += 0.1f;
            foreach ((int id, Vector2 position) in gone)
            {
                Vector2 camera = world.DebugCameraOf(player);
                ThinOutCheck(ThinOutRules.OutOfView(position, camera), $"zombie {id} vanished in view at {position} (camera {camera}) after {simulated:0.0} s");
            }

            int alive = state.Members.Count(id => world.Zombies.TryGetValue(id, out ZombieActor? z) && z.Alive);
            int target = ThinOutRules.Remaining(state.CrowdSize, state.HiddenSeconds);
            ThinOutCheck(alive >= target, $"{alive} left, below the curve {target}, after {simulated:0.0} s");
            ThinOutCheck(world.DebugKills == killsBefore, $"a kill was counted after {simulated:0.0} s");
            if (state.Stage != lastStage)
            {
                lastStage = state.Stage;
                stages.Add(lastStage);
                string text = ThinOutRules.Message(lastStage);
                bool shown = false;
                for (int wait = 0; wait < 60 && !shown; wait++)
                {
                    await Wait(0.2);
                    shown = world.Hud.LocationNoticeShowing && world.Hud.LocationNoticeTitle == text;
                }

                ThinOutCheck(shown, $"the note \"{text}\" does not show at {simulated:0.0} s");
                ThinOutCheck(world.Hud.LocationNoticeCaption.Length == 0, $"the note \"{text}\" has a caption: {world.Hud.LocationNoticeCaption}");
                GD.Print($"THINOUT note stage {lastStage} \"{world.Hud.LocationNoticeTitle}\" at {simulated:0.0} s, hidden {state.HiddenSeconds:0.0} s");
                await Wait(HudNoteTiming.FadeIn + 0.4);
                Shot(lastStage == 1 ? "thinout_quieter" : "thinout_quiet");
            }
        }

        ReportThinOut(world, state, 480);
        ThinOutCheck(stages.SequenceEqual([1, 2]), $"notes came as {string.Join(",", stages)}, not 1,2");
        ThinOutCheck(world.Hud.PlainNotesPending == 0, $"{world.Hud.PlainNotesPending} notes still wait");
        int left = state.Members.Count(id => world.Zombies.TryGetValue(id, out ZombieActor? z) && z.Alive);
        ThinOutCheck(left == 3, $"{left} of the crowd remain after 480 s, not 3");
        ThinOutCheck(state.Removed >= 21 - 2, $"only {state.Removed} removed");
        GD.Print($"THINOUT hidden {state.HiddenSeconds:0.0} s, removed {state.Removed}, kept {state.Members.Count(state.IsKept)}, kills {world.DebugKills - killsBefore}");
        await Wait(HudNoteTiming.Total + 0.3);
        GD.Print(thinOutFails == 0 ? "thinout: ok" : $"thinout: {thinOutFails} FAIL");
    }

    private void ReportThinOut(GameWorld world, ThinOutState state, int seconds)
    {
        int alive = state.Members.Count(id => world.Zombies.TryGetValue(id, out ZombieActor? z) && z.Alive);
        int target = ThinOutRules.Remaining(state.CrowdSize, state.HiddenSeconds);
        GD.Print($"THINOUT t={seconds,3} hidden={state.HiddenSeconds,6:0.0} crowd={state.CrowdSize} curve={target} alive={alive} walking={state.Leaving.Count} removed={state.Removed} zombies={world.Zombies.Count} stage={state.Stage}");
    }
}
