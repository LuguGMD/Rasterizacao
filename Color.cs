using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Color
    {


        private int _r;
        public int r
        {
            get { return Math.Min(Constants.MAX_COLOR_VALUE, Math.Max(0, _r)); }
            set { _r = value; }
        }

        private int _g;
        public int g
        {
            get { return Math.Min(Constants.MAX_COLOR_VALUE, Math.Max(0, _g)); }
            set { _g = value; }
        }

        private int _b;
        public int b
        {
            get { return Math.Min(Constants.MAX_COLOR_VALUE, Math.Max(0, _b)); }
            set { _b = value; }
        }

        #region Constants

        public static readonly Color black = new Color(0, 0, 0);
        public static readonly Color white = new Color(255, 255, 255);
        public static readonly Color red = new Color(255, 0, 0);
        public static readonly Color green = new Color(0, 255, 0);
        public static readonly Color blue = new Color(0, 0, 255);
        public static readonly Color yellow = new Color(255, 255, 0);
        public static readonly Color cyan = new Color(0, 255, 255);
        public static readonly Color magenta = new Color(255, 0, 255);
        public static readonly Color gray = new Color(128, 128, 128);
        public static readonly Color darkGray = new Color(64, 64, 64);
        public static readonly Color lightGray = new Color(192, 192, 192);
        public static readonly Color orange = new Color(255, 165, 0);
        public static readonly Color purple = new Color(128, 0, 128);
        public static readonly Color brown = new Color(165, 42, 42);
        public static readonly Color pink = new Color(255, 192, 203);
        public static readonly Color lime = new Color(0, 255, 0);
        #endregion

        public Color(int r, int g, int b)
        {
            this.r = r;
            this.g = g;
            this.b = b;
        }

        #region Operators

        public static Color operator +(Color c1, Color c2)
        {
            return new Color(c1.r + c2.r, c1.g + c2.g, c1.b + c2.b);
        }

        public static Color operator *(Color c1, Color c2)
        {
            return new Color((c1.r * c2.r), (c1.g * c2.g), (c1.b * c2.b));
        }

        public static Color operator /(Color c1, Color c2)
        {
            return new Color((c1.r / c2.r), (c1.g / c2.g), (c1.b / c2.b));
        }

        public static Color operator *(Color c, float f)
        {
            return new Color((int)(c.r * f), (int)(c.g * f), (int)(c.b * f));
        }

        public static Color operator *(float f, Color c)
        {
            return c * f;
        }

        public static Color operator /(Color c, float f)
        {
            return new Color((int)(c.r / f), (int)(c.g / f), (int)(c.b / f));
        }


        #endregion

        #region Functions

        public Color GetUnit()
        {
            return new Color(r / Constants.MAX_COLOR_VALUE, g / Constants.MAX_COLOR_VALUE, b / Constants.MAX_COLOR_VALUE);
        }

        public override string ToString()
        {
            return $"{r} {g} {b}";
        }

        public static Color Lerp(Color c1, Color c2, float t)
        {
            return (1 - t) * c1 + (t * c2);
        }

        #endregion
    }
}
