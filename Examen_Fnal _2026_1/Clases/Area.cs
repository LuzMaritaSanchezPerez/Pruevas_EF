using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Area
    {
        public string nombre;
        public string tipo;
        public int capacidad;

        public override string ToString()
        {
            return nombre + " (Tipo: " + tipo +  " - Capacidad: " + capacidad + ")";
        }
    }
}
