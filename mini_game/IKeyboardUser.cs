using Microsoft.Xna.Framework.Input;

namespace mini_game
{
    // Every class that implements IKeyboardUser gets told when a key is pressed or released.
    public interface IKeyboardUser
    {
        void OnKeyDown(Keys key);
        void OnKeyUp(Keys key);
    }
}
