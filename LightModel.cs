using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal abstract class LightModel
    {
        public abstract Color GetColor(Hit hit, Material objectMaterial, Light light);
    }
}
