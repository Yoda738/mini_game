using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game.GameObjects
{
    public class Coin : GameObject

    {
        public bool destruct = false;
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
            InitializeComponent();
            this.DoubleBuffered = true;
            shroomsimage = Properties.Resources.collectable_shrooms;
            shroomsBitmap = new Bitmap(shroomsimage,24,24);
            shroomsHitBox = HitBoxGenerator.GeneratePixelMask(shroomsBitmap);
            shroomsBitmap.Dispose();
        }

        private void InitializeComponent()
        {
            //this.SuspendLayout();
            // 
            // Coin
            // 
            //this.BackColor = System.Drawing.Color.Transparent;
            //this.Name = "Coin";
            //this.Size = new System.Drawing.Size(10, 10);
            //this.ResumeLayout(false);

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
                destruct = true;
            }
            if (Core.Form1Y < pt.Y)
            {
                destruct = true;
            }

        }
    }
}
