# Story

The radio story, survivor barks and the ending. The pure parts live in `Source/Story/`; `GameWorld.Story.cs`, `GameHud.Story.cs`, `GameHud.Ending.cs` and `SubtitleBox`, `EndingScreen` in `Source/Ui/` run them.

## Radio broadcasts

A tired operator at Harbor Watch tells the story over the old emergency band. `StoryCatalog` holds 43 `StoryBeat`s (id, title, speaker, 2 to 5 short lines, a condition over a `StorySnapshot`) in the order they are considered: base picked, first night, first horde, every one of the 15 sources connected, groups revealed, outposts, districts first entered, hostiles first seen, specialist recruited, camps freed, beacon parts, final raid started and won, and later milestones (nights, raids, survivors). Recurring voices: Dell the Downtown pharmacist, Sgt. Reyes of the Military Reserve, Foreman Haskell of the Industrial Zone, Teague the Waterfront boatman and Miss Finch the Old Town archivist. The enemy survivors are the Ashen under Warden Voss, hinted at in broadcasts, and the beacon is foreshadowed as the last broadcast that calls every zombie home.

`StoryPlan.Next` returns the first undone beat whose condition holds, never before a base is set, and at least 3 minutes (`MinGap`, real time) after the last one; only the final raid beats are urgent and skip the gap. A loaded game waits at most 45 seconds for its first one. The host checks every 3 seconds (`HostStoryTick`), skips while the ending is open, marks the beat done and tells every peer with `RpcStoryBeat` (the id only, the lines come from the local table). A late joiner gets the done list and the ending flag in `RpcStoryState` after the welcome. The done ids are saved in `SaveData.StoryDone`.

A broadcast plays the `tune` cue, shows a `SubtitleBox` in the lower third (dim box, speaker in the accent color, lines appearing one by one, each held longer when longer) and ends with the `static` cue. Both sounds are synthesized in `SoundBank.Story.cs`. The Journal has a seventh tab, Radio, listing the broadcasts heard with their lines and a Play again button (local only).

A contact radio stands on a shelf in the first room of the base (`ContactRadioView`): while a broadcast is on the air on this machine its handset hangs from the cord, the dial is lit and a lamp winks once a second.

## Barks

`BarkPlan` holds about 210 short lines (`BarkPlan.More` adds trade lines and fog and heat) by `BarkSituation` (idle, zombie, hurt, low health, loot, night, rain, raid, job, taunt, greeting, cower) and trade or specialist. Speech bubbles (`SpeechBubble`: 9 px text on a dim rounded box, 3 seconds) are purely local: every machine decides from replicated state in `GameWorld.UpdateBarks` (every 0.5 s) and nothing is sent. A line said lately is not picked again while another of its pool is unsaid (`BarkPlan.PickFresh`, the last 80 lines). Waiting survivors also mutter the lines of their story until its favour is done. A speaker waits 20 to 40 seconds between lines, at most 2 bubbles show at once, and `GameSettings.Barks` (the Speech bubbles checkbox in settings) turns them off. Speakers: party members (zombie close, hurt, low health, loot near, night, storm, specialist jobs), waiting survivors (cowering while zombies hold the building), hostile survivors (taunts), the trader (greeting) and the crew.

The crew (`CrewActor`) are the recruited survivors who are not in a party, shown at work in the rooms of the base while the local player is inside it. They are only figures, chosen by roster id and room, and they chatter, react to night and storms, and guards call out when a raid horn or the beacon siren cue is heard (`OnCueHeard`).

Talking to people is the dialogue system (`Docs/Components/Dialogue.md`), the one source of what a person says when spoken to; `BarkPlan` keeps only ambient barks (its greeting lines are the trader's stall call).

## Ending

When `CampaignState.Beacon` becomes `Won` and the ending was not seen (`SaveData.EndingSeen`), every machine opens the epilogue 4 seconds later (`GameWorld.WatchEnding`, called when the campaign changes). `EpilogueBuilder` writes 16 lines from an `EpilogueInput` (players, survivors and specialists by name, nights, deaths, camps freed, districts, kills, outposts, raids, hordes, difficulty, play time); the same input always gives the same text. `EndingScreen` is a full screen dark overlay titled THE LAST BROADCAST with the lines rolling upward, the line "They lived to see the morning" naming everyone, the final numbers, the achievement count and the credits. It is laid out on a 640x360 stage that shrinks to fit when a large interface size leaves less room (`DesignDock.ShrinkToFit`). Keep playing closes it (the city keeps few zombies and no hordes) and Return to menu saves and leaves. A Replay ending button is on the Stats and Radio tabs once the raid is won.
