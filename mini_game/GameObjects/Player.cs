using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Windows.Forms;
using mini_game.Gameobjects.Gegner;

namespace mini_game.Gameobjects
{
     public class Player : GameObject, ICollidable
    {
        private short speed = 5;
        public Image wizzardImage;
        public bool[,] PlayerHitbox = null;
        private Bitmap wizzardBitmap;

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

        public Player(IGameEngine engine) : base(engine)
        {
            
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
            Debug.WriteLine($"Player draw Position: {pt.X}, {pt.Y}");
            g.DrawImage(wizzardImage, pt.X, pt.Y, 64, 64); // mit Alphakanal!
        }

        public override void GameUpdate()
        {
            Debug.WriteLine("2");
            Debug.WriteLine("Move");
            Point pt = this.Location;

            if (Core.IsUp)
            {
                pt.Y -= speed;
                Core.Player_y = pt.Y;
                Debug.WriteLine("up");
            }
            if (Core.IsDown)
            {
                pt.Y += speed;
                Core.Player_y = pt.Y;
                Debug.WriteLine(pt.X);
            }
            if (Core.IsLeft)
            {
                pt.X -= speed;
                Core.Player_x = pt.X;
            }
            if (Core.IsRight)
            {
                pt.X += speed;
                Core.Player_x = pt.X;
            }
            Debug.WriteLine($"Player Position: {pt.X}, {pt.Y}");
            // Optional – wird durch Änderung von Left/Top automatisch aktualisiert
            Location = new Point(pt.X, pt.Y);
            InitializeComponent("Player", PlayerHitbox, Location, wizzardImage);
        }

        public override bool Intersect(ICollidable b)
        {
            return false;
        }
    }
}
