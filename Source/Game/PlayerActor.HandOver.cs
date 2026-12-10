namespace Markwardt.ZombieSurvival;

public sealed partial class PlayerActor
{
    /// <summary>The seconds one thing takes to be handed over or taken.</summary>
    public static readonly float HandOverSeconds = 0.8f;

    private static readonly int mostHandOvers = 3;

    private readonly Queue<(string Item, bool Receive)> handOvers = new();

    private (string Item, bool Receive)? handing;

    private float handClock;

    private Sprite2D? goods;

    private Texture2D[]? handPose;

    /// <summary>Gets the item now being handed over or taken, or null.</summary>
    public string? HandItem => handing?.Item;

    /// <summary>Holds a thing out to somebody, or takes it from them: the arm reaches out with it in the hand. The other peers see the same. Several follow one another.</summary>
    public void HandOver(string item, bool receive = false)
    {
        ShowHandOver(item, receive);
        if (IsLocal)
        {
            world.ShareHandOver(item, receive);
        }
    }

    /// <summary>Plays <see cref="HandOver"/> without telling the other peers, for one that came from the player's own machine.</summary>
    public void ShowHandOver(string item, bool receive)
    {
        if (!Dead && !IsHiding && ItemCatalog.Exists(item) && handOvers.Count < mostHandOvers)
        {
            handOvers.Enqueue((item, receive));
            PrepareGestures();
        }
    }

    private void UpdateHandOver(float dt)
    {
        if (handing == null)
        {
            if (!handOvers.TryDequeue(out (string Item, bool Receive) next))
            {
                return;
            }

            handing = next;
            handClock = 0f;
        }

        handClock += dt;
        (string item, bool receive) = handing.Value;
        if (handClock >= HandOverSeconds || Dead || IsHiding)
        {
            handing = null;
            if (goods != null)
            {
                goods.Visible = false;
            }

            if (!Sitting)
            {
                sprite.SetPose(null);
            }

            return;
        }

        (int reach, bool held) = HandOverRules.At(handClock / HandOverSeconds, receive);
        if (goods == null)
        {
            goods = new Sprite2D { ZIndex = 1 };
            AddChild(goods);
        }

        goods.Visible = false;
        if (sprite.Clip != AnimClip.Idle || GestureArt.Frames(ShownLook, WeaponStyle.None, 0, FigureSwing.None) is not { } frames)
        {
            return;
        }

        if (!Sitting)
        {
            if (handPose == null || handPose[0] != frames.Frames[reach])
            {
                handPose = [frames.Frames[reach]];
            }

            sprite.SetPose(handPose);
        }

        goods.Visible = held;
        goods.Texture = ArtLibrary.Goods(item);
        Vector2 hand = frames.Hands[reach];
        goods.Position = new Vector2(MathF.Round((hand.X + 2f) * (sprite.FacingRight ? 1f : -1f)), MathF.Round((Sitting ? -22f : hand.Y) - 2f));
    }
}
