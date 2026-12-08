namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Walks through the specialists: hidden before the Communications source is connected, found and recruited after, then the People, Base and Survey panels.</summary>
    private async Task Specialists(GameWorld world)
    {
        CityMap city = world.City;
        GD.Print($"specialists planned={world.SpecialistEncounters.Count} sources={string.Join(",", city.Sources.Keys)}");
        foreach (SurvivorEncounter planned in world.SpecialistEncounters)
        {
            GD.Print($"  {planned.Specialist} {planned.Name} in building {planned.Building} {city.Buildings[planned.Building].Type} district={city.DistrictOf(city.Buildings[planned.Building].Street)} cost=[{SurvivorCost.Describe(planned.Cost)}] \"{planned.Personality}\"");
        }

        SurvivorEncounter first = world.SpecialistEncounters[0];
        world.DebugClearZombies(first.Building);
        world.DebugTeleport(first.Zone, first.Position + new Vector2(-24, 4));
        await Wait(0.8);
        GD.Print($"before communications: visible={world.EncounterVisible(first)} prompt='{world.PromptText}' blocker={world.RecruitBlocker(first)}");
        Shot("specialists_hidden");

        BuildingInfo home = city.Buildings.First(b => !b.IsManor && b.Id != first.Building && city.Zones[b.Rooms[0]].IsRoom);
        ZoneInfo homeRoom = city.Zones[home.Rooms[0]];
        world.DebugTeleport(homeRoom.Id, homeRoom.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        await Wait(0.3);
        foreach (SourceKind kind in new[] { SourceKind.Communications, SourceKind.Labs, SourceKind.Power, SourceKind.Parts, SourceKind.HeavyIndustry, SourceKind.Medicine })
        {
            city.Sources[kind] = home.Id;
        }

        world.Campaign.SetBase(home.Id);
        world.Hud.RefreshLocations();
        await Wait(0.3);
        GD.Print($"communications connected={world.Campaign.IsConnected(SourceKind.Communications)} known={world.Campaign.SpecialistsKnown()}");

        List<(SurvivorEncounter Encounter, string Shot)> targets = world.SpecialistEncounters.Select(e => (e, $"specialists_{e.Specialist}")).ToList();
        foreach ((SurvivorEncounter encounter, string shot) in targets)
        {
            world.DebugClearZombies(encounter.Building);
            world.DebugTeleport(encounter.Zone, encounter.Position + new Vector2(-70, 6));
            await Wait(0.7);
            world.DebugTeleport(encounter.Zone, encounter.Position + new Vector2(-24, 4));
            await Wait(0.6);
            GD.Print($"{encounter.Specialist}: visible={world.EncounterVisible(encounter)} prompt='{world.PromptText}'");
            Shot($"{shot}_prompt");
            foreach (SurvivorCost cost in encounter.Cost)
            {
                world.DebugGive(cost.Item, cost.Count);
            }

            await Tap(GameInput.Interact);
            await Wait(0.5);
            GD.Print($"recruited {encounter.Name}: has={world.HasSpecialist(encounter.Specialist!.Value)} roster={world.Survivors.Count} regular={world.Survivors.RegularCount} of {world.Survivors.Capacity}");
        }

        GD.Print($"engineers={world.EngineersWorking} full={world.Survivors.IsFull}");
        world.DebugTeleport(homeRoom.Id, homeRoom.Floor.GetCenter());
        await Wait(0.5);
        world.Hud.TogglePeople();
        await Wait(0.4);
        Shot("specialists_people");
        world.Hud.TogglePeople();

        foreach (ItemDef item in ItemCatalog.All)
        {
            world.DebugStash(item.Id, 40);
        }

        await Wait(0.3);
        world.CampaignAction($"project:{BaseProjects.Laboratory}");
        world.CampaignAction($"project:{BaseProjects.Generator}");
        world.CampaignAction($"project:{BaseProjects.Infirmary}");
        await Wait(0.4);
        GD.Print($"projects={string.Join(",", world.Campaign.Projects)} boost={world.InteriorBoost}");
        world.Hud.OpenBase();
        await Wait(0.4);
        Shot("specialists_base_projects");
        world.Hud.OpenBaseResearch();
        await Wait(0.2);
        Shot("specialists_base_research_before");
        world.CampaignAction($"research:{ZombiePower.ThickSkin}");
        await Wait(0.3);
        world.Hud.OpenBaseResearch();
        await Wait(0.4);
        Shot("specialists_base_research");
        GD.Print($"researching={world.Campaign.Researching} maxhp={world.MaxHealthNow}");
        world.Hud.CloseBasePanel();

        BuildingInfo post = city.Buildings.First(b => !b.IsManor && b.Id != home.Id && b.Id != first.Building);
        world.Campaign.AddOutpost(post.Id);
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("specialists_locations_unmanned");
        world.Hud.ToggleLocations();
        world.LoseOutpost(post.Id);
        await Wait(0.3);
        world.Hud.ToggleLocations();
        await Wait(0.4);
        Shot("specialists_locations_lost");
        GD.Print($"lost={string.Join(",", world.Campaign.Lost)} outposts={world.Campaign.Outposts.Count}");
        world.Hud.ToggleLocations();
    }
}
