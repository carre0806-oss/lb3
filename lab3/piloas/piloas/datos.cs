using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace piloas
{
    internal class datos
    {
        public string nombre;
        public double calificacion;
        public string aula;

        // referencia al siguiente nodo
        public datos siguiente;
        // Constructor para inicializar los datos
        public datos(string _nombre, double _calificacion, string _aula)
        {
            // Inicializar los campos con los valores proporcionados
            nombre = _nombre;
            calificacion = _calificacion;
            aula = _aula;
            siguiente = null;
        }

        // Propiedades para acceder a los campos de la clase
        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public double Calificacion
        {
            get { return calificacion; }
            set { calificacion = value; }
        }

        public string Aula
        {
            get { return aula; }
            set { aula = value; }
        }



    }
}
