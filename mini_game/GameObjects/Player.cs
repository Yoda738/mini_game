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
     public class Player : Unit
    {
        private short speed = 5;
        public Image wizzardImage;
        public bool[,] PlayerHitbox = null;
        private Bitmap wizzardBitmap;

        private void InitializeComponent()
        {
            //this.SuspendLayout();
            // 
            // Player
            // 
            //this.BackColor = System.Drawing.Color.Transparent;
            //this.ForeColor = System.Drawing.Color.Transparent;
            // this.Name = "Player";
            //this.Size = new System.Drawing.Size(10, 10);
            // this.ResumeLayout(false);


        }

        public Player()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            wizzardImage = Properties.Resources.wizzard;
            wizzardBitmap = new Bitmap(wizzardImage,64,64);
            Location = new Point(0, 0);
            PlayerHitbox = HitBoxGenerator.GeneratePixelMask(wizzardBitmap);
            wizzardBitmap.Dispose();
        }

        public void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(wizzardImage, pt.X, pt.Y, 64, 64); // mit Alphakanal!
        } 

        public new void Update()
        {
           
            Debug.WriteLine("2");
            Debug.WriteLine("Move");
            Point pt = Location;

            if (Core.IsUp)
            {
                Top -= speed;
                Core.Player_y = Top;
                Debug.WriteLine("up");
            }
            if (Core.IsDown)
            {
                Top += speed;
                Core.Player_y = Top;
                Debug.WriteLine(pt.X);
            }
            if (Core.IsLeft)
            {
                Left -= speed;
                Core.Player_x = Left;
            }
            if (Core.IsRight)
            {
                Left += speed;
                Core.Player_x = Left;
            }
        }
    }
}
