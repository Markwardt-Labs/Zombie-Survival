namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Returns whether an awake zombie is too near for the local player to hide.</summary>
    public bool ZombieTooClose()
    {
        foreach (ZombieActor zombie in ZombiesInZone(Local.Zone))
        {
            if (zombie.Targetable && zombie.Position.DistanceTo(Local.Position) < Shelters.SafeDistance * SkillRules.HideDistance(Skills.Level(SkillKind.Stealth)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Called on the host when a zombie finds a hidden player, which throws them out of their hiding place.</summary>
    public void RevealPlayer(PlayerActor player)
    {
        if (player.IsLocal)
        {
            LeaveShelter();
            return;
        }

        player.SetHidden(false);
        RpcId(player.PeerId, nameof(RpcReveal));
    }

    private void LeaveShelter()
    {
        if (Local == null || !Local.IsHiding)
        {
            return;
        }

        Local.SetHidden(false);
        PlaySound("click", Local.Position, Local.Zone);
    }

    private void HideAway()
    {
        if (InputBlocked || Local.Busy || searching || ZombieTooClose())
        {
            return;
        }

        Local.SetHidden(true);
        PlaySound("door", Local.Position, Local.Zone, 0.5f);
    }

    private Interaction? ShelterInteraction(ZoneInfo zone)
    {
        string? name = null;
        bool inside = true;
        Vector2 position = Local.Position;
        if (zone.IsRoom)
        {
            foreach (PlacedProp prop in zone.Props)
            {
                if (!prop.Def.Shelter || zone.Containers.Any(c => c.PropIndex == prop.Index))
                {
                    continue;
                }

                Vector2 use = prop.UsePoint;
                if (Math.Abs(use.X - position.X) <= (prop.Def.Width / 2f) + 8f && Math.Abs(use.Y - position.Y) <= 16f)
                {
                    name = prop.Def.Name.ToLowerInvariant();
                    break;
                }
            }
        }
        else
        {
            inside = false;
            foreach (StreetProp prop in zone.StreetProps)
            {
                if (!Shelters.IsStreet(prop.Id))
                {
                    continue;
                }

                StreetPropDef def = StreetPropCatalog.Get(prop.Id);
                if (Math.Abs(prop.Position.X - position.X) <= (def.FootWidth / 2f) + 12f && Math.Abs(prop.Position.Y + 10f - position.Y) <= 22f)
                {
                    name = prop.Id.Replace('_', ' ');
                    break;
                }
            }
        }

        if (name == null)
        {
            return null;
        }

        if (ZombieTooClose())
        {
            return new Interaction { Prompt = "Zombies are too close to hide", Primary = static () => { } };
        }

        return new Interaction { Prompt = inside ? $"E  Hide in the {name}" : $"E  Hide behind the {name}", Primary = HideAway };
    }
}
