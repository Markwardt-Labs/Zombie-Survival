# Settings

`GameSettings` (user://settings.json) holds the preferences; `SettingsForm` is the one form shared by the main menu and the Settings tab of the game menu (`Docs/Components/Menu.md`). It is a scrolling list (its height follows the interface scale so the panel always fits 640x360) with Sound, Display, Accessibility, Gameplay and Controls sections. Every change applies and saves at once. Old settings files load: missing fields take their defaults.

## Sound

Master is the Master bus. Effects is the `Sfx` bus (`AudioBuses`, created in `GameSettings.Apply`, sent to Master), which the pooled cue players of `GameWorld.PlaySound` play on. Music is applied in code to the calm and danger music and the ambience beds (their players stay on Master).

## Display

Fullscreen, Vsync, a window size cycle (960, 1280, 1600, 1920 wide at 16 to 9; applied at startup and when changed, never overriding a window the player resized by hand later) and the interface size.

The interface size is 100, 125 or 150 percent (`UiScale`). Modal panels (`ModalPanel`) scale about their centre and shrink below the chosen scale when they would not fit, so they stay on screen. The HUD parts that sit on the screen (hotbar, prompts, banners, roster, compass, toasts) scale about the nearest screen edge or centre point (`GameHud.ApplyUiScale`, `UiScale.Pivot`); full screen overlays are not scaled. The main menu layout itself is not scaled, only its panels.

## Accessibility

- Screen shake, reduce screen flashing (`GameHud.Flash` drops white flashes and weakens colored ones to 40 percent, `Accessibility.Flash`).
- Larger text: font sizes of `UiKit.Label`, check boxes and the theme grow by 2, live (`UiKit.SetSize`, `UiKit.ApplyTextSize`).
- Dark box behind prompts: the interaction prompt lines get a dark bordered box sized to the text.
- Colorblind friendly markers: the manned flag is blue with a white tick instead of green (`BaseMarkerArt`); it shows on markers drawn after the change.
- Show key hints: when off, prompts lose their leading key and the pause menu its key reminder.

## Controls

`KeyBindings.Catalog` lists every action with its default keys; `BindingTable` (no engine state) holds up to two keyboard keys per action. Pause (Esc) and the item keys 1 to 8 are fixed and reserved; the game menu is the `menu` action (Tab) and Inventory defaults to I. `KeyBindingsForm` shows a button per key slot: click, press a key, Esc cancels. Binding a key another action has swaps the two when the slot being replaced had a key; the second key slot may take a spare key of another action but never its only key (it warns instead), and the first key of an action cannot be cleared. Reset to defaults restores everything. Only changed actions are saved, as key names in `GameSettings.Keys`; unknown or duplicate saved keys are ignored. `KeyBindings.Apply` rewrites the keyboard events of the input map (mouse and gamepad events are untouched), at startup (`GameInput.Register`) and after each change. Keys are physical keycodes; names shown follow the keyboard layout (`KeyBindings.KeyName`).

Prompts are written with the default key as a leading token (`E  `, `R  `, `C  `, `X  `); `GameHud.SetPrompt` rewrites it with the bound key through `KeyBindings.Rewrite`. The pause menu key reminder is built from the bindings (`KeyBindings.PauseHints`). Hints inside item and note texts (hint cards, "hold E") still name the default keys.
