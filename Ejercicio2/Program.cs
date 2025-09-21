using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("MENU INTERACTIVO DE CALCULOS");

            int  opcion;

            Console.WriteLine("Elija una opcion: ");
            Console.Write("Opcion 1: ");
            Console.Write("Opcion 2: ");
            Console.Write("Opcion 3: ");
            Console.Write("Opcion 4: ");
            opcion = int.Parse(Console.ReadLine());

            do
            {

                if (opcion == 1)
                {
                    Console.WriteLine("Calcular el cuadrado de un numero: ");

                }
                else if (opcion == 2)
                {
                    Console.WriteLine("Determinar si un numero es par o impar");

                }
                else if (opcion == 3)
                {
                    Console.WriteLine("Calcular el factorial de un numero");

                }
                else
                {
                    Console.WriteLine("salir");
                }
            } while (true);

              

        }
    }
}
