namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly Dictionary<WorldSceneKind, float> sceneAges = new()
    {
        [WorldSceneKind.ChurchBell] = 0.35f,
        [WorldSceneKind.SchoolBell] = 0.35f,
        [WorldSceneKind.BuoySwing] = 0.35f,
        [WorldSceneKind.CanSway] = 0.3f,
        [WorldSceneKind.FlareArc] = 1.3f,
        [WorldSceneKind.TrainGlow] = 4.5f,
        [WorldSceneKind.ShutterDrop] = 1.0f,
        [WorldSceneKind.GlassShards] = 0.7f,
        [WorldSceneKind.PipeSpray] = 1.4f,
        [WorldSceneKind.Crackers] = 1.0f,
        [WorldSceneKind.ScaffoldDust] = 1.4f,
        [WorldSceneKind.RoofDust] = 0.6f,
        [WorldSceneKind.ChimneyDust] = 0.6f,
        [WorldSceneKind.WingFlap] = 1.0f,
        [WorldSceneKind.RubbleHeap] = 2.5f,
        [WorldSceneKind.LootBag] = 0.7f,
        [WorldSceneKind.HymnNotes] = 2.5f,
        [WorldSceneKind.FiddleNotes] = 2.5f,
        [WorldSceneKind.RadioGlow] = 2.5f,
        [WorldSceneKind.WhistleSteam] = 1.2f,
        [WorldSceneKind.AmbushDust] = 1.5f,
    };

    private static readonly HashSet<WorldSceneKind> nightScenes = [WorldSceneKind.FlareArc, WorldSceneKind.SirenLamp, WorldSceneKind.HornLamp, WorldSceneKind.Generator, WorldSceneKind.RadioGlow, WorldSceneKind.HymnNotes, WorldSceneKind.OwlRoof, WorldSceneKind.TrainGlow];

    /// <summary>Sets up and shoots every state the world shows for the mechanics of the audit (building fronts infested and cleared, route blockage, risk lanterns, theft and ambush props, loot bags and every event prop reaction), with full frames and contact sheets of crops around each scene.</summary>
    private async Task WorldVisuals(GameWorld world)
    {
        CityMap city = world.City;
        GD.Print($"viewport {GetViewport().GetTexture().GetSize()}");
        world.DebugMarkStory(StoryCatalog.All.Select(b => b.Id));
        await Wait(1.0);
        world.Lighting.Cycle.Set(12f);
        List<BuildingInfo> pool = [.. city.Buildings.Where(b => b.Street == 0 && !b.IsManor && !world.IsPlaceBuilding(b.Id))];
        BuildingInfo few = pool.First(b => b.Infestation == Infestation.Few);
        BuildingInfo horde = pool.First(b => b.Infestation == Infestation.Horde);
        BuildingInfo empty = pool.First(b => b.Infestation == Infestation.Empty);
        BuildingInfo hidden = pool.First(b => b.Infestation == Infestation.Hidden);
        world.DebugClearZone(0);
        foreach ((string label, BuildingInfo b) in new[] { ("few", few), ("horde", horde), ("empty", empty), ("hidden", hidden) })
        {
            world.DebugHeal();
            world.DebugTeleport(0, new Vector2(b.DoorX, 252f));
            await Wait(1.0);
            GD.Print($"facade {label}: {b.Name} mark={world.MarkOf(b)} shown={world.DebugLocalView.FacadeMarkShown(b.Id)}");
            Shot($"wv_facade_{label}");
        }

        foreach ((string label, BuildingInfo b) in new[] { ("few", few), ("horde", horde) })
        {
            world.DebugTeleport(0, new Vector2(b.DoorX, 252f));
            world.DebugMarkCleared(b.Id);
            await Wait(0.8);
            GD.Print($"facade {label} cleared: mark={world.MarkOf(b)} shown={world.DebugLocalView.FacadeMarkShown(b.Id)}");
            Shot($"wv_facade_{label}_cleared");
        }

        await RouteProps(world);
        await SceneSheets(world);
    }

    private async Task RouteProps(GameWorld world)
    {
        CityMap city = world.City;
        int start = world.DebugRouteBase();
        BuildingInfo baseBuilding = city.Buildings[start];
        List<int> chain = [.. city.Buildings.Where(b => b.Street == baseBuilding.Street && !b.IsManor && b.Id != start && !world.IsPlaceBuilding(b.Id)).OrderBy(b => Math.Abs(b.CenterX - baseBuilding.CenterX)).Take(6).Select(b => b.Id).Where(world.DebugClaim)];
        GD.Print($"route base={baseBuilding.Name} street={baseBuilding.Street} chain={string.Join(',', chain.Select(world.OutpostName))}");
        foreach (int id in chain.Where(id => !CampaignState.IsRouteNode(id)).Take(2))
        {
            BuildingInfo outpost = city.Buildings[id];
            world.DebugClearZone(outpost.Street);
            world.DebugHeal();
            world.DebugTeleport(outpost.Street, new Vector2(outpost.DoorX, 252f));
            await Wait(1.0);
            GD.Print($"outpost {outpost.Name} risk={world.RiskTo(id)} marks={world.DebugLocalView.RouteMarkCount}");
            Shot($"wv_route_post_{id}");
        }

        int blocked = chain.FirstOrDefault(id => !CampaignState.IsRouteNode(id));
        if (blocked != 0 || chain.Count > 0)
        {
            BuildingInfo outpost = city.Buildings[chain[0]];
            world.DebugRouteIncident(RouteIncident.Blocked, chain[0]);
            world.DebugTeleport(outpost.Street, new Vector2(outpost.DoorX + 40f, 252f));
            await Wait(1.2);
            GD.Print($"blocked {outpost.Name}: {world.Campaign.Blocked.Count} marks={world.DebugLocalView.RouteMarkCount}");
            Shot("wv_route_blocked");
            world.DebugRouteIncident(RouteIncident.Theft, chain[0]);
            await Wait(0.8);
            Shot("wv_route_theft");
            world.DebugRouteIncident(RouteIncident.Ambush, chain[0]);
            await Wait(1.6);
            Shot("wv_route_ambush");
        }
    }

    private async Task SceneSheets(GameWorld world)
    {
        world.DebugClearZone(0);
        Image sheet = Image.CreateEmpty(1200, 1100, false, Image.Format.Rgba8);
        int cell = 0;
        int sheets = 0;
        foreach (WorldSceneKind kind in Enum.GetValues<WorldSceneKind>().Where(k => k != WorldSceneKind.None))
        {
            bool night = nightScenes.Contains(kind);
            world.Lighting.Cycle.Set(night ? 22f : 12f);
            world.DebugClearZone(0);
            world.DebugHeal();
            world.DebugTeleport(0, new Vector2(1800f, 262f));
            await Wait(0.5);
            WorldScene? scene = world.DebugScene(kind, 70f);
            if (scene == null)
            {
                GD.Print($"scene {kind}: none");
                continue;
            }

            float target = sceneAges.GetValueOrDefault(kind, 1.2f);
            for (int i = 0; i < 80 && IsInstanceValid(scene) && scene.Age < target; i++)
            {
                await Wait(0.05);
            }

            await Wait(0.02);
            GD.Print($"scene {kind}: age={scene.Age:0.00} anchor={WorldSceneRules.AnchorOf(kind)} count={world.DebugLocalView.SceneCount}");
            Image frame = GetViewport().GetTexture().GetImage();
            if (kind is WorldSceneKind.ChurchBell or WorldSceneKind.FlareArc or WorldSceneKind.RubbleHeap or WorldSceneKind.OwlRoof)
            {
                frame.SavePng($"{output}/wv_scene_{kind}.png");
            }

            float scale = frame.GetWidth() / 640f;
            Vector2 at = (scene.Position - world.DebugCameraCenter + new Vector2(320f, 180f)) * scale;
            Rect2I crop = new((int)Math.Clamp(at.X - (75f * scale), 0f, frame.GetWidth() - (150f * scale)), (int)Math.Clamp(at.Y - (95f * scale), 0f, frame.GetHeight() - (110f * scale)), (int)(150f * scale), (int)(110f * scale));
            Image piece = frame.GetRegion(crop);
            piece.Resize(300, 220, Image.Interpolation.Nearest);
            sheet.BlitRect(piece, new Rect2I(0, 0, 300, 220), new Vector2I((cell % 4) * 300, (cell / 4) * 220));
            cell++;
            if (cell == 20)
            {
                sheet.SavePng($"{output}/wv_scenes_{sheets++}.png");
                sheet.Fill(Colors.Black);
                cell = 0;
            }

            if (IsInstanceValid(scene))
            {
                scene.QueueFree();
            }
        }

        if (cell > 0)
        {
            sheet.SavePng($"{output}/wv_scenes_{sheets}.png");
        }
    }
}
