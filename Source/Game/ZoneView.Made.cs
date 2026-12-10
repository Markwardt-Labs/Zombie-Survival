namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private Node2D? made;

    private Vector2 madeTop;

    private string? spare;

    /// <summary>Gets whether a made item lies on a station of this view now, for automated runs.</summary>
    public bool MadeLaid => made != null && IsInstanceValid(made) && made.GetChildCount() > 1;

    /// <summary>Shows the work of making an item at the station of a project in this zone: steam or sparks while the maker works, then the item lying on the station for a few seconds. Does nothing when the station is not in this zone; one piece lies out at a time.</summary>
    public void ShowMade(string project, string itemId, CrewTool tool)
    {
        BaseDressed? station = baseDressed.FirstOrDefault(d => d.Spot.Project == project);
        if (station == null)
        {
            return;
        }

        if (made != null && IsInstanceValid(made))
        {
            made.QueueFree();
        }

        BasePropInfo info = station.Spot.Info;
        Node2D piece = new() { Position = station.Sprite.GetParent<Node2D>().Position };
        made = piece;
        spare = null;
        Entities.AddChild(piece);
        (float x, float y) = CraftWork.LaidAt(info.Width, info.Height);
        Vector2 top = new(-info.Width / 2f + x, -info.Height + y - (station.Spot.SortY - station.Spot.Foot.Y));
        int seed = (int)(station.Spot.Foot.X + station.Spot.Foot.Y);
        madeTop = top;
        BasePropFx fx = new(CraftWork.Steams(tool) ? BaseFx.Steam : BaseFx.Sparks, seed) { Position = top };
        piece.AddChild(fx);
        Tween tween = piece.CreateTween();
        tween.TweenCallback(Callable.From(() => fx.Burst())).SetDelay(0.3);
        tween.TweenCallback(Callable.From(() => fx.Burst())).SetDelay(0.3);
        tween.TweenCallback(Callable.From(() =>
        {
            fx.Active = false;
            Texture2D icon = ArtLibrary.ItemIcon(itemId);
            piece.AddChild(new Sprite2D { Texture = icon, Position = top + new Vector2(0f, -icon.GetHeight() / 2f), ZIndex = 1 });
        })).SetDelay(CraftWork.WorkSeconds - 0.6);
        tween.TweenInterval(CraftWork.LaidSeconds);
        tween.TweenCallback(Callable.From(piece.QueueFree));
    }

    /// <summary>Gets the material left over beside the made item now, or null, for automated runs.</summary>
    public string? SpareLaid => made != null && IsInstanceValid(made) ? spare : null;

    /// <summary>Lays a material the maker managed to keep beside the item just made, a little smaller than the item. Does nothing when nothing was made at a station here.</summary>
    public void ShowSpare(string itemId)
    {
        if (made == null || !IsInstanceValid(made))
        {
            return;
        }

        Node2D piece = made;
        Vector2 top = madeTop;
        spare = itemId;
        Tween tween = piece.CreateTween();
        tween.TweenInterval(CraftWork.WorkSeconds - 0.4);
        tween.TweenCallback(Callable.From(() =>
        {
            Texture2D icon = ArtLibrary.ItemIcon(itemId);
            piece.AddChild(new Sprite2D { Texture = icon, Position = top + new Vector2(13f, -icon.GetHeight() * 0.35f), Scale = new Vector2(0.7f, 0.7f), ZIndex = 1 });
        }));
    }
}
