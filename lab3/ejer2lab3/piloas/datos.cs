namespace piloas
{
    internal class datos
    {
        public string nombre;
        public string Resolu;
        public string tamano;

        public datos(string _nombre, string _resu, string _tamano)
        {
            nombre = _nombre;
            Resolu = _resu;
            tamano = _tamano;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Resolucion
        {
            get { return Resolu; }
            set { Resolu = value; }
        }

        public string Tamano
        {
            get { return tamano; }
            set { tamano = value; }
        }
    }
}