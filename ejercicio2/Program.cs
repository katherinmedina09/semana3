using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ENTRADA
            float costoinicial =2.50f;
            int horas;
            float extra;
            float costototal;

            //PROCESO
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("ingrese las horas utilizadas: ");
            horas = int.Parse(Console.ReadLine());
            costototal = horas * costoinicial;

            //SALIDA
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("el costo total es: " + costototal);


        }
    }
}
