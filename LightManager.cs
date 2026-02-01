using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal static class LightManager
    {
        public static readonly LightModel LIGHT_MODEL = new PhongLightModel();
        public const float AMBIENT_INTENSITY = 0.2f;
        public const float SPECULAR_INTENSITY = 50f;
        public static Light GLOBAL_LIGHT = new Light(new Vector3(((float)Constants.WIDTH / 2), Constants.HEIGHT * 0.3f, -100), 1f, Color.white);
    }
}
