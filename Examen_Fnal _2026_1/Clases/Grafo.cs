using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
   public class Grafo
    {
        //1. Lista de vertices
        //2. Matriz de adyacencia

        ListaSimple l_vertices = new ListaSimple();
        int[,] ma;

        //Áreas del edificio
        string[] nom_areas =
        {
            "Recepcion",
            "Pasillo A",
            "Pasillo B",
            "Laboratorio",
            "Biblioteca",
            "Escaleras",
            "Salida Norte",
            "Salida Sur"
        };

        string[] tipo_area =
        {
            "Inicio",
            "Circulacion",
            "Circulacion",
            "Zona Critica",
            "Zona Comun",
            "Evacuacion",
            "Salida",
            "Salida"
        };

        int[] capacidad =
        {
            20,
            60,
            60,
            30,
            40,
            100,
            500,
            500
        };

        public Grafo(int cant)
        {
            for (int i = 0; i < cant; i++)
            {
                Area a = new Area();

                a.nombre = nom_areas[i];
                a.tipo = tipo_area[i];
                a.capacidad = capacidad[i];

                l_vertices.Insertar(a);
            }

            ma = new int[cant, cant];
        }

        public Vertice GetInicio()
        {
            return l_vertices.primero;
        }

        public void GenerarMatriz()
        {
            //Recepción
            ma[0, 1] = 1;
            ma[0, 2] = 1;

            //Pasillo A
            ma[1, 3] = 1;
            ma[1, 5] = 1;

            //Pasillo B
            ma[2, 4] = 1;
            ma[2, 5] = 1;

            //Laboratorio
            ma[3, 6] = 1;

            //Biblioteca
            ma[4, 7] = 1;

            //Escaleras
            ma[5, 6] = 1;
            ma[5, 7] = 1;
        }

        public void MostrarMatriz()
        {
            Console.WriteLine("===== MATRIZ DE ADYACENCIA =====");

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    Console.Write(ma[i, j] + "\t");
                }

                Console.WriteLine();
            }

            Console.WriteLine();
        }
        public void CrearGrafo()
        {
            Vertice temp_i = l_vertices.primero;

            for (int i = 0; i < ma.GetLength(0); i++)
            {
                Vertice temp_j = l_vertices.primero;

                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        float peso = 0;

                        if (i == 0 && j == 1) peso = 8;
                        if (i == 0 && j == 2) peso = 10;

                        if (i == 1 && j == 3) peso = 12;
                        if (i == 1 && j == 5) peso = 6;

                        if (i == 2 && j == 4) peso = 8;
                        if (i == 2 && j == 5) peso = 7;

                        if (i == 3 && j == 6) peso = 15;

                        if (i == 4 && j == 7) peso = 10;

                        if (i == 5 && j == 6) peso = 5;
                        if (i == 5 && j == 7) peso = 9;

                        temp_i.ls.Insertar(temp_j, peso);
                    }

                    temp_j = temp_j.sig;
                }

                temp_i = temp_i.sig;
            }
        }

        public void MostrarGrafo()
        {
            Vertice temp = l_vertices.primero;

            while (temp != null)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("--------------------------------");
                Console.WriteLine("AREA: " + temp.dato.nombre);
                Console.ResetColor();

                temp.ls.Mostrar();

                temp = temp.sig;
            }
        }

        public void Recorrer(Vertice v, ref float total)
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("AREA ACTUAL");
            Console.ResetColor();

            Console.WriteLine(v.dato);

            Console.WriteLine("--------------------------------");

            Console.WriteLine("Rutas disponibles:");

            v.ls.Mostrar();

            Console.WriteLine("--------------------------------");
            Console.Write("Seleccione una ruta (0 = Terminar): ");

            int op = int.Parse(Console.ReadLine());

            if (op == 0)
                return;

            Arista temp = v.ls.primero;

            int cont = 1;

            while (temp != null && cont < op)
            {
                temp = temp.sig;
                cont++;
            }

            if (temp == null)
            {
                Console.WriteLine("Ruta incorrecta.");
                Console.ReadKey();
                Recorrer(v, ref total);
                return;
            }

            total += temp.peso;

            Recorrer(temp.destino, ref total);
        }
        public void MostrarAreas()
        {
            Vertice temp = l_vertices.primero;
            int i = 0;

            Console.WriteLine("===== AREAS DEL EDIFICIO =====");

            while (temp != null)
            {
                Console.WriteLine(i + ". " + temp.dato.nombre);
                temp = temp.sig;
                i++;
            }

            Console.WriteLine();
        }

        public Vertice ObtenerVertice(int pos)
        {
            Vertice temp = l_vertices.primero;
            int i = 0;

            while (temp != null)
            {
                if (i == pos)
                    return temp;

                temp = temp.sig;
                i++;
            }

            return null;
        }

        public int ObtenerPosicion(Vertice v)
        {
            Vertice temp = l_vertices.primero;
            int i = 0;

            while (temp != null)
            {
                if (temp == v)
                    return i;

                temp = temp.sig;
                i++;
            }

            return -1;
        }

        public int CantidadVertices()
        {
            return ma.GetLength(0);
        }

        public float ObtenerPeso(int origen, int destino)
        {
            Vertice v = ObtenerVertice(origen);

            if (v == null)
                return 99999;

            Arista temp = v.ls.primero;

            while (temp != null)
            {
                if (ObtenerPosicion(temp.destino) == destino)
                    return temp.peso;

                temp = temp.sig;
            }

            return 99999;
        }
        public void Dijkstra()
        {
            Console.Clear();
            Console.WriteLine("===== RUTA OPTIMA DE EVACUACION =====");
            Console.WriteLine();

            MostrarAreas();

            Console.Write("Ingrese area de inicio: ");
            int inicio = int.Parse(Console.ReadLine());

            Console.Write("Ingrese area destino: ");
            int fin = int.Parse(Console.ReadLine());

            int n = CantidadVertices();

            float[] distancia = new float[n];
            bool[] visitado = new bool[n];
            int[] anterior = new int[n];

            for (int i = 0; i < n; i++)
            {
                distancia[i] = 99999;
                visitado[i] = false;
                anterior[i] = -1;
            }

            distancia[inicio] = 0;

            for (int k = 0; k < n; k++)
            {
                float menor = 99999;
                int u = -1;

                for (int i = 0; i < n; i++)
                {
                    if (!visitado[i] && distancia[i] < menor)
                    {
                        menor = distancia[i];
                        u = i;
                    }
                }

                if (u == -1)
                    break;

                visitado[u] = true;

                Vertice v = ObtenerVertice(u);

                Arista aux = v.ls.primero;

                while (aux != null)
                {
                    int pos = ObtenerPosicion(aux.destino);

                    if (!visitado[pos])
                    {
                        if (distancia[u] + aux.peso < distancia[pos])
                        {
                            distancia[pos] = distancia[u] + aux.peso;
                            anterior[pos] = u;
                        }
                    }

                    aux = aux.sig;
                }
            }

            if (distancia[fin] == 99999)
            {
                Console.WriteLine();
                Console.WriteLine("No existe una ruta disponible.");
                return;
            }

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Distancia minima: " + distancia[fin] + " metros");
            Console.ResetColor();

            int[] ruta = new int[n];
            int cant = 0;

            int actual = fin;

            while (actual != -1)
            {
                ruta[cant] = actual;
                cant++;
                actual = anterior[actual];
            }

            Console.WriteLine();
            Console.WriteLine("Ruta recomendada:");

            for (int i = cant - 1; i >= 0; i--)
            {
                Console.Write(ObtenerVertice(ruta[i]).dato.nombre);

                if (i != 0)
                    Console.Write(" -> ");
            }

            Console.WriteLine();
        }
    }
}

