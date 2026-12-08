namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private Sprite2D? bubble;

    private string bubbleGlyph = string.Empty;

    private float bubbleCheck;

    private float bubbleClock;

    /// <summary>Gets whether the survivor shows the bubble of a request now.</summary>
    public bool BubbleShown => bubble is { Visible: true };

    /// <summary>Gets the glyph of the bubble now shown, or empty.</summary>
    public string BubbleGlyph => BubbleShown ? bubbleGlyph : string.Empty;

    /// <summary>Gets whether the figure wears the armband of a recruit.</summary>
    public bool HasBand => sprite.HasBand;

    /// <summary>Gets whether a work prop stands beside the figure.</summary>
    public bool HasTool { get; private set; }

    // A recruit wears the band of their role; a specialist works beside the prop of their job instead.
    private void DressSocial(SurvivorMember member)
    {
        if (member.Specialist is { } specialist)
        {
            Texture2D tool = SocialArt.Texture(SocialArt.Tool(SocialVisualRules.ToolOf(specialist)));
            float side = member.Id % 2 == 0 ? -1f : 1f;
            Sprite2D prop = new() { Texture = tool, Centered = false, Position = new Vector2((side * 24f) - (tool.GetWidth() / 2f), 4f - tool.GetHeight()), ZIndex = -1 };
            AddChild(prop);
            HasTool = true;
            sprite.ShowBand(-1);
            return;
        }

        sprite.ShowBand(SocialVisualRules.BandOf(member.Role));
    }

    // Shows the request of the survivor as a small bubble over their head, only while a player stands near, and takes it away once the goal is reached.
    private void UpdateBubble(float dt)
    {
        bubbleClock += dt;
        bubbleCheck -= dt;
        if (bubbleCheck <= 0f)
        {
            bubbleCheck = 0.4f;
            SurvivorRequest? request = world.Requests.Active.FirstOrDefault(r => r.Member == MemberId);
            float distance = world.Local.Zone == Zone ? world.Local.Position.DistanceTo(Position) : float.MaxValue;
            bool show = request != null && SocialVisualRules.BubbleShows(true, request.Met, distance);
            if (!show)
            {
                if (bubble != null)
                {
                    bubble.Visible = false;
                }
            }
            else
            {
                string glyph = SocialVisualRules.GlyphOf(request!);
                if (bubble == null)
                {
                    bubble = new Sprite2D { Centered = false, ZIndex = 6 };
                    AddChild(bubble);
                }

                if (glyph != bubbleGlyph || bubble.Texture == null)
                {
                    bubbleGlyph = glyph;
                    bubble.Texture = SocialArt.Texture(SocialArt.Bubble(glyph));
                }

                bubble.Visible = true;
            }
        }

        if (bubble is { Visible: true, Texture: { } texture })
        {
            float lift = MathF.Round(MathF.Sin(bubbleClock * 2.2f) * 1f);
            bubble.Position = new Vector2(-(texture.GetWidth() / 2f), -sprite.BodyHeight - texture.GetHeight() - 6f + lift);
        }
    }
}
