using System.Linq;
using Microsoft.Xna.Framework;

namespace mini_game.GameObjects
{
    // An invisible object that shoots a fireball on every left click.
    // It implements IClickable, so the game sends it every mouse click.
    public class FireballSpawner : GameObject, IClickable
    {
        public FireballSpawner(IGameEngine gameEngine) : base(gameEngine)
        {
        }

        public void OnClick(MouseButtons button, int x, int y)
        {
            if (button != MouseButtons.Left)
            {
                return;
            }

            // FirstOrDefault: the first player in the list, or null if there is none
            Player player = GameEngine.Objects.OfType<Player>().FirstOrDefault();
            if (player == null)
            {
                return;
            }

            GameEngine.SpawnGameObject(new FireBall(player.Position, new Point(x, y), GameEngine));
        }
    }
}
