using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumaProcesoHijo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Uso: Subproceso_SumaParcial <inicio> <fin>");
                return;
            }

            int inicio = int.Parse(args[0]);
            int fin = int.Parse(args[1]);
            long suma = 0;
            long numerosPrimos = 0;

            for (int i = inicio; i <= fin; i++)
            {

                suma += i;
                if (esPrimo(i))
                {
                    numerosPrimos++;
                   
                }
            }

            Console.WriteLine(numerosPrimos);
        }

        public static bool esPrimo(int numero)
        {
            if (numero <= 1) return false;
            for (int i = 2; i * i <= numero; i++)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
    }
}
