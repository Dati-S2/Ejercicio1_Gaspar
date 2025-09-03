using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioTaller3D_Gaspar
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SeleccionarFigura();
        }

        static void SeleccionarFigura()
        {
            //Figuras~
            Circulo nuevocirculo = new Circulo();
            Triangulo nuevotriangulo = new Triangulo();
            Rectangulo nuevorectangulo = new Rectangulo();

            Console.WriteLine("Elige una figura que quieras operar nya~: Círculo, Triángulo o Rectángulo.");
            string figura = Console.ReadLine();

            switch (figura)
            {
                case "Círculo":
                    Console.WriteLine("Has elegido el Círculo nya~");
                    Console.WriteLine("¿Cuánto es el radio de tu Circulo? nya~");
                    string texto_radio = Console.ReadLine();
                    int radio = int.Parse(texto_radio); //transforma el string en un int con el Parse~

                    float AreaTotalC = nuevocirculo.AreaCirculo(radio); //pones el nombre q le estas dando "nuevocirculo"./lo debes almacenar para q jale de tu clase.

                    Console.WriteLine("El Area de tu Círculo es:  " + AreaTotalC + " nya~");

                    Console.WriteLine("Deseas seguir calculando? nya~");

                    Repetir();
                    break;

                case "Triángulo":
                    Console.WriteLine("Has elegido el Triángulo nya~");
                    Console.WriteLine("¿Cuánto es la base de tu Triángulo? nya~");
                    string texto_basT = Console.ReadLine();
                    float basT = float.Parse(texto_basT);

                    Console.WriteLine("¿Cuánto es la altura de tu Triángulo? nya~");
                    string texto_altT = Console.ReadLine();
                    float altT = float.Parse(texto_altT);

                    float AreaTotalT = nuevotriangulo.AreaTriangulo(basT, altT);

                    Console.WriteLine("El Area de tu Triángulo es: " + AreaTotalT + " nya~");

                    Repetir();
                    break;

                case "Rectángulo":
                    Console.WriteLine("Has elegido el Rectángulo nya~");
                    Console.WriteLine("¿Cuánto es la base de tu Rectángulo? nya~");
                    string texto_basR = Console.ReadLine();
                    float basR = float.Parse(texto_basR);

                    Console.WriteLine("¿Cuánto es la altura de tu Rectángulo? nya~");
                    string texto_altR = Console.ReadLine();
                    float altR = float.Parse(texto_altR);

                    float AreaTotalR = nuevorectangulo.AreaRectangulo(basR, altR); //es para recibir la info

                    Console.WriteLine("El Area de tu Rectángulo es: " + AreaTotalR + " nya~");

                    Repetir();
                    break;

                default: //es como un else
                    Console.WriteLine("Debes escoger una figura nya~");
                    SeleccionarFigura();
                    break;
            }            
        }

        static void Repetir()
        {
            Console.WriteLine("¿Deseas calcular otra figura? nya~ (Si / No) ");
            string texto_respuesta = Console.ReadLine();

            switch (texto_respuesta) 
            {
                case "Si":
                    SeleccionarFigura();
                    break;

                case "No":
                    Console.WriteLine("Gracias owo");
                    break;

                default:
                    Console.WriteLine("No procede porque no escoges nada, fsita.");
                    break;
            }   
        }
    }
}
