using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;

namespace mini_game.Gameobjects
{
    public class Unit : Control
    {

        public Unit() 
        {

        }

        public virtual void game()
        {
            Debug.WriteLine("This is update of Unit");

        }
    }

    public class MySpecialUnit : Unit
    {
        public override void game()
        {
            base.game();
            Debug.WriteLine("This is specialized update of MySpecialUnit");
        }
    }

    public class DemoClass
    {
        public DemoClass()
        {
            List<Unit> myUnits = new List<Unit>();
            myUnits.Add(new Unit());
            myUnits.Add(new MySpecialUnit());

            foreach (var unit in myUnits) unit.game();
        }
    }
}
