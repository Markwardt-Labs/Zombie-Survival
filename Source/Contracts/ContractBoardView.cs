namespace Markwardt.ZombieSurvival;

/// <summary>A notice board on the back wall of a room, with a lantern glow over the pinned papers.</summary>
public sealed partial class ContractBoardView : Node2D
{
    private readonly Sprite2D sprite;

    public ContractBoardView()
    {
        Texture2D texture = ContractArt.Board().ToTexture();
        sprite = new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-(texture.GetWidth() / 2), -texture.GetHeight() - 2f) };
        AddChild(sprite);
        Name = "ContractBoard";
        ZIndex = 1;
    }
}

/// <summary>The survivor an escort walks, drawn like any survivor and following the host.</summary>
public sealed partial class ContractEscortNode : Node2D
{
    private readonly ActorSprite sprite = new();

    private bool moving;

    public ContractEscortNode(SurvivorLook look)
    {
        AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Survivor(look, WeaponStyle.None));
    }

    /// <summary>Sets where the escort stands and whether it walks.</summary>
    public void Follow(Vector2 position, bool right, bool walking)
    {
        Position = Position.DistanceTo(position) > 80f ? position : Position.Lerp(position, 0.35f);
        sprite.Face(right);
        if (walking != moving)
        {
            moving = walking;
            sprite.Play(walking ? AnimClip.Walk : AnimClip.Idle);
        }
    }

    public override void _Process(double delta)
        => sprite.Step((float)delta);
}
