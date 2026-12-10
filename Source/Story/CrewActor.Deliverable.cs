namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private readonly List<Sprite2D> deliverable = [];

    private string deliverableKey = string.Empty;

    private float deliverableCheck;

    private Sprite2D? candle;

    private PointLight2D? candleLight;

    private int candleStage = -1;

    /// <summary>Gets the stage of the candle burnt for an open request, or minus one with none.</summary>
    public int CandleShown => candleStage;

    /// <summary>Gets whether the sick person of a medicine request lies beside the survivor.</summary>
    public bool SickShown { get; private set; }

    /// <summary>Gets what stands beside the survivor for their request: `want:item`, `task:kind`, `full:item`, `done`, or empty.</summary>
    public string DeliverableShown => deliverableKey;

    // A survivor who asks has the thing chalked on a card beside an empty crate; once it is brought the crate stands there full and tied.
    private void UpdateDeliverable(float dt)
    {
        deliverableCheck -= dt;
        if (deliverableCheck > 0f)
        {
            return;
        }

        deliverableCheck = 0.4f;
        SurvivorRequest? request = world.Requests.Active.FirstOrDefault(r => r.Member == MemberId);
        string? brought = world.Requests.Delivered(MemberId);
        UpdateCandle(request);
        string key = DeliverableKey(request, brought);
        if (key == deliverableKey)
        {
            return;
        }

        deliverableKey = key;
        foreach (Sprite2D piece in deliverable)
        {
            piece.QueueFree();
        }

        deliverable.Clear();
        float x = MemberId % 2 == 0 ? 20f : -20f;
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

    /// <summary>Returns what should stand beside a survivor with a request open, or after the last one was met.</summary>
    public static string DeliverableKey(SurvivorRequest? request, string? brought)
        => request != null ? RequestRules.Delivery(request) is { } wanted ? $"want:{wanted.Item}:{wanted.Count}" : $"task:{request.Kind}"
            : brought == null ? string.Empty
            : brought.Length > 0 ? $"full:{brought}" : "done";

    private void Stand(Texture2D texture, float x, float foot)
    {
        Sprite2D piece = new() { Texture = texture, Centered = false, Position = new Vector2(x - (texture.GetWidth() / 2f), foot - texture.GetHeight()), ShowBehindParent = foot < 4f };
        AddChild(piece);
        deliverable.Add(piece);
    }

    // The survivor burns a candle while they wait: the shorter it is, the less time is left. Every machine counts the same time down.
    private void UpdateCandle(SurvivorRequest? request)
    {
        int stage = request == null ? -1 : AmountShowRules.CandleStage(RequestRules.TimeFraction(request));
        if (stage == candleStage)
        {
            return;
        }

        candleStage = stage;
        if (candle == null)
        {
            float x = MemberId % 2 == 0 ? -14f : 14f;
            candle = new Sprite2D { Centered = false, Position = new Vector2(x - 7f, -20f), TextureFilter = TextureFilterEnum.Nearest, ZIndex = 1 };
            candleLight = new PointLight2D { Texture = LightTextures.Radial, TextureScale = 40f / 64f, Color = new Color(1f, 0.74f, 0.36f), Energy = 0.7f };
            AddChild(candle);
            AddChild(candleLight);
        }

        candle.Visible = stage >= 0;
        candleLight!.Enabled = stage >= 0;
        if (stage >= 0)
        {
            candle.Texture = AmountArt.Candle(stage);
            candleLight.Position = candle.Position + new Vector2(7f, 19f - (stage * 4f));
        }
    }

    private void HideDeliverable(bool hidden)
    {
        if (candle != null && hidden)
        {
            candle.Visible = false;
            candleLight!.Enabled = false;
        }

        foreach (Sprite2D piece in deliverable)
        {
            piece.Visible = !hidden;
        }
    }
}
