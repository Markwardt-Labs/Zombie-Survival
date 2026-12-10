namespace Markwardt.ZombieSurvival;

/// <summary>Extra pieces painted onto a weapon in the hand.</summary>
[Flags]
public enum WeaponParts
{
    /// <summary>Nothing extra.</summary>
    None = 0,

    /// <summary>Bands of coloured tape on the grip.</summary>
    Tape = 1,

    /// <summary>Wire wound along the grip.</summary>
    Wire = 2,

    /// <summary>A cloth bandage wrapped on the grip.</summary>
    Bandage = 4,

    /// <summary>Nails or spikes sticking out of the head.</summary>
    Spikes = 8,

    /// <summary>A brass guard or ring.</summary>
    Brass = 16,

    /// <summary>A scope on top of a firearm.</summary>
    Scope = 32,

    /// <summary>A suppressor on the muzzle.</summary>
    Suppressor = 64,

    /// <summary>A long magazine under the receiver.</summary>
    LongMagazine = 128,

    /// <summary>A carrying strap.</summary>
    Sling = 256,

    /// <summary>A revolver cylinder.</summary>
    Cylinder = 512,

    /// <summary>A whetted bright edge, from the sharpened mod.</summary>
    Sharpened = 1024,

    /// <summary>A lead weight bound to the head, from the weighted mod.</summary>
    Weighted = 2048,

    /// <summary>Riveted steel straps on the grip and head, from the reinforced mod.</summary>
    Reinforced = 4096,

    /// <summary>Studs through the grip, from the spiked grip mod.</summary>
    GripStuds = 8192,

    /// <summary>A brass collar bolted on at the bench, which marks a scope, a suppressor or a magazine as fitted even on a gun that has one already.</summary>
    Fitted = 16384,

    /// <summary>A claw hammer head on a short haft instead of the crowbar shape.</summary>
    ClawHead = 32768,

    /// <summary>Nicks and rust specks along the head and edge of a weapon worn below half its condition.</summary>
    Worn = 65536,

    /// <summary>A crack and a gouged notch in the head of a weapon close to breaking.</summary>
    Battered = 131072,

    /// <summary>A dark red smear and drips on the head of a weapon that has just struck the dead.</summary>
    Bloodied = 262144,
}

/// <summary>How one weapon item looks in the hand: colours, proportions and extra pieces, worked out from the item alone so every peer paints the same.</summary>
/// <param name="Code">The number of the item among all weapons with the mod mask above bit 16 (see <see cref="ModLook"/>), which is what travels over the network.</param>
/// <param name="Style">The painted weapon style.</param>
/// <param name="Length">The scale of the weapon along its axis, from the grip out.</param>
/// <param name="Girth">The scale across the weapon.</param>
/// <param name="Head">The colour of the head, blade or barrel; null keeps the style's own.</param>
/// <param name="Handle">The colour of the handle, grip or stock; null keeps the style's own.</param>
/// <param name="Accent">The colour of tape, cord and trim.</param>
/// <param name="Parts">The extra pieces.</param>
/// <param name="Unique">The item id of a named weapon with details of its own, or null.</param>
public sealed record WeaponLook(int Code, WeaponStyle Style, float Length, float Girth, Color? Head, Color? Handle, Color Accent, WeaponParts Parts, string? Unique)
{
    /// <summary>Gets the item id of a tool whose head has a shape of its own, such as the tines of a pitchfork, or null for the plain shape of the style.</summary>
    public string? Shape { get; init; }

    /// <summary>Gets the key a painted sheet is cached under, which tells apart every look.</summary>
    public string Key => Code.ToString();

    /// <summary>Gets a string that differs between two looks of one style whenever a player could see a difference in colour or proportion.</summary>
    public string Signature
        => $"{Style}|{(int)MathF.Round(Length / 0.02f)}|{(int)MathF.Round(Girth / 0.02f)}|{Quantize(Head)}|{Quantize(Handle)}|{(int)Parts}|{Unique}|{Shape}";

    private static string Quantize(Color? color)
        => color is { } c ? $"{(int)(c.R * 12f)}.{(int)(c.G * 12f)}.{(int)(c.B * 12f)}" : "-";
}
