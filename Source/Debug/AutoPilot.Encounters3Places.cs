namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    // A sheet of the work station of every trade, then a handful of places visited so the station can be judged on its counter.
    private async Task Places17(GameWorld world)
    {
        SpecialService[] services = Enum.GetValues<SpecialService>();
        int columns = 6;
        PixelCanvas sheet = new(columns * 68, ((services.Length + columns - 1) / columns) * 26);
        sheet.Rect(0, 0, sheet.Width, sheet.Height, new Color(0.34f, 0.3f, 0.27f));
        for (int i = 0; i < services.Length; i++)
        {
            PixelCanvas station = PlaceStationArt.Paint(services[i]);
            sheet.Blit(station, ((i % columns) * 68) + 2, ((i / columns) * 26) + 3);
        }

        sheet.Save($"{output}/enc3_stations.png", 5);
        string[] keys = arguments.TryGetValue("places", out string? named) ? named.Split(',') : ["kitchen", "arms", "clinic", "seams", "sparks", "charts", "farrier", "greengrocer", "apiary", "weaver", "sanctuary", "reading"];
        foreach (SpecialPlan plan in world.Places.Where(p => keys.Contains(p.Location.Key)))
        {
            world.DebugClearZone(plan.Zone);
            world.DebugTeleport(plan.Zone, plan.Position + new Vector2(plan.Position.X > 200f ? -48f : 48f, 22f));
            await Wait(5.5);
            int stations = world.EnsureView(plan.Zone).StationCount;
            bool counter = SpecialPlanner.CounterOf(world.City.Zones[plan.Zone], plan.Position) != null;
            GD.Print($"encounters3: place {plan.Location.Key} counter={counter} stations={stations}");
            if (stations == 0)
            {
                GD.Print($"ENCOUNTERS3 FAIL: {plan.Location.Key} shows no station");
            }

            Shot($"enc3_place_{plan.Location.Key}");
        }
    }

    // The base with a survivor asking, one served and a taken fetch job, then the contact radio quiet and on the air.
    private async Task Radio17(GameWorld world)
    {
        world.DebugMuteStory();
        world.Lighting.DebugBrightInteriors = true;
        world.DebugCampaign(c => c.SetBase(world.City.Manor.BuildingId));
        world.DebugCampaign(c => c.AddProject(BaseProjects.RadioRoom));
        await Wait(1.0);
        world.DebugRecruit(4);
        await Wait(1.5);
        int room = world.City.Buildings[world.Campaign.Base].Rooms[0];
        world.DebugClearZone(room);
        world.DebugTeleport(room, world.City.Zones[room].Floor.GetCenter());
        await Wait(5.5);
        if (world.ContactRadio == null)
        {
            GD.Print("ENCOUNTERS3 FAIL: the base has no contact radio");
            return;
        }

        Vector2 at = world.ContactRadio.Position + new Vector2(30f, 40f);
        world.DebugTeleport(room, at);
        await Wait(1.0);
        Shot("enc3_radio_quiet");
        world.DebugContact(30f);
        await Wait(0.5);
        if (!world.ContactRadio.Live)
        {
            GD.Print("ENCOUNTERS3 FAIL: the radio stays dark during a contact");
        }

        Shot("enc3_radio_live");
        List<(int MemberId, int Zone, Vector2 Position)> crew = [];
        foreach (int zone in world.City.Buildings[world.City.Manor.BuildingId].Rooms.Order().Append(world.City.Manor.YardZone))
        {
            world.DebugClearZone(zone);
            world.DebugTeleport(zone, world.City.Zones[zone].Floor.GetCenter());
            await Wait(0.7);
            crew.AddRange(world.DebugCrew.Where(c => c.Zone == zone && crew.All(k => k.MemberId != c.MemberId)).Select(c => (c.MemberId, c.Zone, c.Position)));
            if (crew.Count >= 3)
            {
                break;
            }
        }

        GD.Print($"encounters3: crew {crew.Count}, in {string.Join(",", crew.Select(c => c.Zone))}");
        for (int i = 0; i < crew.Count && i < 3; i++)
        {
            int member = crew[i].MemberId;
            int home = crew[i].Zone;
            Vector2 post = crew[i].Position;
            world.DebugRequestFor(member, i == 1 ? RequestKind.Scout : RequestKind.Fetch, "beans");
            world.DebugClearZone(home);
            world.DebugTeleport(home, post + new Vector2(56f, 14f));
            await Wait(1.2);
            CrewActor? now = world.DebugCrew.FirstOrDefault(c => c.MemberId == member);
            GD.Print($"encounters3: request {i} shows {now?.DeliverableShown}");
            Shot($"enc3_request_{i}_asked");
            world.Manor.Deposit("beans", 5);
            if (i == 1)
            {
                world.DebugMeetRequests();
            }

            await Wait(3.0);
            now = world.DebugCrew.FirstOrDefault(c => c.MemberId == member);
            GD.Print($"encounters3: request {i} after {now?.DeliverableShown}");
            if (now == null || !now.DeliverableShown.StartsWith(i == 1 ? "done" : "full:", StringComparison.Ordinal))
            {
                GD.Print($"ENCOUNTERS3 FAIL: request {i} shows no completed state");
            }

            Shot($"enc3_request_{i}_done");
        }

        world.DebugTakeFetchJob();
        float board = world.BoardX(world.City.Zones[room]) ?? 100f;
        world.DebugTeleport(room, new Vector2(board + 50f, world.City.Zones[room].Floor.Position.Y + 40f));
        await Wait(1.5);
        Shot("enc3_jobcards");
    }
}
