namespace Markwardt.ZombieSurvival;

public sealed partial class ZoneView
{
    /// <summary>Lays the overlay of a secret over the prop that hides it, so it moves and sorts with the prop.</summary>
    private void AddSecretOverlay(PlacedProp prop, Node2D holder, Sprite2D sprite)
    {
        if (world.SecretOn(Zone.Id, prop.Index) is not { } plan)
        {
            return;
        }

        Sprite2D overlay = new() { Texture = SecretArt.Overlay(prop.Def, RoomLooks.Of(Zone, prop), plan.Kind), Centered = false, Position = sprite.Position, FlipH = sprite.FlipH };
        holder.AddChild(overlay);
        RememberSecretPiece(holder, sprite, overlay, plan);
    }
}
