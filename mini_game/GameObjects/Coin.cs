using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace mini_game.GameObjects
{
    public class Coin : GameObject , ICollidable, IForm

    {
        public bool Destruct { get; private set; }
        public Image shroomsimage;
        public Bitmap shroomsBitmap;
        public bool[,] shroomsHitBox;
        public bool ImageSet = true; 
        public int Shroom_X = 0;
        public int Shroom_Y = 0;
        private int Hight = 450;
        private int Widtht = 800;

        int IForm.Widtht => form.Widtht;
        int IForm.Hight => form.Hight;

        private IForm form;
        private IClickable input;

        public Coin(int x, int y,IForm form, IClickable input, IGameEngine engine) : base(engine)
        {
            this.input = input;
            this.form = form;
            Location = new System.Drawing.Point(x, y);
            Hight = form.Hight;
            Widtht = form.Widtht;
            Shroom_X = x;
            Shroom_Y = y;          
            this.DoubleBuffered = true;
            shroomsimage = Properties.Resources.collectable_shrooms;
            shroomsBitmap = new Bitmap(shroomsimage,24,24);
            shroomsHitBox = HitBoxGenerator.GeneratePixelMask(shroomsBitmap);
            shroomsBitmap.Dispose();
            InitializeComponent("Coin", shroomsHitBox, Location, shroomsimage);
        }


        public override bool Intersect(ICollidable b)
        {
            if (b.Name == "Player" || b.Name == "Bot")
            {
                if (Math.Abs(b.Position.X - Location.X) <= 45 &&
                    Math.Abs(b.Position.Y - Location.Y) <= 45)
                {
                    if (HitBoxGenerator.PixelHitTest(b.Hitbox, b.Position, shroomsHitBox, Location))
                    {
                        return true;
                    }
                }
            }
            if (Destruct == true)
            {
                return true;
            }
            return false;
        }
       
        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }

        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(shroomsimage, pt.X, pt.Y, 24, 24); // mit Alphakanal!
        }

        public override void GameUpdate()
        {           
            Selfdestruct();           
        }

        public override void Spawn()
        {
            Coin_Generate(40);
        }

        private static readonly Random r = new Random();
        public void Coin_Generate( int Max)
        {
            int anzahlCoin = GameEngine.Gameobjects.OfType<Coin>().Count();

            if (anzahlCoin >= Max)
                return;

            int x = r.Next(14, Widtht);
            int y = r.Next(14, Hight);

            Debug.WriteLine($"X {Widtht} Y {Hight}");

            GameEngine.SpawnGameObject(new Coin(x, y,form,input, GameEngine));
        }

        public void Selfdestruct()
        {
            Point pt = Location;

            if (Widtht < pt.X)
            {
                Destruct = true;
            }
            if (Hight < pt.Y)
            {
                Destruct = true;
            }
        }
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            shroomsimage.Dispose();
        }

        public void Formresize(int width, int hight)
        {
            Widtht = width;
            Hight = hight;
        }
    }
}
