using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class FileManager
    {
        const string COLOR_MODE = "P3";
        const string FILE_NAME = ".ppm";
        const string FOLDER = "Images";
        public static void SaveImage(string data, string fileName = "image")
        {
            string header = COLOR_MODE + "\n" +
            Constants.HEIGHT + " " + Constants.WIDTH + "\n" +
            Constants.MAX_COLOR_VALUE + "\n";

            string file = header + data;
            File.WriteAllText(fileName + FILE_NAME, file);
        }
    }
}
