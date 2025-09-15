using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game.GameObjects.Gegner
{
    class Skelet2 : UserControl
    {
        public PictureBox pictureBox1;
        private int speed = 2;

        public Skelet2()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.ErrorImage = null;
            this.pictureBox1.Image = global::mini_game.Properties.Resources.Skelet2;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(42, 61);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // Skelet2
            // 
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pictureBox1);
            this.Name = "Skelet2";
            this.Size = new System.Drawing.Size(40, 57);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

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
            }
            else
            {
                pt.X = x;
                pt.Y = y;

                Location = new Point(pt.X, pt.Y);
            }
        }
        private void update(object sender, EventArgs e)
        {
           // MoveTowards(Core.Player_x, Core.Player_y, speed);
        }
    }
}
