using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using mini_game.GameObjects;
using mini_game.GameObjects.Gegner;

namespace mini_game
{
    public class GameObject : Control
    {

        List<FireBall> fireballsToRemove = new List<FireBall>();
        List<Skelet1> Skelet1ToRemove = new List<Skelet1>();
        public IGameEngine GameEngine { get; }

        public GameObject(IGameEngine parentEngine)
        {
            // Konstruktor – leer (noch keine Initialisierung nötig)
            GameEngine = parentEngine;
        }


        public virtual void GameUpdate()
        {

        }

        public virtual void Spawn()
        {

        }

        private void PVE_Update()
        {


         }
        private void Coin_Vollect()
        {
        }

        public virtual void Draw(Graphics g)
        {
            // Basismethode, ggf. leer oder mit Standardlogik
        }

        public virtual bool Intersect(ICollidable other)
        {
            return false;
        }
    }
}

