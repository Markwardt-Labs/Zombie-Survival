namespace Markwardt.ZombieSurvival;

/// <summary>What stands beside a survivor for their request, wherever they are posted: a candle that burns down, the wanted thing chalked on a card by an empty crate and the sick on a pallet; once it is met, the filled crate.</summary>
public sealed class RequestDisplay
{
    private readonly GameWorld world;

    private readonly Node2D host;

    private readonly int member;

    private readonly List<Sprite2D> pieces = [];

    private float check;

    private float side;

    private Sprite2D? candle;

    private PointLight2D? candleLight;

    /// <summary>Creates the display of a survivor; its pieces are added as children of the host node, around its origin.</summary>
    public RequestDisplay(GameWorld world, Node2D host, int member)
    {
        this.world = world;
        this.host = host;
        this.member = member;
    }

    /// <summary>Gets the stage of the candle burnt for an open request, or minus one with none.</summary>
    public int CandleShown { get; private set; } = -1;

    /// <summary>Gets whether the sick person of a medicine request lies beside the survivor.</summary>
    public bool SickShown { get; private set; }

    /// <summary>Gets what stands beside the survivor for their request.</summary>
    public string DeliverableShown { get; private set; } = string.Empty;

    /// <summary>Returns what should stand beside a survivor with a request open, or after the last one was met.</summary>
    public static string Key(SurvivorRequest? request, string? brought)
        => request != null ? RequestRules.Delivery(request) is { } wanted ? $"want:{wanted.Item}:{wanted.Count}" : $"task:{request.Kind}"
            : brought == null ? string.Empty
            : brought.Length > 0 ? $"full:{brought}" : "done";

    /// <summary>Returns the side the wanted things of a survivor stand on, -1 or 1: their own, unless somebody else stands there and the other side is free, so nobody is drawn standing in a neighbor's crate.</summary>
    public static float Side(int member, Vector2 at, IReadOnlyList<Vector2> others)
    {
        float own = member % 2 == 0 ? 1f : -1f;
        bool Taken(float way)
            => others.Any(o => (o.X - at.X) * way > 4f && (o.X - at.X) * way < 36f && Math.Abs(o.Y - at.Y) < 16f);

        return Taken(own) && !Taken(-own) ? -own : own;
    }

    /// <summary>Brings the pieces up to date with the request, a few times a second. Every machine counts the same time down.</summary>
    public void Update(float dt)
    {
        check -= dt;
        if (check > 0f)
        {
            return;
        }

        check = 0.4f;
        SurvivorRequest? request = world.Requests.Active.FirstOrDefault(r => r.Member == member);
        string? brought = world.Requests.Delivered(member);
        float way = Side(member, host.Position, Neighbors());
        UpdateCandle(request, way);
        string key = Key(request, brought);
        if (key == DeliverableShown && way == side)
        {
            return;
        }

        side = way;

        DeliverableShown = key;
        foreach (Sprite2D piece in pieces)
        {
            piece.QueueFree();
        }

        pieces.Clear();
        float x = way * 20f;
        SickShown = request?.Kind == RequestKind.Medicine;
        if (SickShown)
        {
            Stand(AmountArt.SickPallet(), -x * 2.1f, 7f);
        }

        if (request != null)
        {
            if (RequestRules.Delivery(request) is { } wanted)
            {
                Stand(DeliverableArt.WantCard(wanted.Item, wanted.Count), x, 0f);
                Stand(DeliverableArt.WaitingCrate(), x * 1.15f, 8f);
            }
            else
            {
                Stand(DeliverableArt.TaskSlate(request.Kind), x, 4f);
            }
        }
        else if (!string.IsNullOrEmpty(brought))
        {
            Stand(DeliverableArt.FilledCrate(brought), x, 7f);
        }
        else if (brought != null)
        {
            Stand(DeliverableArt.DoneSlate(), x, 4f);
        }
    }

    /// <summary>Puts the pieces out of sight, as for a survivor who fell, or brings them back.</summary>
    public void Hide(bool hidden)
    {
        if (candle != null && hidden)
        {
            candle.Visible = false;
            candleLight!.Enabled = false;
        }

        foreach (Sprite2D piece in pieces)
        {
            piece.Visible = !hidden;
        }
    }

    // Everybody else standing among the same entities.
    private List<Vector2> Neighbors()
        => host.GetParent() is { } parent ? [.. parent.GetChildren().OfType<Node2D>().Where(n => n != host && n is CrewActor or SurvivorActor or SpecialActor).Select(n => n.Position)] : [];

    private void Stand(Texture2D texture, float x, float foot)
    {
        Sprite2D piece = new() { Texture = texture, Centered = false, Position = new Vector2(x - (texture.GetWidth() / 2f), foot - texture.GetHeight()), ShowBehindParent = foot < 4f };
        host.AddChild(piece);
        pieces.Add(piece);
    }

    // The survivor burns a candle while they wait: the shorter it is, the less time is left.
    private void UpdateCandle(SurvivorRequest? request, float way)
    {
        int stage = request == null ? -1 : AmountShowRules.CandleStage(RequestRules.TimeFraction(request));
        // The candle burns on the other side from the card.
        if (candle != null && way != side)
        {
            candle.Position = new Vector2((-way * 14f) - 7f, -20f);
            candleLight!.Position = candle.Position + new Vector2(7f, 19f - (Math.Max(0, CandleShown) * 4f));
        }

        if (stage == CandleShown)
        {
            return;
        }

        CandleShown = stage;
        if (candle == null)
        {
            candle = new Sprite2D { Centered = false, Position = new Vector2((-way * 14f) - 7f, -20f), TextureFilter = CanvasItem.TextureFilterEnum.Nearest };
            candleLight = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 40f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 0.7f };
            host.AddChild(candle);
            host.AddChild(candleLight);
        }

        candle.Visible = stage >= 0;
        candleLight!.Enabled = stage >= 0;
        if (stage >= 0)
        {
            candle.Texture = AmountArt.Candle(stage);
            candleLight.Position = candle.Position + new Vector2(7f, 19f - (stage * 4f));
        }
    }
}
