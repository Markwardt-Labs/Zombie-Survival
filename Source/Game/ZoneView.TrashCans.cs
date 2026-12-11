namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private static readonly float fallSeconds = 0.22f;

    private readonly Dictionary<int, (Sprite2D Sprite, StreetProp Prop, int Look)> canNodes = [];

    /// <summary>Returns whether the can that is a street prop is drawn lying down by this view.</summary>
    public bool CanLies(int propIndex)
        => canNodes.TryGetValue(propIndex, out (Sprite2D Sprite, StreetProp Prop, int Look) can) && can.Sprite.HasMeta(lyingMeta);

    private static readonly StringName lyingMeta = "can_lying";

    // The look is the one the standing can was painted in, so it lies down in its own paint.
    private void RegisterCan(int propIndex, StreetProp prop, Sprite2D sprite, int look, StreetChunk? chunk = null)
    {
        if (!TrashCanRules.CanTip(prop))
        {
            return;
        }

        canNodes[propIndex] = (sprite, prop, look);
        chunk?.Cans.Add(propIndex);
        // What the scenery stands in front of is shown to whoever comes near, as a container lost behind a car is.
        if (OcclusionRules.Buried(Zone.StreetProps, propIndex) && sprite.GetParent() is Node2D holder)
        {
            holder.SetMeta(tuckedMeta, true);
        }

        if (world.CanTipped(Zone.Id, propIndex))
        {
            LayCan(sprite, prop, look);
        }
    }

    /// <summary>Lays down every can of this view that is known to have been tipped out and still stands.</summary>
    public void RefreshCans()
    {
        foreach ((int index, (Sprite2D Sprite, StreetProp Prop, int Look) can) in canNodes)
        {
            if (!can.Sprite.HasMeta(lyingMeta) && world.CanTipped(Zone.Id, index))
            {
                LayCan(can.Sprite, can.Prop, can.Look);
            }
        }
    }

    private void UnregisterCans(IEnumerable<int> props)
    {
        foreach (int prop in props)
        {
            canNodes.Remove(prop);
        }
    }

    /// <summary>Knocks the can that is a street prop over: it keels round its foot and comes to lie in its rubbish.</summary>
    /// <param name="propIndex">The street prop.</param>
    /// <param name="watched">Whether somebody is there to see it fall.</param>
    public void TipCan(int propIndex, bool watched)
    {
        if (!canNodes.TryGetValue(propIndex, out (Sprite2D Sprite, StreetProp Prop, int Look) can) || can.Sprite.HasMeta(lyingMeta))
        {
            return;
        }

        if (!watched || !can.Sprite.IsInsideTree())
        {
            LayCan(can.Sprite, can.Prop, can.Look);
            return;
        }

        Sprite2D sprite = can.Sprite;
        sprite.SetMeta(lyingMeta, true);
        // The sprite turns about its foot, which its offset now carries instead of its position.
        sprite.Offset = sprite.Position;
        sprite.Position = Vector2.Zero;
        Tween fall = sprite.CreateTween();
        fall.TweenProperty(sprite, "rotation", TrashCanRules.FallsRight(can.Prop.Seed) ? 1.45f : -1.45f, fallSeconds).SetTrans(Tween.TransitionType.Quad).SetEase(Tween.EaseType.In);
        fall.TweenCallback(Callable.From(() =>
        {
            LayCan(sprite, can.Prop, can.Look);
            world.SpawnDust(Zone.Id, can.Prop.Position);
        }));
    }

    private void LayCan(Sprite2D sprite, StreetProp prop, int look)
    {
        bool right = TrashCanRules.FallsRight(prop.Seed);
        Texture2D texture = TrashCanArt.Get(look);
        sprite.Rotation = 0f;
        sprite.Offset = Vector2.Zero;
        sprite.Texture = texture;
        sprite.FlipH = right;
        sprite.Position = new Vector2(right ? TrashCanArt.Foot - texture.GetWidth() : -TrashCanArt.Foot, -texture.GetHeight());
        sprite.SetMeta(lyingMeta, true);
        Node holder = sprite.GetParent();
        if (holder.GetChild(0) is Sprite2D shadow && shadow != sprite)
        {
            shadow.Texture = ArtLibrary.Shadow(30);
        }

        // In a flooded tunnel the water was drawn to the width of the standing can.
        List<DrawLayer> water = holder.GetChildren().OfType<DrawLayer>().ToList();
        if (water.Count > 0 && WaterlineArt.Foot(texture, right) is { } foot)
        {
            water.ForEach(layer => layer.QueueFree());
            float shift = sprite.Position.X + (texture.GetWidth() / 2);
            holder.AddChild(new DrawLayer(layer => WaterlineArt.Draw(layer, foot.Left + shift, foot.Right + shift), 0));
        }
    }
}
