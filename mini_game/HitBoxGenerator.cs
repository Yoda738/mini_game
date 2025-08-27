using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace mini_game
{
    public class HitBoxGenerator
    {
        public static bool[,] GeneratePixelMask(Bitmap image)
        {
            bool[,] mask = new bool[image.Width, image.Height];

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    Color pixel = image.GetPixel(x, y);
                    mask[x, y] = pixel.A != 0;
                }
            }

            return mask;
        }

        public static bool PixelHitTest(
        bool[,] maskA, Point positionA,
        bool[,] maskB, Point positionB)
        {
            int widthA = maskA.GetLength(0);
            int heightA = maskA.GetLength(1);
            int widthB = maskB.GetLength(0);
            int heightB = maskB.GetLength(1);

            // Berechne den Überlappungsbereich (Schnittmenge der Bounding-Boxes)
            int overlapX = Math.Max(positionA.X, positionB.X);
            int overlapY = Math.Max(positionA.Y, positionB.Y);
            int endX = Math.Min(positionA.X + widthA, positionB.X + widthB);
            int endY = Math.Min(positionA.Y + heightA, positionB.Y + heightB);

            for (int y = overlapY; y < endY; y++)
            {
                for (int x = overlapX; x < endX; x++)
                {
                    int localAx = x - positionA.X;
                    int localAy = y - positionA.Y;
                    int localBx = x - positionB.X;
                    int localBy = y - positionB.Y;

                    if (maskA[localAx, localAy] && maskB[localBx, localBy])
                    {
                        return true; // Pixel-Kollision
                    }
                }
            }

            return false; // Keine Kollision
        }

    }
}
