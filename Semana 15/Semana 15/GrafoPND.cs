using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_15
{
    internal class GrafoPND
    {
        private int[,] matriz;
        private int cantidadND;
        public int origen, destino, peso;
        public GrafoPND(int cantidadND)
        {
            this.cantidadND = cantidadND;
            matriz = new int[cantidadND, cantidadND];
        }
        public void Agregar(int origen, int destino, int peso)
        {
            matriz[origen, destino] = peso;
            matriz[destino, origen] = peso;
        }
        public void Mostrar()
        {
            for (int i = 0; i < cantidadND; i++)
            {
                for (int j = 0; j < cantidadND; j++)
                {
                    Console.Write(matriz[i, j] + "\t");
                }
                Console.WriteLine();
            }
        }
        public void BuscarDistancia() {
            Agregar(origen, destino, peso);
            int peso1;
            Console.Write("Ingrese un valor: ");
        }
        public void CalcularDijkstra(int origen)



        {

            int[] distancias = { 0, 0, 0, 0 };

            bool[] visitados = { false, false, false, false };

            for (int i = 0; i < 4; i++) { if (i != origen) distancias[i] = 999; }

            for (int i = 0; i < 3; i++)

            {

                int u = -1;

                int min = 999;

                for (int j = 0; j < 4; j++)

                {



                    if (!visitados[j] && distancias[j] < min)

                    {

                        min = distancias[j];

                        u = j;

                    }

                }



                if (u == -1) break;

                visitados[u] = true;

                for (int v = 0; v < 4; v++)

                {

                    if (matriz[u, v] != 0 && distancias[u] + matriz[u, v] < distancias[v])

                    {

                        distancias[v] = distancias[u] + matriz[u, v];

                    }

                }

            }



            Console.WriteLine($"\nResultados desde el nodo {origen}:");

            for (int i = 0; i < 4; i++)



                Console.WriteLine($"Distancia al nodo {i} es: {distancias[i]}");



        }



    }

}
    

