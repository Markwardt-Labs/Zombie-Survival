namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    // The small things on a base prop that follow the world: the produce crate that fills by the garden, the flies and the green tint of food that has turned.
    private void AddBaseExtras(BaseDressed item, Node2D holder)
    {
        BaseSpot spot = item.Spot;
        BasePropInfo info = spot.Info;
        if (spot.Prop is BaseProp.Planters or BaseProp.PotatoBed or BaseProp.FarmField)
        {
            item.Crate = new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.YieldCrate(0)), Centered = false, Position = new Vector2((info.Width / 2f) - 24f, -13f) };
            holder.AddChild(item.Crate);
        }

        if (spot.Prop is BaseProp.Stash or BaseProp.ColdLarder)
        {
            int seed = (int)(spot.Foot.X + (spot.Foot.Y * 5f)) + 17;
            item.Flies = new BasePropFx(BaseFx.Flies, seed) { Position = new Vector2(0f, -(info.Height * 0.6f)), Active = false };
            holder.AddChild(item.Flies);
        }
    }

    private void UpdateBaseExtras(BaseDressed item, int stage)
    {
        if (item.Crate != null)
        {
            int fill = BaseCrewRules.YieldFill(world.BaseHour);
            if (fill != item.Fill)
            {
                item.Fill = fill;
                item.Crate.Texture = BaseDetailArt.Texture(BaseDetailArt.YieldCrate(fill));
            }

            if (BaseStages.HarvestPop(item.Previous, stage))
            {
                item.Previous = stage;
                PopHarvest(item);
            }
        }

        if (item.Flies != null)
        {
            int spoil = world.BaseSpoilOf(item.Spot.Prop);
            item.Flies.Active = spoil >= 2;
            item.Sprite.Modulate = spoil >= 3 ? new Color(0.78f, 0.95f, 0.62f) : Colors.White;
        }
    }

    // A few pieces of produce fly from the beds into the crate beside them when the morning harvest comes, only where the player can see it.
    private void PopHarvest(BaseDressed item)
    {
        if (world.Local.Zone != Zone.Id || item.Crate == null)
        {
            return;
        }

        BasePropInfo info = item.Spot.Info;
        Node2D holder = item.Sprite.GetParent<Node2D>();
        Vector2 crate = item.Crate.Position + new Vector2(9f, 2f);
        SeededRandom random = SeededRandom.From(world.Seed, 8841, (int)item.Spot.Foot.X);
        for (int i = 0; i < 4; i++)
        {
            Sprite2D produce = new() { Texture = BaseDetailArt.Texture(BaseDetailArt.Produce(i + random.Int(0, 3))), Centered = true, ZIndex = 4 };
            Vector2 from = new(random.Range(-(info.Width / 2f) + 8f, (info.Width / 2f) - 8f), -14f);
            produce.Position = from;
            holder.AddChild(produce);
            float lift = 14f + random.Range(0f, 10f);
            Tween tween = produce.CreateTween();
            tween.TweenInterval(i * 0.18);
            tween.TweenMethod(Callable.From<float>(t => produce.Position = new Vector2(Mathf.Lerp(from.X, crate.X, t), Mathf.Lerp(from.Y, crate.Y, t) - (MathF.Sin(t * MathF.PI) * lift))), 0f, 1f, 0.8);
            tween.TweenCallback(Callable.From(produce.QueueFree));
        }
    }

    // The handcar of the Handcar Line waits on the rails at the stations of the subway and the boat of the Boatyard is moored at the junctions of the large sewers, only once they are built.
    private void AddMoorings()
    {
        foreach (RouteNode node in world.City.Nodes.Where(n => n.Zone == Zone.Id))
        {
            RideKind? ride = node.Kind switch
            {
                RouteNodeKind.Station when world.Campaign.HasProject(BaseProjects.Handcar) => RideKind.Handcar,
                RouteNodeKind.Junction when Zone.Access == AccessType.LargeSewer && world.Campaign.HasProject(BaseProjects.Boatyard) => RideKind.Boat,
                _ => null,
            };
            if (ride is not { } kind)
            {
                continue;
            }

            Texture2D texture = TransportArt.Of(kind);
            float y = Zone.Kind == ZoneKind.Tunnel ? Zone.Floor.Position.Y + 48f : CityMap.BaseY + 48f;
            Node2D holder = new() { Position = new Vector2(MathF.Round(Math.Max(70f, node.X - 78f)), MathF.Round(y)) };
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, texture.GetWidth() - 8)), ZIndex = -1, Position = new Vector2(0f, -2f) });
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2f), -texture.GetHeight() + 1f) });
            Entities.AddChild(holder);
            baseDressNodes.Add(holder);
        }
    }
}
