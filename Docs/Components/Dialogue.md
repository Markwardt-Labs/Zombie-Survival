# Dialogue

One data driven system for every conversation with a person. Special locations (`Docs/Components/Places.md`) are speakers of kind `Place` with a tree each.

## Model (`Source/Dialogue/`, no engine state)

- `DialogueTree` is a set of `DialogueNode`s built with `DialogueBuilder`. A node has `DialogueLine`s (text, an optional condition, a priority), `DialogueChoice`s (text, next node or the end, a condition that hides it, a `Needs` condition that dims it with a short `Why`, an optional `Known` condition that keeps the reason hidden until the player knows the mechanic, and effects) and enter effects. Conditions are `Req` functions of a `DialogueContext`.
- `DialogueContext` is a snapshot the world fills before every node: speaker, seed, hour, trust, bag, skills, reputation, base, groups, outposts, discovery flags, shown hints, heard rumours, flags, roster, request and party state, zombies near, and the `{variable}` values (`Vars`).
- `DialogueEffect` is data (`Fx`: give, take, swap, xp, heal, trust, reputation, flag, recruit, open trade, open panel, open board, ask request, reveal, hint, role, hold, and for places use, cure, repair, mend, mod, rest, buff, wager, care). `DialogueEffects.Apply` sends one to an `IDialogueHost`, which the world implements. Open board ends the talk first. Open trade and open panel (`Fx.OpenPanel(kind, nodes)`) open a panel over the talk instead (`Docs/Components/NpcPanels.md`).
- `DialogueText.Fill` replaces `{name}`, `{trade}`, `{title}`, `{time}`, `{day}`, `{cost}`, `{item}` and the context variables; unknown names become empty, and a name starting with "The" drops it after "the" or "this". A node line is the best matching one: lines with a condition beat plain ones, then the highest priority, then a seeded pick from world seed, speaker id and how often the player has talked to them (`DialogueText.Pick`), so the same person says the same thing in the same state.
- `DialogueSession` runs a tree: `Begin`, `Choose`, `Refresh` (re-evaluates conditions after effects), `Options` (hidden choices dropped, unmet `Needs` dimmed with the reason) and `Ended`.
- `DialogueTree.Validate` follows choices and the nodes a panel lists, and reports missing targets, unreachable nodes, nodes without an always sayable line, dead ends and nodes from which the talk cannot end. Tests run it on every tree.

## Content (`DialogueCatalog`)

`DialogueCatalog.For(speaker)` picks a tree by `DialogueSpeaker.TreeKey`: `survivor.<trade>` (7 trades), `specialist.<kind>` (4), `place.<key>` (26 special locations), `trader`, `member` (recruited survivor in the base), `party` (survivor travelling with the player), else `Fallback(tone)`. Dogs and hostiles do not talk. A line of personality text maps to a `DialogueTone` (friendly, grim, jumpy, practical, funny, gentle) that changes wording through conditional lines. Trees are composed from shared modules (`DialogueModules*`): greeting, who they are, area and rumours, advice, recruit, gifts, small talk, goodbye, crew status, needs, orders and trading.

- Area hints and rumours are real: the nearest building, safehouse, hostile district, trader street and nearest unconnected source come from the seeded city (`GameWorld.RumorPlaces`). A rumour is told once per player (`RumorBook`), is added to the Journal Notes page and is hidden when it has no place.
- One person knows only three places (`RumorCatalog.PlacesPerPerson`) over the whole game, counted by `DialogueState.Tell` under `DialogueSpeaker.Teller` (each named trader is a person of their own), saved and shared with every player. Rumours, bought intel and chart lines, and area small talk that names a place all count (`DialogueSession.Naming`); a place told again does not. After the third, that person offers only the places already told, and the rumour node says so.
- A "Tell me something else" choice in the advice node opens `AddLore` (`DialogueModules.Lore.cs`): 14 topics (weather, family, district news, a tip for each skill, haggling, gear, food, the nights, base comforts and the final raid) with lines by trade, district, skill and item. A second page (`lore.more`, `DialogueModules.LoreMore.cs`) adds 15 topics: what people say in each district, trader feuds, cooking, how the dead behave (after a first kill), spitters and sappers (after their hint was shown), omens, dogs, repairs, jobs, caravans, power cuts, morale, the tide and the old sirens. Major trees may hold up to 90 nodes.
- Advice only lists what the player has already met (`DiscoveryFlag`) and gives the matching hint through a `Hint` effect.
- Recruit: `Pay ... and ask them to join` is dimmed with the cost when the player cannot pay; a held building, a full roster, an unconnected radio (specialists) and an already recruited survivor are said in the speaker's words. The `Recruit` effect uses the normal payment and `RpcRecruit` path.
- Gifts raise trust (0 to 5, `DialogueState.MaxTrust`); a trusted speaker gives something back once.
- The trader opens the Trade panel from the talk; the fixed swaps (`DialogueModules.Trader`, node `swaps`) that stay above the trade margin are listed in that panel.
- Members ask for a request (`AskRequest`) and take orders (role, hold and follow) through the existing paths; party members take hold and follow orders.

## Interaction and UI

E on a waiting survivor, specialist, trader stall, base member or party member calls `GameWorld.StartTalk` (prompt `E  Talk to NAME`). The camera stays, the world runs, the local player is busy, and the speaker turns to the player (`PartyActor.FaceToward` for travelling members). Talking is refused during other panels.

