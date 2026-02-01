using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Ray
    {
        public Vector3 position;
        public Vector3 direction;
        public Ray(Vector3 position, Vector3 direction)
        {
            this.position = position;
            this.direction = direction;
        }

        public void SetPosition(float x, float y, float z)
        {
            position.x = x;
            position.y = y;
            position.z = z;
        }
    }
}
