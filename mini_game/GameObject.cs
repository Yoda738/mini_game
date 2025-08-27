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

        /// <summary>
        /// Führt alle spielrelevanten Updates pro Frame aus:
        /// - Spieler-Updates
        /// - Kollisionen
        /// - Entfernen von Objekten
        /// </summary>
        public virtual void GameUpdate()
        {
            Debug.WriteLine("1");

            try
            {
                foreach (FireBall f in Core.FireBalllist)
                {
                    // Kontrolieren ob FireBall no exestieren sollte
                    f.Update();
                    if (f.Destruct)
                    {
                        fireballsToRemove.Add(f);
                    }
                }

                    foreach (Player player in Core.player)
                {
                    player.Update();
                }
                foreach (Skelet1 skelet in Core.SkeletList)
                {
                    skelet.Update();
                }

                foreach (BotGatherer bots in Core.bots)
                {
                    bots.Update();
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
                   
                    FireBallpos = new Point(f.FireBall_X, f.FireBall_Y);

                    if (Math.Abs(Skelet1pos.X - FireBallpos.X) <= 30 &&
                        Math.Abs(Skelet1pos.Y - FireBallpos.Y) <= 30)
                    {
                        if (HitBoxGenerator.PixelHitTest(f.FireBallHitbox, FireBallpos, s.Skelet1Hitbox, Skelet1pos))
                        {
                            Skelet1ToRemove.Add(s);
                            fireballsToRemove.Add(f);
                            break; // Treffer erkannt → Fireball wird entfernt
                        }
                    }
                }
            }

            foreach (FireBall fireBall in fireballsToRemove)
            {
                Core.FireBalllist.Remove(fireBall);
                Controls.Remove(fireBall);
                fireBall.fireballImage.Dispose();
                fireBall.Dispose();
            }

            foreach (Skelet1 s in Skelet1ToRemove)
            {
                Core.SkeletList.Remove(s);
                Controls.Remove(s);
                s.Skelet1Image.Dispose();
                s.Dispose();
            }

        }
        private void Coin_Vollect()
        {
            List<Coin> coinsToRemove = new List<Coin>();
            foreach (Coin coin in Core.Coinlist)
            {
                Shroompos = new Point(coin.Shroom_X, coin.Shroom_Y);
                coin.Selfdestruct(); // Autodestroy (z. B. Zeitablauf)

                if (coin.destruct)
                {
                    coinsToRemove.Add(coin);
                    continue;
                }

                // Spieler sammelt Coin
                foreach (Player p in Core.player)
                {
                    Playerpos = new Point(Core.Player_x, Core.Player_y);

                    if (Math.Abs(Playerpos.X - Shroompos.X) <= 45 &&
                        Math.Abs(Playerpos.Y - Shroompos.Y) <= 45)
                    {
                        if (HitBoxGenerator.PixelHitTest(p.PlayerHitbox, Playerpos, coin.shroomsHitBox, Shroompos))
                        {
                            coinsToRemove.Add(coin);
                            Core.Coins++;
                            break;
                        }
                    }
                }

                // Bot sammelt Coin
                foreach (BotGatherer b in Core.bots)
                {
                    Botpos = new Point(Core.Bot_x, Core.Bot_y);

                    if (Math.Abs(Botpos.X - Shroompos.X) <= 50 &&
                        Math.Abs(Botpos.Y - Shroompos.Y) <= 50)
                    {
                        if (HitBoxGenerator.PixelHitTest(b.BotHitbox, Botpos, coin.shroomsHitBox, Shroompos))
                        {
                            coinsToRemove.Add(coin);
                            Core.Coins++;
                            break;
                        }
                    }
                }
            }

            foreach (Coin coin in coinsToRemove)
            {
                Core.Coinlist.Remove(coin);
                Controls.Remove(coin);
                coin.shroomsimage.Dispose();
                coin.Dispose();
            }
        }

    }
}

