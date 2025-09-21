using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("-------Promedio de notas-----");


            double promedio;
            int cantidadNotas;
            int suma = 0;
            int notas = 0;
            Console.Write("Ingrese la cantidad de notas que desea calificar: ");
            cantidadNotas = int.Parse(Console.ReadLine());

            for (int i = 1; i <= cantidadNotas; i++)

            {
                Console.Write("Ingrese la nota" + i + " :");
                notas = int.Parse(Console.ReadLine());



                suma += notas;

                

            }
                promedio = suma / notas;

            if (promedio >= 17 && promedio <= 20)
            {
                Console.WriteLine("Excelente");

            }
            else if (promedio >= 13 && promedio <= 16.99)
            {
                Console.WriteLine("Aprobado");

            }
            else if (promedio >= 10 && promedio <= 12.99)
            {
                Console.WriteLine("Recuperacion");

            }
            else
            {
                Console.WriteLine("Reprobado");
            }

            Console.WriteLine("El promedio general de las notas es: " + promedio);








        }
    }      
  }
