using System;
using System.Collections.Generic;

// Instituto Tecnologico de Parral
// Materia: Estructura de Datos
// Unidad 4 - Estructuras no lineales: arboles y grafos
// Programa 15: Grafo no dirigido
// Autores:
// Jesus Yamil Castro Cano
// Gabriel Angel Avalos Silva

namespace ExamenUnidad4Grafo
{
    class Grafo
    {
        private readonly Dictionary<string, List<string>> adyacencia;

        public Grafo()
        {
            adyacencia = new Dictionary<string, List<string>>(
                StringComparer.OrdinalIgnoreCase);
        }

        public bool AgregarVertice(string vertice)
        {
            if (adyacencia.ContainsKey(vertice))
            {
                return false;
            }

            adyacencia.Add(vertice, new List<string>());
            return true;
        }

        public bool AgregarArista(string origen, string destino)
        {
            if (!adyacencia.ContainsKey(origen)
                || !adyacencia.ContainsKey(destino)
                || string.Equals(origen, destino,
                    StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (ContieneVertice(adyacencia[origen], destino))
            {
                return false;
            }

            adyacencia[origen].Add(destino);
            adyacencia[destino].Add(origen);
            return true;
        }

        public bool MostrarVecinos(string vertice)
        {
            if (!adyacencia.ContainsKey(vertice))
            {
                return false;
            }

            List<string> vecinos = adyacencia[vertice];

            if (vecinos.Count == 0)
            {
                Console.WriteLine("El vertice no tiene vecinos.");
            }
            else
            {
                Console.WriteLine("Vecinos de " + vertice + ": "
                                  + string.Join(", ", vecinos));
            }

            return true;
        }

        public List<string> RecorridoDFS(string inicio)
        {
            List<string> recorrido = new List<string>();

            if (!adyacencia.ContainsKey(inicio))
            {
                return recorrido;
            }

            HashSet<string> visitados = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);

            DFS(inicio, visitados, recorrido);
            return recorrido;
        }

        private void DFS(
            string actual,
            HashSet<string> visitados,
            List<string> recorrido)
        {
            visitados.Add(actual);
            recorrido.Add(actual);

            foreach (string vecino in adyacencia[actual])
            {
                if (!visitados.Contains(vecino))
                {
                    DFS(vecino, visitados, recorrido);
                }
            }
        }

        public List<string> RecorridoBFS(string inicio)
        {
            List<string> recorrido = new List<string>();

            if (!adyacencia.ContainsKey(inicio))
            {
                return recorrido;
            }

            HashSet<string> visitados = new HashSet<string>(
                StringComparer.OrdinalIgnoreCase);
            Queue<string> pendientes = new Queue<string>();

            visitados.Add(inicio);
            pendientes.Enqueue(inicio);

            while (pendientes.Count > 0)
            {
                string actual = pendientes.Dequeue();
                recorrido.Add(actual);

                foreach (string vecino in adyacencia[actual])
                {
                    if (!visitados.Contains(vecino))
                    {
                        visitados.Add(vecino);
                        pendientes.Enqueue(vecino);
                    }
                }
            }

            return recorrido;
        }

        private bool ContieneVertice(
            List<string> vertices,
            string buscado)
        {
            foreach (string vertice in vertices)
            {
                if (string.Equals(vertice, buscado,
                    StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }

            return false;
        }
    }

    class Program
    {
        static void Main()
        {
            Grafo grafo = new Grafo();
            int opcion;

            Console.WriteLine("INSTITUTO TECNOLOGICO DE PARRAL");
            Console.WriteLine("Estructura de Datos - Unidad 4");
            Console.WriteLine("Autores:");
            Console.WriteLine("Jesus Yamil Castro Cano");
            Console.WriteLine("Gabriel Angel Avalos Silva");

            do
            {
                Console.WriteLine("\n--- GRAFO NO DIRIGIDO ---");
                Console.WriteLine("1. Agregar vertice");
                Console.WriteLine("2. Agregar arista");
                Console.WriteLine("3. Mostrar vecinos");
                Console.WriteLine("4. Recorrido DFS");
                Console.WriteLine("5. Recorrido BFS");
                Console.WriteLine("0. Salir");
                opcion = LeerEntero("Opcion: ");

                switch (opcion)
                {
                    case 1:
                        string vertice = LeerTexto("Nombre del vertice: ");
                        Console.WriteLine(grafo.AgregarVertice(vertice)
                            ? "Vertice agregado correctamente."
                            : "El vertice ya existe.");
                        break;

                    case 2:
                        string origen = LeerTexto("Vertice de origen: ");
                        string destino = LeerTexto("Vertice de destino: ");
                        Console.WriteLine(grafo.AgregarArista(origen, destino)
                            ? "Arista agregada correctamente."
                            : "No se agrego. Verifica que ambos vertices "
                              + "existan, sean distintos y no esten unidos.");
                        break;

                    case 3:
                        string consulta = LeerTexto("Vertice a consultar: ");
                        if (!grafo.MostrarVecinos(consulta))
                        {
                            Console.WriteLine("El vertice no existe.");
                        }
                        break;

                    case 4:
                        string inicioDFS = LeerTexto("Vertice inicial: ");
                        MostrarRecorrido("DFS", grafo.RecorridoDFS(inicioDFS));
                        break;

                    case 5:
                        string inicioBFS = LeerTexto("Vertice inicial: ");
                        MostrarRecorrido("BFS", grafo.RecorridoBFS(inicioBFS));
                        break;

                    case 0:
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }
            }
            while (opcion != 0);
        }

        static void MostrarRecorrido(
            string nombre,
            List<string> recorrido)
        {
            if (recorrido.Count == 0)
            {
                Console.WriteLine("El vertice inicial no existe.");
                return;
            }

            Console.WriteLine(nombre + ": "
                              + string.Join(" -> ", recorrido));
        }

        static string LeerTexto(string mensaje)
        {
            string texto;

            do
            {
                Console.Write(mensaje);
                texto = Console.ReadLine();

                if (texto != null)
                {
                    texto = texto.Trim();
                }
            }
            while (string.IsNullOrWhiteSpace(texto));

            return texto;
        }

        static int LeerEntero(string mensaje)
        {
            int numero;

            while (true)
            {
                Console.Write(mensaje);

                if (int.TryParse(Console.ReadLine(), out numero))
                {
                    return numero;
                }

                Console.WriteLine("Entrada no valida. Escribe un numero entero.");
            }
        }
    }
}
