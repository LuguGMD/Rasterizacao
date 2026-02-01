using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Background
    {
        public static Color color1 = Color.purple;
        public static Color color2 = Color.magenta;

        public static string GetColor(int x, int y)
        {
            int w = x / (Constants.WIDTH / 10);
            int h = y / (Constants.HEIGHT / 10);
            float factor = GetHorizontalGradientBackground(x, y);
            Color color = Color.Lerp(color1, color2, factor);
            return color.ToString() + " ";
        }

        public static float GetCheckersBackground(int x, int y)
        {
            int w = x / (Constants.WIDTH / 10);
            int h = y / (Constants.HEIGHT / 10);
            return (float)((w + h) % 2);
        }
        public static float GetHorizontalGradientBackground(int x, int y)
        {
            return (float)x / (float)Constants.WIDTH;
        }
        public static float GetVerticalGradientBackground(int x, int y)
        {
            return (float)y / (float)Constants.HEIGHT;
        }
        public static float GetDiagonalGradientBackground(int x, int y)
        {
            return ((float)x / (float)Constants.WIDTH + (float)y / (float)Constants.HEIGHT) / 2f;
        }
    }
}
