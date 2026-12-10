namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    private static readonly Color workColor = new(0.6f, 0.95f, 0.6f);

    internal Control BuildPeople()
    {
        SurvivorRoster roster = world.Survivors;
        VBoxContainer box = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(480), 0) };
        box.AddThemeConstantOverride("separation", 4);
        bool baseSet = world.Campaign.Base >= 0;
        if (roster.Count == 0)
        {
            box.AddChild(new FocusPane(MenuTheme.EmptyState("people", "Nobody has joined you yet.")));
        }

        if (roster.RegularCount > 0)
        {
            box.AddChild(UiKit.Label(PeopleText.SurvivorsHeader(roster.RegularCount, roster.Capacity, baseSet), 13, baseSet && roster.IsFull ? UiKit.Accent : UiKit.Text));
            if (baseSet)
            {
                box.AddChild(UiKit.Label($"Room for {SurvivorRoster.BaseCapacity}, {SurvivorRoster.FoodCapacity} more with the Food source connected and one more per outpost.", 10, UiKit.Muted));
            }

            box.AddChild(UiKit.Label($"Party: click a role button to reach Party. Up to {PartyRules.MaxMembers} survivors travel with you and fight; {KeyBindings.Label(GameInput.Party)} holds or releases them.", 10, UiKit.Muted));
            ScrollContainer scroll = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(480), Math.Min((roster.RegularCount * 38) + 6, 110)), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
            VBoxContainer rows = new() { CustomMinimumSize = new Vector2(MenuMetrics.Fit(462), 0), SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
            rows.AddThemeConstantOverride("separation", 4);
            scroll.AddChild(rows);
            foreach (SurvivorMember member in roster.Members.Where(m => m.Specialist == null))
            {
                rows.AddChild(PersonRow(roster, member));
            }

            box.AddChild(scroll);
        }

        if (roster.SpecialistCount > 0)
        {
            box.AddChild(new HSeparator());
            box.AddChild(UiKit.Label(PeopleText.SpecialistsHeader(roster.SpecialistCount), 13, UiKit.Text));
            foreach (SurvivorMember member in roster.Specialists)
            {
                box.AddChild(SpecialistRow(member));
            }
        }

        if (roster.RegularCount > 0)
        {
            box.AddChild(new HSeparator());
            foreach (SurvivorRole role in new[] { SurvivorRole.Farmer, SurvivorRole.Crafter, SurvivorRole.Engineer, SurvivorRole.Medic })
            {
                string? blocker = roster.RoleBlocker(role);
                if (blocker != null && PeopleText.RoleSource(role) is { } source && world.SourceKnown(source))
                {
                    box.AddChild(UiKit.Label($"{role} locked: {blocker}", 10, UiKit.Muted));
                }
            }

            string effects = PeopleText.Effects(roster.GuardStrength, roster.CraftSpeed, roster.EngineerLevel, roster.FarmYield, roster.MedicHealing, SurvivorRoster.FarmInterval);
            if (effects.Length > 0)
            {
                box.AddChild(UiKit.Label(effects, 10, UiKit.Muted));
            }
        }

        if (world.LoyaltyText() is { } loyalty)
        {
            box.AddChild(UiKit.Label(loyalty, 10, UiKit.Muted));
        }

        return box;
    }

    private Control SpecialistRow(SurvivorMember member)
    {
        Specialist kind = member.Specialist!.Value;
        HBoxContainer line = new();
        line.AddThemeConstantOverride("separation", 6);
        Label name = UiKit.Label($"{member.Name}  ({SpecialistCatalog.Noun(kind)})", 13, workColor);
        name.CustomMinimumSize = new Vector2(UiText.ButtonWidth(150), 0);
        name.MouseFilter = Control.MouseFilterEnum.Pass;
        name.TooltipText = $"{member.Personality}{(member.Missed > 0 ? $"\nMissed {member.Missed} meals" : string.Empty)}";
        line.AddChild(name);
        Label job = UiKit.Label(SpecialistCatalog.Job(kind), 10, UiKit.Muted);
        job.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        job.CustomMinimumSize = new Vector2(UiText.ButtonWidth(230), 0);
        job.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        line.AddChild(job);
        line.AddChild(UiKit.Label(AilmentRules.Word(member.Missed, member.Sick), 11, UiKit.Danger));
        line.AddChild(UiKit.Button("Dismiss", () => world.DismissSurvivor(member.Id), 64, 22));
        return line;
    }

    private Control PersonRow(SurvivorRoster roster, SurvivorMember member)
    {
        bool working = roster.IsWorking(member);
        HBoxContainer line = new();
        line.AddThemeConstantOverride("separation", 6);
        Label name = UiKit.Label($"{member.Name}  ({member.Trade})", 13, working ? workColor : UiKit.Text);
        name.CustomMinimumSize = new Vector2(UiText.ButtonWidth(150), 0);
        name.MouseFilter = Control.MouseFilterEnum.Pass;
        name.TooltipText = $"{member.Personality}\n{SurvivorNames.Skill(member.Trade)}{(member.Missed > 0 ? $"\nMissed {member.Missed} meals" : string.Empty)}";
        line.AddChild(name);
        string roleText = member.Role == SurvivorRole.Idle ? "Idle" : member.Role == SurvivorRole.Party ? (member.Leader == world.Local.DisplayName ? "Party" : $"Party ({member.Leader})") : working ? member.Role.ToString() : $"{member.Role} (stopped)";
        if (working && SurvivorRoster.Matches(member.Trade, member.Role))
        {
            roleText += " x2";
        }

        Button role = UiKit.Button(roleText, () => world.SetSurvivorRole(member.Id, roster.NextRole(member, world.Local.DisplayName)), 116, 22);
        role.TooltipText = $"Click to change role. Party members travel with you, fight and follow through gates ({KeyBindings.Label(GameInput.Party)} holds or releases them)";
        line.AddChild(role);
        if (member.Role == SurvivorRole.Outpost)
        {
            string post = world.Campaign.Outposts.Contains(member.Outpost) ? world.OutpostName(member.Outpost) : "none";
            Button target = UiKit.Button(post, () => world.SetSurvivorRole(member.Id, SurvivorRole.Outpost, roster.NextOutpost(member)), 110, 22);
            target.TooltipText = "Click to guard another outpost";
            line.AddChild(target);
        }
        else
        {
            Label status = UiKit.Label(AilmentRules.Word(member.Missed, member.Sick), 11, UiKit.Danger);
            status.CustomMinimumSize = new Vector2(UiText.ButtonWidth(110), 0);
            line.AddChild(status);
        }

        Control spacer = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        line.AddChild(spacer);
        line.AddChild(UiKit.Button("Dismiss", () => world.DismissSurvivor(member.Id), 64, 22));
        return line;
    }
}
