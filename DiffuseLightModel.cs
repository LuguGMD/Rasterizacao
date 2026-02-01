using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class DiffuseLightModel : LightModel
    {
        public override Color GetColor(Hit hit, Material objectMaterial, Light light)
        {
            Vector3 lightDir = Vector3.Normalize(light.position - hit.point);

            //Getting light intensity
            float NdotL = Math.Max(0, Vector3.Dot(hit.normal, lightDir));
            //NdotL *= light.intensity;
            NdotL = Math.Min(1, NdotL);

            return objectMaterial.color * NdotL;
        }
    }
}
