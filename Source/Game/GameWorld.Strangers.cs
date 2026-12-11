namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<(StrangerSpot Spot, double Until)> strangers = [];

    private readonly Dictionary<int, StrangerActor> strangerNodes = [];

    private int nextStrangerId = StrangerPlan.IdBase;

    private float strangerTimer;

    /// <summary>Returns the speaker of a stranger.</summary>
    public static DialogueSpeaker SpeakerOf(StrangerSpot spot)
        => new()
        {
            Id = spot.Id,
            Kind = DialogueKind.Stranger,
            Name = spot.Name,
            Trade = spot.Trade,
            Personality = spot.Personality,
            Tone = DialogueTones.Of(spot.Personality),
            Look = SurvivorLook.Decode(spot.LookCode),
        };

    /// <summary>A lone survivor or a scavenger party turns up in a street near a player and stays a while (host only). Only one group is out at a time.</summary>
    private bool LeaveStrangers(int street, Vector2 around)
    {
        if (strangers.Count > 0 || !StrangerPlan.CanCome(lighting.Cycle.Hour))
        {
            return false;
        }

        Vector2? lead = City.FindStreetPoint(spawnRandom, street, around, 240f, 520f);
        if (lead == null)
        {
            return false;
        }

        int size = StrangerPlan.PartySize(spawnRandom.Float(), ZombieGroup);
        List<StrangerSpot> spots = [];
        for (int i = 0; i < size; i++)
        {
            Vector2? point = i == 0 ? lead : City.FindStreetPoint(spawnRandom, street, lead.Value, 30f, 70f);
            if (point == null)
            {
                continue;
            }

            List<Vector2> taken = [.. spots.Select(s => s.Position)];
            if (trader != null && trader.Zone == street)
            {
                taken.Add(trader.Position);
            }

            Vector2 wanted = new(point.Value.X, CityMap.LaneY + (spots.Count % 2 * 8f));
            Vector2 stand = StandingRoom.Near(City.Zones[street], wanted, 7f, 600f, taken) ?? point.Value;
            spots.Add(StrangerPlan.Make(Seed, nextStrangerId, street, stand, size > 1));
            nextStrangerId = StrangerPlan.NextId(nextStrangerId);
            for (int guard = 0; guard < StrangerPlan.IdRange && Survivors.HasFallen(NpcKeys.Of(NpcKind.Stranger, nextStrangerId)); guard++)
            {
                nextStrangerId = StrangerPlan.NextId(nextStrangerId);
            }
        }

        if (spots.Count == 0)
        {
            return false;
        }

        AddStrangers(spots, PlayedSeconds + (StrangerPlan.StaySeconds * ProjectGoods.StayFactor(Campaign.HasProject(BaseProjects.MarketStall)) * SpecialistEffects.StayFactor(HasSpecialist(Specialist.Scout))));
        if (HasPeers)
        {
            Rpc(nameof(RpcStrangers), StrangerPlan.Encode(spots));
        }

        BroadcastSound(Campaign.HasProject(BaseProjects.RadioNetwork) ? "radioblip" : "murmur", street, lead.Value);
        return true;
    }

    private void AddStrangers(IEnumerable<StrangerSpot> spots, double until)
    {
        foreach (StrangerSpot spot in spots.Where(s => strangers.All(o => o.Spot.Id != s.Id)))
        {
            strangers.Add((spot, until));
        }

        strangerTimer = 0f;
    }

    private void RemoveStrangers(IEnumerable<int> ids)
    {
        HashSet<int> gone = [.. ids];
        strangers.RemoveAll(s => gone.Contains(s.Spot.Id));
        strangerTimer = 0f;
    }

    // The group moves on after a while (host decides, clients are told).
    private void TickStrangers()
    {
        List<int> gone = strangers.Where(s => s.Until <= PlayedSeconds).Select(s => s.Spot.Id).ToList();
        if (gone.Count == 0)
        {
            return;
        }

        RemoveStrangers(gone);
        if (HasPeers)
        {
            Rpc(nameof(RpcStrangersGone), gone.ToArray());
        }
    }

    // Keeps the figures of the strangers in the street the local player is in.
    private void UpdateStrangers(float dt)
    {
        strangerTimer -= dt;
        if (strangerTimer > 0f)
        {
            return;
        }

        strangerTimer = 0.5f;
        foreach (int id in strangerNodes.Keys.ToList())
        {
            if (strangers.All(s => s.Spot.Id != id) || strangerNodes[id].Spot.Zone != Local.Zone)
            {
                strangerNodes.Remove(id, out StrangerActor? gone);
                if (gone != null && gone.Spot.Zone == Local.Zone && !gone.Dead)
                {
                    Depart(gone.Spot.Zone, SurvivorLook.Decode(gone.Spot.LookCode), gone.FigureSpot);
                }

                gone?.QueueFree();
                RemoveBelonging(strangerBelongings, id);
            }
        }

        foreach ((StrangerSpot spot, _) in strangers.Where(s => s.Spot.Zone == Local.Zone && !strangerNodes.ContainsKey(s.Spot.Id)))
        {
            StrangerActor actor = new(this, spot);
            strangerNodes[spot.Id] = actor;
            EntityParent(spot.Zone).AddChild(actor);
            strangerBelongings[spot.Id] = ShowBelonging(StoryOf(spot.Id, spot.Trade), spot.Id, spot.Zone, spot.Position);
        }
    }

    private Interaction? StrangerInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (StrangerActor actor in strangerNodes.Values.Where(a => a.Spot.Zone == zone.Id))
        {
            Vector2 spot = actor.FigureSpot;
            if (!NpcDead(NpcKeys.Of(NpcKind.Stranger, actor.Spot.Id)) && Math.Abs(spot.X - position.X) <= 34f && Math.Abs(spot.Y - position.Y) <= 24f)
            {
                StrangerActor figure = actor;
                return new Interaction { Prompt = $"E  Talk to {actor.Spot.Name}", Primary = () => StartTalk(SpeakerOf(figure.Spot), spot, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(spot) };
            }
        }

        return null;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStrangers(string json)
    {
        if (built && !IsHost)
        {
            AddStrangers(StrangerPlan.Decode(json, City.Zones.Count), double.MaxValue);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcStrangersGone(int[] ids)
    {
        if (built && !IsHost)
        {
            RemoveStrangers(ids);
        }
    }
}
