using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace MiniGame.Engine;

/// <summary>
/// Liest Tastatur und Maus einmal pro Frame. Objekte fragen hier nach,
/// statt dass Events an alle Objekte verteilt werden.
/// </summary>
public static class Input
{
    private static KeyboardState _keys, _previousKeys;
    private static MouseState _mouse, _previousMouse;
    private static bool _windowActive;

    public static void Update(bool windowActive)
    {
        _windowActive = windowActive;
        _previousKeys = _keys;
        _previousMouse = _mouse;
        _keys = Keyboard.GetState();
        _mouse = Mouse.GetState();
    }

    public static bool IsKeyDown(Keys key) => _windowActive && _keys.IsKeyDown(key);

    public static bool WasKeyPressed(Keys key) =>
        _windowActive && _keys.IsKeyDown(key) && _previousKeys.IsKeyUp(key);

    /// <summary>true nur im Frame, in dem die linke Maustaste gedrückt wurde.</summary>
    public static bool LeftClicked =>
        _windowActive &&
        _mouse.LeftButton == ButtonState.Pressed &&
        _previousMouse.LeftButton == ButtonState.Released;

    public static Vector2 MousePosition => new(_mouse.X, _mouse.Y);
}
