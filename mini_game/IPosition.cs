using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mini_game
{
    public interface IPosition
    {
        int Player_x { get; }
        int Player_y { get; }

        int Bot_x { get; }
        int Bot_y { get; }

        int Form1X { get; }
        int Form1Y { get; }

        int Mouse_x { get; }
        int Mouse_y { get; }
    }
}
