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
        void OnClick(MouseButtons button,int x, int y);
    }

    public interface IKeyboardUser
    {
        void OnKeyDown(Keys key);
        void OnKeyUP(Keys key);
    }

    public interface IForm
    {
        int Widtht { get; }
        int Hight { get; }
        void Formresize(int width, int hight);
    }
}
