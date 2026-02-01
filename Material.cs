using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Material
    {
        public Color color;
        public float specular;
        public float metallic;

        public Material(Color color, float specular = 0.5f, float metallic = 0.5f)
        {
            this.color = color;
            this.specular = specular;
            this.metallic = metallic;
        }
    }
}
