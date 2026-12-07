namespace Markwardt.ZombieSurvival;

/// <summary>Registers the input actions in code so no editor setup is needed.</summary>
public static class GameInput
{
    public static readonly StringName Left = "move_left";

    public static readonly StringName Right = "move_right";

    public static readonly StringName Up = "move_up";

    public static readonly StringName Down = "move_down";

    public static readonly StringName Sprint = "sprint";

    public static readonly StringName Attack = "attack";

    public static readonly StringName Interact = "interact";

    public static readonly StringName Inventory = "inventory";

    public static readonly StringName QuickHeal = "quick_heal";

    public static readonly StringName Pause = "pause";

    public static readonly StringName Secondary = "secondary";

    public static readonly StringName Flashlight = "flashlight";

    public static readonly StringName Unbarricade = "unbarricade";

    public static readonly StringName Brace = "brace";

    public static readonly StringName Survey = "survey";

    public static readonly StringName People = "people";

    public static readonly StringName Party = "party";

    public static readonly StringName Skills = "skills";

    public static readonly StringName Journal = "journal";

    /// <summary>The action that reloads the held firearm or bow.</summary>
    public static readonly StringName Reload = "reload";

    /// <summary>Adds all actions to the input map once.</summary>
    public static void Register()
    {
        if (InputMap.HasAction(Left))
        {
            return;
        }

        Add(Left, Key.A, Key.Left);
        Add(Right, Key.D, Key.Right);
        Add(Up, Key.W, Key.Up);
        Add(Down, Key.S, Key.Down);
        Add(Sprint, Key.Shift);
        Add(Attack, Key.Space);
        Add(Interact, Key.E);
        Add(Inventory, Key.Tab, Key.I);
        Add(QuickHeal, Key.Q);
        Add(Pause, Key.Escape);
        Add(Secondary, Key.R);
        Add(Flashlight, Key.F);
        Add(Unbarricade, Key.X);
        Add(Brace, Key.C);
        Add(Survey, Key.B);
        Add(People, Key.N);
        Add(Party, Key.Y);
        Add(Skills, Key.K);
        Add(Journal, Key.J);
        Add(Reload, Key.T);
        InputEventMouseButton click = new() { ButtonIndex = MouseButton.Left };
        InputMap.ActionAddEvent(Attack, click);
        AddPad(Left, JoyAxis.LeftX, -1f);
        AddPad(Right, JoyAxis.LeftX, 1f);
        AddPad(Up, JoyAxis.LeftY, -1f);
        AddPad(Down, JoyAxis.LeftY, 1f);
        AddButton(Attack, JoyButton.X);
        AddButton(Interact, JoyButton.A);
        AddButton(Sprint, JoyButton.RightShoulder);
        AddButton(Inventory, JoyButton.Y);
        AddButton(Pause, JoyButton.Start);
        AddButton(QuickHeal, JoyButton.B);
        AddButton(Flashlight, JoyButton.LeftShoulder);
    }

    private static void Add(StringName action, params Key[] keys)
    {
        InputMap.AddAction(action, 0.3f);
        foreach (Key key in keys)
        {
            InputMap.ActionAddEvent(action, new InputEventKey { PhysicalKeycode = key });
        }
    }

    private static void AddPad(StringName action, JoyAxis axis, float value)
        => InputMap.ActionAddEvent(action, new InputEventJoypadMotion { Axis = axis, AxisValue = value });

    private static void AddButton(StringName action, JoyButton button)
        => InputMap.ActionAddEvent(action, new InputEventJoypadButton { ButtonIndex = button });
}
