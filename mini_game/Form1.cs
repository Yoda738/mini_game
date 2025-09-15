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
    public partial class Form1 : Form, IGameEngine, IClickable, IKeyboardUser, IForm
    {
        
        private List<GameObject> gameObjects = new List<GameObject>();        
        public static List<GameObject> gameObjectsRemove = new List<GameObject>();
        public List<GameObject> Gameobjects => gameObjects;


        public int mouseX = 0;
        public int mouseY = 0;

        public int Widtht => widtht;
        public int Hight => height;

        public int widtht = 800;
        public int height = 450;

        private readonly IClickable _clickable;

        public Form1(IClickable clickable)
        {
            _clickable = clickable;
            Formresize(widtht, height);
            InitializeComponent();

            timerupdate.Start();

            this.Resize += Form1_Resize;

            KeyPreview = true;
            GameObject obj = new GameObject(this);

 //           FireBall f = new FireBall(1,1,this,this);
//            gameObjects.Add(f);
            Coin c = new Coin(1, 1,this,this, this);
            gameObjects.Add(c);


            SpawnGameObject(new Player(this, this));
            SpawnGameObject(new BotGatherer(this));

            var skSpawner = new SkeletSpawner(this, this);
            SpawnGameObject(skSpawner);
            gameObjects.Add(skSpawner);

            var fbSpawner = new FireballSpawner(this);
            SpawnGameObject(fbSpawner);
            gameObjects.Add(fbSpawner);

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

        public void OnKeyDown(Keys key)
        {
            foreach (var go in gameObjects)
            {
                if (go is IKeyboardUser keyboardUser)
                {
                    keyboardUser.OnKeyDown(key);
                }
            }
        }


        private void OnKeyUp(object sender, KeyEventArgs e)
        {
            OnKeyUP(e.KeyCode);
        }

        public void OnKeyUP(Keys key)
        {
            foreach (var go in gameObjects)
            {
                if (go is IKeyboardUser keyboardUser)
                {
                    keyboardUser.OnKeyUP(key);
                }
            }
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
            for (int i = gameObjects.Count-1; i >= 0; i--)
            {
                var go = gameObjects[i]; // aktuelles Objekt holen
                if (go is IClickable clickable)
                {
                    clickable.OnClick(button, x, y);
                }
            }
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.DarkGreen); // Hintergrund

            try
            {
                for (int i = 1; i < gameObjects.Count; i++)
                {
                    gameObjects[i].Draw(g); // Zeichnet mit Alpha
                }
            }
            catch { }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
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
            foreach (var go in gameObjects)
            {
                if (go is IForm form)
                {
                    form.Formresize(width,hight);
                }
            }
            widtht = width;
            height = hight;
    }
        public void SpawnGameObject(GameObject go)
        {
           // Controls.Add(go);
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

            for (int i = 1; i < collidables.Count; i++)
            {
                
                for (int j = 1; j < collidables.Count; j++)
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
