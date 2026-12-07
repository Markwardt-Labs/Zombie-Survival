# Campaign

The campaign layer sits over the city: special sources, one base, claimed outposts and a compass. `CampaignState` holds it and is shared by every peer; the host applies changes (`GameWorld.HostCampaignAction`) and broadcasts `CampaignData` (base building and outpost buildings), which is also saved in `SaveData.Campaign` and sent in the welcome message.

## Sources

`SourceCatalog` lists the 15 sources in five groups, each with a district, the building kinds that can hold it and what connecting it unlocks. `SourcePlanner` picks one building per source from the seed (`CityMap.Sources`), each in a different building, preferring the listed kinds and falling back to any building of the district. Only districts the city has are placed: the two lower streets are the suburbs (group 1) and the two upper streets midtown (group 2). Sources of groups 3 to 5 exist in the catalog but are not placed yet, so nothing past group 2 is ever revealed.

## Network

Distances use a city-wide plane (`CampaignState.Plane`: x along the street, streets stacked 500 px apart). The base reaches 1700 px and an outpost 1150 px; two buildings are linked when both are within the shorter of their reaches. The network is every building linked to the base through a chain of claimed buildings. A source is connected when its building is within reach of any building in the network. A group is complete when every placed source in it is connected, and completing group n reveals group n+1; the player knows group 1 from the start.

## Base and outposts

The B key opens the Survey panel (`GameHud.Survey`): the known sources with Track buttons, and, inside a building, the buttons to make it the single base (moving the base is allowed), claim it as an outpost or give the outpost up. An outpost needs a base, no living zombie of the building, and a barricaded front door at the moment of claiming; the manor can only be the base. Inside the base the panel also opens the shared stash and rests and saves. Banners tell when a source connects and when a group is revealed.

## Compass

`CompassView` at the top right shows a needle toward the tracked source and its name, never a distance. Each player tracks their own source (saved in `PlayerSave.Tracking`); only sources of revealed groups can be tracked.

## Base projects and recipes

`BaseProjects` lists nine projects, each needing a connected source and paid from the base storage (the manor stash) through the Base panel (`GameHud.Base`, opened from the Survey while inside the base): Kitchen and Garden Beds (Food), Fuel Store (Fuel), Barricaded Windows, Palisade and Watch Post (Materials), Armory (Light weapons), Water Purifier (Water) and Advanced Workbench (Parts). The built set is saved in `CampaignData.Projects` and stays with the player when the base moves. Each project has a defense value and a threat value. The Advanced Workbench also lets weapons be repaired at the base.

`Recipes` lists what the base can make from the player's bag. Basic recipes (bandages, rope, tape, wire, whistle, firecrackers, spiked bat and similar) need only the base. The rest need a station project, and two advanced ones also need an engineer survivor working. Working crafters give a chance (20 percent each, at most 60) that a craft uses one less of every input.

## Objectives

`Objectives` holds 27 small goals in four tiers (searching, kills, cleared buildings, crafting, connected sources, outposts, projects, survivors, hordes, groups). A tier opens when three quarters of the one before are done. The host counts the stats every two seconds (`GameWorld.HostCampaignTick`), finishes met objectives, pays the reward into the base storage and broadcasts; the Survey panel shows the next six with progress.

## Raids

While a base has any threat (project threat plus one per outpost) the host runs raids (`RaidPlan`, `GameWorld.Raids`): the first after about six minutes, then every 720 seconds minus 25 per threat point (floor 300). A 20 second warning is followed by 4 plus 2 per threat zombies (scaled by the group, at most 36) spawned in the base's street. Every six seconds the defense (project defense plus guard strength) puts some down, at half rate while players are at the base. After 100 seconds the rest leave. If none were fought by players and some are left alive the storage loses 8 to 30 percent of each item. A repelled raid pays scrap. Raid timers are not saved.
