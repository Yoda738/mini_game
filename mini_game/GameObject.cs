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
        public IGameEngine GameEngine { get; }

        public Point Position { get; set; }
        public bool[,] Hitbox { get; set; }
        public Image Image { get; set; }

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

