using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game
{
    public interface IClickable
    {
        bool IsUp { get; }
        bool IsDown { get; }
        bool IsLeft { get; }
        bool IsRight { get; }
        bool Mouse_R { get; }
        bool Mouse_L { get; }
        int MouseX { get; }
        int MouseY { get; }
        int Widtht { get; }
        int Hight { get; }
        void OnClick(MouseButtons button,int x, int y);
        void OnKeyDown(Keys key);
        void OnKeyUP(Keys key);
        void Formresize(int width, int hight);
    }
}
