using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game.Gameobjects.Gegner
{
    public class Skelet1 : GameObject, ICollidable
    {
        private int speed = 4;
        public Image Skelet1Image;
        private Bitmap Skelet1Bitmap;
        public bool[,] Skelet1Hitbox = null;

        public int Skelet1_X = 0;
        public int Skelet1_Y = 0;

        public Point Position { get; set; }
        public Image Image { get; set; }
        public bool[,] Hitbox { get; set; }
        public new string Name { get; set; }

        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }

        public Skelet1(int x, int y, IGameEngine engine) : base(engine)
        {
            
            Location = new Point(x, y);
            this.DoubleBuffered = true;
            Skelet1Image = Properties.Resources.Skelet_1400x1400;
            Skelet1Bitmap = new Bitmap(Skelet1Image, 64, 64);
            //Location = new Point(0, 0);
            Skelet1Hitbox = HitBoxGenerator.GeneratePixelMask(Skelet1Bitmap);
            Skelet1Bitmap.Dispose();
        }

        public override bool Intersect(ICollidable b)
        {
            if(b.Name == "FireBall")

            if (Math.Abs(Location.X - b.Position.X) <= 40 &&
                Math.Abs(Location.Y - b.Position.Y) <= 40)
            {
                if( HitBoxGenerator.PixelHitTest(b.Hitbox, b.Position, Skelet1Hitbox, Location))
                {
                    return true;                       
                }
            }
            return false;
        }

        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(Skelet1Image, pt.X, pt.Y, 64, 64); // mit Alphakanal!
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
                Skelet1_X = pt.X;
                Skelet1_Y = pt.Y;
            }
            else
            {
                pt.X = x;
                pt.Y = y;

                Location = new Point(pt.X, pt.Y);
                Skelet1_X = pt.X;
                Skelet1_Y = pt.Y;
            }
        }

        public override void GameUpdate()
        {
            MoveTowards(Core.Player_x, Core.Player_y, speed);
            InitializeComponent("Skelet1", Skelet1Hitbox, Location, Skelet1Image);
        }
    }
}
