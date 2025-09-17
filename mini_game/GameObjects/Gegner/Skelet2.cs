using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace mini_game.GameObjects.Gegner
{
    public class Skelet2 : EnemyBase
    {
        public Skelet2(int x, int y, IClickable input, IGameEngine engine)
            : base(
                x,
                y,
                input,
                engine,
                Properties.Resources.Skelet2, // Bild aus Ressourcen
                "Skelet2",                             // Name des Gegners
                4                                      // Geschwindigkeit
            )
        {
            // Falls Skelet1 etwas eigenes braucht, hier ergänzen.
        }
    }
}
