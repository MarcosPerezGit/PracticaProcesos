using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace PracticaProcesos
{
    internal class Program
    {
        class ProcesosGuapardos
        {
            public void EjemploProcesos0()
            {
                Console.WriteLine("\nHola, que programa quieres abrir??");

                bool input_valido = false;
                while (!input_valido)
                {
                    Console.WriteLine("\n 1. Calculadora \n 2.Explorador de carpetas de Windows\n 3.Paint\n (BackSpace).Salir");
                    ConsoleKeyInfo key = Console.ReadKey(true);

                    if (key.Key == ConsoleKey.NumPad1)
                    {
                        Console.Write("\n Lanzando Calculadora");
                        Process p = Process.Start("calc.exe");
                    }
                    else if (key.Key == ConsoleKey.NumPad2)
                    {
                        Console.WriteLine("Lanzando Explorador de Carpetas");
                        Process p = Process.Start("explorer.exe");
                    }
                    else if (key.Key == ConsoleKey.NumPad3)
                    {
                        Console.WriteLine("Lanzando el Paint");
                        Process p = Process.Start("mspaint.exe");
                        p.WaitForExit();
                        while(Console.KeyAvailable)
                            Console.ReadKey(true);
                    }
                    else if (key.Key == ConsoleKey.Backspace)
                    {
                        Console.WriteLine("Se ha cerrado el programa");
                        input_valido = true;
                        break;
                    }
                    else
                    {
                        {
                             Console.WriteLine("\n Opcion no valida, por favor elige una opcion correcta");
                            continue;
                        }
                    }
                }

                
            }
        }

        static void Main(string[] args)
        {
            ProcesosGuapardos p = new ProcesosGuapardos();
            p.EjemploProcesos0();
        }
    }
}
