using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;
using mini_game.GameObjects.Gegner;

namespace mini_game.GameObjects
{
     public class Player : GameObject, ICollidable
    {
        private short speed = 5;
        public Image wizzardImage;
        public bool[,] PlayerHitbox = null;
        private Bitmap wizzardBitmap;

        private IClickable input;
        public ICollidable collide;

        public bool[,] Hitbox { get; set; }
        public Image Image { get; set; }
        public Point Position { get; set; }
        public new string Name { get; set; }

        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }

        public Player(IClickable input, IGameEngine engine) : base(engine)
        {
            this.collide = engine as ICollidable;
            this.input = input;
            this.DoubleBuffered = true;
            wizzardImage = Properties.Resources.wizzard;
            wizzardBitmap = new Bitmap(wizzardImage,64,64);
            Location = new Point(0, 0);
            PlayerHitbox = HitBoxGenerator.GeneratePixelMask(wizzardBitmap);
            wizzardBitmap.Dispose();
            
        }

        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(wizzardImage, pt.X, pt.Y, 64, 64); // mit Alphakanal!
        }

        public override void GameUpdate()
        {
            Point pt = this.Location;


            if (input.IsUp)
            {
                pt.Y -= speed;
                Core.Player_y = pt.Y;
            }
            if (input.IsDown)
            {
                pt.Y += speed;
                Core.Player_y = pt.Y;
            }
            if (input.IsLeft)
            {
                pt.X -= speed;
                Core.Player_x = pt.X;
            }
            if (input.IsRight)
            {
                pt.X += speed;
                Core.Player_x = pt.X;
            }
            // Optional – wird durch Änderung von Left/Top automatisch aktualisiert
            Location = new Point(pt.X, pt.Y);
            InitializeComponent("Player", PlayerHitbox, Location, wizzardImage);
        }

        public override void Spawn()
        {
            base.Spawn();
        }
        public override bool Intersect(ICollidable b)
        {
            return false;
        }
    }
}
