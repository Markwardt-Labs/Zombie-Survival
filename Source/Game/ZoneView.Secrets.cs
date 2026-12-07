namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    private readonly Dictionary<int, Sprite2D> secretOverlays = [];

    /// <summary>Lays the overlay of a secret over the prop that hides it, so it moves and sorts with the prop.</summary>
    private void AddSecretOverlay(PlacedProp prop, Node2D holder, Sprite2D sprite)
    {
        if (world.SecretOn(Zone.Id, prop.Index) is not { } plan)
        {
            return;
        }

        Sprite2D overlay = new() { Texture = SecretArt.Overlay(prop.Def, prop.Seed, plan.Kind, world.IsSecretFound(plan.Building)), Centered = false, Position = sprite.Position, FlipH = sprite.FlipH };
        holder.AddChild(overlay);
        secretOverlays[prop.Index] = overlay;
    }

    /// <summary>Shows the hiding spot of a prop as opened once its stash has been found.</summary>
    public void RefreshSecret(int propIndex)
    {
        if (secretOverlays.TryGetValue(propIndex, out Sprite2D? overlay) && world.SecretOn(Zone.Id, propIndex) is { } plan)
        {
            PlacedProp prop = Zone.Props[propIndex];
            overlay.Texture = SecretArt.Overlay(prop.Def, prop.Seed, plan.Kind, world.IsSecretFound(plan.Building));
        }
    }
}
