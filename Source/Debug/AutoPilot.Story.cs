namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Sets a base, lets the first radio broadcast go out, then shows a subtitle, the Radio tab and every journal tab bar, speech bubbles above a party and the crew of the base.</summary>
    private async Task StoryTour(GameWorld world)
    {
        CityMap city = world.City;
        List<BuildingInfo> row = city.Buildings.Where(b => b.Street == city.StartZone && !b.IsManor && b.FrontGate >= 0).OrderBy(b => b.CenterX).ToList();
        BuildingInfo home = row[2];
        world.Lighting.Cycle.Set(12f);
        world.DebugTeleport(city.StartZone, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(4.0);
        GD.Print($"before a base, broadcasts={world.StoryDone.Count}");
        world.DebugCampaign(c => c.SetBase(home.Id));
        await Wait(5.0);
        GD.Print($"after the base, broadcasts={string.Join(",", world.StoryDone)} playing={world.Hud.Subtitles.Playing}");
        StoryBeat beat = StoryCatalog.Find("group_three")!;
        world.DebugMarkStory(["group_three"]);
        world.ReplayStory("group_three");
        world.Hud.Subtitles.Seek(StoryPlan.LineStart(beat, 1) + 0.9f);
        await Wait(0.5);
        Shot("story_subtitle_two");
        world.Hud.Subtitles.Seek(StoryPlan.LineStart(beat, 2) + 1.0f);
        await Wait(0.3);
        Shot("story_subtitle_three");
        GD.Print($"subtitle lines shown={world.Hud.Subtitles.ShownLines} of {beat.Lines.Count}");

        world.Hud.OpenJournalRadio();
        await Wait(0.5);
        Shot("story_radio_few");
        world.Hud.ToggleJournal();
        world.DebugMarkStory(StoryCatalog.All.Take(24).Select(b => b.Id));
        world.Hud.OpenJournalRadio("downtown");
        await Wait(0.5);
        Shot("story_radio_many");
        world.Hud.OpenJournalTab(0);
        await Wait(0.4);
        Shot("story_tabs_requests");
        world.Hud.OpenJournalTab(3);
        await Wait(0.4);
        Shot("story_tabs_awards");
        world.Hud.ToggleJournal();

        int joined = world.DebugRecruitParty(2);
        await Wait(1.0);
        List<PartyActor> party = world.PartyActors.Values.OrderBy(a => a.Id).ToList();
        GD.Print($"party joined={joined} actors={party.Count}");
        bool first = world.DebugBark(party[0], BarkSituation.Zombie, party[0].Trade);
        bool second = world.DebugBark(party[^1], BarkSituation.Hurt, party[^1].Trade);
        await Wait(0.5);
        GD.Print($"bubbles={world.DebugBubbleCount} first={first} second={second}");
        Shot("story_bubbles");
        await Wait(3.5);
        GD.Print($"bubbles after three seconds={world.DebugBubbleCount}");

        // The subtitles share the top of the screen with the party and the compass.
        world.Track(LocationId.Of(SourceKind.Food));
        world.ReplayStory("group_three");
        world.Hud.Subtitles.Seek(StoryPlan.LineStart(beat, 2) + 1.0f);
        await Wait(0.8);
        Shot("story_subtitle_party");
        world.Track(null);

        world.DebugCrewRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Farmer);
        await Wait(0.5);
        int room = home.Rooms.First(r => city.Zones[r].Level == 0);
        world.DebugTeleport(room, city.Zones[room].Floor.GetCenter());
        await Wait(2.5);
        GD.Print($"crew figures={world.DebugCrew.Count}");
        world.DebugRaidWarning();
        foreach (CrewActor crew in world.DebugCrew.Take(2))
        {
            SurvivorMember member = world.Survivors.Find(crew.MemberId)!;
            world.DebugBark(crew, crew.MemberId % 2 == 0 ? BarkSituation.Raid : BarkSituation.Idle, member.Trade);
        }

        await Wait(0.6);
        Shot("story_crew");
        GD.Print($"settings barks={GameSettings.Current.Barks} bubbles={world.DebugBubbleCount}");
    }

    /// <summary>Wins the final raid, lets the epilogue open by itself and shows it at several places, then closes it and replays it from the journal.</summary>
    private async Task EndingTour(GameWorld world)
    {
        CityMap city = world.City;
        world.DebugFillProgress();
        world.DebugRecruitParty(3);
        await Wait(0.5);
        world.DebugCrewRoles(SurvivorRole.Guard, SurvivorRole.Farmer);
        world.DebugCampaign(c => c.Beacon = BeaconPhase.Won);
        GD.Print($"won, endingSeen={world.EndingSeen} open={world.Hud.EndingOpen}");
        await Wait(5.2);
        GD.Print($"after the wait: endingSeen={world.EndingSeen} open={world.Hud.EndingOpen}");
        Shot("ending_fade");
        await Wait(1.6);
        foreach ((string name, float at) in new[] { ("start", 0f), ("lines", 0.2f), ("middle", 0.45f), ("numbers", 0.7f), ("credits", 0.95f), ("end", 1f) })
        {
            world.Hud.DebugEndingScroll(at);
            await Wait(0.2);
            Shot($"ending_{name}");
        }

        Epilogue epilogue = world.EpilogueNow();
        GD.Print($"epilogue lines={epilogue.Lines.Count}");
        GD.Print(string.Join("\n", epilogue.Lines));
        GD.Print(epilogue.Survivors);
        world.Hud.CloseEnding();
        await Wait(0.3);
        GD.Print($"closed, open={world.Hud.EndingOpen} panel={world.Hud.AnyPanelOpen}");
        world.Hud.OpenJournalTab(2);
        await Wait(0.5);
        Shot("ending_stats_replay");
        world.Hud.OpenJournalRadio();
        await Wait(0.5);
        Shot("ending_radio_replay");
        world.Hud.ToggleJournal();
        world.ReplayEnding();
        await Wait(2.0);
        GD.Print($"replayed, open={world.Hud.EndingOpen}");
        world.Hud.DebugEndingScroll(0.2f);
        await Wait(0.3);
        Shot("ending_replay");
        world.DebugTeleport(city.StartZone, new Vector2(300f, CityMap.LaneY));
    }
}
