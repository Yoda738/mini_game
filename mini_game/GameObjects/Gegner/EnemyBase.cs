using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using mini_game.GameObjects.Gegner;

namespace mini_game.GameObjects.Gegner
{
    public abstract class EnemyBase : GameObject, ICollidable
    {
        protected int speed;
        public Image EnemyImage;
        protected bool[,] EnemyHitbox;

        public int Enemy_X { get; protected set; }
        public int Enemy_Y { get; protected set; }

        protected int Player_X;
        protected int Player_Y;

        protected IClickable input;
        private IGameEngine engine;
        private Bitmap skelet;

        protected EnemyBase(int x, int y, IClickable input, IGameEngine engine, Image image, string name, int speed = 4)
            : base(engine)
        {
            this.input = input;
            this.speed = speed;

            Location = new Point(x, y);
            Name = name;

            EnemyImage = image;
            using (Bitmap bmp = new Bitmap(EnemyImage, 64, 64))
            {
                EnemyHitbox = HitBoxGenerator.GeneratePixelMask(bmp);
            }

            // Wichtig: Hitbox direkt im GameObject setzen
            Hitbox = EnemyHitbox;
            Position = Location;
            Image = EnemyImage;
        }

//        protected EnemyBase(IGameEngine engine, Bitmap skelet_1400x1400)
//        {
//            this.engine = engine;
//            this.skelet_1400x1400 = skelet_1400x1400;
//        }

        public override bool Intersect(ICollidable b)
        {
            if (b.Name == "Player")
            {
                Player_X = b.Position.X;
                Player_Y = b.Position.Y;
            }

            if (b.Name == "FireBall")
            {
                if (Math.Abs(Location.X - b.Position.X) <= 40 &&
                    Math.Abs(Location.Y - b.Position.Y) <= 40)
                {
                    if (HitBoxGenerator.PixelHitTest(b.Hitbox, b.Position, EnemyHitbox, Location))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(EnemyImage, pt.X, pt.Y, 64, 64);
        }

        protected void MoveTowards(int x, int y, float speed)
        {
            Point pt = Location;

            float tx = x - pt.X;
            float ty = y - pt.Y;
            float length = (float)Math.Sqrt(tx * tx + ty * ty);

            if (length > speed)
            {
                pt.X = (int)(pt.X + speed * tx / length);
                pt.Y = (int)(pt.Y + speed * ty / length);
            }
            else
            {
                pt.X = x;
                pt.Y = y;
            }

            Location = new Point(pt.X, pt.Y);
            Enemy_X = pt.X;
            Enemy_Y = pt.Y;
        }

        public override void GameUpdate()
        {
            var player = GameEngine.Gameobjects.FirstOrDefault(go => go.Name == "Player");
            if (player != null)
            {
                Player_X = player.Position.X;
                Player_Y = player.Position.Y;

                MoveTowards(Player_X, Player_Y, speed);
            }

            // Hitbox & Position aktuell halten
            Position = Location;
        }
    }
}

