using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Light
    {
        public Vector3 position;
        public float intensity;
        public Color color;
        public Light(Vector3 position, float intensity, Color color)
        {
            this.position = position;
            this.intensity = intensity;
            this.color = color;
        }
    }
}
