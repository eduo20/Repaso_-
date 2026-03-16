using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repaso__
{
    internal class Sueldo
    {
        int no_empleado;
        decimal horastrabajadas;
        int mes;

        public int No_empleado { get => no_empleado; set => no_empleado = value; }
        public decimal Horastrabajadas { get => horastrabajadas; set => horastrabajadas = value; }
        public int Mes { get => mes; set => mes = value; }
    }
}
