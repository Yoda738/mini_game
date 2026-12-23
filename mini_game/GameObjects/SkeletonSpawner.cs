using System;
using System.Linq;
using Microsoft.Xna.Framework;
using mini_game.GameObjects.Enemies;

namespace mini_game.GameObjects
{
    // An invisible object that keeps up to 10 skeletons in the game,
    // but never spawns them right next to the player.
    public class SkeletonSpawner : GameObject
    {
        private const int MaxSkeletons = 10;
        private const int SafeDistance = 100; // pixels around the player where nothing spawns
        private const int Margin = 14;

        private static readonly Random random = new Random();

        public SkeletonSpawner(IGameEngine gameEngine) : base(gameEngine)
        {
        }

        public override void Spawn()
        {
            // OfType<EnemyBase>() counts every enemy type at once
            int skeletonCount = GameEngine.Objects.OfType<EnemyBase>().Count();
            if (skeletonCount >= MaxSkeletons)
            {
                return;
            }

            Point playerPosition = new Point(0, 0);
            Player player = GameEngine.Objects.OfType<Player>().FirstOrDefault();
            if (player != null)
            {
                playerPosition = player.Position;
            }

            int x = RandomAwayFrom(playerPosition.X, GameEngine.Width);
            int y = RandomAwayFrom(playerPosition.Y, GameEngine.Height);

            // Randomly pick one of the two skeleton types
            if (random.Next(2) == 0)
            {
                GameEngine.SpawnGameObject(new Skeleton1(x, y, GameEngine));
            }
            else
            {
                GameEngine.SpawnGameObject(new Skeleton2(x, y, GameEngine));
            }
        }

        // Returns a random number between Margin and max that is not within
        // SafeDistance of "center": either on the left/top side or on the right/bottom side.
        private int RandomAwayFrom(int center, int max)
        {
            if (random.Next(2) == 0)
            {
                return random.Next(Margin, Math.Max(Margin, center - SafeDistance));
            }
            else
            {
                return random.Next(Math.Min(center + SafeDistance, max), max);
            }
        }
    }
}
