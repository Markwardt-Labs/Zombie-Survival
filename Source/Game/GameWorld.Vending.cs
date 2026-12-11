namespace Markwardt.ZombieSurvival;

public sealed partial class GameWorld
{
    // Breaking the front of a machine open takes work with whatever pries, which peers see through the work byte.
    private void BeginSmash(ZoneInfo zone, ContainerInfo container)
    {
        float seconds = VendingRules.SmashSeconds * Campaign.SearchMultiplier * SearchTimeFactor;
        // Bare hands are the figure's own: only a crowbar is drawn as a tool.
        CrewTool tool = Local.Bag.CountOf("crowbar") > 0 ? CrewTool.Crowbar : CrewTool.None;
        Local.FaceRight(container.UsePoint.X >= Local.Position.X);
        BeginHold(() => FinishSmash(zone, container), seconds, tool, SoundPicks.Open(ContainerKind.Vending));
        // A machine stands taller than a person, so they work at it on their feet instead of kneeling.
        searchContainer = container;
        searchStance = SearchStance.Reach;
    }

    private void FinishSmash(ZoneInfo zone, ContainerInfo container)
    {
        if (IsSearched(zone.Id, container.Id))
        {
            return;
        }

        GrantXp(SkillKind.Scavenging, SkillRules.SearchXp);
        if (IsHost)
        {
            HostSearch(Local.PeerId, zone.Id, container.Id);
        }
        else
        {
            RpcId(1, nameof(RpcSearch), zone.Id, container.Id);
        }
    }

    // Everyone near hears the glass of a machine that was just opened (host only).
    private void HostBreakMachine(ZoneInfo zone, ContainerInfo container)
    {
        if (VendingRules.IsMachine(VendingRules.PropIdOf(zone, container)))
        {
            BroadcastSound(VendingRules.Sound, zone.Id, container.UsePoint);
        }
    }
}
