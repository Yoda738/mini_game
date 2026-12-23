namespace mini_game.GameObjects.Enemies
{
    // A second enemy type: same as Skeleton1, only a different image.
    public class Skeleton2 : EnemyBase
    {
        public Skeleton2(int x, int y, IGameEngine gameEngine)
            : base(x, y, image: Properties.Resources.Skeleton2, speed: 4, gameEngine: gameEngine)
        {
        }

        // Walks in a straight line towards the player
        protected override void MoveTowardsPlayer(Player player)
        {
            MoveTowards(player.Position, Speed);
        }
    }
}
