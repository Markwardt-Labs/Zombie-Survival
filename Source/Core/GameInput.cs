namespace Markwardt.ZombieSurvival;

/// <summary>Registers the input actions in code so no editor setup is needed. The keyboard keys come from <see cref="KeyBindings"/>; mouse and gamepad events are fixed here.</summary>
public static class GameInput
{
    public static readonly StringName Left = "move_left";

    public static readonly StringName Right = "move_right";

    public static readonly StringName Up = "move_up";

    public static readonly StringName Down = "move_down";

    public static readonly StringName Sprint = "sprint";

    /// <summary>The action held to crouch: slower, quieter and harder for the dead to notice.</summary>
    public static readonly StringName Crouch = "crouch";

    public static readonly StringName Attack = "attack";

    public static readonly StringName Interact = "interact";

    public static readonly StringName Inventory = "inventory";

    /// <summary>The action that opens the game menu on the page it was last on.</summary>
    public static readonly StringName Menu = "menu";

    public static readonly StringName QuickHeal = "quick_heal";

    public static readonly StringName Pause = "pause";

    public static readonly StringName Secondary = "secondary";

    public static readonly StringName Flashlight = "flashlight";

    public static readonly StringName Unbarricade = "unbarricade";

    public static readonly StringName Brace = "brace";

    /// <summary>The action that opens or closes a door without going through it.</summary>
    public static readonly StringName OpenDoor = "open_door";

    public static readonly StringName Survey = "survey";

    public static readonly StringName People = "people";

    public static readonly StringName Party = "party";

    public static readonly StringName Skills = "skills";

    public static readonly StringName Journal = "journal";

    /// <summary>The action that opens the Base page of the game menu.</summary>
    public static readonly StringName Base = "base";

    /// <summary>The action that reloads the held firearm or bow.</summary>
    public static readonly StringName Reload = "reload";

    /// <summary>Adds all actions to the input map once.</summary>
    public static void Register()
    {
        if (InputMap.HasAction(Left))
        {
            return;
        }

        foreach (KeyAction action in KeyBindings.Catalog.Where(k => !k.Locked))
        {
            InputMap.AddAction(action.Name, 0.3f);
        }

        InputMap.AddAction(Pause, 0.3f);
        InputMap.ActionAddEvent(Pause, new InputEventKey { PhysicalKeycode = Key.Escape });
        InputEventMouseButton click = new() { ButtonIndex = MouseButton.Left };
        InputMap.ActionAddEvent(Attack, click);
        AddPad(Left, JoyAxis.LeftX, -1f);
        AddPad(Right, JoyAxis.LeftX, 1f);
        AddPad(Up, JoyAxis.LeftY, -1f);
        AddPad(Down, JoyAxis.LeftY, 1f);
        AddButton(Attack, JoyButton.X);
        AddButton(Interact, JoyButton.A);
        AddButton(Sprint, JoyButton.RightShoulder);
        AddButton(Crouch, JoyButton.RightStick);
        AddButton(Menu, JoyButton.Y);
        AddButton(Pause, JoyButton.Start);
        AddButton(QuickHeal, JoyButton.B);
        AddButton(Flashlight, JoyButton.LeftShoulder);
        KeyBindings.Apply();
    }

    private static void AddPad(StringName action, JoyAxis axis, float value)
        => InputMap.ActionAddEvent(action, new InputEventJoypadMotion { Axis = axis, AxisValue = value });

    private static void AddButton(StringName action, JoyButton button)
        => InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = button });
}
