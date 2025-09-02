using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using mini_game.GameObjects;
using mini_game.GameObjects.Gegner;
using mini_game;



namespace mini_game
{
    public partial class Form1 : Form
    {
        
        private List<GameObject> gameObjects = new List<GameObject>();
        
        public static List<GameObject> gameObjectsRemove = new List<GameObject>();
        

        public Form1()
        {
            InitializeComponent();
            timerupdate.Start();

            this.Resize += Form1_Resize;

            KeyPreview = true;

            BotGatherer b = new BotGatherer();
            Controls.Add(b);
            Core.bots.Add(b);
            gameObjects.Add(b);



            Player player = new Player();
            Controls.Add(player);
            Core.player.Add(player);
            gameObjects.Add(player);

            Baum ba = new Baum(200,200);
            Controls.Add(ba);
            Core.BaumList.Add(ba);

            this.DoubleBuffered = true;

            DemoClass demo = new DemoClass();

            gameObjects.Add(new GameObject());
           // gameObjects.Add(new Player());

        }
        
        private static readonly Random r = new Random();

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            Debug.WriteLine("Key Imput");
            try
            {
                if (e.KeyCode == Core.KeyUp)
                    Core.IsUp = true;
                if (e.KeyCode == Core.KeyDown)
                    Core.IsDown = true;
                if (e.KeyCode == Core.KeyRight)
                    Core.IsRight = true;
                if (e.KeyCode == Core.KeyLeft)
                    Core.IsLeft = true;
            }
            catch (Exception ex)
            {
                // Optional: nur zum Debuggen – nicht in Produktivcode spammen
                Debug.WriteLine("Fehler in OnKeyDown: " + ex.Message);
            }
        }

        private void OnKeyUp(object sender, KeyEventArgs e)
        {

            if (e.KeyCode == Core.KeyUp)
                Core.IsUp = false;
            if (e.KeyCode == Core.KeyDown)
                Core.IsDown = false;
            if (e.KeyCode == Core.KeyRight)
                Core.IsRight = false;
            if (e.KeyCode == Core.KeyLeft)
                Core.IsLeft = false;

        }

        private void Tree_Generate()
        {

            if (Core.BaumList.Count >= 20)
                return;
            
           

        }


        private void Coin_Generate()
        {

            if (Core.Coinlist.Count >= 50)
                return;

            int x = r.Next(14, Core.Form1X);
            int y = r.Next(14, Core.Form1Y);

            Coin coin = new Coin(x, y);
            Controls.Add(coin);
            Core.Coinlist.Add(coin);
            gameObjects.Add(coin);
            label2.Text = $"{Core.Coinlist.Count} Left";
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.DarkGreen); // Hintergrund

            try
            {
                foreach (var fb in Core.BaumList)
                    fb.Draw(g); // Zeichnet mit Alpha

                foreach (var fb in Core.Coinlist)
                    fb.Draw(g); // Zeichnet mit Alpha

                foreach (var fb in Core.player)
                {
                    Debug.WriteLine($"Player Draw: {fb.Location}");
                    fb.Draw(g); // Zeichnet mit Alpha
                }
                foreach (var fb in Core.bots)
                {
                    Debug.WriteLine($"Player Draw: {fb.Location}");
                    fb.Draw(g); // Zeichnet mit Alpha
                }
                foreach (var fb in Core.SkeletList)
                    fb.Draw(g); // Zeichnet mit Alpha

                foreach (var fb in Core.FireBalllist)
                    fb.Draw(g); // Zeichnet mit Alpha

                
            }
            catch { }
        }
    
        public void AddCoin()
        {
            label1.Text = $"{Core.Coins} Coins";
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            Core.Mouse_x = e.X;
            Core.Mouse_y = e.Y;

        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            Debug.WriteLine("Klick");
            if (e.Button == MouseButtons.Left)
            {
                FireBall f = new FireBall();
                Controls.Add(f);
                Core.FireBalllist.Add(f);
                gameObjects.Add(f);
            }

        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            int aktuelleBreite = this.Width;  // Aktuelle Fensterbreite
            int aktuelleHoehe = this.Height;  // Aktuelle Fensterhöhe

            Core.Form1X = aktuelleBreite;
            Core.Form1Y = aktuelleHoehe;
            // Beispiel: Ausgabe in einem Label anzeigen
            Debug.WriteLine($"Breite: {aktuelleBreite} Höhe: {aktuelleHoehe}");
        }

        private void SkeletSpaner()
        {
            if (Core.SkeletList.Count >= 5)
                return;

            int playerRangeMinX = Core.Player_x - 100;
            int playerRangeMaxX = Core.Player_x + 100;
            int playerRangeMinY = Core.Player_y - 100;
            int playerRangeMaxY = Core.Player_y + 100;

            int x;
            int y;

            // X außerhalb des Spielerbereichs wählen
            if (r.Next(2) == 0)
            {
                // Links vom Spieler
                x = r.Next(14, Math.Max(14, playerRangeMinX));
            }
            else
            {
                // Rechts vom Spieler
                x = r.Next(Math.Min(playerRangeMaxX, Core.Form1X), Core.Form1X);
            }

            // Y außerhalb des Spielerbereichs wählen
            if (r.Next(2) == 0)
            {
                // Über dem Spieler
                y = r.Next(14, Math.Max(14, playerRangeMinY));
            }
            else
            {
                // Unter dem Spieler
                y = r.Next(Math.Min(playerRangeMaxY, Core.Form1Y), Core.Form1Y);
            }

            // Skelett erstellen
            Skelet1 s = new Skelet1(x, y);
            Controls.Add(s);
            Core.SkeletList.Add(s);
            gameObjects.Add(s);
        }



        private void GUpdate(object sender, EventArgs e)
        {
            Debug.WriteLine("update");
            Coin_Generate();
            Tree_Generate();
            AddCoin();
            SkeletSpaner();

            List<ICollidable> collidables = gameObjects.OfType<ICollidable>().ToList();

            foreach (GameObject Object in gameObjects)
            {
                Object.GameUpdate();
            }


            for (int i = 0; i < collidables.Count; i++)
            {
                for (int j = 0; j < collidables.Count; j++)
                {
                    ICollidable a = collidables[i];
                    ICollidable b = collidables[j];

                    if (a.Intersect(b))
                    {
                        Console.WriteLine($"Collision detected between object {i} and object {j}");

                    }
                }
            }


            foreach (GameObject Object in gameObjectsRemove)
            {
                gameObjects.Remove(Object);
                Controls.Remove(Object);
                Object.Dispose();
            }
        }

    private void Ausgabe(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
