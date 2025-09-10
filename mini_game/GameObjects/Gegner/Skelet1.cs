using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace mini_game.GameObjects.Gegner
{
    public class Skelet1 : GameObject, ICollidable, IForm
    {
        private int speed = 4;
        public Image Skelet1Image;
        private Bitmap Skelet1Bitmap;
        public bool[,] Skelet1Hitbox = null;

        public int Skelet1_X = 0;
        public int Skelet1_Y = 0;

        private int Widtht = 800;
        private int Hight = 450;

        int IForm.Widtht => form.Widtht;
        int IForm.Hight => form.Hight;

        private IClickable input;
        private IForm form;
        private ICollidable collidable;

        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }

        public Skelet1(int x, int y,IForm form, IClickable input, IGameEngine engine) : base(engine)
        {
            this.collidable = collidable; 
            this.input = input;
            this.form = form;
            Widtht = form.Widtht;
            Hight = form.Hight;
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

        public override void Spawn()
        {
            Skelet1_Generate(10);
        }

        private static readonly Random r = new Random();
        public void Skelet1_Generate(int Max)
        {
           
            // Optional: Anzahl Skelet1 begrenzen (z.B. max 10 im Spiel)
            int anzahlSkelette = GameEngine.Gameobjects.OfType<Skelet1>().Count();

            if (anzahlSkelette >= Max)
                return;

            int playerRangeMinX = Core.Player_x - 100;
            int playerRangeMaxX = Core.Player_x + 100;
            int playerRangeMinY = Core.Player_y - 100;
            int playerRangeMaxY = Core.Player_y + 100;
            int x, y;

            // X wählen, nicht im Spielerbereich
            if (r.Next(2) == 0)
                x = r.Next(14, Math.Max(14, playerRangeMinX));
            else
                x = r.Next(Math.Min(playerRangeMaxX, Widtht), Widtht);

            // Y analog dazu
            if (r.Next(2) == 0)
                y = r.Next(14, Math.Max(14, playerRangeMinY));
            else
                y = r.Next(Math.Min(playerRangeMaxY, Hight), Hight);

            GameEngine.SpawnGameObject(new Skelet1(x, y,form,input, GameEngine));
        }
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            Skelet1Image.Dispose();
        }

        public void Formresize(int width, int hight)
        {
            Width = width;
            Hight = hight;
        }
    }
}
