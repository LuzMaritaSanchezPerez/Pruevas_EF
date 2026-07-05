using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Examen_Fnal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grafo g = new Grafo(8);

            g.GenerarMatriz();
            g.CrearGrafo();

            int op;
            float total = 0;

            do
            {
                Console.Clear();

                Console.WriteLine("==========================================");
                Console.WriteLine(" SISTEMA DE RUTAS DE EVACUACION");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Mostrar matriz de adyacencia");
                Console.WriteLine("2. Mostrar conexiones del edificio");
                Console.WriteLine("3. Realizar recorrido manual");
                Console.WriteLine("4. Calcular ruta optima (Dijkstra)");
                Console.WriteLine("0. Salir");
                Console.WriteLine("==========================================");
                Console.Write("Ingrese opcion: ");

                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 1:
                        Console.Clear();
                        g.MostrarMatriz();
                        break;

                    case 2:
                        Console.Clear();
                        g.MostrarGrafo();
                        break;

                    case 3:
                        Console.Clear();

                        total = 0;

                        g.Recorrer(g.GetInicio(), ref total);

                        Console.WriteLine();
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("--------------------------------");
                        Console.WriteLine("TOTAL RECORRIDO: " + total + " metros");
                        Console.WriteLine("--------------------------------");
                        Console.ResetColor();
                        break;

                    case 4:
                        Console.Clear();
                        g.Dijkstra();
                        break;

                    case 0:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opcion incorrecta.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Presione una tecla para continuar...");
                Console.ReadKey();

            } while (op != 0);
        }
    }
    
}
