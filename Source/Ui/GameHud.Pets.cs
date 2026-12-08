namespace Markwardt.ZombieSurvival;

public partial class GameHud
{
    /// <summary>Builds the Pets page of the journal: the pets of the local player and the ones they keep at the base, each with its picture, name, species and where it stays.</summary>
    internal Control BuildPets()
    {
        VBoxContainer list = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        list.AddThemeConstantOverride("separation", 4);
        IReadOnlyList<PetMember> pets = world.Pets.KeptBy(world.Local.DisplayName);
        if (pets.Count == 0)
        {
            list.AddChild(WrappedLabel("No pets are with you right now.", 12, UiKit.Muted, 530));
        }

        foreach (PetMember pet in pets.OrderBy(p => p.AtBase).ThenBy(p => p.Name, StringComparer.Ordinal))
        {
            list.AddChild(PetRow(pet));
        }

        return list;
    }

    private Control PetRow(PetMember pet)
    {
        PanelContainer frame = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        frame.AddThemeStyleboxOverride("panel", UiKit.Box(new Color(0.11f, 0.095f, 0.11f), pet.AtBase ? new Color(0.38f, 0.27f, 0.18f) : perkColor, 1, 6, 2));
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        TextureRect portrait = new()
        {
            Texture = PetArt.Portrait(pet.Species, pet.Variant),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            CustomMinimumSize = new Vector2(40, 30),
        };
        row.AddChild(portrait);
        VBoxContainer text = new() { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        text.AddThemeConstantOverride("separation", 1);
        text.AddChild(UiKit.Label(pet.Name, 14, UiKit.Accent, true));
        string species = PetCatalog.Info(pet.Species).Name;
        text.AddChild(WrappedLabel($"{char.ToUpperInvariant(species[0])}{species[1..]}, {(pet.AtBase ? "at the base" : "follows you")}", 11, UiKit.Muted, 440));
        row.AddChild(text);
        frame.AddChild(row);
        return frame;
    }
}
