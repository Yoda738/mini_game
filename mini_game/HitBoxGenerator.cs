using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace mini_game
{
    // Pixel-perfect collision: only visible pixels count, not the whole rectangle.
    // STATIC CLASS: only has static methods, called like HitBoxGenerator.PixelHitTest(...)
    public static class HitBoxGenerator
    {
        // Creates a 2D array (bool[x, y]): true where the image has a visible pixel.
        public static bool[,] GeneratePixelMask(Texture2D image)
        {
            bool[,] mask = new bool[image.Width, image.Height];
            Color[] pixels = new Color[image.Width * image.Height];
            image.GetData(pixels);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = pixels[y * image.Width + x];
                    mask[x, y] = pixel.A != 0; // A = alpha (transparency), 0 = invisible
                }
            }

            return mask;
        }

        public static bool PixelHitTest(bool[,] maskA, Point positionA, bool[,] maskB, Point positionB)
        {
            int widthA = maskA.GetLength(0);
            int heightA = maskA.GetLength(1);
            int widthB = maskB.GetLength(0);
            int heightB = maskB.GetLength(1);

            // Calculate the overlapping area (intersection of the two bounding boxes).
            // If they don't overlap, the loops below don't run at all.
            int startX = Math.Max(positionA.X, positionB.X);
            int startY = Math.Max(positionA.Y, positionB.Y);
            int endX = Math.Min(positionA.X + widthA, positionB.X + widthB);
            int endY = Math.Min(positionA.Y + heightA, positionB.Y + heightB);

            for (int y = startY; y < endY; y++)
            {
                for (int x = startX; x < endX; x++)
                {
                    bool pixelA = maskA[x - positionA.X, y - positionA.Y];
                    bool pixelB = maskB[x - positionB.X, y - positionB.Y];

                    if (pixelA && pixelB)
                    {
                        return true; // pixel collision
                    }
                }
            }

            return false; // no collision
        }
    }
}
