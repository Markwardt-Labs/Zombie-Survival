# Journal

The J key opens the Journal tab of the game menu (`JournalPage`, `Docs/Components/Menu.md`) with up to eight sub pages, each listed only once it has content (`Docs/Components/Discovery.md`) and with no counts in its name: the open survivor requests, the notes the player has read, the stats, awards and hints described in `Docs/Components/Progress.md`, the radio broadcasts of `Docs/Components/Story.md` and the Jobs tab of `Docs/Components/Contracts.md`. A Pets page (`GameHud.BuildPets`, `Docs/Components/Pets.md`) is the last one and shows after the first pet.

## Survivor requests

A recruited survivor (any member of `SurvivorRoster`) now and then asks for something. The host waits 8 to 15 minutes (`RequestPlan.NextDelay`, seeded by the world seed, play time and request number) while the roster is not empty and fewer than 3 requests are open, picks a survivor without an open request and a kind from `RequestPlan.Weights`, which only allows kinds the world can offer (`RequestContext`). A request has a deadline of 15 to 25 minutes, a reward paid into the base storage; nothing announces it, the Requests tab lists it.

- Fetch: bring N of an item to the base storage; the item comes from a tier set by the revealed group.
- Medicine: bring an antiseptic or medkit, the same way.
- Clear: clear a named building of zombies (`clearedBuildings`).
- Scout: any player enters a named building.
- Defend: the next raid ends without the base being raided (`GameWorld.HostRaidHeld`).
- Recover: a Lost Keepsake (`ItemCatalogNotes.Keepsake`) is added to the loot of one unsearched container of a seeded building (`GameWorld.HostSearchExtras`); bring it to the base storage.

### Errands

Four kinds are done by hand at spots in a street and leave something standing there for good (`ErrandRules`, `GameWorld.Errands.cs`, art in `ErrandArt`). Holding E at a spot takes the cost from the bag.

- Burial (2 planks): a body under a sheet beside a spade becomes a grave with a cross, flowers and a candle.
- Notices (2 nails at each of 3 posts): a bare board gets a notice with the missing face.
- Lantern (1 battery, 2 scrap metal): a post with an empty hook and a broken lamp gets a lantern that lights the street.
- Pump (3 scrap metal, 4 nails): a broken hand pump is mended and gives 2 clean water a day; its bucket is empty while drawn.

Spots (`ErrandSites`) are picked by the host when the request is made, on free ground in the streets of the districts the players have got to (never closer than Midtown), clear of doors, scenery, containers and the marks of other systems; the request carries them, so nothing about the city changes. Errands get 1.4 times the deadline and a three item reward. Track on a journal row of an errand points the compass at the nearest spot still to do, and on a clear, scout or keepsake row at the door of the building, or at the base once the keepsake is in the bag (`GameWorld.TrackErrand`); the needle is shared with the locations, so tracking one lets the other go, and the choice is saved with the player. A hint explains this at the first errand and finishing errands counts toward two achievements. Digging and pump hammering lure the dead. What was finished stays in `RequestState.Works` (saved and synced with the requests), the oldest of a kind coming down past its limit; posts and pumps are solid. A spot done by somebody else first refunds the cost. The journal names the street and which part of it.

Every two seconds the host checks the requests (`RequestRules.IsMet`): fetch, medicine and recover take their item from the base storage when it holds enough, then the reward is paid. A request whose time runs out is dropped and has no other effect. A request disappears when its survivor leaves the roster. `RequestState` holds the requests and each survivor's finished count (loyalty); a survivor with more than 3 finished requests does 25 percent more work (`SurvivorRoster.LoyaltyBonus`, rounded for guard, craft and engineer counts, exact for medic healing and farm yield), and the People panel lists the counts. Requests are broadcast by `RpcRequests`, sent in the welcome message and saved in `SaveData.Requests`; every machine counts the time down between broadcasts.

## Found notes

There are 146 hand written notes (`NoteCatalog`, texts in `NoteTexts`, `NoteTexts.More` and `NoteTexts.Field`): the story of the outbreak told by different people across the districts, practical advice and map notes. Each is an item with its own id `note01` to `note146` (`ItemCatalogNotes`; they and the keepsake are reachable through `ItemCatalog.Get` and `Exists` but are not in `ItemCatalog.All`) whose icon shows what it is written on (`NoteForms`: torn page, envelope, small book, till receipt, index card, tag, posted bill, clipboard, child's drawing, advice slip or map, read from the title; the Notes tab shows it beside the open note). `LootTable.Roll` adds a note to a search with a small chance (`NoteCatalog.Chance`: 2 to 12 percent by container kind, 1.6 times in libraries, offices, schools and churches, 1.3 in banks and police stations, at most 20 percent). When loot arrives, a note the player already read is swapped for the next unread one.

Rumours learned in conversation (`RumorBook`, per player, saved with the player) are listed on the Notes page as "Heard: ..." lines with the real place name. A special location (`Docs/Components/Places.md`) is listed without "Heard:" as `Word is that ...`, `Found ...` or `Met X at Y`, moving up as the player is told, finds and meets it, and also as a row of the Places section of the Locations tab. Using a note from the bag (`GameWorld.ReadNote`) consumes it, adds it to the journal and opens the Notes tab at it. Reading a note also rolls a chance to learn a location (`Docs/Components/Locations.md`). A map note also picks a building that holds a survivor who is not recruited yet (`NoteRules.MapTarget`, the same for a seed and a note), adds that survivor to the Locations tab, shows `The note mentions a survivor hiding in NAME on STREET` and keeps the building in the journal entry, marked as a map. The read notes are saved in `PlayerSave.Notes`. Only read notes are listed, with no total.

The Notes page also lists the last deals made with traders (`BarterLog`), and the Base tab lists the lines of a Watchtower, if the base has one.

## Fourth wave notes

30 more notes (the first 176 keep their numbers, now 206 in all): archery club sheets, ledgers, receipts and diary pages as lore, and five hints (throwing, bows, bleeding, howlers, rippers).

## Sixth wave notes and hints

30 notes (22 lore and 8 hints) and 15 hints, each shown once the player has met what it explains.

## Seventh wave notes and hints

30 lore notes (`NoteTextsSeventh`) and 15 hints (`HintPlanSeventh`), each waiting for the item, weather or base day it explains.
