namespace Markwardt.ZombieSurvival;

/// <summary>Shows the belonging of a person beside them, and changes it once their favour was done.</summary>
public sealed partial class BelongingView : Node2D
{
    private readonly Sprite2D picture;

    private readonly Func<bool> done;

    private float checkTimer;

    /// <summary>Creates the view of one belonging at a foot position.</summary>
    public BelongingView(Belonging thing, Vector2 foot, Func<bool> done)
    {
        Thing = thing;
        this.done = done;
        Position = foot;
        Done = done();
        AddChild(new Sprite2D { Texture = ArtLibrary.Shadow(14), Position = new Vector2(0f, -1f), ZIndex = -1, Modulate = new Color(1f, 1f, 1f, 0.7f) });
        picture = new Sprite2D { Texture = BelongingArt.Texture(thing, Done), Centered = false, Position = new Vector2(-BelongingArt.Size / 2, -BelongingArt.Size) };
        AddChild(picture);
    }

    /// <summary>Gets what is shown.</summary>
    public Belonging Thing { get; }

    /// <summary>Gets whether it is shown as it looks after the favour.</summary>
    public bool Done { get; private set; }

    public override void _Process(double delta)
    {
        checkTimer -= (float)delta;
        if (checkTimer > 0f)
        {
            return;
        }

        checkTimer = 0.3f;
        bool now = done();
        if (now != Done)
        {
            Done = now;
            picture.Texture = BelongingArt.Texture(Thing, now);
        }
    }
}
