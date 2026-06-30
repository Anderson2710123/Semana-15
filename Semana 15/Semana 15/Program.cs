using Semana_15;
GrafoPND g = new GrafoPND(4);
g.Agregar(0, 1, 1);
g.Agregar(0, 2, 2);
g.Agregar(0,3,3);
g.Agregar(1, 2, 3);
g.Agregar(1, 3, 4);
g.Agregar(2, 3, 5);

g.Mostrar();
Console.Write("Ingresa el nodo de origen (0, 1, 2 o 3): ");

int nodoInicio = int.Parse(Console.ReadLine());

g.CalcularDijkstra(nodoInicio);

Console.WriteLine("\nPresiona cualquier tecla para salir...");

Console.ReadKey();
