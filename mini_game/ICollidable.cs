using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game
{
    public interface ICollidable
    {
        bool[,]Hitbox { get; set; }
        string Name { get; set; }
        bool Intersect(ICollidable b);
    }
}
