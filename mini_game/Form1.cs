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
    public partial class Form1 : Form, IGameEngine, IClickable
    {
        
        private List<GameObject> gameObjects = new List<GameObject>();        
        public static List<GameObject> gameObjectsRemove = new List<GameObject>();
        public List<GameObject> Gameobjects => gameObjects;

        public bool IsUp => isUp;
        public bool IsDown => isDown;
        public bool IsLeft => isLeft;
        public bool IsRight => isRight;
        public bool Mouse_R => throw new NotImplementedException();
        public bool Mouse_L => throw new NotImplementedException();

        public bool isUp = false;
        public bool isDown = false;
        public bool isRight = false;
        public bool isLeft = false;

        public Form1()
        {
            InitializeComponent();
            timerupdate.Start();

            this.Resize += Form1_Resize;

            KeyPreview = true;

            SpawnGameObject(new Coin(1,1,this));
            SpawnGameObject(new Skelet1(1, 1, this));
            SpawnGameObject(new Player(this, this));
            SpawnGameObject(new BotGatherer(this));

            Baum ba = new Baum(200,200,this);
            Controls.Add(ba);

            this.DoubleBuffered = true;

            GameObject obj = new GameObject(this);
        }
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.W)
                    isUp = true;
                if (e.KeyCode == Keys.S)
                    isDown = true;
                if (e.KeyCode == Keys.D)
                    isRight = true;
                if (e.KeyCode == Keys.A)
                    isLeft = true;
            }
            catch (Exception ex)
            {
                // Optional: nur zum Debuggen – nicht in Produktivcode spammen
                Debug.WriteLine("Fehler in OnKeyDown: " + ex.Message);
            }
        }
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
                isUp = false;
            if (e.KeyCode == Keys.S)
                isDown = false;
            if (e.KeyCode == Keys.D)
                isRight = false;
            if (e.KeyCode == Keys.A)
                isLeft = false;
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

        private void GUpdate(object sender, EventArgs e)
        {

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

        public void OnClick()
        {
            throw new NotImplementedException();
        }
    }
}
