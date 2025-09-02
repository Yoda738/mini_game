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
    public class Coin : GameObject , ICollidable

    {
        public bool Destruct { get; private set; }
        public Image shroomsimage;
        public Bitmap shroomsBitmap;
        public bool[,] shroomsHitBox;
        public bool ImageSet = true; 
        public int Shroom_X = 0;
        public int Shroom_Y = 0;

        public Coin(int x, int y)
        {
            Location = new System.Drawing.Point(x, y);
            Shroom_X = x;
            Shroom_Y = y;          
            this.DoubleBuffered = true;
            shroomsimage = Properties.Resources.collectable_shrooms;
            shroomsBitmap = new Bitmap(shroomsimage,24,24);
            shroomsHitBox = HitBoxGenerator.GeneratePixelMask(shroomsBitmap);
            shroomsBitmap.Dispose();
            InitializeComponent("Coin", shroomsHitBox);
        }

        public override bool Intersect(ICollidable b)
        {
            Debug.WriteLine(b.Name);
            if (b.Name == "Player")
            {
                Point playerPos = new Point(Core.Player_x, Core.Player_y);
                if (Math.Abs(playerPos.X - Location.X) <= 45 &&
                    Math.Abs(playerPos.Y - Location.Y) <= 45)
                {
                    if (HitBoxGenerator.PixelHitTest(b.Hitbox, playerPos, shroomsHitBox, Location))
                    {
                        Destruct = true;
                        return true;
                    }
                }
            }
            if (b is BotGatherer bot)
            {
                Point botPos = bot.Location;
                if (Math.Abs(botPos.X - Location.X) <= 50 &&
                    Math.Abs(botPos.Y - Location.Y) <= 50)
                {
                    if (HitBoxGenerator.PixelHitTest(bot.BotHitbox, botPos, shroomsHitBox, Location))
                    {
                        Destruct = true;
                        return true;
                    }
                }
            }
            return false;
        }

        public bool[,] Hitbox { get; set; }
        public new string Name { get; set; }

        public void InitializeComponent(string name, bool[,] hitbox)
        {
            Name = name;
            Hitbox = hitbox;
        }

        public void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(shroomsimage, pt.X, pt.Y, 24, 24); // mit Alphakanal!
        } 

        public void Selfdestruct()
        {
            Point pt = Location;

            if (Core.Form1X < pt.X)
            {
                Destruct = true;
            }
            if (Core.Form1Y < pt.Y)
            {
                Destruct = true;
            }

        }

    }
}
