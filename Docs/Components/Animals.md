# Animals

Stray dogs that become companions or gate guards. Pure rules and data live in `Source/Animals/`, the art in `Source/Art/Animals/`, and the world glue in `GameWorld.Animals.cs`.

## Strays

`DogPlanner` seeds one hungry stray in a street of every district after the suburbs (seven in all), on free ground chosen by `SpotFinder`, with a breed (shepherd, husky, mutt, hound, drawn as palette variants by `DogPalette`) and a name from the dog's seed. A stray sits in its street until it is befriended. Holding E for 3 seconds next to it while any cooked food or canned item is in the bag (`DogRules.Food`) spends one item and asks the host (`RpcDogAction("befriend")`). The host checks distance and food, and refuses when nobody has room.

## Companion rules

The dog pack event (`Docs/Components/Events.md`) adds two or three temporary strays with ids from 1000 for ten minutes; they use the same befriend path. A Kennel project doubles the defense of the guard dogs at the base.

`DogRoster` holds the befriended dogs (`DogMember`): at most one per player walking along, up to three guarding the base gate. A dog joins its befriender first; with a companion already, it goes to the base if there is one. A guard dog can be taken along again at the base with E, and a companion is sent to guard with E inside the base.

- Following: the host simulates each dog (`DogActor.HostThink`). It trails the owner, follows through gates a moment after the owner, and sits at the base post just inside the front door.
- Barking: a dog barks once at a zombie within 260 px (9 s cooldown), with a speech bubble ("Ruff!") and a red marker with an arrow toward the zombies. Barks off in Settings hides the bubble.
- Biting: 3 to 6 damage every 1.2 s within 30 px. A bite never takes an elite below 1 health.
- Hurt: 40 health. Zombies scratch it, below 30 percent it flees, at zero it lies down and gets up again at half health after 40 s. It regenerates faster at the base.
- Hunger: one meal lasts 40 minutes (60 with the Kitchen). When it runs out the dog takes one dog food item from the base stash; with none it stays hungry, asks again every 5 s and stops fighting, barking and guarding. R feeds a hungry dog by hand from the bag.
- Guards: each fed dog on its feet at the base adds 1 to the raid defense (`GameWorld.DogDefense`).
- Nose: within 90 px of an unfound stash (`SecretRooms`) or an unsearched container the dog sits and wags with a yellow exclamation mark, shown to its owner only. It gives up when the owner walks 220 px away.

## Sync and saving

The host sends the roster as json on change (`RpcDogRoster`) and the figures as an unreliable byte snapshot ten times a second (`RpcDogs`); clients show puppets that follow the snapshot, like party actors. Strays are drawn locally from the seeded plan and removed once the roster says they were adopted. `SaveData.Dogs` stores the members and the set of strays already befriended; saves without it load with no dogs.

## Art

`DogArt` paints every breed with `DogPose`: four walk frames, an idle, a sitting pose with a wagging tail, a bark, a bite and a lying frame. Sounds `bark`, `whine`, `bite` come from `SoundBank.Animals`.
