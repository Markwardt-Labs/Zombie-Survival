# Progress

Play counters, stats, achievements, difficulty, hints and the base markers on the street. The pure parts live in `Source/Progress/`. There is no list of goals that pays out: progress is the base, its projects and the sources. Survivor requests, contract jobs, world events, encounters and repelled raids still pay items, but they are things that happen in the world, not targets.

## Counters

Every counter is a `PlayStat`. The host fills them every two seconds in `GameWorld.HostCampaignTick` (`GameWorld.CurrentStats` for the campaign ones, `AddProgressStats` for the rest) and they travel with `CampaignData.Stats` (keyed by the enum name, so unknown names from older saves are ignored), so every machine sees them. The achievements, the Stats page, the hints and the epilogue read them. Skill levels, notes read and party size are read from all players on the host (`SkillsOf`, `remoteNotes`, `partyActors`). The counters nothing else keeps live in `ProgressStats`: zombies by kind, hostile survivors, blockages cleared, ambushes met, raids repelled, hordes survived with nobody hurt, nights (each dawn), tunnels crossed (a player moves 70 percent of a tunnel from where they came in), districts entered, metres walked (20 px a metre, jumps ignored), deaths, safe drinks and the largest party. The host counts them (`GameWorld.Progress.cs`), saves them in `SaveData.Progress`, sends them in the welcome message and every ten seconds (`RpcProgress`). A client reports its own deaths and safe drinks to the host (`RpcProgressEvent`). What only a client would know reaches the host too (`FeatShareRules`): the things a client holds that a feat counts, the rumors they hear and the special places they find (saved in `LivingData.Shared`), and their cooked dishes, small finds eaten and weather met dressed for it (once per event).

## Journal tabs

The Journal tab (J) has up to seven pages: Requests, Notes, Stats (`StatsRows`: play time and the difficulty, then only the counters above zero, such as distance, days, deaths, kills by kind, buildings, containers, crafts, survivors, requests, notes, districts, tunnels, hordes and raids, none with a total), Awards (only the earned ones), Hints (no count), Radio and Jobs, each shown once it has content. The Locations page lists only the locations found, the base and the outposts.

## Achievements

`AchievementCatalog` holds 71 achievements, each a counter and a target checked against the stats snapshot (`Achievement.IsMet`). The host checks every two seconds, adds new ones to the unlocked set, plays the objective chime and tells the clients (`RpcAchievement`). An achievement gives no item or reward; the medal case of the base shows it (`Docs/Components/BaseProps.md`). The unlocked set is saved in `SaveData.Achievements`, so it belongs to the save slot.

## Difficulty

The Start dialog has Easy, Normal, Hard and Nightmare buttons with a tooltip and a description line. The choice is in `GameSession.Difficulty`, stored in `SaveData.Difficulty` (a loaded game keeps it), sent in the welcome message and exposed as `GameWorld.Difficulty`, a `DifficultyRules`. Multipliers: zombie health, zombie density (buildings, skirmishes, hordes, lairs, events), detect range, damage taken, loot amount (each stack, never an empty search), raid size, raid frequency, event frequency, hostile scout frequency. Normal is all ones and changes nothing, not even the random numbers the loot uses.

## Hints

`HintPlan` holds 60 hints (`HintPlan.More` adds the later ones, gated by items seen, weather or stats) in the order they are offered. Each has a condition over a `HintContext` (play minutes, night, a weapon in the bag and the stats). The local machine checks every five seconds, adds the first one whose condition holds to the Hints tab of the journal with no pop-up, at most one every four minutes of play and none in the first minute. Shown hints are saved with `SaveData.Progress`.

## Base markers

