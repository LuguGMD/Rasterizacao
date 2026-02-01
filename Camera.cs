using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rasterizacao
{
    internal class Camera
    {
        private static Camera m_main;
        public static Camera main
        {
            get
            {
                if (m_main == null)
                    m_main = new Camera(new Vector3(0, 0, -10), Vector3.forward);
                return m_main;
            }
        }

        public Vector3 position;
        public Vector3 forward;

        public Camera(Vector3 position, Vector3 forward)
        {
            this.position = position;
            this.forward = forward;
        }

        public Ray Ray
        {
            get { return new Ray(position, forward); }
        }
    }
}
