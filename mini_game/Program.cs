using System;

namespace mini_game
{
    // "static class" = a class you never create an object from.
    // It only holds static methods, like Main here.
    static class Program
    {
        /// <summary>
        /// The main entry point of the application. The program starts here.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // "using" makes sure the game is cleaned up (Dispose) when it ends.
            using (var game = new MiniGame())
            {
                game.Run(); // starts the game loop: Update() and Draw() over and over
            }
        }
    }
}
