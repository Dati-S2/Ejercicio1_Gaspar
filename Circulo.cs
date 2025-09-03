using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioTaller3D_Gaspar
{
    internal class Circulo
    {
        public float AreaCirculo(int radio) //si quieres que devuelva una info debes cambiar el void(vacio) -> int/float
        {
            float areatotalC; //es el resultado final. El double se usa cuando hay mas decimales.
            areatotalC = (float) Math.PI * (radio * radio); //poniendo el (float) todo se limita al numero de decimales que tiene el float
            return areatotalC;
        }
    }
}
