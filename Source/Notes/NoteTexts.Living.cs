namespace Markwardt.ZombieSurvival;

/// <summary>The notes of the third content wave: bedrolls and the road, the kinds of raid, prices and named weapons, and small papers of a base that keeps hours. They are appended after the first 146, so every saved note keeps its number.</summary>
internal static class NoteTextsLiving
{
    public static readonly (NoteKind Kind, string Title, string Text)[] All =
    [
        (NoteKind.Lore, "Rolled up blanket tag", "Property of Dana, bed 4, Shelter on Fifth. If found, return to a warm floor and tell whoever has my place that it is a good spot, by the pipe."),
        (NoteKind.Lore, "Night watch roster", "Odd numbers walk the roof until two, even numbers until dawn. Whoever sleeps through a turn does the pots. Nobody has slept through a turn."),
        (NoteKind.Lore, "Kitchen schedule", "Stove lit at five thirty, bread by seven, soup at noon and a pot kept warm for the watch. If you hear the ladle on the rim, it is dinner and not a warning."),
        (NoteKind.Lore, "Pier lantern log", "Hung the lantern at dusk, took it down at dawn. Eleven nights, and on the ninth a boat answered with three flashes. We never found out whose."),
        (NoteKind.Lore, "Road toll receipt", "Paid two cans and a candle to pass the underpass. The man who took them was polite about it and did not look up. I got across and I did not look back."),
        (NoteKind.Lore, "Tower keeper's slate", "Eight lit windows in Downtown tonight, nine yesterday. I do not know who goes out, but I wrote down every one so someone will have counted."),
        (NoteKind.Lore, "Lightning rod invoice", "Installed on the church roof, one copper rod and a wire to the cellar. The deacon said it was not faithless to be careful. It took the bolt in July and the bell rang all night."),
        (NoteKind.Lore, "Looters' tally", "Three wagons, one van, a bus, and a dog that does not bite. Do not walk the east road after the rain, we split the wreck and nobody agreed on the shares."),
        (NoteKind.Lore, "Salvage yard gate sign", "Wrecks towed free, strip and keep. Leave the doors, we need the hinges. Mind the dog, mind the fence, mind the tetanus."),
        (NoteKind.Lore, "Rain barrel ledger", "Eight barrels, one hose, one very pleased grandmother. Tuesday it rained for six hours and we had water to wash the dog. First time since March."),
        (NoteKind.Lore, "Trader's notebook page", "Beans up, bandages down. Everyone buys the same things and nobody sells the thing I need. A good week has no rules."),
        (NoteKind.Lore, "Marshal's holster", "An empty holster with a name scratched inside the flap: Cobb. A note is tucked in the lining. It says: oiled, loaded, and not for show."),
        (NoteKind.Lore, "Bell rope", "We hung a ship's bell on the roof so the first one who sees them can ring it. We have rung it three times and been glad every time, and once ashamed."),
        (NoteKind.Lore, "Crawlers in the cellar", "Heard them under the floor first, a long swelling sound like a tide in a pipe. By morning the whole cellar was full. Do not go down with a short weapon."),
        (NoteKind.Lore, "Folded stranger's card", "A card with a name and a street and nothing else. On the back: if you pass through, knock twice. We always have a bowl."),
        (NoteKind.Lore, "School of the base", "Lessons at four in the dining room. Reading, sums and how to hold a door. Marcus is seven and says the door lesson is the best one."),
        (NoteKind.Lore, "Evening walk record", "Walked the fence twice, counted the lamps, shut the gate. The quiet was thick. I have decided that quiet is not the same as safe."),
        (NoteKind.Lore, "Songbook with a dog ear", "Page forty has a note in the margin: sing it softly, they do not like the tune. The last verse is crossed out and written again in a steadier hand."),
        (NoteKind.Hint, "Raid warnings", "A long howl is crawlers, a deep horn is armor, a siren that climbs is runners from both ends, a rumble is something under the street and a scream is a caller. Listen, then act."),
        (NoteKind.Hint, "Laying a bedroll", "Roll it out in a room, not on the open street. Nothing awake near, nothing awake in the next room. It gives back a third of your health and it is where you wake up."),
        (NoteKind.Hint, "Armor and gaps", "Riot plates stop most of a swing. Go for the knees, or lure them into a trap. A turret does more than three hands, and a fence does more than a turret."),
        (NoteKind.Hint, "Kill the caller", "A screamer calls two waves behind the first. If you drop it early, the rest never come. Hide behind a car, wait for the scream to end, then run it down."),
        (NoteKind.Hint, "Price sense", "Prices move a little every day and climb when everyone buys the same thing. Three of a kind is a small discount. A trader who knows you asks less, never more than a tenth."),
        (NoteKind.Hint, "Named things", "Some weapons have names and a history. Keepers give them to people they trust and they sleep in hidden stashes. They are better than the plain kind by a little and wear out the same."),
        (NoteKind.Hint, "Tower words", "A tower over the base tells you if a district is sparse, scattered, crowded or thick. It only covers streets you have walked, and it never gives a number."),
        (NoteKind.Hint, "Water without a trip", "A rain collector, then a barrel network, and you stop walking for water. Dry days still give some, wet days give three times as much."),
        (NoteKind.Hint, "Down the drain", "A street with a manhole or a subway stair can have the dead come up out of it. Stalkers come first. Cover the gates, or hold a street that goes nowhere."),
        (NoteKind.Hint, "Lightning rules", "Stay clear of lamp posts and tall things in a thunderstorm. A bolt leaves a fire, and a fire draws everything near. Do not go and look until it is out."),
        (NoteKind.Hint, "Looter band", "A group by a wreck is not the dead and not friends. One at a time from a corner, never into the circle. What they guard is usually worth it."),
        (NoteKind.Hint, "A base keeps hours", "People work in the day, eat at noon and sleep at night, with half the guards awake. Do not look for the cook after dark, and do not look for a guard in the kitchen."),
    ];
}
