using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace albolBBL
{
    internal class Nodo
    {
        public int Data;
        public Nodo Izquierdo;
        public Nodo Derecho;

        public Nodo(int valor)
        {
            Data = valor;
            Izquierdo = null;
            Derecho = null;
        }
    }
}
