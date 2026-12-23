using System;
using System.IO;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace mini_game.Properties
{
    /// <summary>
    /// Replacement for the Windows Forms resources (Properties.Resources).
    /// The images are loaded once at the start and scaled down to the size
    /// the game draws them at (before: new Bitmap(image, 64, 64)).
    /// </summary>
    internal static class Resources
    {
        public static Texture2D Wizard { get; private set; }
        public static Texture2D WizardRed { get; private set; }
        public static Texture2D CollectableShrooms { get; private set; }
        public static Texture2D FireBall { get; private set; }
        public static Texture2D Skeleton1 { get; private set; }
        public static Texture2D Skeleton2 { get; private set; }
        public static Texture2D PixelTree { get; private set; }

        public static void Load(GraphicsDevice device)
        {
            Wizard = Load(device, "wizard.png", 64, 64);
            WizardRed = Load(device, "wizardRed.png", 64, 64);
            CollectableShrooms = Load(device, "collectable_shrooms.png", 24, 24);
            FireBall = Load(device, "FireBall.png", 40, 40);
            Skeleton1 = Load(device, "Skeleton1.png", 64, 64);
            Skeleton2 = Load(device, "Skeleton2.png", 64, 64);
            PixelTree = Load(device, "PixelTree.png", 70, 70);
        }

        private static Texture2D Load(GraphicsDevice device, string file, int width, int height)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "Resources", file);
            using (Texture2D source = Texture2D.FromFile(device, path))
            {
                Color[] pixels = new Color[source.Width * source.Height];
                source.GetData(pixels);

                Texture2D result = new Texture2D(device, width, height);
                result.SetData(Downscale(pixels, source.Width, source.Height, width, height));
                return result;
            }
        }

        /// <summary>
        /// Scales an image down: every new pixel is the average of the original pixels under it.
        /// The result uses "premultiplied alpha", which is what SpriteBatch expects.
        /// </summary>
        private static Color[] Downscale(Color[] src, int srcW, int srcH, int dstW, int dstH)
        {
            Color[] dst = new Color[dstW * dstH];

            for (int ty = 0; ty < dstH; ty++)
            {
                int y0 = ty * srcH / dstH;
                int y1 = Math.Max(y0 + 1, (ty + 1) * srcH / dstH);

                for (int tx = 0; tx < dstW; tx++)
                {
                    int x0 = tx * srcW / dstW;
                    int x1 = Math.Max(x0 + 1, (tx + 1) * srcW / dstW);

                    long r = 0, g = 0, b = 0, a = 0;
                    for (int y = y0; y < y1; y++)
                    {
                        for (int x = x0; x < x1; x++)
                        {
                            Color c = src[y * srcW + x];
                            r += c.R * c.A;
                            g += c.G * c.A;
                            b += c.B * c.A;
                            a += c.A;
                        }
                    }

                    long count = (long)(x1 - x0) * (y1 - y0);
                    dst[ty * dstW + tx] = new Color(
                        (int)(r / 255 / count),
                        (int)(g / 255 / count),
                        (int)(b / 255 / count),
                        (int)(a / count));
                }
            }

            return dst;
        }
    }
}
