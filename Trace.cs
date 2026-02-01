using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Trace
    {
        public static string GetColor(Ray ray, Light light, params Sphere[] spheres)
        {
            float hit = Constants.INFINITY;
            int obj_index = -1;

            //Passing trough all spheres
            for (int i = 0; i < spheres.Length; i++)
            {
                //Starting with no collision
                float t0 = Constants.INFINITY;
                float t1 = Constants.INFINITY;

                //Checking for collision
                if (spheres[i].Intersection(ray, ref t0, ref t1))
                {
                    //Checking if its the closest collision
                    if (t1 < hit)
                    {
                        hit = t0;
                        obj_index = i;
                    }
                }
            }
            //No collision
            if (obj_index == -1)
            {
                return Background.GetColor((int)ray.position.x, (int)ray.position.y);
            }

            Hit traceHit = new Hit();

            traceHit.point = ray.position + ray.direction * hit;
            traceHit.normal = Vector3.Normalize(traceHit.point - spheres[obj_index].center);

            return LightManager.LIGHT_MODEL.GetColor(traceHit, spheres[obj_index].material, light).ToString() + " ";
        }
    }
}
