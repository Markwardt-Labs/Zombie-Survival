namespace Markwardt.ZombieSurvival;

/// <summary>The notes of the second content wave: school bus drawings, the old watch and the sirens, small papers of the places and the street finds, and advice about the new gear and dangers. They are appended after the first 106, so every saved note keeps its number. The first three are the drawings the school bus gives.</summary>
internal static class NoteTextsField
{
    public static readonly (NoteKind Kind, string Title, string Text)[] All =
    [
        (NoteKind.Lore, "Crayon bus drawing", "A drawing of a yellow bus with seven round faces in the windows and one very large sun. Underneath, in careful capitals: WE ARE GOING TO THE TOWER. Mrs Pruitt says it is a field trip."),
        (NoteKind.Lore, "Class pet roster", "Ms Odell's class: Biscuit the hamster, Nibbles the other hamster, and a rock named Gerald. Please feed all three. Gerald does not mind if you forget."),
        (NoteKind.Lore, "Lunch menu taped to a seat", "Tuesday, chicken noodle. Wednesday, chicken noodle. Thursday, the cook said she had run out of chicken, so it was noodles with hope. Friday, the bus was already gone."),
        (NoteKind.Lore, "Watch captain's order", "All stations report to the river tower at the first siren. Do not wait for the all clear. If the tower is dark, light a fire on the roof and hold it until dawn."),
        (NoteKind.Lore, "Siren test log", "First Friday of the month, test of nine towers. Tower seven coughed, tower four was late and tower nine, the one by the river, sounded clear to the far bank. Please service seven."),
        (NoteKind.Lore, "Tower key tag", "A brass tag stamped RIVER TOWER, DOOR TWO. Scratched on the back: Agnes has the other half. Cobb has the fuel. Do not ask who has the courage."),
        (NoteKind.Lore, "Handwritten ledger page", "Fuel, 40 liters, to the tower. Coil, one, to Mabel. Blankets, twelve, to the sanctuary. The watch has not been paid since March, and nobody has asked."),
        (NoteKind.Lore, "Ferry schedule", "Last boat 5:40. If the river is high, the boat does not run. If the river is higher, Quill runs it anyway. Do not tip, he will not accept it."),
        (NoteKind.Lore, "Barkeep's tab", "Four rounds for the watch on the night of the drill. One extra for the quiet man at the end, who said it was going to be a long night. He did not pay, and I did not ask."),
        (NoteKind.Lore, "Piano stool note", "The piano in the old hall still plays four notes. It is enough for a lullaby, and the two kids at the base learned to hum it. Every night, one note at a time."),
        (NoteKind.Lore, "Guitar case scrap", "If you find the case, the guitar is two streets away on a bench. It is out of tune, but it is a good one. Leave a can if you take a song."),
        (NoteKind.Lore, "Caravan bell tag", "This bell hung on the lead cart. Three rings means we are staying, two means we are leaving, and none means it is not safe. We always rang three."),
        (NoteKind.Lore, "Rivals' truce", "Mid and Down agree: neither stall sells to the other's people on a Monday. The truce held until somebody sold on a Monday. Now it is only a rumor of a truce."),
        (NoteKind.Lore, "Bakery recipe back", "Porridge, but with the honey and a spoon of peanut butter. For the cold nights. For the long ones. Do not skip the salt, whatever your grandmother said."),
        (NoteKind.Lore, "Mechanic's last page", "Jack slipped at 4:10. I could hear the street through the floor. If you find this, the kit on the shelf is for whoever comes with a bar and a patient face."),
        (NoteKind.Lore, "Spitter sketch", "A hasty drawing of a figure with a swollen throat, and a long smear under it. Beneath: Do not wait for it to wind up. It keeps its distance, so close it or hide."),
        (NoteKind.Lore, "Door log", "Three doors this week, all the same way: one long blow, then the door in two. It does not tire and it does not hurry. Next time I will leave before it starts."),
        (NoteKind.Lore, "Power cut notice", "The grid is down district wide. Anyone with a generator, please keep it running. Anyone without, please keep your voice down, the dead can hear the silence."),
        (NoteKind.Lore, "Hospital freezer tag", "Freezer three, labeled CURE, stands open and empty. A note on the door in marker: it was only ice. Do not go looking, there is nothing there."),
        (NoteKind.Lore, "Hunter's map corner", "A corner torn from a map with two circles. One says GOOD WATER and the other says DO NOT. Somebody crossed out the second and wrote it again, harder."),
        (NoteKind.Lore, "Old Town lamp note", "The lamplighter walked every street until the last night. Nobody lit the lamps after, and the districts went dark one by one, east to west."),
        (NoteKind.Lore, "Sanctuary candle list", "Candles for the watch, the ferry and the kids on the bus, and one for whoever reads this. Please keep them lit."),
        (NoteKind.Lore, "Salvage yard sign", "If it runs, we fix it. If it does not run, we make it run. If it never ran, we say so, and charge you for the honesty."),
        (NoteKind.Lore, "Dog pack warning", "Four strays on Maple, all thin, all watching the corner. They bark when anyone comes close. They stop when you hold out a biscuit."),
        (NoteKind.Lore, "Radio log fragment", "Log, 03:12 and 03:14, signal. At 03:20 a voice said all stations, hold the beacon, and then static. I have been listening for the second half ever since."),
        (NoteKind.Lore, "Final raid sketch", "A pencil drawing of the tower, with arrows from every side. The note beneath reads: they will come all at once, and we will not be ready. Be ready anyway."),
        (NoteKind.Hint, "Spitter tactics", "A spitter keeps its distance. Break its line of sight with a car or a corner, or close the gap fast. Its acid pools on the ground and burns for a few seconds."),
        (NoteKind.Hint, "Sapper tactics", "A sapper hits a door like a sledge and never gets tired of it. A barricade buys seconds. Use them to set a trap, move the stash or leave."),
        (NoteKind.Hint, "Repair kit tip", "A repair kit mends a weapon from the bag and an armor patch kit mends worn armor. A rack at the base makes the same job cheaper and the kits stronger."),
        (NoteKind.Hint, "Field kit list", "Binoculars for scouting a street, a compass for a tracked place, a bedroll for rest, a thermos for the cold and a whetstone for the blade. None of them is big, all are worth the slot."),
        (NoteKind.Hint, "Bedroll rules", "A bedroll heals some health and stamina, but only where no awake zombie is within earshot. It works once in a long while, so use it when it counts."),
        (NoteKind.Hint, "Food that heals", "A pot in the bag makes hot meals heal more. Honey, porridge and broth keep well. Dog biscuits keep a dog alive, and with a kennel a dog at the base counts twice on guard."),
        (NoteKind.Hint, "Reading a rush order", "A rush order has a short clock. Check the hour, check the bag, and walk to the board before you do anything else. It pays well because nobody wants it."),
        (NoteKind.Hint, "Holding a corner", "A hold job asks you to stand still at a flagged spot. The street notices, so bring a weapon and a way out. The count keeps if you step away."),
        (NoteKind.Hint, "Power outage drill", "When the grid fails, the electric fence goes quiet unless the base has a generator. Check the fuel, check the walls, and keep the turret loaded."),
        (NoteKind.Hint, "Caravan etiquette", "A caravan stays long enough to be crowded and long enough to draw the dead. Shop in turns, and keep somebody watching both ends of the street."),
        (NoteKind.Hint, "Dogs and kennels", "A hungry stray will take a biscuit or a can. Each player keeps one dog along, and the base can keep three. A kennel makes the dogs there count double."),
        (NoteKind.Hint, "Flooded streets", "A flooded underpass hides boat parts, rope and fittings. Tie a rope on before you wade in, and watch the banks, the splashing draws company."),
        (NoteKind.Hint, "Mechanic's rule", "If you hear someone calling from under a car, bring a bar. Lever, do not heave. Heaving costs time, and time costs noise."),
        (NoteKind.Hint, "Bake sale rule", "A bake sale swaps food for materials, never for coin. Bring the nails or the cloth, and eat what you buy at the base, where the pot is."),
    ];
}
