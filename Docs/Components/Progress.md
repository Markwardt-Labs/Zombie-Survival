# Progress

Objectives, stats, achievements, difficulty, hints and the base markers on the street. The pure parts live in `Source/Progress/`.

## Objectives and counters

`Objectives` holds 102 goals in nine tiers. Tiers 1 to 6 hold the original goals and a few for the later systems (notes, distance, skills, requests, nights, districts, party, guardians, stations, blockages, raids, hostile survivors, zombie kinds, safe water, tunnels). Tiers 7 to 9 are the long game, with heavier rewards. A tier opens when three quarters of the one before are done, and `Objectives.Open` lists the open goals lowest tier first.

Every goal reads an `ObjectiveStat`. The host fills them in `GameWorld.HostCampaignTick` (`GameWorld.CurrentStats` for the original ones, `AddProgressStats` for the rest) and they travel with `CampaignData.Stats`, so every machine sees them. Skill levels, notes read and party size are read from all players on the host (`SkillsOf`, `remoteNotes`, `partyActors`). The counters nothing else keeps live in `ProgressStats`: zombies by kind, hostile survivors, blockages cleared, ambushes met, raids repelled, hordes survived with nobody hurt, nights (each dawn), tunnels crossed (a player moves 70 percent of a tunnel from where they came in), districts entered, metres walked (20 px a metre, jumps ignored), deaths, safe drinks and the largest party. The host counts them (`GameWorld.Progress.cs`), saves them in `SaveData.Progress`, sends them in the welcome message and every ten seconds (`RpcProgress`). A client reports its own deaths and safe drinks to the host (`RpcProgressEvent`).

## Journal tabs

The Journal tab (J) has seven pages: Requests, Notes, Goals (every open objective with progress and reward, scrolling), Stats (play time, distance, days, deaths, kills by kind, buildings, containers, crafts, survivors, requests, notes, districts, tunnels, hordes, raids and the difficulty), Awards, Hints and Radio. The Survey shows three goals and a View all button that opens Goals.

## Achievements

`AchievementCatalog` holds 33 achievements, each a counter and a target checked against the stats snapshot (`Achievement.IsMet`). The host checks every two seconds, adds new ones to the unlocked set, shows a gold toast (`GameHud.ShowAchievement`) with the objective cue and tells the clients (`RpcAchievement`). The unlocked set is saved in `SaveData.Achievements`, so it belongs to the save slot.

## Difficulty

The Start dialog has Easy, Normal, Hard and Nightmare buttons with a tooltip and a description line. The choice is in `GameSession.Difficulty`, stored in `SaveData.Difficulty` (a loaded game keeps it), sent in the welcome message and exposed as `GameWorld.Difficulty`, a `DifficultyRules`. Multipliers: zombie health, zombie density (buildings, skirmishes, hordes, lairs, events), detect range, damage taken, loot amount (each stack, never an empty search), raid size, raid frequency, event frequency, hostile scout frequency and infection chance. Normal is all ones and changes nothing, not even the random numbers the loot uses.

## Hints

`HintPlan` has 25 hints in the order they are offered. Each has a condition over a `HintContext` (play minutes, night, a weapon in the bag and the stats). The local machine checks every five seconds, shows the first one whose condition holds as `New hint: title (J, Hints)` in the small banner line, at most one every four minutes of play and none in the first minute, and keeps it in the Hints tab. Shown hints are saved with `SaveData.Progress`.

## Base markers

`ZoneView.RefreshBaseMarkers` draws what shows a base from the street without rebuilding street chunks, and redraws a building only when its signature changes (`BaseMarkerPlan`). The base gets a faded banner, and per project: sandbags (Windows, Palisade), palisade, electric fence, garden planters, a lit lamp with a generator (Generator), a turret, watch post, radio mast, the lit beacon tower and the siren horns, and a green cross sign (Infirmary). An outpost has a flag, green when manned and grey when not. A station or junction has a lantern (lit at night, and always underground) and a flag. A lost outpost has a red cross. The art is painted by `BaseMarkerArt`, the lights are `MarkerGlow`. The game refreshes the markers when the campaign changes and every three seconds.
