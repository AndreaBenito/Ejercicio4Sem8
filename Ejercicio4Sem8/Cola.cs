using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio4Sem8
{
    internal class Cola
    {
        public Nodo inicio, fin;
        public int tope, limite;

        public Cola()
        {
            inicio = fin = null;
            tope = 0;
            limite = 10;
        }

        public bool estaVacio()
        {
            return (tope == 0);
        }
        public bool estaLleno()
        {
            return (tope == limite);
        }

        public void Encolar(string dato, string prioridad)
        {
            Nodo aux = new Nodo(dato, prioridad);
            if (estaVacio())
            {
                inicio = fin = aux;
            }
            else
            {
                fin.siguiente = aux;
                fin = aux;
            }
            tope++;
        }

        public Nodo Desencolar()
        {
            Nodo retirado = null;
            if (!estaVacio())
            {
                retirado = inicio;
                if (inicio == fin) inicio = fin = null;
                else inicio = inicio.siguiente;
                tope--;
            }
            return retirado;
        }

        public void mostrar(DataGridView DGV)
        {
            DGV.Rows.Clear();
            Nodo actual = inicio;
            while (actual != null)
            {
                DGV.Rows.Add(
                    actual.dato,
                    actual.prioridad
                );
                actual = actual.siguiente;
            }
        }
    }
}
