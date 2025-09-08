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
    public partial class Form1 : Form, IGameEngine
    {
        
        private List<GameObject> gameObjects = new List<GameObject>();        
        public static List<GameObject> gameObjectsRemove = new List<GameObject>();

        private static readonly Random r = new Random();
        public List<GameObject> Gameobjects => gameObjects;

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

            Skelet1 skelet = new Skelet1(1, 1, this);
            Controls.Add(skelet);
            gameObjects.Add(skelet);

            Player player = new Player(this);
            Controls.Add(player);
            gameObjects.Add(player);

            BotGatherer bot = new BotGatherer(this);
            Controls.Add(bot);
            gameObjects.Add(bot);

            Baum ba = new Baum(200,200,this);
            Controls.Add(ba);

            this.DoubleBuffered = true;

            GameObject obj = new GameObject(this);
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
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
            if (e.Button == MouseButtons.Left)
            {
                SpawnGameObject(new FireBall(this));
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

            if (this.WindowState == FormWindowState.Minimized)
            {
                timerupdate.Stop(); // Spiel pausieren
            }
            else if (this.WindowState == FormWindowState.Normal)
            {
                timerupdate.Start(); // Spiel fortsetzen
            }
            // Beispiel: Ausgabe in einem Label anzeigen
        }
       
        public void SpawnGameObject(GameObject go)
        {
            Controls.Add(go);
            gameObjects.Add(go);
        }

        private void Tree_Generate()
        {

        }

        private void GUpdate(object sender, EventArgs e)
        {
            Tree_Generate();
          
            List<ICollidable> collidables = gameObjects.OfType<ICollidable>().ToList();

            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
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
