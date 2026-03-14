using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace piloas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // usamos linkest
        LinkedList<datos> pilanom = new LinkedList<datos>();

        Queue<datos> cola = new Queue<datos>();
        // equivalente a una pila, pero con una lista enlazada
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        //  equivalente a Push
        private void button1_Click(object sender, EventArgs e)
        {
            // creamos un nuevo objeto datos con la información de los textboxes
            datos jo = new datos(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
            );

            // equivalente a Push
            pilanom.AddFirst(jo);

            int n = dataGridView1.Rows.Add();
            dataGridView1.Rows[n].Cells[0].Value = jo.Nombre;
            dataGridView1.Rows[n].Cells[1].Value = jo.Resolucion;
            dataGridView1.Rows[n].Cells[2].Value = jo.Tamano;
        }


        private void button2_Click(object sender, EventArgs e)
        {
            //  verificamos si la pila está vacía
            if (pilanom.Count == 0)
            {
                MessageBox.Show("Pila vacia");
                return;
            }

            datos elemento = pilanom.First.Value;

            // equivalente a Pop
            pilanom.RemoveFirst();

            MessageBox.Show("Se eliminó: " + elemento.Nombre);
            // actualizamos el DataGridView
            dataGridView1.Rows.Clear();
            // volvemos a agregar los elementos restantes de la pila al DataGridView

            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Resolucion, d.Tamano);
            }
        }


        private void button3_Click(object sender, EventArgs e)
        {
            // verificamos si la pila está vacía
            int aux = pilanom.Count;

            if (pilanom.Count == 0)
            {
                MessageBox.Show("datos vaci0");
                return;
            }
            // movemos la mitad de los elementos de la pila a la cola

            for (int i = 0; i < aux / 2; i++)
            {// obtenemos el elemento superior de la pila
                datos elemento = pilanom.First.Value;
                pilanom.RemoveFirst();
                cola.Enqueue(elemento);
            }
            // agregamos el nuevo elemento a la pila
            datos nuevo = new datos(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
            );
            // equivalente a Push
            pilanom.AddFirst(nuevo);
            // movemos los elementos de la cola de vuelta a la pila
            while (cola.Count > 0)
            {
                pilanom.AddFirst(cola.Dequeue());
            }
            // actualizamos el DataGridView
            dataGridView1.Rows.Clear();
            // volvemos a agregar los elementos de la pila al DataGridView
            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Resolucion, d.Tamano);
            }
        }

        int poc; private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label2_Click(object sender, EventArgs e) { }
        private void button4_Click(object sender, EventArgs e)
        {// verificamos si la pila está vacía

            while (pilanom.Count > 0)
            {// movemos la mitad de los elementos de la pila a la cola
                cola.Enqueue(pilanom.First.Value);
                pilanom.RemoveFirst();
            }
            // agregamos el nuevo elemento a la pila
            datos nuevo = new datos(
                textBox1.Text,
                textBox2.Text,
                textBox3.Text
            );
            // equivalente a Push
            pilanom.AddFirst(nuevo);

            while (cola.Count > 0)
            {
                pilanom.AddFirst(cola.Dequeue());
            }
            // actualizamos el DataGridView

            dataGridView1.Rows.Clear();

            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Resolucion, d.Tamano);
            }
        }


        private void button5_Click(object sender, EventArgs e)
        {// verificamos si la pila está vacía
            string buscar = textBox1.Text;

            bool encontrado = false;
            // buscamos el elemento en la pila
            foreach (datos d in pilanom)
            {
                if (d.Nombre == buscar)
                {
                    MessageBox.Show("Encontrado\nNombre: " + d.Nombre +
                                    "\nResolucion: " + d.Resolucion +
                                    "\ntamano: " + d.tamano);

                    encontrado = true;
                    break;
                }
            }
            // si no se encontró el elemento, mostramos un mensaje
            if (!encontrado)
            {
                MessageBox.Show("No se encontró el nombre");
            }
        }
    }
}