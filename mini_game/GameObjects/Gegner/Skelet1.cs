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
    public class Skelet1 : EnemyBase
    {
        public Skelet1(int x, int y, IClickable input, IGameEngine engine)
            : base(
                x,
                y,
                input,
                engine,
                Properties.Resources.Skelet_1400x1400, // Bild aus Ressourcen
                "Skelet1",                             // Name des Gegners
                4                                      // Geschwindigkeit
            )
        {
            // Falls Skelet1 etwas eigenes braucht, hier ergänzen.
        }
    }
}
