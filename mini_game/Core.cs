using mini_game.GameObjects;
using mini_game.GameObjects.Gegner;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mini_game
{
    public static class Core
    {
        // Input Keys
        public readonly static Keys KeyUp = Keys.W;
        public readonly static Keys KeyDown = Keys.S;
        public readonly static Keys KeyLeft = Keys.A;
        public readonly static Keys KeyRight = Keys.D;

        // Movement
        public static bool IsUp = false;
        public static bool IsDown = false;
        public static bool IsLeft = false;
        public static bool IsRight = false;

        // Stats
        public static List<Coin> Coinlist = new List<Coin>();
        public static int Coins = 0;

        public static int Mouse_x = 0;
        public static int Mouse_y = 0;

        public static bool Mouse_R = false;
        public static bool Mouse_L = false;

        public static int Player_x = 0;
        public static int Player_y = 0;

        public static int Bot_x = 0;
        public static int Bot_y = 0;

       



        public static List<FireBall> FireBalllist = new List<FireBall>();
        public static bool SelfeDestruct = false;

        public static List<BotGatherer> bots = new List<BotGatherer>();

        public static List<Player> player = new List<Player>();

        public static List<Skelet1> SkeletList = new List<Skelet1>();

        public static List<Baum> BaumList = new List<Baum>();

        public static int Form1X = 800;
        public static int Form1Y = 450;

    }
}
