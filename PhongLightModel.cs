using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class PhongLightModel : LightModel
    {
        public override Color GetColor(Hit hit, Material objectMaterial, Light light)
        {
            Vector3 lightDir = Vector3.Normalize(light.position - hit.point);

            Color diffuse = GetDiffuse(hit, objectMaterial, light);
            Color ambient = GetAmbient(objectMaterial);
            Color specular = GetSpecular(hit, objectMaterial, light);

            return specular + diffuse + ambient;
        }

        private Color GetDiffuse(Hit hit, Material objectMaterial, Light light)
        {
            return new DiffuseLightModel().GetColor(hit, objectMaterial, light);
        }

        private Color GetAmbient(Material objectMaterial)
        {
            return objectMaterial.color * LightManager.AMBIENT_INTENSITY;
        }

        private Color GetSpecular(Hit hit, Material objectMaterial, Light light)
        {
            Vector3 lightDir = Vector3.Normalize(light.position - hit.point);
            Vector3 viewDir = Vector3.Normalize(-Camera.main.Ray.direction);
            Vector3 reflectDir = Vector3.Reflect(-lightDir, hit.normal);

            float spec = (float)(Math.Pow(Math.Max(Vector3.Dot(reflectDir, viewDir),0), Math.Max(objectMaterial.specular * LightManager.SPECULAR_INTENSITY, 1)));

            spec *= objectMaterial.metallic;
            spec *= light.intensity;

            return light.color * spec; // White specular highlight

        }
    }
}
