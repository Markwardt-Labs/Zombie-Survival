namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly Dictionary<string, Texture2D> goodTextures = [];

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

        if (BaseStages.YieldItem(spot.Prop) is { } good)
        {
            // What the project makes waits beside it: more of it the more the storage holds.
            float foot = info.Stand == BaseStand.Wall ? -info.Hang : 0f;
            for (int i = 0; i < 3; i++)
            {
                Sprite2D piece = new() { Texture = GoodTexture(good), Centered = false, Visible = false, ZIndex = 1, Position = new Vector2((info.Width / 2f) - 12f - (i % 2 * 9f), foot - 12f - (i / 2 * 9f)) };
                holder.AddChild(piece);
                item.Goods.Add(piece);
            }

            ShowGoods(item, good);
        }

        if (spot.Prop is BaseProp.TallyWall or BaseProp.PinBoard)
        {
            item.Chalk = new BaseChalkNode(spot.Prop, (int)spot.Foot.X) { Position = new Vector2(-info.Width / 2f, -info.Height - info.Hang + 1) };
            holder.AddChild(item.Chalk);
            item.Chalk.Show(world.TallyDayMarks, world.TallyKillMarks, world.PinnedNotes);
        }

        if (spot.Prop == BaseProp.MedalCase)
        {
            item.Medals = new MedalCaseNode { Position = new Vector2(-info.Width / 2f, -info.Height - info.Hang + 1) };
            holder.AddChild(item.Medals);
            item.Medals.Show(world.Achievements);
        }

        if (spot.Prop == BaseProp.Stash)
        {
            item.Lid = new Sprite2D { Texture = BaseDetailArt.Texture(BaseDetailArt.Lid()), Centered = false, Visible = false, ZIndex = 1 };
            holder.AddChild(item.Lid);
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
        item.Chalk?.Show(world.TallyDayMarks, world.TallyKillMarks, world.PinnedNotes);
        item.Medals?.Show(world.Achievements);
        if (item.Goods.Count > 0 && BaseStages.YieldItem(item.Spot.Prop) is { } good)
        {
            ShowGoods(item, good);
        }

        if (item.Crate != null)
        {
            int fill = BaseCrewRules.YieldFill(world.BaseHour);
            if (fill != item.Fill)
            {
                item.Fill = fill;
                item.Crate.Texture = BaseDetailArt.Texture(BaseDetailArt.YieldCrate(fill));
            }

            if (BaseStages.HarvestPop(item.Previous % BaseStages.CropStages, stage % BaseStages.CropStages))
            {
                item.Previous = stage;
                PopHarvest(item);
            }
        }

        if (item.Lid != null)
        {
            int total = world.StashTotal;
            if (item.Total >= 0 && total > item.Total && world.Local.Zone == Zone.Id)
            {
                OpenStashLid(item, stage);
            }

            item.Total = total;
        }

        if (item.Flies != null)
        {
            int spoil = world.BaseSpoilOf(item.Spot.Prop);
            item.Flies.Active = spoil >= 2;
            item.Sprite.Modulate = spoil >= 3 ? new Color(0.78f, 0.95f, 0.62f) : Colors.White;
        }
    }

    private static Texture2D GoodTexture(string good)
    {
        if (!goodTextures.TryGetValue(good, out Texture2D? texture))
        {
            texture = DeliverableArt.Small(good).ToTexture();
            goodTextures[good] = texture;
        }

        return texture;
    }

    private void ShowGoods(BaseDressed item, string good)
    {
        int pieces = BaseStages.YieldPieces(world.Manor.Stash.GetValueOrDefault(good));
        for (int i = 0; i < item.Goods.Count; i++)
        {
            item.Goods[i].Visible = i < pieces;
        }
    }

    // The lid of the top crate of the stash lifts and a parcel or two drop in when stock goes into it, only where the player can see it.
    private void OpenStashLid(BaseDressed item, int stage)
    {
        if (item.Lid == null || item.Lid.Visible)
        {
            return;
        }

        BasePropInfo info = item.Spot.Info;
        Node2D holder = item.Sprite.GetParent<Node2D>();
        bool bare = stage == 0;
        float left = (-info.Width / 2f) + (bare ? 8f : 2f);
        float top = -14f - (item.Spot.SortY - item.Spot.Foot.Y);
        item.Lid.Visible = true;
        item.Lid.Position = new Vector2(left, top - 3f);
        item.Lid.Rotation = 0f;
        Tween lid = item.Lid.CreateTween();
        lid.TweenProperty(item.Lid, "rotation", -1.0, 0.16);
        lid.TweenInterval(0.5);
        lid.TweenProperty(item.Lid, "rotation", 0.0, 0.2);
        lid.TweenCallback(Callable.From(() => item.Lid.Visible = false));
        SeededRandom random = SeededRandom.From(world.Seed, 8851, (int)item.Spot.Foot.X + item.Total);
        for (int i = 0; i < 2; i++)
        {
            Sprite2D parcel = new() { Texture = BaseDetailArt.Texture(BaseDetailArt.Parcel(random.Int(0, 3))), Centered = true, ZIndex = 4 };
            Vector2 from = new(left + (bare ? 30f : 26f) + (i * 5f), top - 20f);
            Vector2 to = new(left + 8f + (i * 3f), top - 2f);
            parcel.Position = from;
            holder.AddChild(parcel);
            Tween drop = parcel.CreateTween();
            drop.TweenInterval(0.12 + (i * 0.16));
            drop.TweenMethod(Callable.From<float>(t => parcel.Position = new Vector2(Mathf.Lerp(from.X, to.X, t), Mathf.Lerp(from.Y, to.Y, t) - (MathF.Sin(t * MathF.PI) * 9f))), 0f, 1f, 0.45);
            drop.TweenCallback(Callable.From(parcel.QueueFree));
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

            Texture2D texture = TransportArt.Of(kind, RideLookRules.For(kind, 1 + node.Zone, world.DayNumber, false, false, 0));
            float y = Zone.Kind == ZoneKind.Tunnel ? Zone.Floor.Position.Y + 48f : CityMap.BaseY + 48f;
            Node2D holder = new() { Position = new Vector2(MathF.Round(Math.Max(70f, node.X - 78f)), MathF.Round(y)) };
            holder.AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(Math.Max(10, texture.GetWidth() - 8)), ZIndex = -1, Position = new Vector2(0f, -2f) });
            holder.AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2f), -texture.GetHeight() + 1f) });
            // The gear lies on the far side from the node, where a ridden one does not cover it.
            Texture2D gear = TransportArt.Mooring(kind).ToTexture();
            holder.AddChild(new Sprite2D { Texture = gear, Centered = false, FlipH = true, Position = new Vector2(-(texture.GetWidth() / 2f) - gear.GetWidth() + 2f, -15f) });
            Entities.AddChild(holder);
            baseDressNodes.Add(holder);
        }
    }
}
