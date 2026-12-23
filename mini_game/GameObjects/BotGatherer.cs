using System;
using Microsoft.Xna.Framework;
using System.Linq;

namespace mini_game.GameObjects
{
    // A computer-controlled wizard that always walks to the closest coin.
    public class BotGatherer : GameObject, ICollidable
    {
        private const int Speed = 5; // pixels per tick

        public BotGatherer(IGameEngine gameEngine) : base(gameEngine)
        {
            SetImage(Properties.Resources.WizardRed);
            Position = new Point(0, 0);
        }

        public override void GameUpdate()
        {
            Coin closest = FindClosestCoin();

            if (closest != null) // null = no coin found
            {
                MoveTowards(closest.Position, Speed); // MoveTowards comes from GameObject
            }
        }

        // A method with a RETURN VALUE: gives back the closest coin, or null if there is none
        private Coin FindClosestCoin()
        {
            Coin closest = null;
            float closestDistance = float.MaxValue;

            // LINQ: OfType<Coin>() picks only the objects that are coins
            foreach (Coin coin in GameEngine.Objects.OfType<Coin>())
            {
                float dx = coin.Position.X - Position.X;
                float dy = coin.Position.Y - Position.Y;
                float distance = (float)Math.Sqrt(dx * dx + dy * dy);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closest = coin;
                }
            }

            return closest;
        }
    }
}
