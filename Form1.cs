using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Repaso__
{
    public partial class Form1 : Form
    {
        List<Sueldo> sueldos = new List<Sueldo>();
        List<Empleados> empleados = new List<Empleados>();
        List<Resultados> resultados = new List<Resultados>();
        List<Resultados2> resultados1 = new List<Resultados2>();
        public Form1()
        {
            InitializeComponent();
        }
        private void Leer_Empleados()
        {
            string fileName = @"C:\Users\eduar\Desktop\UMES 2025\3 semestre ing\Progra III\rep\Empleados.txt";
            if (File.Exists(fileName))
            {
                FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                StreamReader reader = new StreamReader(stream);
                while(reader.Peek() > -1) 
                {
                    Empleados empleado = new Empleados();
                    empleado.NoEmpleado = Convert.ToInt32(reader.ReadLine());
                    empleado.Nombre = reader.ReadLine();
                    empleado.Sueldo_porhora = Convert.ToDecimal(reader.ReadLine());
                    empleados.Add(empleado);

                }
                reader.Close();
            }
        }

        private void Leer_datosSueldo()
        {
            string fileName = @"C:\Users\eduar\Desktop\UMES 2025\3 semestre ing\Progra III\rep\sueldo.txt";
            if(File.Exists(fileName))
            {
                FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
                StreamReader reader = new StreamReader(stream);
                while(reader.Peek() > -1)
                {
                    Sueldo sueldo = new Sueldo();
                    sueldo.No_empleado = Convert.ToInt32(reader.ReadLine());
                    sueldo.Horastrabajadas = Convert.ToDecimal(reader.ReadLine());
                    sueldo.Mes = Convert.ToInt32(reader.ReadLine());
                    sueldos.Add(sueldo);
                }
                reader.Close();
            }
        }

       
        private void Guardar_datos()
        {
            string fileName = @"C:\Users\eduar\Desktop\UMES 2025\3 semestre ing\Progra III\rep\sueldo.txt";
            FileStream stream = new FileStream(fileName, FileMode.Create, FileAccess.Write);
            StreamWriter writer = new StreamWriter(stream);
            foreach (Sueldo sueldo in sueldos)
            {
                writer.WriteLine(sueldo.No_empleado);
                writer.WriteLine(sueldo.Horastrabajadas);
                writer.WriteLine(sueldo.Mes);
            }
            writer.Close();
        }



        private void buttonIngresar_Click(object sender, EventArgs e)
        {
            int mes= Convert.ToInt32(textBoxMes.Text);
            if(mes< 1 || mes > 12)
            {
                MessageBox.Show("Ingrese un mes valido", 
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                textBoxMes.Focus();
                return;
            }
            decimal horas = Convert.ToDecimal(numericUpDownHoras.Value);
            if(horas < 1 || horas > 248)
            {
                MessageBox.Show("Ingrese un numero de horas valido",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                numericUpDownHoras.Focus();
                return;
            }
            Sueldo sueldo = new Sueldo();
            sueldo.No_empleado = Convert.ToInt32(textBoxNumero.Text);
            sueldo.Horastrabajadas = horas;
            sueldo.Mes = mes;
            sueldos.Add(sueldo);
            Guardar_datos();

            MessageBox.Show("Datos guardados correctamente.",
                            "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonMostrar1_Click(object sender, EventArgs e)
        {
            resultados.Clear();

            foreach(Sueldo sueldo in sueldos)
            {
                
                foreach(Empleados empleado in empleados)
                {
                    if (sueldo.No_empleado == empleado.NoEmpleado)
                    {
                        Resultados resultado = new Resultados();
                        resultado.No_empleado1 = sueldo.No_empleado;
                        resultado.Nombre_emp = empleado.Nombre;
                        resultado.Sueldo_hora = empleado.Sueldo_porhora;
                        resultado.Sueldo_total = sueldo.Horastrabajadas;
                        resultado.Mes = sueldo.Mes;
                        resultados.Add(resultado);
                    }
                }

            }
            mostrar1();

        }
        private void mostrar1()
        {
            dataGridViewDatos.DataSource = null;
            dataGridViewDatos.DataSource = resultados;
            dataGridViewDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dataGridViewResultado_final.DataSource = null;
            dataGridViewResultado_final.DataSource = resultados1;
            dataGridViewResultado_final.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Leer_datosSueldo();
            Leer_Empleados();
            mostrar1();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            resultados1.Clear();
            foreach (Sueldo sueldo in sueldos)
                
            {
                foreach (Empleados empleado in empleados)
                {
                    if(sueldo.No_empleado == empleado.NoEmpleado)
                    {
                        Resultados2 resultado2 = new Resultados2();
                        resultado2.Nombre_empleado = empleado.Nombre;
                        resultado2.Sueldo_total = sueldo.Horastrabajadas * empleado.Sueldo_porhora;
                        resultado2.Mes = sueldo.Mes;
                        resultados1.Add(resultado2);
                    }
                }
            }mostrar1();
        }
    }
}
