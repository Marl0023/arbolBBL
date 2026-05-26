using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace albolBBL
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArbolBinario arbol = new ArbolBinario();

            // Insertando datos de prueba
            arbol.Insertar(50);
            arbol.Insertar(30);
            arbol.Insertar(20);
            arbol.Insertar(40);
            arbol.Insertar(70);
            arbol.Insertar(60);
            arbol.Insertar(80);

            Console.WriteLine("--- RECORRIDOS INICIALES ---");
            Console.Write("Preorden: ");
            arbol.PreOrden(arbol.Raiz);
            Console.WriteLine();

            Console.Write("Inorden (Datos Ordenados): ");
            arbol.InOrden(arbol.Raiz);
            Console.WriteLine();

            Console.Write("Posorden: ");
            arbol.PosOrden(arbol.Raiz);
            Console.WriteLine("\n");

            Console.WriteLine("--- MODIFICAR ---");
            // Modificamos el 40 por un 45 (mantiene el orden del BST en esa posición)
            if (arbol.Modificar(arbol.Raiz, 40, 45))
            {
                Console.Write("Inorden tras modificar 40 por 45: ");
                arbol.InOrden(arbol.Raiz);
                Console.WriteLine();
            }

            Console.WriteLine("\n--- ELIMINAR ---");
            // Eliminamos un nodo con dos hijos (el 70)
            Console.WriteLine("Eliminando el nodo 70...");
            arbol.Eliminar(70);

            Console.Write("Inorden final (sigue ordenado automáticamente): ");
            arbol.InOrden(arbol.Raiz);
            Console.WriteLine();
        }
    }
}
