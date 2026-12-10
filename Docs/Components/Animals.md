# Animals

Stray dogs that become companions or gate guards. Pure rules and data live in `Source/Animals/`, the art in `Source/Art/Animals/`, and the world glue in `GameWorld.Animals.cs`.

Pets (cats, birds and the like) are a separate cosmetic system, see `Docs/Components/Pets.md`.

## Strays

`DogPlanner` seeds one hungry stray in a street of every district after the suburbs (seven in all), on free ground chosen by `SpotFinder`, with a breed (shepherd, husky, mutt, hound, drawn as palette variants by `DogPalette`) and a name from the dog's seed. A stray sits in its street until it is befriended. Holding E for 3 seconds next to it while any cooked food or canned item is in the bag (`DogRules.Food`) spends one item and asks the host (`RpcDogAction("befriend")`). The host checks distance and food, and refuses when nobody has room.

Every dog also has a build from its id (`DogRules.TraitFor`, stream 8007): one of twelve combinations of ear shape (upright, floppy, rose, pointed), tail (plume, stub, whip, curl), snout (short, long) and body (stocky) painted on top of its breed and coat by `DogPalette.Of(breed, coat, trait)`; `DogArt.Frames(breed, coat, trait)` caches the frames.

## Companion rules

The dog pack event (`Docs/Components/Events.md`) adds two or three temporary strays with ids from 1000 for ten minutes; they use the same befriend path. A Kennel project doubles the defense of the guard dogs at the base.

`DogRoster` holds the befriended dogs (`DogMember`): at most one per player walking along, up to three guarding the base gate. A dog joins its befriender first; with a companion already, it goes to the base if there is one. A guard dog can be taken along again at the base with E, and a companion is sent to guard with E inside the base.

- Following: the host simulates each dog (`DogActor.HostThink`). It trails the owner, follows through gates a moment after the owner, and sits at the base post just inside the front door.
- Barking: a dog barks once at a zombie within 260 px (9 s cooldown), with a speech bubble ("Ruff!") and a red marker with an arrow toward the zombies. Barks off in Settings hides the bubble.
- Biting: 3 to 6 damage every 1.2 s within 30 px. A bite never takes an elite below 1 health.
- Hurt: 40 health. Zombies scratch it, below 30 percent it flees, at zero it lies down and gets up again at half health after 40 s. The wait shows on every machine (`DogRules.DownFrame`, the seconds in the `RpcDogs` snapshot): flat and panting in a spreading pool, then licking the wound, then propped on its forelegs. It regenerates faster at the base. A lying dog is saved with the seconds it has lain (`DogSave.DownFor`).
- Commands: a companion obeys its owner, who tells it with E on the dog (R feeds it; a hungry dog gets E for the meal and R for the command): `DogCommandRules.Next` cycles follow, stay, guard and fetch. Stay sits where it was told and only bites what comes within 40 px; guard holds that spot, barks and fights within 170 px of it; fetch runs to the nearest unsearched container or unfound stash 70 to 380 px from the owner, sits there marking it (the yellow mark, owner only) and goes back to following when the owner comes within 56 px, 30 s pass, the spot is searched or the owner leaves the zone. A stay or guard dog is not brought along through gates. A dog at the base always follows, so sending it to the gate or taking it along resets the command. There is no text for it besides the action label: the dog sits, growls, yips or barks (`yip`, `growl`, `bark`). A dog on guard, and the guards at the base gate, stand with the head up (the idle clip) where a dog told to stay sits; a dog under half its health limps (slower stride, a one pixel dip on every other step, `DogRules.Limps`) and lies down when it falls.
- Hunger: one meal lasts 40 minutes (60 with the Kitchen). When it runs out the dog takes one dog food item from the base stash; with none it stays hungry, asks again every 5 s and stops fighting, barking and guarding. R feeds a hungry dog by hand from the bag. A hungry dog that stands or sits about has an empty bowl before its nose.
- Guards: each fed dog on its feet at the base adds 1 to the raid defense (`GameWorld.DogDefense`).
- Nose: within 90 px of an unfound stash (`SecretRooms`) or an unsearched container the dog sits and wags with a yellow exclamation mark, shown to its owner only. It gives up when the owner walks 220 px away.

## Sync and saving

The host sends the roster as json on change (`RpcDogRoster`) and the figures as an unreliable byte snapshot ten times a second (`RpcDogs`); clients show puppets that follow the snapshot, like party actors. Strays are drawn locally from the seeded plan and removed once the roster says they were adopted. `SaveData.Dogs` stores the members (with the name of their command, appended; saves without one follow) and the set of strays already befriended; saves without it load with no dogs. The command travels in the roster json, so every machine knows it, and `RpcDogAction("command", id, name)` is checked on the host for owner and distance.

## Art

`DogArt` paints every breed with `DogPose`: four walk frames, an idle, a sitting pose with a wagging tail, a bark, a bite and a lying frame. Sounds `bark`, `whine`, `bite` come from `SoundBank.Animals`.

- Command mark: a dog told to stay, guard or fetch shows a small pale pin, amber shield or green arrow over its head (not while it warns, sniffs, lies hurt or follows). The command rides in bits 32 and 64 of the snapshot flags. A following dog's prompt only shows when nothing else is in reach.

## Sixth wave

Dogs howl together as a world cue (`DogChorus`). `SaveRoundTripTests` pin the save of the dog commands, bedroll, strangers, trade market, barter log, standing, conditions and skills.

## Seventh wave

`DogTricks` ties what a companion dog knows to the skills of its owner, with nothing to teach and no HUD: scavenging widens the sniff at hidden stashes from 90 to 150 pixels, stealth widens the bark at the dead from 260 to 360 and from level 3 the dog barks at a dormant lurker ("dogyip"). A Dog Run project widens the sniff by a quarter. The tricks run on the host through the existing sniff and bark interactions; each one counts toward `PlayStat.DogTricks`.
