using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Sphere
    {
        public Vector3 center;
        public float radius;
        public Material material;

        public Sphere(Vector3 center, float radius, Color color, float spec = 0.5f, float metal = 0.5f)
        {
            this.center = center;
            this.radius = radius;
            this.material = new Material(color, specular: spec, metallic: metal);
        }

        public Sphere(Vector3 center, float radius, Material material)
        {
            this.center = center;
            this.radius = radius;
            this.material = material;
        }

        public bool Intersection(Ray ray, ref float t0, ref float t1)
        {
            Vector3 d = center - ray.position;
            float tca = Vector3.Dot(d, ray.direction);
            if(tca < 0) return false;
            float d2 = Vector3.Dot(d, d) - tca * tca;
            if (d2 > radius * radius) return false;
            float thc = (float)Math.Sqrt(radius * radius - d2);
            t0 = tca - thc;
            t1 = tca + thc;
            return true;
        }

        public string GetColor()
        {
            return material.color.ToString() + " ";
        }

    }
}
