using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cat = Console.ReadLine().ToUpper();
            double horas = Convert.ToDouble(Console.ReadLine());
            int anios = Convert.ToInt32(Console.ReadLine());
            double tarifa = 0;

            if (cat == "A") tarifa = 25; // categoría A
            else if (cat == "B") tarifa = 20; // categoría B
            else if (cat == "C") tarifa = 15; // categoría C
            else
            {
                Console.WriteLine("Categoría inválida");
                return;
            }

            double bono = 0;

            if (anios <= 1) bono = 0.00;
            else if (anios >= 2 && anios <= 5) bono = 0.10;
            else if (anios >= 6 && anios <= 10) bono = 0.20;
            else bono = 0.30;

            double sueldoFinal = tarifa * horas * (1 + bono);
            Console.WriteLine($"Sueldo: S/. {sueldoFinal:F2}");
        }
    }
}
