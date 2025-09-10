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
     public class Player : GameObject, ICollidable, IKeyboardUser
    {
        private short speed = 5;
        public Image wizzardImage;
        public bool[,] PlayerHitbox = null;
        private Bitmap wizzardBitmap;

        private IClickable input;
        public ICollidable collide;

        private bool IsUp = false;
        private bool IsDown = false;
        private bool IsLeft = false;
        private bool IsRight = false;


        // public string Name { get; set; }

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
            Point pt = Location;

            if (IsUp) pt.Y -= speed;
            if (IsDown) pt.Y += speed;
            if (IsLeft) pt.X -= speed;
            if (IsRight) pt.X += speed;
            
            // Optional – wird durch Änderung von Left/Top automatisch aktualisiert
            Location = pt;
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

        public void OnKeyDown(Keys key)
        {
            if (key == Keys.W) IsUp = true;
            if (key == Keys.S) IsDown = true;
            if (key == Keys.A) IsLeft = true;
            if (key == Keys.D) IsRight = true;
        }

        public void OnKeyUP(Keys key)
        {
            if (key == Keys.W) IsUp = false;
            if (key == Keys.S) IsDown = false;
            if (key == Keys.A) IsLeft = false;
            if (key == Keys.D) IsRight = false;
        }
    }
}
