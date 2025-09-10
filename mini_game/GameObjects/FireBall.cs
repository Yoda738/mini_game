using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;

namespace mini_game.GameObjects
{
    public class FireBall : GameObject, ICollidable
    {
        private int Mousex = 0;
        private int Mousey = 0;

        public bool Destruct = false;

        public Image fireballImage;
        public bool[,] FireBallHitbox = null;
        private Bitmap fireballBitmap;

        public int FireBall_X = 1000;
        public int FireBall_Y = 1000;

        private int speed = 10;

        public bool[,] Hitbox { get; set; }
        public Image Image { get; set; }
        public Point Position { get; set; }
        public new string Name { get; set; }

        private IClickable input;
        private ICollidable collide;

        public FireBall(IClickable input, IGameEngine engine) : base(engine)
        {
            this.collide = engine as ICollidable;
            this.input = input;
            Mousex = input.MouseX;
            Mousey = input.MouseY;
            Location = new Point(Core.Player_x, Core.Player_y);
            this.DoubleBuffered = true;
            fireballImage = Properties.Resources.FireBall;
            fireballBitmap = new Bitmap(fireballImage, 40, 40);
            FireBallHitbox = HitBoxGenerator.GeneratePixelMask(fireballBitmap);
            fireballBitmap.Dispose();
        }

        public FireBall(IGameEngine parentEngine) : base(parentEngine)
        {
        }

        public override bool Intersect(ICollidable b)
        {
            if (b.Name == "Skelet1")
            {
                if (Math.Abs(b.Position.X - Location.X) <= 45 &&
                    Math.Abs(b.Position.Y - Location.Y) <= 45)
                {
                    if (HitBoxGenerator.PixelHitTest(b.Hitbox, b.Position, FireBallHitbox, Location))
                    {
                        return true;
                    }
                }
            }
            if(Destruct == true)
            {
                return true;
            }
            return false;
        }

        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(fireballImage, pt.X, pt.Y, 40, 40); // mit Alphakanal!
        }
        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }

        public override void GameUpdate()
        {

            MoveTowards(Mousex, Mousey, speed);
            InitializeComponent("FireBall", FireBallHitbox, Location, fireballImage);
        }

        public void MoveTowards(int x, int y, float speed)
        {
            Point pt = Location;

            float tx = x - pt.X;
            float ty = y - pt.Y;
            float length = (float)Math.Sqrt(tx * tx + ty * ty);
            if (length > speed)
            {
                pt.X = (int)(pt.X + speed * tx / length);
                pt.Y = (int)(pt.Y + speed * ty / length);

                Location = new Point(pt.X, pt.Y);
                FireBall_X = pt.X;
                FireBall_Y = pt.Y;
            }
            else
            {
                pt.X = x;
                pt.Y = y;

                Location = new Point(pt.X, pt.Y);
                FireBall_X = pt.X;
                FireBall_Y = pt.Y;
                Destruct = true;
                
            }
        }

        public override void Spawn()
        {
            if(input.Mouse_L)
            { 
                GameEngine.SpawnGameObject(new FireBall(input, GameEngine));
                
            }
            
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            fireballImage.Dispose();
        }
    }
}
