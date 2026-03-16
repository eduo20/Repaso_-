using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repaso__
{
    internal class Resultados
    {
        int No_empleado;
        string nombre_emp;
        decimal sueldo_hora;
        decimal sueldo_total;
        int mes;

        public int No_empleado1 { get => No_empleado; set => No_empleado = value; }
        public string Nombre_emp { get => nombre_emp; set => nombre_emp = value; }
        public decimal Sueldo_hora { get => sueldo_hora; set => sueldo_hora = value; }
        public decimal Sueldo_total { get => sueldo_total; set => sueldo_total = value; }
        public int Mes { get => mes; set => mes = value; }
    }
}
