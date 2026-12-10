namespace Markwardt.ZombieSurvival;

/// <summary>The litter of a field dressing where a player was brought back round by the infirmary of the base.</summary>
public sealed partial class FieldDressing : Node2D
{
    public FieldDressing(int peer)
    {
        Peer = peer;
        Texture2D texture = FieldDressingArt.Texture();
        AddChild(new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight() + 4f) });
        ZIndex = -1;
    }

    /// <summary>Gets the player who was patched up here.</summary>
    public int Peer { get; }
}
