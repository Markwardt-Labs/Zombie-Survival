# World events

Random events break up a quiet stretch of play. `WorldEventPlan` holds the pure rules (weights, cooldown, durations, effects) and `GameWorld.Events.cs` runs them: the host decides and simulates, every peer mirrors through RPCs (`RpcWorldEvent`, `RpcEventSite`, `RpcSiteOpened`, sounds through the usual broadcasts).

## Choosing

The host waits 200 s after a world starts, then 240 to 540 s after each event (`WorldEventPlan.Cooldown`). The countdown only runs when no timed event is active, no raid (`RaidActive`), no final raid and the pacing phase is not Warning or Horde. The anchor is a random living player (`SpawnAnchor`, so a player indoors counts as standing at the door of the building); its street gives the district, and the event is picked by `WorldEventPlan.Weights(group, district, night)` with `RevealedGroups()` as the group. Supply Drop, Storm, Cold Snap, Fog and Thunderstorm are always possible; Heatwave only by day; Distress, Migration, Airdrop and Refugees from group 2; Blackout from group 2 and only at night; Convoy from group 3 and only in a district from Downtown on. Medical, Old Town and Downtown favour Distress, Military favours Supply Drop, and Military, Industrial and Downtown favour Convoy. An event that cannot be placed (a tunnel anchor, no free spot) retries after 30 to 45 s.

## Events

