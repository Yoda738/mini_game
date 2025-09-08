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
using mini_game.Gameobjects;
using mini_game.Gameobjects.Gegner;
using mini_game;



namespace mini_game
{
    public partial class Form1 : Form, IGameEngine
    {
        
        private List<GameObject> gameObjects = new List<GameObject>();        
        public static List<GameObject> gameObjectsRemove = new List<GameObject>();
        

        public Form1()
        {
            InitializeComponent();
            timerupdate.Start();

            this.Resize += Form1_Resize;

            KeyPreview = true;

            BotGatherer b = new BotGatherer(this);

            Coin coin = new Coin(1,1,this);
            Controls.Add(coin);
            gameObjects.Add(coin);

            Player player = new Player(this);
            Controls.Add(player);
            gameObjects.Add(player);

            Baum ba = new Baum(200,200,this);
            Controls.Add(ba);

            this.DoubleBuffered = true;

            GameObject obj = new GameObject(this);


        }
        
        private static readonly Random r = new Random();

        public List<GameObject> Gameobjects => throw new NotImplementedException();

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
                FireBall f = new FireBall(this);

            }

        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.DarkGreen); // Hintergrund

            try
            {
                foreach (var fb in gameObjects)
                    fb.Draw(g); // Zeichnet mit Alpha
            }
            catch { }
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



        

        public void SpawnGameObject(GameObject go)
        {
            Controls.Add(go);
            gameObjects.Add(go);
        }

        private void Tree_Generate()
        {

        }


        public void AddCoin()
        {
            label1.Text = $"{Core.Coins} Coins";
        }



        private void SkeletSpaner(List<GameObject> objekte, int Max)
        {
            // Optional: Anzahl Skelet1 begrenzen (z.B. max 10 im Spiel)
            int anzahlSkelette = gameObjects.OfType<Skelet1>().Count();
            if (anzahlSkelette >= Max)
                return;

            int playerRangeMinX = Core.Player_x - 100;
            int playerRangeMaxX = Core.Player_x + 100;
            int playerRangeMinY = Core.Player_y - 100;
            int playerRangeMaxY = Core.Player_y + 100;
            int x, y;

            // X wählen, nicht im Spielerbereich
            if (r.Next(2) == 0)
                x = r.Next(14, Math.Max(14, playerRangeMinX));
            else
                x = r.Next(Math.Min(playerRangeMaxX, Core.Form1X), Core.Form1X);

            // Y analog dazu
            if (r.Next(2) == 0)
                y = r.Next(14, Math.Max(14, playerRangeMinY));
            else
                y = r.Next(Math.Min(playerRangeMaxY, Core.Form1Y), Core.Form1Y);

            Skelet1 s = new Skelet1(x, y,this); // Objekt erzeugen
;            // Liste updaten
        }



        private void GUpdate(object sender, EventArgs e)
        {
            Debug.WriteLine($"gameObjects.Count = {gameObjects.Count}");
            Tree_Generate();
            AddCoin();
            SkeletSpaner(gameObjects,10);

            

            List<ICollidable> collidables = gameObjects.OfType<ICollidable>().ToList();

            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
                Debug.WriteLine("Test");
                gameObjects[i].GameUpdate();
                gameObjects[i].Spawn();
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
                        gameObjectsRemove.Add((GameObject)a);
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
