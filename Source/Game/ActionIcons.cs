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
        (Words("hide"), ActionIcon.Hide),
        (Words("come out|leave the (grounds|sewer)|go outside|go out|go back"), ActionIcon.Leave),
        (Words("climb the ladder|ladder|go down to the street"), ActionIcon.Ladder),
        (Words("climb up|climb to|up to the|climb out|climb the stairs|stairs up"), ActionIcon.ClimbUp),
        (Words("climb down|go down|stairs down"), ActionIcon.ClimbDown),
        (Words("contract"), ActionIcon.Contract),
        (Words("board|ride|boat"), ActionIcon.Ride),
        (Words("enter|go through|take the alley|cross into"), ActionIcon.Enter),
        (Words("search|ransack|rummage|loot|inspect the"), ActionIcon.Search),
        (Words("pick up|take|grab"), ActionIcon.PickUp),
        (Words("talk"), ActionIcon.Talk),
        (Words("recruit"), ActionIcon.Recruit),
        (Words("trade"), ActionIcon.Trade),
        (Words("workbench|craft"), ActionIcon.Craft),
        (Words("build|plan upgrades"), ActionIcon.Build),
        (Words("rest|sleep|sit|get up|bed"), ActionIcon.Rest),
        (Words("read"), ActionIcon.Read),
        (Words("fire|campfire|fuel"), ActionIcon.Fire),
        (Words("feed|dog|stray|wags|pet"), ActionIcon.Pet),
        (Words("fish"), ActionIcon.Fish),
        (Words("tune|radio"), ActionIcon.Radio),
        (Words("trap"), ActionIcon.Trap),
        (Words("snare|forage|plant|berries|herbs|pick"), ActionIcon.Forage),
        (Words("collect|rain water|water"), ActionIcon.Collect),
        (Words("dress|bandage"), ActionIcon.Heal),
        (Words("eat|meal"), ActionIcon.Eat),
        (Words("give|offer|hand over|hold out|leave a"), ActionIcon.Give),
        (Words("survey|map|outpost"), ActionIcon.Map),
        (Words("switch|lever|breaker|throw|use"), ActionIcon.Switch),
        (Words("look|examine|inspect"), ActionIcon.Inspect),
    ];

    private static readonly Regex refusal = Words("too close|clear (it|the building) first|cannot|can't|needed|needs|rusted|blocked|waits for|locked|dead|hungry stray");

    /// <summary>Returns the icon of a gate from what it is, the kind of zone it leads out of and the edge it is on.</summary>
    public static ActionIcon ForGate(GateKind kind, ZoneKind zone, GateSide side)
        => kind switch
        {
            GateKind.FrontDoor or GateKind.HouseDoor => zone == ZoneKind.Room ? ActionIcon.Leave : ActionIcon.Enter,
            GateKind.BackDoor => zone == ZoneKind.Room ? ActionIcon.Leave : ActionIcon.Enter,
            GateKind.ManorGate => zone == ZoneKind.Yard ? ActionIcon.Leave : ActionIcon.Enter,
            GateKind.Alley or GateKind.RubbleEdge => ActionIcon.Enter,
            GateKind.StairsUp => ActionIcon.ClimbUp,
            GateKind.StairsDown => ActionIcon.ClimbDown,
            GateKind.RoofLadder => ActionIcon.Ladder,
            GateKind.SubwayEntrance => zone == ZoneKind.Tunnel ? ActionIcon.ClimbUp : ActionIcon.ClimbDown,
            GateKind.StationStairs => zone == ZoneKind.Tunnel ? ActionIcon.ClimbUp : ActionIcon.ClimbDown,
            GateKind.Manhole => ActionIcon.Ladder,
            GateKind.LargeSewer => ActionIcon.Ride,
            GateKind.Catacomb => zone == ZoneKind.Street && side == GateSide.North ? ActionIcon.ClimbDown : ActionIcon.ClimbUp,
            _ => ActionIcon.Enter,
        };

    /// <summary>Returns the icon of a manor furnishing.</summary>
    public static ActionIcon ForSpecial(ManorSpecial special)
        => special switch
        {
            ManorSpecial.Stash => ActionIcon.Open,
            ManorSpecial.Ledger => ActionIcon.Build,
            ManorSpecial.Bed => ActionIcon.Rest,
            ManorSpecial.Workbench => ActionIcon.Repair,
            ManorSpecial.Kitchen => ActionIcon.Eat,
            _ => ActionIcon.Switch,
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
            return ActionIcon.Inspect;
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

        return keyed ? ActionIcon.Switch : ActionIcon.Inspect;
    }

    private static Regex Words(string alternatives)
        => new($@"\b({alternatives})\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Compiled);
}
