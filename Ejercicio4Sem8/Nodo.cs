using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio4Sem8
{
    internal class Nodo
    {
        public string dato;
        public string prioridad;
        public Nodo siguiente;

        public Nodo(string dato,string prioridad)
        {
            this.dato = dato;
            this.prioridad = prioridad;
            this.siguiente = null;
        }
    }
}