- Supply Drop: a supply crate 200 to 420 px from the anchor with a swaying red flare plume, a few wandering zombies. Holding E for 2.4 s opens it and gives a large stack (`LootTable.Event`, rich in the district's own items) to the player who opened it.
- Distress Signal: picks a building on the anchor's street at least 220 px away that is not the manor, the base or a cleared building, marks one unsearched container as a cache with better loot (`EventCacheLoot`, applied when it is searched), adds 3 to 5 zombies (scaled) to that room and shows a flare at the door. If no building fits, a supply drop happens instead.
- Convoy Wreck: three wreck props (`WorldEventPlan.ConvoyProps` by district) in a row 150 px apart on the road, two locked cargo crates between them and 4 to 6 zombies guarding. Cargo opens by holding E for 6 s, or 3 s with a lockpick set in the bag. The wrecks stand on the lower road row and, like supply crates and cargo, block movement until the site is removed; opened sites look the same as closed ones.
- Zombie Migration (60 s): 8 to 12 zombies in a line spawn 360 px from the anchor and shamble toward the base street (`ZombieActor.March`, the leaving walk at 0.4 speed); they stop near the base door when it is on the same street, otherwise they march the way of the base street's number. A migrant that spots a player behaves normally. Migrants are exempt from `DespawnFar` while the event runs.
- Storm (180 s): the light is tinted and 28 percent darker, zombie detect range is 70 percent, and a `RainOverlay` (150 streaks, anchored in the world so they pass by as the player walks) draws in the HUD canvas layer under the vignette while the local player is outdoors.
- Blackout (300 s, night only): the light loses up to 55 percent, fading with daylight.
- Cold Snap (240 s): stamina recovers at half speed and the light takes a cold tint.
- Fog (200 s): the light is 14 percent darker and grey, zombie detect range is 75 percent.
- Heatwave (240 s, day only): stamina recovers at 70 percent speed and the light is warm.
- Thunderstorm (150 s): rain like a storm, 40 percent darker, detect range 60 percent, stamina at 80 percent, lightning flashes and thunder every 5 to 16 s outdoors, and the interior light boost is off. A rain poncho cancels its stamina penalty, a winter coat softens a cold snap and a canteen a heatwave (`GearRules.WeatherRelief`).
- Airdrop: a plane flies over and one of four crates (medicine, arms, food, tools; `LootTable.Airdrop`) comes down near the anchor on a parachute and lights a flare. Players call the same drop with the signal pistol (`Docs/Components/Signal.md`).
- Dog pack (from group 2, instant): two or three hungry strays turn up in a street near the anchor with a couple of the dead drawn by the barking (`GameWorld.EventsMore.cs`). They are temporary `DogSpot`s (ids from 1000, synced with `RpcDogPack`) that follow the normal befriend path with any dog food and wander off after 10 minutes; only one pack is out at a time.
- Power outage (from group 2, 270 s): the light is slightly darker and cool, and the electric fence is dead (`WorldEventPlan.FencePowered`, `GameWorld.FenceHasPower`) unless the base has a Generator. In a power outage or a blackout the mains lights go out: lit windows and room lights, lamps, blade and neon signs (the neon shows its dark tubes), screens, traffic and signal lamps, beacons and tram sparks (`AmbientLoops.NeedsPower`), while flames, gas heaters, batteries and buoys burn on. Saved like other weather.
- Traders caravan (from group 3, by day, instant): a trader visit starts near the anchor and stays 1.5 times as long (`WorldEventPlan.TraderStay`), with a bell and a crowd murmur and a few of the dead drawn to the noise. It does nothing while a trader is already out.
- Refugees: three abandoned duffel bags or suitcases lie along the street with zombies behind them (`LootTable.Belongings`, held E for 1.8 s).

- Lightning strike (from group 2, instant): a bolt hits a point of the street 260 to 620 px from the anchor with thunder, sparks and a burning patch (`GadgetRules.ThrowMolotov`) that draws the dead (`GameWorld.EventsLiving.cs`).
- Looter band (from group 3 in Midtown or later, instant): a wreck, a cargo crate and two to four hostile survivors; one band at a time.
- Strangers (daytime only, instant): a lone survivor or a party of two or three (`StrangerPlan`, ids from 3000, `GameWorld.Strangers.cs`) stand in a street near the anchor for 9 minutes. They can only be talked to (`DialogueKind.Stranger`, the `stranger` tree), never recruited or hurt, are drawn by `StrangerActor`, synced with `RpcStrangers` and `RpcStrangersGone` and not saved. A first talk counts for the feats.

Fog, Heatwave and Thunderstorm are timed weather (`WorldEventPlan.IsWeather`), saved like Storm; rain barrels fill during any rain (`WorldEventPlan.Rains`).

Weather looks are pure rules in `WeatherRules`: wind strength (`WindStrength`, `WindSpeed`) speeds up flags, bunting, banners, washing lines and hanging signs up to three times in a windstorm, `FogDensity` scales the fog by district (Waterfront heaviest, Downtown thinnest), `PuddleFill` and `Ease` grow puddles with the ground wetness and dry them slowly, and `SnowCover` lays white drifts on roofs and a pale bluish dusting on the street in a cold snap (`GameWorld.GroundSnow`, eased like wetness, painted by `AmbientLife`, melting after the weather). A dust storm, a windstorm, hail and a smoke pall leave sand, leaf and paper litter, ice pellets and ash on the street (`WeatherMarkRules`, `WeatherMarkArt`, `GameWorld.GroundMark`): patches appear one by one along the walls and curb, then over the road, and go again (ice within a minute, the rest over a few). Animals keep out of sight in weather that would drive them to cover (`CritterRules.Sheltering`): the small street animals, crows, rats, bats (also in a cold snap) and the loops that are animals (wire birds, roof cats, rat tails, flies and moths). Footprints (`FootprintRules`, `FootprintTrail`) are flat ground marks of the local player's steps by surface (snow once the street is dusted, drawn as soft pressed bluish dents with a pale lip, none on bare asphalt; mud, wet, dust, blood from a stain), at most 28, fading; glass shards (`FxKind.Shards`) fall from a broken bottle or a sprung glass trap. Weather eases in and out over 4 s; weather already running in a loaded or joined game is up at once, snow included. `LightRig.SetWeather` carries the tint and gloom (halved indoors), and `GameWorld.EventDetect` and `EventStamina` feed `ZombieActor` and `PlayerActor`.

## Sites and saving

`EventSite` records (crate, cargo, wreck, signal) are drawn by `EventSiteView` in the zone's entity layer and removed 15 minutes after they appear; opening is host authoritative (`HostOpenSite`, loot sent to the opener like a search); an opened site shows it: the supply crate stands open with its lid off and straw out, dropped duffels and suitcases lie unpacked, wreck cargo dims and the flare plume is gone. A distress flare goes out once its marked cache has been searched. Sites (with their age and opened flag), marked caches, distress flares and the strays of a dog pack are kept in the save (`SaveData.Lying`). Whatever an event spawned along with loot to open or search guards it (`GameWorld.Guards.cs`): living guards of loot not yet taken are saved with their look, health and place, and after loading each is put down once a player is near (at once in a room), so loading elsewhere does not clear them away. Migrants are not saved. A joining client gets the sites with their age and opened flag in the welcome message (`WelcomeData.Sites`). `WorldEventData` (`SaveData.Events` and the welcome message) holds the active timed event, its seconds left and the cooldown; a migration is not restored.

`GameWorld.ForceEvent(kind)` starts an event at once for the `events` AutoPilot scenario (`-- --auto=events`, screenshots of each event).

## Fourth wave

Six more events (ids 19 to 24, group 2 and later). Timed weather: Hail (120 s, day only, rain overlay, zombies notice 35 percent less, fires burn a quarter shorter, noise carries a fifth less, a little darker) and Bright Moon (240 s, night only, a cool tint, a large full moon with a halo in the sky behind the skyline (`SkyView.ApplyMoon`) and silver blue light over the open street (`LightRig`), zombies notice 15 percent more). One shot: Car Alarm (Midtown and later; a parked car with a live alarm 280 to 1100 px away goes off, see `Docs/Components/Hazards.md`, `GameWorld.EventsFourth.cs`), Gunfire Afar (3 to 5 shots 520 to 900 px away draw the dead of the street for 14 s, twice as often in the Military district, rarer by day), Roadside Stash (a wreck, a dropped bag of belongings and the dead that chased the traveler) and Howler Call (Downtown and later; a howler stands 380 to 700 px away, more often at night). There is no banner: the sounds, the weather and the barks are the cue. Rain muffles noise through `WeatherRules.NoiseFactor`.

## Fifth wave

Smoke pall and windstorm are timed weather (the dead notice less, fires burn lower, shots carry less). Bells toll and generator hum are noise beacons that lure the dead near them for 30 and 40 s (`StartBeacon`, `TickBeacon`). A wall collapse drops rubble and a small cache, and carrion crows mark a spot with a dropped bag. All run on the host and ride the usual `RpcWorldEvent` and sound broadcasts.

## Sixth wave cues

Seven world cues (`WorldCues`: flare arc, train horn, shutter slam, glass crash, far siren, dog chorus and pipe burst) sound in a street near the player, pull the dead of the street toward the spot for a few seconds and may leave one to four standing there. The dust storm is a timed weather event. With the Radio Network the events that bring strangers and traders weigh 1.8 times as much.

## Seventh wave cues

Eight noises in `WorldCues.Seventh`, chosen like the sixth wave cues with no announcement: a hymn, a shift whistle, a string of firecrackers, a falling scaffold, a radio song, a dropped pack, a collapsing roof and a rattling cart. They count as `seventhcues`. Clothing that suits a timed weather (warm in a cold snap, cool in a heat wave, rain gear in a storm) counts as dressed.

## Ninth wave cues

Ten noises in `WorldCues.Ninth` (a buoy bell, a gate clang, a fiddle, a creaking tower, a crumbling chimney, a wing clap, a school bell, a stuck horn, a rattling can, an owl), announced like the seventh wave cues with no text; each counts for the `ninthcues` feat counter. The base events (toast, funeral bell, scuffle, wedding chime) are cues played at dawn by `BaseEventRules`.

## Prop reactions

Every noise cue, bells, generator hum, wall collapse and carrion crows also show a small prop reaction at their spot on every machine (`WorldScene`, see `Docs/Components/World.md`), so the sound has something to look at. A reaction still playing is also shown to a player who joins or walks into that street later (`WorldSceneRules.Replays`), already that far along.

## Tenth wave cues

Eight noises in `WorldCues.Tenth` (`kettlewhistle`, `bottleroll`, `clockchime`, `manholelid`, `vanecreak`, `tarpflap`, `barrelflare`, `lampbuzz`) come from `WorldCues.AddTenthWeights` from the second group on, with the kettle and clock by day, the lamp and barrel by night and the lid and barrel from midtown out. Each has its own scene in `WorldScene.Tenth.cs`, drawn from rects and lines (steam in a lit window, rolling bottles, a clock face with rings, a lid on a steam plume, a spinning vane, a tarp, a barrel fire and a lamp with moths); the barrel and the lamp are lights that also glow at the screen edge. `tenthcues` counts them for the achievements.

## Twelfth wave cues

Six noises in `WorldCues.Twelfth` (`beamhum`, `tannoy`, `pyrecrackle`, `dronebuzz`, `transformerpop`, `doorpound`) come from `WorldCues.AddTwelfthWeights` from the second group on: the searchlight by night over the army and the hospital, the drone by day, the loudspeaker and the burn pit where the quarantine is hardest, the transformer and the pounded door in the built up and quiet districts. Each has a scene at its spot (a sweeping beam from a roof, a pole with two flared horns and a blinking red beacon lamp, a burning pyre of logs on the pavement with smoke over the roofs, a drone with a slow red light, a transformer arcing on a pole above a snapped line that spits sparks on the street, a boarded door shaking) and the tannoy, transformer and door also pull one or two stragglers. They never fire during a horde or a raid.

## Seventeenth wave cues

Four noises in `WorldCues.Round17` (`convoyrumble`, `flarelaunch`, `surgebuzz`, `raidrush`) come from `WorldCues.AddRound17Weights` from the second group on, the convoy and the raid from the third. `WorldScene.Seventeenth.cs` stages them: a jeep and two trucks pass down the lane and leave ruts and a dropped ration crate; a flare climbs and hangs on its canopy, washes the street red and leaves a smoking casing; three street lamps swell and burst, leaving glass, glowing filaments and short falls of sparks; looters break a shopfront, run down the line of the road the street's props hide least (`WorldSceneRules.LooterRun`) and leave the shutter hanging over spilled tins. They never fire during a horde or a raid.