`ZoneView.RefreshBaseMarkers` draws what shows a base from the street without rebuilding street chunks, and redraws a building only when its signature changes (`BaseMarkerPlan`). The base gets a faded banner, and per project: sandbags (Windows, Palisade), palisade, electric fence, garden planters, a lit lamp with a generator (Generator), a turret, watch post, radio mast, the lit beacon tower and the siren horns, and a green cross sign (Infirmary). The turret, watch post, mast, beacon and siren stand on the roof line under each of them (`RoofStand`, never so high that they leave the screen), things hung from the top of a front are measured from its typical roof line, and the turret fires from where it stands. An outpost has a flag, green when manned and grey when not. A station or junction has a lantern (lit at night, and always underground) and a flag. A lost outpost has a red cross. The art is painted by `BaseMarkerArt`, the lights are `MarkerGlow`. The game refreshes the markers when the campaign changes and every three seconds.

## Third wave

Fifteen achievements (bedroll rests, strangers, deals, named weapons, raid kinds, standing, optional projects) read the counters `PlayStat.Rests` to `OptionalProjects`, added by `GameWorld.AddLivingStats` from `SaveData.Living` (appended, old saves load as zero). Fifteen hints (one per raid type and seven systems) and 30 more notes (176 in all) were appended.

## Fourth wave

21 more achievements (`complete_collection` now counts every zombie kind), 15 hints (`HintPlanFourth`, each waits for the thing it explains), and the counters `Throws`, `BleedKills`, `HowlersKilled`, `RippersKilled` and `TrapsSprung`. 60 barks (`BarkPlan.Fourth`) and 15 synthesized sounds (`SoundBank.Fourth`: throws, bow, thunk, shatter, whoomp, howl, slice, thud, gulp, pills, strap, tape).

## Fifth wave

Twenty achievements count recoveries, prowlers and sludge put down, trap catches, bleed kills, howlers and rippers, Marksmanship and Mechanics levels, the five new contract kinds and the quiet world cues, through new `PlayStat` members read in `AddLivingStats`. Fifteen hints and thirty notes are added; the bark pool gains sixty lines.

## Sixth wave feats

19 achievements on new counters (`LurkersKilled`, `RottersKilled`, `MaulersKilled`, `SixthCues`, `Remedies`, `PostProjects`, `GarrisonRank`) and on older ones with higher targets.

## Seventh wave feats

26 achievements on new counters (weapons, wear and remedies held, dressed weather, dog tricks, odd noises, visitors, quiet days, inspections, aftermath raids, rumors, escalation, the three faction ranks, new jobs, places and projects), 15 hints, 60 barks and 30 notes, all filled in by `AddLivingStats`.

## Ninth wave feats and hints

25 achievements (`AchievementsNinth`) read 17 new `PlayStat` counters; the world fills them in `GameWorld.AddLivingStats` (held and discovered items, the `cooked`, `feasts`, `funerals`, `weddings`, `ninthfinds`, `ninthcues` and `ninthjobs` counters, kills of the three new kinds, places and projects). 15 hints (`HintPlanNinth`) each wait for the thing they explain. 30 notes (`NoteTextsNinth`) and 60 barks (`BarkPlan.Ninth.cs`, plus 30 for the base events and bonds) are appended.

## Tenth wave feats and hints

20 achievements (`AchievementsTenth`) read six new `PlayStat` counters (foods, keepsakes and goods held, goods used, finds, cues) and seven older ones. 15 hints (`HintPlanTenth`) wait for an item held, a find searched or a cue heard. 30 notes (`NoteTextsTenth`) are appended, and `lore.tenth` (15 topics, `DialogueModules.TenthTopics`) hangs off the ninth page. 60 barks (`BarkPlan.Tenth.cs`) cover 20 situations.

## Room scenes

The first room scene comes with the hint "Left as it was" (`HintContext.SawScene`), and the keepsakes taken from scenes (the `keepsakes` counter, `PlayStat.Keepsakes`) earn two feats, one for the first and one for twelve.

## Errands

Two achievements (`AchievementsErrands`) count finished errands (`PlayStat.Errands`, the `errands` counter, counted on the host), and one hint (`HintPlanErrands`) waits for the first open errand.

## Campfire cooking

Two achievements (`AchievementsCooking`) count meals taken off a campfire done and not burnt (`PlayStat.CampfireMeals`, the `campfiremeals` counter, counted on the host).
