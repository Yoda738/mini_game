using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;
using mini_game.GameObjects.Gegner;

namespace mini_game.GameObjects
{
    class SkeletSpawner : GameObject, IForm
    {

        int IForm.Widtht => form.Widtht;
        int IForm.Hight => form.Hight;

        private int Widtht = 800;
        private int Hight = 450;

        private IForm form;
        private IClickable input;

        public SkeletSpawner(IForm form, IGameEngine engine) : base(engine)
        {
            this.form = form;
                        Widtht = form.Widtht;
            Hight = form.Hight;
        }

        public override void Spawn()
        {

            Skelet1_Generate(10);
        }

        private static readonly Random r = new Random();
        public void Skelet1_Generate(int Max)
        {


            // Optional: Anzahl Skelet1 begrenzen (z.B. max 10 im Spiel)
            int anzahlSkelette = GameEngine.Gameobjects.OfType<Skelet1>().Count();
            anzahlSkelette += GameEngine.Gameobjects.OfType<Skelet2>().Count();

            if (anzahlSkelette >= Max)
                return;

            Point spawnPos = new Point(0, 0);
            foreach (var go in GameEngine.Gameobjects)
            {
                if (go.Name == "Player")
                {
                    spawnPos = go.Position;
                }
            }

            int playerRangeMinX = spawnPos.X - 100;
            int playerRangeMaxX = spawnPos.X + 100;
            int playerRangeMinY = spawnPos.Y - 100;
            int playerRangeMaxY = spawnPos.Y + 100;
            int x, y,s;

            // X wählen, nicht im Spielerbereich
            if (r.Next(2) == 0)
                x = r.Next(14, Math.Max(14, playerRangeMinX));
            else
                x = r.Next(Math.Min(playerRangeMaxX, Widtht), Widtht);

            // Y analog dazu
            if (r.Next(2) == 0)
                y = r.Next(14, Math.Max(14, playerRangeMinY));
            else
                y = r.Next(Math.Min(playerRangeMaxY, Hight), Hight);

            s = r.Next(2);
            if(s == 0)
                GameEngine.SpawnGameObject(new Skelet1(x, y, input, GameEngine));
            if(s == 1)
                GameEngine.SpawnGameObject(new Skelet2(x, y, input, GameEngine));
        }

        public void Formresize(int width, int hight)
        {
            Width = width;
            Hight = hight;
        }
    }
}
