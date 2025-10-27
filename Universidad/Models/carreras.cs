using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Universidad.models
{
    public class Carrera
    {
        public string Codigo { set; get; }
        public string Nombre{set; get; }

        public double Precio { set; get; }

        public Carrera (string codigo, string nombre, double precio)
        {
            Codigo = codigo;
            Nombre = nombre;
            Precio = precio;
        }   
    }
}
