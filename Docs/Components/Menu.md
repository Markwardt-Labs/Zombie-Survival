# Menu

Tab opens one themed game menu (`MenuShell`, held by `GameHud`) with up to nine tabs: Character, Inventory, Crafting, Skills, Journal, Map, People, Base and Settings. Only Character, Inventory and Settings exist at the start; the rest appear when found (`Docs/Components/Discovery.md`), keep their order, and a new one carries a small dot until opened. It replaces the separate inventory, survey, people, skills, journal, character and settings panels. The world keeps running while it is open (the game is not paused, so peers keep playing), input is blocked through `GameHud.AnyPanelOpen`, and the menu closes when the local player dies. The player is not protected while it is open.

## Opening and navigation

- Tab opens the menu on the tab used last (`MenuMemory`, Character the first time in a session); Tab or Esc closes it. A and D, the arrow keys or the mouse wheel over the tab strip change tab (wrapping, skipping tabs not yet found); the tabs can be clicked.
- I, K, J, B and N (the `inventory`, `skills`, `journal`, `survey` and `people` actions) open the matching tab and close the menu when it is already shown (`MenuTabs.Hotkey`); the key of a tab that is not found does nothing. The `menu` action is Tab; the gamepad Y button opens the menu too. `inventory` is bound to I only.
- The public `GameHud` calls (`ToggleInventory`, `TogglePeople`, `ToggleSkills`, `ToggleJournal`, `ToggleSurvey`, `OpenCharacter`, `OpenSettings`, `OpenJournalTab`, `OpenJournalNote`, `OpenJournalRequests`, `OpenJournalRadio`, `OpenJournalContracts`, `CloseOpenPanel`) route to the tabs. Opening a context modal (trade, stash, base projects or research, mods bench, contract board, story, ending, ledger) closes the menu, and opening the menu closes the modal. The modals share the menu palette (`UiKit` and `ModalPanel` use `MenuTheme`).
- While a conversation is open (`DialoguePanel`, `Docs/Components/Dialogue.md`) the menu, the trade and board panels and the map do not open; Esc ends the talk first.
- Tab labels and the footer hints come from `KeyBindings.Label`; the footer hides with the Show key hints setting.

## Header

`MenuHeader.Describe` (pure, tested for every zone kind) builds the strip: the district of the local zone as the title (rooms use the district of their street; tunnels read Subway Tunnel, Sewers, Large Sewer, Catacombs or Collapsed Streets with "name, to district" below), the place name, the day (`GameWorld.DayNumber`), the clock and a weather badge (Storm, Cold snap, Blackout). It refreshes four times a second.

## Pages

- Character: portrait, health, stamina and armor bars, status cards (`CharacterModel`: sick, hurt) and the look summary. Change appearance swaps the page for the `CharacterEditor` (compact, with a live preview), Apply and Cancel. Nothing changes until Apply; then the sprite updates, the look is saved in the settings like the main menu's and sent to the peers by the existing look RPC (`GameWorld.ChangeLook`). Worn armor and the weapon are kept (`AppearanceDraft`).
- Inventory: the survivor with the Head, Body and Hand slots, the 16 slot bag grid, and the details of the selected item with Use or Equip, Reload, Recipes, Discard, Take off, and a row that moves the item to quick slot 1 to 8 (`InventoryModel`, `Inventory.Swap`).
- Crafting: the recipes the player knows, grouped by category, with filter chips and a Can make now toggle once the list is long (`CraftingModel`). Rows are colored Ready, Short or Locked; the detail shows each ingredient as have over need, the station requirements and the reason a recipe cannot be made (`CraftBlocker`). Crafting itself still needs the base.
- Skills, Journal (up to seven sub pages in a left list, each shown once it has content, named without counts), Map (the survey) and People reuse the builders of the old panels.
- Base: a read-only overview (place, guard strength, storage, the projects built and ready, outposts, route risk) with buttons that open the Base panel and the storage as modals.
- Settings: Resume, Save game and Leave to menu above the shared `SettingsForm` and key bindings, embedded so it fills the page.

## Look and scale

`MenuTheme` draws the survival journal look at run time (frame, folder tabs, section headers, segmented bars, beveled slots with category colors, tooltips, `MenuIcons` for the tab icons). Buttons inside the menu use a slightly smaller font (`UiKit.MenuButtons`).

The menu is laid out in the logical size of the interface (the whole window in interface units, `InterfaceLayer.LogicalOf`, see `Docs/Components/Settings.md`) minus a margin (`MenuLayout.Fit`); the interface layer itself carries the scale, so the menu has the same pixel size in every window and at 100, 125 and 150 percent still fits. Under 540 logical width it uses the compact layout: the tab strip shows only the active name, pages stack their columns and shared builders shrink their fixed widths (`MenuMetrics`). Pages scroll inside the frame (the scroll position is kept when a page redraws) and never grow it. Larger text, reduce flashing and high contrast prompts apply as everywhere else. The frame is pulled back to the fitted size every frame it differs, so a live change of the interface size never leaves it wider than the window. The menu and the modal panels fade in over 0.1 s (`UiKit.FadeIn`) and out over 0.08 s on close (`UiKit.FadeOut`: the panel stops taking the mouse at once and frees itself, so the next one can open on top). Opening a menu or modal plays `menu_open` and closing one for good plays `menu_close` (not when one panel replaces another). The selected choice of a row of buttons (interface size, dialogue speed, base tabs) is lit with `MenuTheme.Selected` and stays enabled instead of looking disabled.

## Testing

`Tests/Unit/MenuTests.cs` covers the pure parts. `-- --auto=uiscale` (run with `--resolution WxH`) captures the main menu, the HUD and the Character, Inventory, Settings and Map pages, and clicks the main menu, a slider, the tabs, a key binding button, the scroll wheel and the interface size buttons with real mouse events, printing `UISCALE ok` or `UISCALE FAIL` lines. `-- --auto=gamemenu` opens every tab in several districts and states, at 125 and 150 percent, with larger text, high contrast and no hints, edits and applies the look, checks the key navigation and the death close, and writes screenshots. It restores `user://settings.json` when it ends. `-- --auto=visualtour --only=ui` opens every tab, the contract board and the trade panel at 100, 125 and 150 percent and prints a `TOUR FAIL` line for any panel that leaves the window or is drawn under 85 percent scale; `--only=weapons` saves a sheet of every held weapon style in the idle, walk, sprint and attack frames; run it with `--resolution` for other window shapes (for example 1680x720 and 960x720).

## Loading

The main menu is usable at once: its backdrop (`MenuBackdrop`) paints the ground, facades and zombie sheets on worker threads, assembles them a piece per frame and fades in, and the saves are read on a worker thread (Continue and Load enable when they are in). Starting or joining a game shows the loading screen of `GameHud.ShowLoading`: the message of `LoadSequence`, a thin progress bar, then a 0.3 s fade out once the world is built (`Docs/Components/World.md`, Loading). Input is blocked until it is gone.
