using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;

namespace mini_game.GameObjects
{
    // The player's wizard, moved with W A S D.
    // INHERITANCE: ": GameObject" means Player gets everything GameObject has.
    // It also implements two interfaces: it can collide and it gets keyboard input.
    public class Player : GameObject, ICollidable, IKeyboardUser
    {
        private const int Speed = 5; // pixels per tick

        // Which keys are held down right now
        private bool isUp;
        private bool isDown;
        private bool isLeft;
        private bool isRight;

        // ": base(gameEngine)" passes gameEngine on to the GameObject constructor
        public Player(IGameEngine gameEngine) : base(gameEngine)
        {
            SetImage(Properties.Resources.Wizard);
            Position = new Point(0, 0);
        }

        // OVERRIDE: replaces the empty GameUpdate method of GameObject
        public override void GameUpdate()
        {
            // Point is a STRUCT (value type): pt is a copy, so we change it and assign it back
            Point pt = Position;

            if (isUp) pt.Y -= Speed;
            if (isDown) pt.Y += Speed;
            if (isLeft) pt.X -= Speed;
            if (isRight) pt.X += Speed;

            Position = pt;
        }

        // From IKeyboardUser: a key was pressed
        public void OnKeyDown(Keys key)
        {
            if (key == Keys.W) isUp = true;
            if (key == Keys.S) isDown = true;
            if (key == Keys.A) isLeft = true;
            if (key == Keys.D) isRight = true;
        }

        // From IKeyboardUser: a key was released
        public void OnKeyUp(Keys key)
        {
            if (key == Keys.W) isUp = false;
            if (key == Keys.S) isDown = false;
            if (key == Keys.A) isLeft = false;
            if (key == Keys.D) isRight = false;
        }
    }
}
