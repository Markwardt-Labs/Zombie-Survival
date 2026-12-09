# Pets

Cosmetic animal friends, separate from the dogs in `Docs/Components/Animals.md`. A pet has no stats, loot, morale, noise or enemy attraction and gates no dialogue, so `BalanceTests` are unchanged. Pure rules and data live in `Source/Pets/`, the art in `Source/Art/Animals/PetArt*.cs`, the world glue in `GameWorld.Pets.cs` and the journal page in `GameHud.Pets.cs`.

## Species

Fourteen species in `PetCatalog`, each with 3 to 6 colour looks (cat 6; kitten, parrot and rabbit 4; the rest 3): cat, kitten, pigeon, sparrow, canary, parrot, crow, rabbit, hamster, guinea pig, turtle, ferret, chicken and duckling. Each has a kind (feline, bird, small, waddler), a pace, a voice cue, a liked food and street and room weights. Sparrow, canary, parrot and hamster perch on the owner's shoulder.

## Strays

`PetPlanner` plans strays lazily per zone from the seed: 20 percent of streets and 9 percent of house, cottage, apartment, brownstone and tenement living rooms, bedrooms and kitchens get up to two, with ids `zone.Id * 4 + index`. A stray shows the usual world marker. Holding E next to it for 1.6 s (0.8 s when the bag holds a food it likes) befriends it and asks the host (`RpcPetAction("tame")`). There is no banner: the first pet only makes the journal Pets page appear (`DiscoveryFlag.Pets`).

## Followers and the base

`PetRules.MaxFollowing` (6) pets trail each player and `MaxAtBase` (24) stay at the base. A new pet follows its befriender while there is room, goes to the base when the trail is full and is refused when both are full. E on a following pet inside the base sends it home and E on a pet at the base takes it along (`home`, `along`). Pets belong to the player who befriended them; only that player sees them as followers.

Every client simulates the pets itself from the roster and the owner's position (`PetOwnerState`, `PetTrail`), with no pathfinding and no per-peer position sync; each step goes through `PetRules.Step`, which slides along props, walls and the floor edge and stops where it cannot go on, so a pet at rest never overlaps a blocker. `PetBehaviorRules` is a pure state machine: Follow, Idle, Nap, Wander, Perch and Hide, with the clip chosen by `ClipFor`. Pets hide while a zombie is within `DangerRadius` and come out again, follow through doors and stairs a moment after the owner, and are hidden with the zone's sight sweep (`ISightHideable`). Followers trail along the owner's recent path at `Spacing`; pets at the base wander within `WanderRadius` of a spot inside the base building. Names come from `PetNames`, seeded per species family. Pets call now and then (`PetRules.MayCall`, quiet and rare, never with a nearby threat).

## Journal

The Pets page (eighth section) shows after the first pet: a row per pet with portrait, name, species and whether it follows or waits at the base. It uses the expanding layout, so it fits at 100, 125 and 150 percent. Achievements `new_friend` (first pet) and `menagerie` (five) are cosmetic and use `PlayStat.PetsBefriended`.

## Sync and saving

The host owns the roster (`PetRoster`) and sends it as json on change and right behind the welcome (`RpcPetRoster`); clients send `RpcPetAction(action, id)` and the host checks distance, room and ownership. `SaveData.Pets` stores the members and the set of strays already befriended; saves without it load with no pets, and loading drops unknown species, bad looks, empty names, repeated ids and anything over the limits.

## Art and sound

`PetArt` paints every look with shared quadruped and bird painters from size and palette tables (cat and pigeon reuse the street animal frames, moved onto the bottom row). Clips are idle, walk (4 frames), rest, nap and flutter (2 frames each), sprites at most 20 px, feet on the bottom row with a soft shadow. Images are painted lazily on workers and the textures are cached in a bounded set. `SoundBank.Pets` has ten synthesized cues: meow, mew, purr, coo, chirp, trill, caw, squeak, cluck and rustle.

## Checking

`-- --auto=pets` runs the scenario (strays, befriending, trail, gathering, perching, doors, the base, danger and the journal), `varietygallery --part=pets` shows every look and the `pets` group of `visualtour` is opt in.

Round eleven adds the hedgehog (found on lawns, swapped in for some outdoor rabbits and turtles) and the mouse (swapped in for some indoor hamsters and guinea pigs), both with three coats, and two later patterns each for kittens (ginger tabby, tortoiseshell) and rabbits (black with white socks, fawn). `PetPlanner.Rarer` makes the swaps from a stream of its own, so the older strays keep their species and looks; `PetCatalog.BaseVariants` is what the older draw uses.
