using System.Collections;
using System.Runtime.Intrinsics.X86;

namespace piloas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Configurar las columnas del DataGridView
        }
        // Crear una pila para almacenar los datos
        Stack<datos> pilanom = new Stack<datos>();

        Queue<datos> cola = new Queue<datos>();
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

            // Crear un nuevo objeto datos con la información ingresada
            datos jo = new datos(
        textBox1.Text,
        double.Parse(textBox2.Text),
        textBox3.Text
    );
            // Agregar el nuevo objeto a la pila

            pilanom.Push(jo);

            int n = dataGridView1.Rows.Add();
            dataGridView1.Rows[n].Cells[0].Value = jo.Nombre;
            dataGridView1.Rows[n].Cells[1].Value = jo.Calificacion;
            dataGridView1.Rows[n].Cells[2].Value = jo.Aula;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // Verificar si la pila está vacía antes de intentar eliminar un elemento
            if (pilanom.Count == 0)
            {
                MessageBox.Show("Pila vacia");
                return;
            }
            else
            {
                datos elemento = pilanom.Pop();

                MessageBox.Show("Se eliminó: " + elemento.Nombre);


            }
            // Limpiar el DataGridView y volver a agregar los elementos restantes de la pila
            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Calificacion, d.Aula);
            }

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            // Verificar si la pila está vacía antes de intentar eliminar un elemento
            int aux = pilanom.Count;

            if (pilanom.Count == 0)
            {
                MessageBox.Show("Pila vacia");
                return;
            }
            // Mover la mitad de los elementos de la pila a la cola

            for (int i = 0; i < aux / 2; i++)
            {
                datos elemento = pilanom.Pop();
                cola.Enqueue(elemento);
            }
            // Crear un nuevo objeto datos con la información ingresada
            datos nuevo = new datos(
                textBox1.Text,
                double.Parse(textBox2.Text),
                textBox3.Text
            );
            // Agregar el nuevo objeto a la pila
            pilanom.Push(nuevo);
            // Mover los elementos de la cola de vuelta a la pila
            while (cola.Count > 0)
            {
                pilanom.Push(cola.Dequeue());
            }
            // Limpiar el DataGridView y volver a agregar los elementos de la pila
            dataGridView1.Rows.Clear();

            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Calificacion, d.Aula);
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        int poc;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            int aux = pilanom.Count;

            // mover toda la pila a la cola
            while (pilanom.Count > 0)
            {
                cola.Enqueue(pilanom.Pop());
            }

            // crear el nuevo dato
            datos nuevo = new datos(
                textBox1.Text,
                double.Parse(textBox2.Text),
                textBox3.Text
            );

            // insertar primero en la pila
            pilanom.Push(nuevo);

            // regresar los datos
            while (cola.Count > 0)
            {
                pilanom.Push(cola.Dequeue());

            }
            // Limpiar el DataGridView y volver a agregar los elementos de la pila
            dataGridView1.Rows.Clear();
            foreach (datos d in pilanom)
            {
                dataGridView1.Rows.Add(d.Nombre, d.Calificacion, d.Aula);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {// Obtener el nombre a buscar desde el TextBox
            string buscar = textBox1.Text;
            // Variable para indicar si se encontró el nombre
            bool encontrado = false;
            // Recorrer la pila para buscar el nombre
            foreach (datos d in pilanom)
            {// Comparar el nombre del objeto con el nombre a buscar
                if (d.Nombre == buscar)
                {// Si se encuentra, mostrar la información en un MessageBox
                    MessageBox.Show("Encontrado\nNombre: " + d.Nombre +
                                    "\nCalificación: " + d.Calificacion +
                                    "\nAula: " + d.Aula);

                    encontrado = true;
                    break;
                }
            }
            // Si no se encontró el nombre, mostrar un mensaje indicando que no se encontró

            if (!encontrado)
            {
                MessageBox.Show("No se encontró el nombre");
            }
        }
    }
}
