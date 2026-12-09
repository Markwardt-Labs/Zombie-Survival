namespace Markwardt.ZombieSurvival;

/// <summary>The contact radio on a shelf of the base: hung up and dark while the air is quiet; while Harbor Watch is on, the handset swings from its cord, the dial is lit and a lamp winks once a second.</summary>
public sealed partial class ContactRadioView : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false };

    private readonly Sprite2D lamp = new() { Centered = false, Visible = false };

    private readonly Sprite2D dial = new() { Centered = false, Visible = false };

    private static Texture2D? quiet;

    private static Texture2D? live;

    private static Texture2D? glow;

    private static Texture2D? lit;

    private float time;

    /// <summary>Creates the radio in its quiet state.</summary>
    public ContactRadioView()
    {
        quiet ??= ContactRadioArt.Radio(false).ToTexture();
        sprite.Texture = quiet;
        sprite.Position = new Vector2(-16f, -48f);
        AddChild(sprite);
        lit ??= ContactRadioArt.Dial().ToTexture();
        dial.Texture = lit;
        dial.Position = sprite.Position + ContactRadioArt.DialAt;
        dial.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        dial.Modulate = new Color(1f, 1f, 1f, 0.85f);
        AddChild(dial);
        glow ??= ContactRadioArt.Lamp().ToTexture();
        lamp.Texture = glow;
        lamp.Position = sprite.Position + ContactRadioArt.LampAt;
        lamp.Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded };
        AddChild(lamp);
        Name = "ContactRadio";
        ZIndex = 1;
    }

    /// <summary>Gets whether the radio shows a contact on the air.</summary>
    public bool Live { get; private set; }

    /// <summary>Shows the radio on the air or quiet.</summary>
    public void Show(bool on)
    {
        if (on == Live)
        {
            return;
        }

        Live = on;
        live ??= ContactRadioArt.Radio(true).ToTexture();
        sprite.Texture = on ? live : quiet;
        lamp.Visible = on;
        dial.Visible = on;
        time = 0f;
    }

    public override void _Process(double delta)
    {
        if (!Live)
        {
            return;
        }

        time += (float)delta;
        lamp.Visible = time % 1f < 0.6f;
    }
}
