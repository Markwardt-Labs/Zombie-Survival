namespace Markwardt.ZombieSurvival;

/// <summary>One small pop of a glyph that rises from a point and fades: the good leaving a harvest for the stash, a glint of experience, a plate at a meal, a beam on the horizon. It draws one sprite, owns no logic and frees itself.</summary>
public sealed partial class CuePop : Node2D
{
    private readonly CueKind kind;

    private readonly Sprite2D sprite;

    private readonly float life;

    private readonly float rise;

    private float age;

    /// <summary>Creates a pop at a ground point showing a glyph.</summary>
    public CuePop(CueKind kind, string argument, Vector2 position)
    {
        this.kind = kind;
        life = CueRules.Life(kind);
        rise = CueRules.Rise(kind);
        Texture2D texture = CueArt.Texture(CueRules.GlyphKey(kind, argument));
        sprite = new Sprite2D { Texture = texture, Centered = false, Position = new Vector2(-texture.GetWidth() / 2f, kind == CueKind.Beam ? -texture.GetHeight() : -texture.GetHeight() / 2f), TextureFilter = TextureFilterEnum.Nearest };
        AddChild(sprite);
        Position = position;
        ZIndex = 40;
        AddToGroup(CueGroup);
        if (kind == CueKind.Beam)
        {
            sprite.Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add };
        }
    }

    /// <summary>The group every live pop belongs to, so the number alive can be counted.</summary>
    public static readonly StringName CueGroup = "cuepops";

    /// <summary>Gets the kind of pop.</summary>
    public CueKind Kind => kind;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= life)
        {
            QueueFree();
            return;
        }

        float t = age / life;
        float eased = 1f - ((1f - t) * (1f - t));
        sprite.Position = new Vector2(sprite.Position.X, sprite.Position.Y - (rise * (float)delta / life * (1f - eased) * 2f));
        float alpha = t < 0.15f ? t / 0.15f : t > 0.6f ? (1f - t) / 0.4f : 1f;
        if (kind == CueKind.Beam)
        {
            alpha *= t < 0.5f ? 1f : 0.75f;
        }

        sprite.Modulate = new Color(1f, 1f, 1f, Math.Clamp(alpha, 0f, 1f));
    }
}
