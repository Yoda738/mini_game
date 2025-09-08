using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace mini_game.GameObjects
{
    public class BotGatherer : GameObject, ICollidable
    {
        private int speed = 5;
        public Image wizzardRedImage;
        public bool[,] BotHitbox = null;
        private Bitmap wizzardRedBitmap;

        public bool[,] Hitbox { get; set; }
        public  Image Image { get; set; }
        public Point Position { get; set; }
        public new string Name { get; set; }

        public void InitializeComponent(string name, bool[,] hitbox, Point position, Image image)
        {
            Position = position;
            Name = name;
            Hitbox = hitbox;
            Image = image;
        }
        public BotGatherer(IGameEngine engine) : base(engine)
        {
            
            this.DoubleBuffered = true;
            wizzardRedImage = Properties.Resources.wizzardRed;
            wizzardRedBitmap = new Bitmap(wizzardRedImage, 64, 64);
            Location = new Point(0, 0);
            BotHitbox = HitBoxGenerator.GeneratePixelMask(wizzardRedBitmap);
            wizzardRedBitmap.Dispose();
        }



        public override void Draw(Graphics g)
        {
            Point pt = Location;
            g.DrawImage(wizzardRedImage, pt.X, pt.Y, 64, 64); // mit Alphakanal!
        }
        public override void GameUpdate()
        {
            Coin c = GetClosest();

            if(c != null)
            {
                MoveTowards(c.Location.X, c.Location.Y, speed);
                InitializeComponent("Bot", BotHitbox, Location, wizzardRedImage);
            }

        }


        public void MoveTowards(int x, int y, float speed)
        {
            Point pt = Location;

            float tx = x - pt.X;
            float ty = y - pt.Y;
            float length = (float)Math.Sqrt(tx * tx + ty * ty);
            if (length  > speed)
            {
                pt.X = (int)(pt.X + speed * tx / length);
                pt.Y = (int)(pt.Y + speed * ty / length);

                Location = new Point(pt.X, pt.Y);
                Core.Bot_x = pt.X;
                Core.Bot_y = pt.Y;
            }
            else
            {
                pt.X = x;
                pt.Y = y;

                Location = new Point(pt.X, pt.Y);
                Core.Bot_x = pt.X;
                Core.Bot_y = pt.Y;
                
            }
        }
        private Coin GetClosest()
        {
            Coin c = null;
            int distClosest = 9999;
            int anzahlCoin = GameEngine.Gameobjects.OfType<Coin>().Count();

            if (anzahlCoin > 0)
            {
                foreach(var item in GameEngine.Gameobjects.OfType<Coin>())
                {
                    float tx = item.Location.X - Location.X;
                    float ty = item.Location.Y - Location.Y;

                    int lenght = (int)Math.Sqrt(tx * tx + ty * ty);

                    if(lenght < distClosest)
                    {
                        distClosest = lenght;
                        c = item;
                    }
                }     
            }
            return c;
        }
        public override bool Intersect(ICollidable b)
        {
            return false;
        }
    }
}
