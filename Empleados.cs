using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repaso__
{
    internal class Empleados
    {
        int noEmpleado;
        string nombre;
        decimal sueldo_porhora;

        public int NoEmpleado { get => noEmpleado; set => noEmpleado = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public decimal Sueldo_porhora { get => sueldo_porhora; set => sueldo_porhora = value; }
    }
}
