using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace albolBBL
{
    internal class ArbolBinario
    {
        public Nodo Raiz;

        public ArbolBinario()
        {
            Raiz = null;
        }

        // Insertar un nodo (esencial para construir el árbol)
        public void Insertar(int valor)
        {
            Raiz = InsertarRec(Raiz, valor);
        }

        private Nodo InsertarRec(Nodo raiz, int valor)
        {
            if (raiz == null)
            {
                raiz = new Nodo(valor);
                return raiz;
            }

            if (valor < raiz.Data)
                raiz.Izquierdo = InsertarRec(raiz.Izquierdo, valor);
            else if (valor > raiz.Data)
                raiz.Derecho = InsertarRec(raiz.Derecho, valor);

            return raiz;
        }
        public void PreOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.Data + " ");
                PreOrden(nodo.Izquierdo);
                PreOrden(nodo.Derecho);
            }
        }

        // 2. Inorden: Izquierdo -> Raíz -> Derecho (¡Este recorre el árbol de forma ordenada!)
        public void InOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                InOrden(nodo.Izquierdo);
                Console.Write(nodo.Data + " ");
                InOrden(nodo.Derecho);
            }
        }

        // 3. Posorden: Izquierdo -> Derecho -> Raíz
        public void PosOrden(Nodo nodo)
        {
            if (nodo != null)
            {
                PosOrden(nodo.Izquierdo);
                PosOrden(nodo.Derecho);
                Console.Write(nodo.Data + " ");
            }
        }
        public bool Modificar(Nodo nodo, int valorViejo, int valorNuevo)
        {
            if (nodo == null) return false;

            if (nodo.Data == valorViejo)
            {
                nodo.Data = valorNuevo;
                return true;
            }

            if (valorViejo < nodo.Data)
                return Modificar(nodo.Izquierdo, valorViejo, valorNuevo);
            else
                return Modificar(nodo.Derecho, valorViejo, valorNuevo);
        }

        // Eliminar un nodo
        public void Eliminar(int valor)
        {
            Raiz = EliminarRec(Raiz, valor);
        }

        private Nodo EliminarRec(Nodo raiz, int valor)
        {
            if (raiz == null) return raiz;

            // Buscar el nodo a eliminar
            if (valor < raiz.Data)
                raiz.Izquierdo = EliminarRec(raiz.Izquierdo, valor);
            else if (valor > raiz.Data)
                raiz.Derecho = EliminarRec(raiz.Derecho, valor);
            else
            {
                // Caso 1: El nodo no tiene hijos o tiene un solo hijo
                if (raiz.Izquierdo == null)
                    return raiz.Derecho;
                else if (raiz.Derecho == null)
                    return raiz.Izquierdo;

                // Caso 2: El nodo tiene dos hijos. 
                // Buscamos el sucesor en inorden (el menor del subárbol derecho)
                raiz.Data = EncontrarValorMinimo(raiz.Derecho);

                // Eliminar el sucesor
                raiz.Derecho = EliminarRec(raiz.Derecho, raiz.Data);
            }
            return raiz;
        }

        private int EncontrarValorMinimo(Nodo raiz)
        {
            int minV = raiz.Data;
            while (raiz.Izquierdo != null)
            {
                minV = raiz.Izquierdo.Data;
                raiz = raiz.Izquierdo;
            }
            return minV;
        }
    }
}
