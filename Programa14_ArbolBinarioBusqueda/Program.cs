using System;

// Instituto Tecnologico de Parral
// Materia: Estructura de Datos
// Unidad 4 - Estructuras no lineales: arboles y grafos
// Programa 14: Arbol binario de busqueda
// Autores:
// Jesus Yamil Castro Cano
// Gabriel Angel Avalos Silva

namespace ExamenUnidad4Arbol
{
    class Nodo
    {
        public int Valor { get; set; }
        public Nodo Izquierdo { get; set; }
        public Nodo Derecho { get; set; }

        public Nodo(int valor)
        {
            Valor = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }

    class ArbolBinarioBusqueda
    {
        private Nodo raiz;

        public bool Insertar(int valor)
        {
            if (raiz == null)
            {
                raiz = new Nodo(valor);
                return true;
            }

            Nodo actual = raiz;

            while (true)
            {
                if (valor == actual.Valor)
                {
                    return false;
                }

                if (valor < actual.Valor)
                {
                    if (actual.Izquierdo == null)
                    {
                        actual.Izquierdo = new Nodo(valor);
                        return true;
                    }

                    actual = actual.Izquierdo;
                }
                else
                {
                    if (actual.Derecho == null)
                    {
                        actual.Derecho = new Nodo(valor);
                        return true;
                    }

                    actual = actual.Derecho;
                }
            }
        }

        public bool Buscar(int valor)
        {
            Nodo actual = raiz;

            while (actual != null)
            {
                if (valor == actual.Valor)
                {
                    return true;
                }

                actual = valor < actual.Valor
                    ? actual.Izquierdo
                    : actual.Derecho;
            }

            return false;
        }

        public void MostrarPreorden()
        {
            Console.Write("Preorden:  ");
            Preorden(raiz);
            Console.WriteLine();
        }

        private void Preorden(Nodo nodo)
        {
            if (nodo == null)
            {
                return;
            }

            Console.Write(nodo.Valor + " ");
            Preorden(nodo.Izquierdo);
            Preorden(nodo.Derecho);
        }

        public void MostrarInorden()
        {
            Console.Write("Inorden:   ");
            Inorden(raiz);
            Console.WriteLine();
        }

        private void Inorden(Nodo nodo)
        {
            if (nodo == null)
            {
                return;
            }

            Inorden(nodo.Izquierdo);
            Console.Write(nodo.Valor + " ");
            Inorden(nodo.Derecho);
        }

        public void MostrarPostorden()
        {
            Console.Write("Postorden: ");
            Postorden(raiz);
            Console.WriteLine();
        }

        private void Postorden(Nodo nodo)
        {
            if (nodo == null)
            {
                return;
            }

            Postorden(nodo.Izquierdo);
            Postorden(nodo.Derecho);
            Console.Write(nodo.Valor + " ");
        }

        public int ContarNodos()
        {
            return ContarNodos(raiz);
        }

        private int ContarNodos(Nodo nodo)
        {
            if (nodo == null)
            {
                return 0;
            }

            return 1 + ContarNodos(nodo.Izquierdo)
                     + ContarNodos(nodo.Derecho);
        }
    }

    class Program
    {
        static void Main()
        {
            ArbolBinarioBusqueda arbol = new ArbolBinarioBusqueda();
            int opcion;

            Console.WriteLine("INSTITUTO TECNOLOGICO DE PARRAL");
            Console.WriteLine("Estructura de Datos - Unidad 4");
            Console.WriteLine("Autores:");
            Console.WriteLine("Jesus Yamil Castro Cano");
            Console.WriteLine("Gabriel Angel Avalos Silva");

            do
            {
                Console.WriteLine("\n--- ARBOL BINARIO DE BUSQUEDA ---");
                Console.WriteLine("1. Insertar numero");
                Console.WriteLine("2. Buscar numero");
                Console.WriteLine("3. Mostrar recorridos");
                Console.WriteLine("4. Contar nodos");
                Console.WriteLine("0. Salir");
                opcion = LeerEntero("Opcion: ");

                switch (opcion)
                {
                    case 1:
                        int nuevo = LeerEntero("Numero a insertar: ");
                        if (arbol.Insertar(nuevo))
                        {
                            Console.WriteLine("Numero insertado correctamente.");
                        }
                        else
                        {
                            Console.WriteLine("El numero ya existe; no se inserto.");
                        }
                        break;

                    case 2:
                        int buscado = LeerEntero("Numero a buscar: ");
                        Console.WriteLine(arbol.Buscar(buscado)
                            ? "El valor existe en el arbol."
                            : "El valor no existe en el arbol.");
                        break;

                    case 3:
                        arbol.MostrarPreorden();
                        arbol.MostrarInorden();
                        arbol.MostrarPostorden();
                        break;

                    case 4:
                        Console.WriteLine("Total de nodos: "
                                          + arbol.ContarNodos());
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
