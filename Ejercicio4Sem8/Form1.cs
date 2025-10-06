using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio4Sem8
{
    public partial class Form1 : Form
    {
        Cola _cola = new Cola();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnEncolar_Click(object sender, EventArgs e)
        {
            string dato = txtElemento.Text;
            string prioridad = cmbPrioridades.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(dato) && !string.IsNullOrEmpty(prioridad))
            {
                _cola.Encolar(dato, prioridad);
                _cola.mostrar(dgvCola);
                MessageBox.Show("Elemento insertado con prioridad: " + prioridad);
            }
            else
            {
                MessageBox.Show("Ingrese el dato y seleccione la prioridad.");
            }
        }

        private void btnDesencolar_Click(object sender, EventArgs e)
        {
            if (!_cola.estaVacio())
            {
                Nodo desencolado = _cola.Desencolar();
                _cola.mostrar(dgvCola);
                MessageBox.Show("Elemento desencolado: " + desencolado.dato + " con prioridad: " + desencolado.prioridad);
            }
            else
            {
                MessageBox.Show("La cola está vacía.");
            }
        }
    }
}
