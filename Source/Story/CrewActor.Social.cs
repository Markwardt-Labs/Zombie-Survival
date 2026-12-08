namespace Markwardt.ZombieSurvival;

public sealed partial class CrewActor
{
    private float requestCheck;

    private float requestQuiet;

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

    // A survivor with an open request says it out loud in a speech bubble while a player stands near, then stays quiet for a while.
    private void UpdateRequestSpeech(float dt)
    {
        requestQuiet -= dt;
        requestCheck -= dt;
        if (requestCheck > 0f || requestQuiet > 0f)
        {
            return;
        }

        requestCheck = 0.4f;
        SurvivorRequest? request = world.Requests.Active.FirstOrDefault(r => r.Member == MemberId);
        float distance = world.Local.Zone == Zone ? world.Local.Position.DistanceTo(Position) : float.MaxValue;
        if (request != null && SocialVisualRules.BubbleShows(true, request.Met, distance) && world.Say(MemberId, this, SocialVisualRules.RequestLine(request)))
        {
            requestQuiet = SocialVisualRules.RequestRepeat;
        }
    }
}
