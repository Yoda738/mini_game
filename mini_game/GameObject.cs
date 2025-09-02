using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using mini_game.GameObjects;
using mini_game.GameObjects.Gegner;

namespace mini_game
{
    public class GameObject : Control 
    {
        // Positionen temporärer Objekte
        private Point Playerpos;
        private Point Botpos;
        private Point Shroompos;
        private Point Skelet1pos;
        private Point FireBallpos;

        List<FireBall> fireballsToRemove = new List<FireBall>();
        List<Skelet1> Skelet1ToRemove = new List<Skelet1>();
        public GameObject()
        {
            // Konstruktor – leer (noch keine Initialisierung nötig)
        }
        public virtual void GameUpdate()
        {
            Debug.WriteLine("1");

            try
            {
                foreach (FireBall f in Core.FireBalllist)
                {
                    // Kontrolieren ob FireBall no exestieren sollte
                    if (f.Destruct)
                    {
                        fireballsToRemove.Add(f);
                    }
                }

                Coin_Vollect();
                PVE_Update();                
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Update error: {ex.Message}");
            }
        }

        private void PVE_Update()
        {
            

            foreach (Skelet1 s in Core.SkeletList)
            {
                Skelet1pos = new Point(s.Skelet1_X, s.Skelet1_Y);

                foreach (FireBall f in Core.FireBalllist)
                {
                    // Kontrolieren ob FireBall no exestieren sollte

                    if (s.Intersects(f))
                    {
                        Skelet1ToRemove.Add(s);
                        fireballsToRemove.Add(f);
                        break;
                    }
                }
            }

            foreach (FireBall fireBall in fireballsToRemove)
            {
                Core.FireBalllist.Remove(fireBall);
                Controls.Remove(fireBall);
                fireBall.fireballImage.Dispose();
                fireBall.Dispose();
                Form1.gameObjectsRemove.Add(fireBall);
            }

            foreach (Skelet1 s in Skelet1ToRemove)
            {
                Core.SkeletList.Remove(s);
                Controls.Remove(s);
                s.Skelet1Image.Dispose();
                s.Dispose();
                Form1.gameObjectsRemove.Add(s);
            }

        }
        private void Coin_Vollect()
        {
            List<Coin> coinsToRemove = new List<Coin>();
            foreach (Coin coin in Core.Coinlist)
            {
                coin.Selfdestruct();
            }


                foreach (Coin coin in coinsToRemove)
            {
                Core.Coinlist.Remove(coin);
                Controls.Remove(coin);
                coin.shroomsimage.Dispose();
                coin.Dispose();
                Form1.gameObjectsRemove.Add(coin);
            }
        }

        public virtual bool Intersect(ICollidable other)
        {
            return false;
        }
    }
}

