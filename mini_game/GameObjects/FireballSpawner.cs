using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace mini_game.GameObjects
{
    public class FireballSpawner : GameObject, IClickable
    {
        public FireballSpawner(IGameEngine engine) : base(engine)
        {

        }

        public void OnClick(MouseButtons button, int x, int y)
        {
            Point spawnPos = new Point(0,0);
            foreach (var go in GameEngine.Gameobjects)
            {
                if (go.Name == "Player")
                {
                    spawnPos = go.Position;
                }
            }

            if(button == MouseButtons.Left)
            {
                GameEngine.SpawnGameObject(new FireBall(spawnPos,x,y,this, GameEngine));
            }

            
        }


    }
}