`DialoguePanel` (in the HUD interface layer, scales with `UiScale`, only exists during a talk) is a box at the bottom of the screen that leaves the middle of the view free: a framed bust of the speaker (the world figure, `PanelPortrait`, cropped from the top of that figure so a shorter one keeps its head in the frame) with a Leave button under it, a nameplate (name, trade, and a faint cue "new face" before the first talk or "friend" from trust 3; trust is never shown as a number), the words typed out (`Label.VisibleCharacters`) on a paper page with a blinking caret when done, and the choices as rows with number badges. A hovered or selected row is tinted with a brass edge; a dimmed choice shows its reason in small faint type under it; what a choice takes from the bag shows as item chips with the count held over the count needed (`DialogueOption.Price`, the bracketed cost in the text is dropped, `DialogueOption.Display`); a long list scrolls: it is as tall as its first five rows, less on a low screen (`DialogueLayout.ListHeight`), and moves with the mouse wheel, the scroll bar or the selection. E, Space or a click completes the typing; 1 to 9 (the first nine rows carry the number, later ones a dot), W/S or the arrows plus E or Enter, or the mouse, pick a choice; Esc or Leave ends the talk. Typing speed follows `GameSettings.DialogueSpeed` (`DialogueRules.CharsShown`: instant, normal 40, fast 90 characters a second). The box wraps its words and its choices in a text column that is 420 units wide at most and narrows (`DialogueLayout.TextWidth`, never under 200) to fit a small interface, so the text stays at whole pixels; only a box that still does not fit is scaled down (`DialogueLayout.BoxScale`, `BoxPosition`). The key reminder is drawn only when the header has room for all of it. The box fades in over 0.1 s with a short slide up.

Menu-like parts of a tree are not chat choices. `PanelLinks.Apply` (run on every place tree) replaces the choices of the services node `svc` that lead to nodes of deals, work or services by one choice per panel kind that has `Fx.OpenPanel`; the nodes stay in the tree and the panel lists their choices (`Docs/Components/NpcPanels.md`). The panel opens over the talk, which goes on underneath at the same node, so closing the panel (Esc or Close) goes back to the talk. The trader's "Show me your goods" and "Show me the small swaps" open the trade panel the same way. Plain talk choices (tips, how to find food, the beacon) stay as chat.

The talk breaks off when a zombie that targets the local player is within `DialogueRules.SafeDistance`, when the player is hurt, or when they leave `ReachDistance` of the speaker (`DialogueRules.Interrupted`, `InReach`). With speech bubbles on the speaker shouts "Behind you!".

## Multiplayer and saving

Local checks run first and each effect that changes shared state goes to the host with `RpcDialogueEffect(npcId, effectId, arg)` (give, recruit, trust, flags, request, role, hold); the host applies it with the same checks as the normal actions and broadcasts talk counts, trust and flags (`RpcDialogueState`). Trust and flags apply locally at once so the panel stays consistent. `DialogueState` (talk counts, trust, flags, daily service uses) is in `SaveData.Dialogue` and `WelcomeData`; heard rumours are per player (`PlayerSave.Heard`). Old saves load with empty values.

## Third lore page and strangers

`lore.life` (from `lore.more`, `DialogueModules.LoreLife.cs`) holds 16 more topics (sleeping rough, the kinds of raid, crawlers, armor, screamers, tunnels, prices, named weapons, the watchtower, rain barrels, the salvage yard, lightning, looters, strangers, the base's hours, what people say), each with extra lines for trade, skill, standing (`Req.StandingAtLeast`) and deeds (`Req.Deed`). Traders and place keepers greet differently from standing Respected. The `stranger` tree is for the people of the Strangers event. A keeper who trusts the players at level 3 hands over a named weapon once (`named` node in `about.past`).

## Fourth lore page

A "Still more." choice on the third page leads to `lore.deep` with 15 topics (`DialogueModules.DeepTopics`: thrown weapons, bows, bleeding, edges, stagger, howlers, rippers, the glass and fire traps, kits, cups, soup, rain, unlabeled cans, salt). Each waits for something the speaker could see (an item in the bag, a hint shown, night, hurt, sick) or the third group, and has extra lines for a trade or a skill.

## Fifth lore page

`lore.wild`, reached from `lore.deep` ("Beyond that."), holds 15 topics: slings, darts, nets, the forge, the loom, prowlers, sludge, night stealth, packs, smoke, wind, bells, crows, humming generators and the board's odd jobs. Each waits for an item, a hint seen or a group, like the earlier pages.

## Sixth wave lore

`lore.late` (reached from the fifth page with "Beyond that") holds 15 topics: the three new dead, honey, boots, oats, tin, flares, horns, sirens, floodlights, the garrison, the radio network, farmland and the medic's bag. Four places (apiary, cobbler, mill, tinsmith) add counters through `AddSixthService`.

## Seventh wave lore and rumors

`lore.last` (reached from `lore.late` with "One more handful") holds 15 topics: reach and quiet weapons, heavy blows, coats, oilskins, heat, plate that rings, stimulants, syrups, wise dogs, quiet days, inspections, factions, the ten day rhythm and the days after the beacon. Three more rumors point at real features of the world: a hidden stash (the nearest unfound), the dark of the subway and the manor. Six new places add six service trees (`AddSeventhService`).

## Ninth page of lore

`lore.ninth` is reached from the seventh page and holds 15 topics (`DialogueModules.NinthTopics`): eggs, potatoes, flour, bacon, spoilage, cold keeping, dishes, the camp stove, quiet feet, swarms, gas, the heavy dead, kitchen cures, feasts and the people of the base. Each waits for an item in the bag, a state of the base or group 3.

## Personal stories

Survivor, specialist, recruited, party and stranger trees share the `story` and `story.done` nodes (`AddStory`). `DialogueContext.Story` fills the `{story.*}` variables; for people with a story it also replaces the trade line of `about` and the tone line of `about.past`, so two people of one trade do not repeat each other. The favour is described in `Docs/Components/Survivors.md`.
