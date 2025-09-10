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
        public bool Mouse_R => mouse_R;
        public bool Mouse_L => mouse_L;

        public int MouseX => mouseX;
        public int MouseY => mouseY;
        public int Widtht => widtht;
        public int Hight => height;

        public bool isUp = false;
        public bool isDown = false;
        public bool isRight = false;
        public bool isLeft = false;
        public bool mouse_R = false;
        public bool mouse_L = false;

        public int mouseX = 0;
        public int mouseY = 0;

        public int widtht = 800;
        public int height = 450;


        private readonly IClickable _clickable;

        public Form1(IClickable clickable)
        {
            _clickable = clickable;
            
            InitializeComponent();

            timerupdate.Start();

            this.Resize += Form1_Resize;

            KeyPreview = true;
            GameObject obj = new GameObject(this);

            FireBall f = new FireBall(this,this);
            gameObjects.Add(f);
            Coin c = new Coin(1, 1,this, this);
            gameObjects.Add(c);
            Skelet1 s = new Skelet1(1, 1,this, this);
            gameObjects.Add(s);

            SpawnGameObject(new Player(this,this));
            SpawnGameObject(new BotGatherer(this));

            Baum ba = new Baum(200,200,this);
            Controls.Add(ba);

            this.DoubleBuffered = true;

           
        }

        public Form1()
        {
        }

        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            OnKeyDown(e.KeyCode);
        }
        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            OnKeyUP(e.KeyCode);
        }

        public void OnKeyDown(Keys key)
        {
            try
            {
                if (key == Keys.W)
                    isUp = true;
                if (key == Keys.S)
                    isDown = true;
                if (key == Keys.D)
                    isRight = true;
                if (key == Keys.A)
                    isLeft = true;
            }
            catch (Exception ex)
            {
                // Optional: nur zum Debuggen – nicht in Produktivcode spammen
                Debug.WriteLine("Fehler in OnKeyDown: " + ex.Message);
            }
        }

        public void OnKeyUP(Keys key)
        {
            if (key == Keys.W)
                isUp = false;
            if (key == Keys.S)
                isDown = false;
            if (key == Keys.D)
                isRight = false;
            if (key == Keys.A)
                isLeft = false;
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
           // Core.Mouse_x = e.X;
           // Core.Mouse_y = e.Y;
        }

        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            OnClick(e.Button, e.X, e.Y); // hier X und Y mit übergeben
        }

        public void OnClick(MouseButtons button, int x, int y)
        {
            if (button == MouseButtons.Left)
            {
                mouse_L = true;
                mouseX = x;
                mouseY = y;

                // hier kannst du mouseX und mouseY weiterverwenden
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.DarkGreen); // Hintergrund

            try
            {
                for (int i = 3; i < gameObjects.Count; i++)
                {
                    gameObjects[i].Draw(g); // Zeichnet mit Alpha
                }
            }
            catch { }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            // Aktuelle Fensterhöhe
            Formresize(this.Width, this.Height);

 /*           if (this.WindowState == FormWindowState.Minimized)
            {
                timerupdate.Stop(); // Spiel pausieren
            }
            else if (this.WindowState == FormWindowState.Normal)
            {
                timerupdate.Start(); // Spiel fortsetzen
            }
 */           // Beispiel: Ausgabe in einem Label anzeigen
        }
        public void Formresize(int width, int hight)
        {
            height = hight;
            widtht = width;
        }
        public void SpawnGameObject(GameObject go)
        {
           // Controls.Add(go);
            gameObjects.Add(go);
            mouse_L = false;
        }

        private void GUpdate(object sender, EventArgs e)
        {

            List<ICollidable> collidables = gameObjects.OfType<ICollidable>().ToList();

            for (int i = gameObjects.Count - 1; i >= 0; i--)
            {
                gameObjects[i].GameUpdate();
                gameObjects[i].Spawn();
            }

            for (int i = 3; i < collidables.Count; i++)
            {
                
                for (int j = 3; j < collidables.Count; j++)
                {
                    ICollidable a = collidables[i];
                    ICollidable b = collidables[j];
                    

                    if (a.Intersect(b))
                    {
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
