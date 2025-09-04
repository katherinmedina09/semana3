using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //ENTRADA (definir variables)
            string nombre; 
            int edad;      
            float estatura;
            float aniodenacimiento;
            float anioactual = 2025;
            float aniodenacimientocalculado;

            //PROCESO (logica)
            
            Console.WriteLine("ingrese su nombre: ");
            nombre=Console.ReadLine();
            Console.Beep(500,600);
            Console.WriteLine("ingrese su edad: ");
            edad = int.Parse(Console.ReadLine());
            Console.Beep(500,600);
            Console.WriteLine("ingrese su estatura: ");
            estatura= float.Parse(Console.ReadLine());
            Console.Beep(500,600);
            aniodenacimientocalculado = anioactual - edad;
            //SALIDA (mostrar resultado)
            Console.WriteLine("holaaa");
            Console.WriteLine(nombre+" tu edad es: "+edad+"años");
            Console.WriteLine("tu estatura es: " + estatura);
            Console.WriteLine("y tu año de nacimiento es:"+aniodenacimientocalculado);
        }
    }
}
