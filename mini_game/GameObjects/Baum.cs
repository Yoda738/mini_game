using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game.Gameobjects
{
    public class Baum : GameObject
    {
        public bool destruct = false;
        public Image baumimage;
        public Bitmap baumBitmap;
        public bool[,] baumHitBox;
        public bool ImageSet = true;
        public int baum_X = 0;
        public int baum_Y = 0;

        public Baum(int x, int y, IGameEngine engine) : base(engine)
        {
            Location = new System.Drawing.Point(x, y);
            baum_X = x;
            baum_Y = y;
            InitializeComponent();
            this.DoubleBuffered = true;
            baumimage = Properties.Resources.PixelTree;
            baumBitmap = new Bitmap(baumimage, 70, 70);
            baumHitBox = HitBoxGenerator.GeneratePixelMask(baumBitmap);
            baumBitmap.Dispose();
        }

        private void InitializeComponent()
        {
        }

        public void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(baumimage, pt.X, pt.Y, 70, 70); // mit Alphakanal!
        }

    }


}
