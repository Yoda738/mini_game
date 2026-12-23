using System;
using System.Linq;

namespace mini_game.GameObjects
{
    // An invisible object that keeps up to 40 coins in the game.
    public class CoinSpawner : GameObject
    {
        private const int MaxCoins = 40;
        private const int Margin = 14; // keep new coins away from the window edge

        // STATIC field: shared by all CoinSpawner objects
        private static readonly Random random = new Random();

        public CoinSpawner(IGameEngine gameEngine) : base(gameEngine)
        {
        }

        public override void Spawn()
        {
            int coinCount = GameEngine.Objects.OfType<Coin>().Count();
            if (coinCount >= MaxCoins)
            {
                return;
            }

            int x = random.Next(Margin, GameEngine.Width);
            int y = random.Next(Margin, GameEngine.Height);
            GameEngine.SpawnGameObject(new Coin(x, y, GameEngine));
        }
    }
}
