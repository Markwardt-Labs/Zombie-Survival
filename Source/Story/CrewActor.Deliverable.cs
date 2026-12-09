namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private readonly List<Sprite2D> deliverable = [];

    private string deliverableKey = string.Empty;

    private float deliverableCheck;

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

    private void HideDeliverable(bool hidden)
    {
        foreach (Sprite2D piece in deliverable)
        {
            piece.Visible = !hidden;
        }
    }
}
