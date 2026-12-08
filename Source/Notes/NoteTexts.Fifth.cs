namespace Markwardt.ZombieSurvival;

/// <summary>The notes of the fifth content wave: the forge and the loom, slings and spears, packs and fire, prowlers and sludge, and the jobs of the road. They are appended after the older ones, so every saved note keeps its number.</summary>
internal static class NoteTextsFifth
{
    public static readonly (NoteKind Kind, string Title, string Text)[] All =
    [
        (NoteKind.Lore, "Blacksmith's apprentice log", "Day one, learned to hold the tongs. Day nine, learned to hold my tongue. The master says the metal does not care who is shouting. Day nineteen, my first blow on a billhook rang the whole street awake."),
        (NoteKind.Lore, "Weaver's guild card", "Member in good standing, loom number four. Dues paid through the end of the year, which did not come. Pinned behind it, a scrap of quilting: the only warm thing in the shop that last winter."),
        (NoteKind.Lore, "Schoolyard rules", "No sling stones indoors. No sling stones at teachers. No sling stones at the bus. Under the last one in felt pen: unless the bus is full of them."),
        (NoteKind.Lore, "Fisherman's tide table", "High at six, low at noon, and a note that the nets should be dry by then. The last column has been used for counting something else. Tally marks in fives, over and over, down the whole page."),
        (NoteKind.Lore, "Herbalist's chalk list", "Yarrow for the cut, chamomile for the nerves, willow for the fever. Underlined twice: not the pale one with the red stem, not ever. Someone has written a name under it and crossed the name out."),
        (NoteKind.Lore, "Foreman's memo", "Hammer on a door, and the whole yard hears it. Tell the crew: no hammering after dusk. If you must break a door, break it quickly, once, and leave. The dead have good ears and no patience."),
        (NoteKind.Lore, "Bell ringer's diary", "The bell was cast in the year my grandfather was born and never rang a wrong note. Last night it rang with nobody pulling the rope. By morning the street below was thick with them, all looking up."),
        (NoteKind.Lore, "Generator logbook", "Ran it for forty minutes to charge the batteries. Noticed the shapes in the street around minute thirty. Stopped it at forty. They stood there another hour, listening to nothing, and then they drifted off."),
        (NoteKind.Lore, "Crow counter's page", "Counted eleven on the roof at dawn, forty by noon. They gather where the dead gather, and where there is something dropped. If the crows are circling a place, you can see it from three streets away."),
        (NoteKind.Lore, "Demolition crew sketch", "Wall comes down toward the road if you cut the lower row first. Do it at noon, not at night. A wall coming down is the loudest thing in the world, and it pulls the dead from everywhere."),
        (NoteKind.Lore, "Cattle prod manual", "Not for use on persons. Hold the contact against the animal for no more than one second. Someone has added in pencil: works on the dead too, a little. They stop, but they do not stay stopped."),
        (NoteKind.Lore, "Spear maker's price card", "One boar spear, ash shaft, forged blade, crossbar to hold it from sliding in. For hunters and anyone with a fence to keep. Not for use against one's neighbour. Underneath: all sales final, now more than ever."),
        (NoteKind.Lore, "Tailor's measure book", "Chest, waist, sleeve, and a column marked: will it stop a bite? The answer, in every row, is an honest no, until the last row, where it says: quilted twice, maybe. Wear two."),
        (NoteKind.Lore, "Net maker's receipt", "Twelve fathoms of cast net, weighted every hand with lead. Delivered to the harbour on the second of the month. The reply, scrawled across the receipt: caught a car with it last night. Do not ask."),
        (NoteKind.Lore, "Locksmith's dead drop slip", "Box under the third bench, bring your own pick. Contents are for the one who needs them, and they will know. If it is empty, leave a note, not a threat. Somebody has left both."),
        (NoteKind.Lore, "Smoke jumper's letter", "From the hill you can see five fires. None of them are ours. I stopped counting the second night. The air tastes like a struck match and the sun is a coin behind a dirty window."),
        (NoteKind.Lore, "Windy day sign", "Closed because of the wind. Come back when you can hear. Someone has taped a second sign over it: do not come back at all. A third, over both: we are still here, around the back."),
        (NoteKind.Lore, "Route survey sheet", "Mile one, clear. Mile two, three of them, slow. Mile three, a pack that follows each other like sheep. The surveyor's last entry is in a very steady hand: I am taking mile three."),
        (NoteKind.Lore, "Stranger's waybill", "One passenger, to be delivered to the safehouse on the hill before dark. Fare: whatever they have. The passenger, in a different hand: I have nothing, please walk fast. The last line: arrived, thank you."),
        (NoteKind.Lore, "Salvage tag", "Driver's side door still good, one gearbox, two springs, a spare in the trunk. Strip it in the morning when they are slow. Use the bar gently and never a hammer, they hear a hammer."),
        (NoteKind.Hint, "Sling hint", "A sling is silent and its stones cost nothing. Half of them come back from a hit. It will not drop a heavy one quickly, so use it for the first of a few, or to draw a straggler away from a pack."),
        (NoteKind.Hint, "Armor hint", "Light blows are turned by plating. Anything that hits for 24 or more goes through. A war pick, an axe or a sledge is what a riot suit fears. A knife only scratches it."),
        (NoteKind.Hint, "Pack hint", "When one of them is drawn by a noise, its neighbours often follow. Lead them to a bottleneck on purpose and they come one at a time. Lead them into the open and they do not."),
        (NoteKind.Hint, "Fire hint", "A burning patch turns aside the ones that wander. It does not stop a chase, but it will keep a street from filling up while you work. Set it between you and the way they are coming from."),
        (NoteKind.Hint, "Door hint", "The sound of a door under attack calls the dead from all around. If you are breaking in, do it quickly. If you are defending, make them work at it, but know it is a signal fire."),
        (NoteKind.Hint, "Light hint", "At night a flashlight is a beacon and a campfire a lighthouse. A dark street is cover, and a quiet step in it is quieter still. Light the room, not the road."),
        (NoteKind.Hint, "Blood hint", "A wounded player can be smelt from farther off. Stop the bleed, eat, and drink before you go on. Do not cross a street with a red coat sleeve."),
        (NoteKind.Hint, "Net hint", "A cast net ties three of them for a few seconds and barely scratches any. Throw it at the front of a crowd and walk away, or use the time to reach a door."),
        (NoteKind.Hint, "Job hint", "A medicine run is against the clock and a chaperone goes at the speed of the slowest walker. A nest is thicker than a sweep. Take the job you can finish before it is dark."),
        (NoteKind.Hint, "Station hint", "A forge makes the heavy things and a loom makes the soft ones. Neither is needed to win, but a billhook and a quilted coat do more for you than a pile of scrap."),
    ];
}
