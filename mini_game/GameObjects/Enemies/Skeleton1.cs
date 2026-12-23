namespace mini_game.GameObjects.Enemies
{
    // A concrete enemy: it passes its image and speed to EnemyBase
    // and writes its own MoveTowardsPlayer.
    public class Skeleton1 : EnemyBase
    {
        public Skeleton1(int x, int y, IGameEngine gameEngine)
            : base(x, y, image: Properties.Resources.Skeleton1, speed: 4, gameEngine: gameEngine)
        {
        }

        // Walks in a straight line towards the player
        protected override void MoveTowardsPlayer(Player player)
        {
            MoveTowards(player.Position, Speed);
        }
    }
}
