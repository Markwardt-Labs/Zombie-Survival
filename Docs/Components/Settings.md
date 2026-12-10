# Settings

`GameSettings` (`user://settings.json`) holds the preferences; `SettingsForm` is the one form shared by the main menu and the Settings tab of the game menu (`Docs/Components/Menu.md`). Scripted (`--auto`) and test runs keep settings and saves under `user://automation/` instead (`UserFiles`), so they never touch the player's own. It is a scrolling list (its height follows the interface height so the panel always fits) with Sound, Display, Accessibility, Gameplay and Controls sections. Every change applies and saves at once. Old settings files load: missing fields take their defaults.

## Sound

Master is the Master bus. Effects is the `Sfx` bus (`AudioBuses`, created in `GameSettings.Apply`, sent to Master), which the pooled cue players of `GameWorld.PlaySound` play on. Music is the `Music` bus (`ScoreVolume`, default 0.5, an old file gets the default) that the adaptive score plays on (`Docs/Components/Music.md`); Ambience (`MusicVolume`) is applied in code to the ambience beds (their players stay on Master).

## Display

Fullscreen, Vsync, a window size cycle (960, 1280, 1600, 1920 wide at 16 to 9; applied at startup and when changed, never overriding a window the player resized by hand later) and the interface size.

The interface size is 100, 125 or 150 percent (`UiScale`). It is applied to the whole interface at once and live, and it is independent of the window size: one interface unit is `UiMetrics.BaseUiScale` (2) window pixels times the setting, so buttons and text have the same pixel size in every window. Only when the window is under twice the base canvas (below 1280x720) does the unit shrink with the window (to the stretch factor), so the interface still has at least 640x360 units at 100 percent. At 125 and 150 percent the interface has fewer units on purpose (512x288 and 427x240 at 1280x720), which the menu's compact layout and the panel shrinking handle. Modal panels (`ModalPanel`) keep the chosen scale: content taller than the interface scrolls inside the frame (`ModalPanel.ScrollRoom`), and only content wider than the interface shrinks the panel, never below 85 percent (`ModalPanel.MinimumScale`), after which it scrolls sideways.

How it works: the window still stretches the 640x360 base canvas for the world (stretch mode `canvas_items`, aspect `expand`, so the view is wider or taller than the base canvas on other window shapes and covers the whole window). `InterfaceLayer` (the base of `GameHud` and the layer under the main menu) is a canvas layer whose scale is the interface pixels per unit over the stretch, and whose `Root` control is the whole window in interface units (updated on window resize and setting change), so the HUD sits at the real window edges. HUD parts keep their 640x360 design coordinates inside `DesignDock` blocks that hug an edge or the centre. The right column of the HUD (other players, the party, then the compass and its label) is stacked top down (`HudLayout.RightColumn`), so nothing covers anything else however many people there are (the lists shrink to thin rows and a `+N` line before they would push the compass off the screen). Tooltips are popup windows stretched like the world, so `UiKit.SetTooltipScale` scales their font and margins to match.

## Accessibility

- Screen shake, reduce screen flashing (`GameHud.Flash` drops white flashes and weakens colored ones to 40 percent, `Accessibility.Flash`; a lightning flash lifts only a quarter of the storm darkness, `Accessibility.Lightning`, and flashes are 5 s or more apart). Buttons and sliders reached by keyboard focus show a brass outline (`UiKit` theme).
- Larger text: font sizes of `UiKit.Label`, check boxes and the theme grow by 2, live (`UiKit.SetSize`, `UiKit.ApplyTextSize`).
- Solid plate behind action icons (`HighContrastPrompts`): the action marker plate gets a border and is nearly opaque instead of translucent.
- Action labels (off by default, `ActionLabels`): the marker also names the actions in small text above its icons.
- Colorblind friendly markers: the manned flag is blue with a white tick instead of green (`BaseMarkerArt`); it shows on markers drawn after the change.

Check boxes are a small painted box with a brass tick beside plain text (not a button plate), and a button that cannot be undone (Delete a save, Leave to menu) needs two presses: the first reads Sure? or Leave? Press again for three seconds.

## Gameplay

- Show key hints: when off, the action marker loses its key caps and the pause menu its key reminder.
- Dialogue text speed (`DialogueSpeed`): instant, normal (40 characters a second, the default also for old settings) or fast (90) for the typed text of conversations.
- Speech bubbles (`Barks`): survivors, enemies, traders and dogs say short lines in a bubble; off hides the bubbles.
- Notices (`LocationNotices`, on by default, saved by that name so old files get it): the brief corner notes for a learned location, for the dead sounding quieter and for a horde coming and going; off shows nothing (`Docs/Components/Locations.md`, `Docs/Components/Combat.md`).

## Controls

`KeyBindings.Catalog` lists every action with its default keys; `BindingTable` (no engine state) holds up to two keyboard keys per action. The World keys are Interact (E), Open or close door (Z), Remove barricade (X) and Push furniture (C) and Party orders (Y, hold); the menu keys are Inventory (I), Locations (B), People (N), Skills (K), Journal (J) and Base (H, the `base` action, appended to the catalog so old settings files keep their keys and get H); an old settings file without `open_door` gets Z. Pause (Esc) and the item keys 1 to 8 are fixed and reserved; the game menu is the `menu` action (Tab) and Inventory defaults to I. `KeyBindingsForm` shows a button per key slot: click, press a key, Esc cancels. Binding a key another action has swaps the two when the slot being replaced had a key; the second key slot may take a spare key of another action but never its only key (it warns instead), and the first key of an action cannot be cleared. The note about the last change (listening, a swap, a refusal, a cancel) sits right under the row it is about, or above the fixed keys line after Reset, so it is in view however far the long list is scrolled. Reset to defaults restores everything. Only changed actions are saved, as key names in `GameSettings.Keys`; unknown or duplicate saved keys are ignored. `KeyBindings.Apply` rewrites the keyboard events of the input map (mouse and gamepad events are untouched), at startup (`GameInput.Register`) and after each change. Keys are physical keycodes; names shown follow the keyboard layout (`KeyBindings.KeyName`).

Prompts are written with the default key as a leading token (`E  `, `R  `, `C  `, `X  `, `Z  `); `KeyBindings.ActionOfToken` maps it to the action whose bound key `ActionMarker` shows on a key cap. The pause menu key reminder is built from the bindings (`KeyBindings.PauseHints`). Texts that name a key (hint cards, notes, job descriptions, spoken advice) write it as an action token such as `{interact}`, filled with the bound key where it is shown (`KeyBindings.Fill`; dialogue lines through `DialogueText.Fill`, which knows only `{interact}`).
