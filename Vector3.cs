using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Vector3
    {
        public float x;
        public float y;
        public float z;

        #region Constants

        public readonly static Vector3 zero = new Vector3(0, 0, 0);
        public readonly static Vector3 one = new Vector3(1, 1, 1);
        public readonly static Vector3 up = new Vector3(0, 1, 0);
        public readonly static Vector3 down = new Vector3(0, -1, 0);
        public readonly static Vector3 right = new Vector3(1, 0, 0);
        public readonly static Vector3 left = new Vector3(-1, 0, 0);
        public readonly static Vector3 forward = new Vector3(0, 0, 1);
        public readonly static Vector3 back = new Vector3(0, 0, -1);

        #endregion

        public Vector3(float x = 0, float y = 0, float z = 0)
        {
            this.x = x;
            this.y = y;
            this.z = z;
        }

        #region Operators

        public static Vector3 operator+(Vector3 a, Vector3 b)
        {
            return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        }

        public static Vector3 operator-(Vector3 a, Vector3 b)
        {
            return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
        }

        public static Vector3 operator *(Vector3 a, float b)
        {
            return new Vector3(a.x * b, a.y * b, a.z * b);
        }

        public static Vector3 operator *(float b, Vector3 a)
        {
            return a * b;
        }

        public static Vector3 operator /(Vector3 a, float b)
        {
            return new Vector3(a.x / b, a.y / b, a.z / b);
        }

        public static Vector3 operator -(Vector3 a)
        {
            return new Vector3(-a.x, -a.y, -a.z);
        }

        #endregion

        public static float Dot(Vector3 a, Vector3 b)
        {
            return a.x * b.x + a.y * b.y + a.z * b.z;
        }

        public static float Magnitude(Vector3 a)
        {
            return (float)Math.Sqrt(a.x * a.x + a.y * a.y + a.z * a.z);
        }

        public static Vector3 Normalize(Vector3 a)
        {
            float mag = Magnitude(a);
            if (mag == 0) return Vector3.zero;
            return a / mag;
        }

        public static Vector3 Reflect(Vector3 incomingVector, Vector3 normal)
        {
            return incomingVector - 2 * normal * Dot(incomingVector, normal);
        }

        public override string ToString()
        {
            return x + ", " + y + ", " + z + ", ";
        }

    }
}
