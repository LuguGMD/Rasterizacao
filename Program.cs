using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            int frameNumbers = 1;

            Sphere[] spheres =
            {
                new Sphere(new Vector3(Constants.WIDTH* 0.5f, Constants.HEIGHT* 0.5f, 70), Constants.WIDTH* 0.4f, Color.blue, 0.2f, 1),
                new Sphere(new Vector3(Constants.WIDTH* 0.2f, Constants.HEIGHT* 0.4f, 10), Constants.WIDTH* 0.2f, Color.green, 0.5f, 1),
                new Sphere(new Vector3(Constants.WIDTH* 0.8f, Constants.HEIGHT* 0.85f, 5), Constants.WIDTH* 0.1f, Color.cyan, 1, 0)
            };

            Ray ray = Camera.main.Ray;

            for (int i = 0; i < frameNumbers; i++)
            {
                string frame = "";
                Light light = LightManager.GLOBAL_LIGHT;

                for (int y = 0; y < Constants.HEIGHT; y++)
                {
                    for (int x = 0; x < Constants.WIDTH; x++)
                    {
                        ray.SetPosition(x, y, 0);
                        frame += Trace.GetColor(ray, light, spheres);

                        //Console.WriteLine($"Frame {i} - {((y * Constants.WIDTH + x + 1) * 100) / (Constants.WIDTH * Constants.HEIGHT)}%");
                    }
                    frame += "\n";
                }
                Console.Beep();

                FileManager.SaveImage(frame, $"Frame{i}");
                Console.WriteLine($"Frame {i} Done");
            }
            Console.WriteLine("All Frames Done");
        }
    }
}
