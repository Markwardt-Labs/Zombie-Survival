# Discovery

The learning curve of the menus. A player sees only what they have found: tabs, journal pages, recipes, projects, skills, people and key reminders appear after an event, and no text anywhere prints a total of what exists (no "3 of 33", no recipe count). `Discovery` (`Source/Progress/Discovery/`) is pure and local to each player; `DiscoveryRules` holds the unlock rules.

## State

`Discovery` holds a set of `DiscoveryFlag`s and the ids of the items ever held. `world.Discover(flag)` raises a flag (idempotent), and every half second and on each bag change `GameWorld.UpdateDiscovery` also reads the bag and the shared state (`DiscoveryFacts`: campaign, roster, requests, achievements, stories, hints, contracts, stats, local skills and notes) through `Discovery.Observe`, so a client unlocks from what it already receives and nothing about discoveries is sent over the network. A newly unlocked tab gets a small gold dot until it is opened. It is saved in `PlayerSave.Discovery`, and for a remote player the host keeps the last copy. An old save has none (null): the first tick runs `Discovery.Backfill` on the loaded state, which unlocks quietly everything the state implies (base, notes, roster, party, skill xp, requests, radio, awards, hints, jobs, kills and searches, crafts and projects, the bag, the stash and the ingredients of built stations), and a game played for five minutes or more also counts the sprint and push furniture keys as known. A new game starts empty.

## Unlocks

- Always: Character, Inventory, Settings (also from the Esc pause menu).
- Crafting: the first recipe becomes known.
- Skills: the first skill experience.
- Journal: any page below except Stats.
- Locations: inside a building (or a base, outpost, tracked location, or a station reached), any location found (`DiscoveryFlag.Locations`, called Map in older saves), or a special location told of, seen or met (`DiscoveryFlag.SpecialPlace`). A new find marks the tab with the new dot again until it is opened.
- People: a survivor or specialist met (standing at them) or recruited.
- Base: the base building chosen, or a building entered (the tab holds the buttons that make the base, so it shows when the Locations tab does).

Journal pages: Notes (a note held or read), Requests (first request), Stats (first kill or search), Awards (first achievement), Hints (first hint shown), Radio (first broadcast), Jobs (a contract board opened, or a job taken). Hotkeys of locked tabs do nothing, and A and D skip them.

## Content

- Recipes are listed when every ingredient was ever held, the station project is revealed and the source is known. A listed recipe that cannot be made shows greyed with what is missing. Filters appear only above `DiscoveryRules.FilterThreshold` recipes.
- Projects show when built, or when their source is known and the projects they follow are built. The base panel's Research tab needs the Laboratory revealed, Modify needs a known mod; mods need their cost items held.
- Awards list only earned ones. Notes list only read ones. Stats list only non zero rows. A skill shows from its first xp, with the unlocked perks and only the next one. The People page lists only recruited people and shows capacity only once a base is set. The Locations tab lists only the locations found (sources, specialists, places, survivors in hiding) in sections that appear when they hold something, with an archive for the ones the player put away, and, once a base exists, the base and outposts as plain rows (the controls are on the Base tab); unclaimed stations are listed only in visited districts. Sources, specialists and places are found by searching papers, maps, rumours and visits and only up to the tier reached (`Docs/Components/Locations.md`); recipes and projects that name a source wait until the source is found or connected. The Jobs page lists the titles reached and the next one.
- Key reminders in the pause menu (`KeyBindings.PauseHints`): move, attack, interact, open or close door, menu, inventory and pause always; sprint after sprinting; flashlight, barricade, heal, reload and the item keys after such an item was held; push furniture after pushing; party after a party; the others with their tab. The Controls list in Settings still shows every action.

## HUD and debug

The game shows no pop-up notices (no banners, toasts or hint messages) except the brief corner notes for a newly learned location (`Docs/Components/Locations.md`), the dead sounding quieter and a horde coming and going (`Docs/Components/Combat.md`). Journal pages, action markers, sounds and what the world looks like carry every change. Trader visits, enemy scouting, link and route bookkeeping and events announce nothing.

Nothing was added to the HUD. The compass shows only once the Locations tab is unlocked; the other players' health, and the party box already appear only when they exist (sickness and bleeding show on the figure, not as text). `world.DebugUnlockAll()` raises every flag and makes every item seen; automated scenarios call it after starting, except `-- --auto=unlocks`, which screenshots the Tab menu at the start, after a first note and ingredients, and with everything unlocked.
