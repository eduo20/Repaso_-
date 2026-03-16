using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repaso__
{
    internal class Resultados2
    {
        string nombre_empleado;
        decimal sueldo_total;
        int mes;

        public string Nombre_empleado { get => nombre_empleado; set => nombre_empleado = value; }
        public decimal Sueldo_total { get => sueldo_total; set => sueldo_total = value; }
        public int Mes { get => mes; set => mes = value; }
    }
}
