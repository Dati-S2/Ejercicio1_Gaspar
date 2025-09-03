using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioTaller3D_Gaspar
{
    internal class Triangulo
    {
        public float AreaTriangulo(float basT, float altT)
        {
            float areatotalT;
            areatotalT = (basT * altT)/2;
            return areatotalT; //devuelve el resultado siempre, no necesita guardarlo en un valor (osea todo se puede hacer en el return)
        }
    }
}
