namespace Markwardt.ZombieSurvival;

/// <summary>Maps the things a player can act on to the icon of the action marker.</summary>
public static class ActionIcons
{
    private static readonly (Regex Pattern, ActionIcon Icon)[] rules =
    [
        (Words("unbarricade|remove (the )?barricade|pull the furniture|pull away"), ActionIcon.Unbarricade),
        (Words("open|latch"), ActionIcon.Open),
        (Words("barricade|board up"), ActionIcon.Barricade),
        (Words("push|brace"), ActionIcon.Brace),
        (Words("repair|fix|mend|seal|insulate"), ActionIcon.Repair),
        (Words("lockpick|pick the lock|unlock|key"), ActionIcon.Unlock),
        (Words("force the lock|pry|heave|smash|break|chop|cut|clear the|strip"), ActionIcon.Smash),
        (Words("lock"), ActionIcon.Lock),
        (Words("close|shut"), ActionIcon.Close),
        (Words("hide|come out"), ActionIcon.Hide),
        (Words("climb down|go down|stairs down"), ActionIcon.TravelDown),
        (Words("climb up|climb to|up to the|climb out|climb the stairs|climb the ladder|ladder|stairs up"), ActionIcon.TravelUp),
        (Words("contract"), ActionIcon.Read),
        (Words("leave the (grounds|sewer)|go outside|go out|go back|board|ride|boat|enter|go through|take the alley|cross into"), ActionIcon.Travel),
        (Words("search|check|ransack|rummage|loot|inspect the"), ActionIcon.Search),
        (Words("pick up|take|grab|forage|snare|plant|berries|herbs|pick|collect|rain water|water|fish|cast a line"), ActionIcon.Take),
        (Words("talk"), ActionIcon.Talk),
        (Words("recruit"), ActionIcon.Recruit),
        (Words("trade|give|offer|hand over|leave a"), ActionIcon.Trade),
        (Words("workbench|craft|build|plan upgrades"), ActionIcon.Craft),
        (Words("fire|campfire|fuel|sit|get up"), ActionIcon.Fire),
        (Words("rest|sleep|bed"), ActionIcon.Rest),
        (Words("read|look|examine|inspect"), ActionIcon.Read),
        (Words("feed|dog|stray|wags|pet|hold out"), ActionIcon.Pet),
        (Words("dress|bandage"), ActionIcon.Heal),
        (Words("eat|meal"), ActionIcon.Eat),
        (Words("tune|radio|survey|locations|map|outpost|switch|lever|breaker|throw|use"), ActionIcon.Use),
    ];

    private static readonly Regex refusal = Words("too close|clear (it|the building) first|cannot|can't|needed|needs|rusted|blocked|waits for|locked|dead|hungry stray");

    /// <summary>Returns the icon of a gate from what it is, the kind of zone it leads out of and the edge it is on: going through is always the travel family, with an up or down arrow where the way is vertical.</summary>
    public static ActionIcon ForGate(GateKind kind, ZoneKind zone, GateSide side)
        => kind switch
        {
            GateKind.StairsUp => ActionIcon.TravelUp,
            GateKind.StairsDown => ActionIcon.TravelDown,
            GateKind.RoofLadder or GateKind.BackLadder => zone == ZoneKind.Roof ? ActionIcon.TravelDown : ActionIcon.TravelUp,
            GateKind.SubwayEntrance or GateKind.StationStairs => zone == ZoneKind.Tunnel ? ActionIcon.TravelUp : ActionIcon.TravelDown,
            GateKind.Manhole or GateKind.Catacomb => zone == ZoneKind.Street && side == GateSide.North ? ActionIcon.TravelDown : ActionIcon.TravelUp,
            _ => ActionIcon.Travel,
        };

    /// <summary>Returns the icon of a manor furnishing.</summary>
    public static ActionIcon ForSpecial(ManorSpecial special)
        => special switch
        {
            ManorSpecial.Stash => ActionIcon.Search,
            ManorSpecial.Ledger => ActionIcon.Craft,
            ManorSpecial.Bed => ActionIcon.Rest,
            ManorSpecial.Workbench => ActionIcon.Repair,
            ManorSpecial.Kitchen => ActionIcon.Eat,
            _ => ActionIcon.Use,
        };

    /// <summary>Returns the icon of opening a lock one way or another; with no way, the lock itself.</summary>
    public static ActionIcon ForLock(LockMethod method)
        => method switch
        {
            LockMethod.Key or LockMethod.Lockpick => ActionIcon.Unlock,
            LockMethod.Force => ActionIcon.Smash,
            _ => ActionIcon.Lock,
        };

    /// <summary>Returns the icon of the one action of a bound key token ('E' is the main action, 'R' the second one, 'C' bracing and 'X' removing; 'Z' opening or closing is told from its words by <see cref="FromPrompt"/>).</summary>
    public static ActionIcon ForToken(char token, ActionIcon secondary)
        => token switch
        {
            'C' => ActionIcon.Brace,
            'X' => ActionIcon.Unbarricade,
            _ => secondary,
        };

    /// <summary>Guesses the icon from the words of a prompt, for the few places that cannot name the action. A prompt without a leading key that tells what is missing or in the way gives <see cref="ActionIcon.Blocked"/>.</summary>
    public static ActionIcon FromPrompt(string? prompt)
    {
        if (string.IsNullOrWhiteSpace(prompt))
        {
            return ActionIcon.Read;
        }

        bool keyed = KeyBindings.HasToken(prompt);
        string text = keyed ? prompt[3..] : prompt;
        if (!keyed && refusal.IsMatch(text))
        {
            return ActionIcon.Blocked;
        }

        foreach ((Regex pattern, ActionIcon icon) in rules)
        {
            if (pattern.IsMatch(text))
            {
                return icon;
            }
        }

        return keyed ? ActionIcon.Use : ActionIcon.Read;
    }

    private static Regex Words(string alternatives)
        => new($@"\b({alternatives})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
}
