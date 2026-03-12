using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace Laboratorio_De_Repaso3
{
    public partial class Form1 : Form
    {
        List<Propietario> propietarios = new List<Propietario>();
        List<Propiedad> propiedades = new List<Propiedad>();

        public Form1()
        {
            InitializeComponent();
        }

        private void LeerPropietarios()
        {
            string fileName = @"Propietarios.txt";

            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                Propietario propietario = new Propietario();

                propietario.Dpi = Convert.ToInt32(reader.ReadLine());
                propietario.Nombre = reader.ReadLine();
                propietario.Apellido = reader.ReadLine();

                propietarios.Add(propietario);
            }

            reader.Close();
        }

        private void LeerPropiedades()
        {
            string fileName = @"Propiedades.txt";

            FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            StreamReader reader = new StreamReader(stream);

            while (reader.Peek() > -1)
            {
                Propiedad propiedad = new Propiedad();

                propiedad.NumeroDeCasa =Convert.ToInt32 (reader.ReadLine());
                propiedad.DpiDelDue = Convert.ToInt32(reader.ReadLine());
                propiedad.CuotaDeMantenimiento = Convert.ToDouble(reader.ReadLine());

                propiedades.Add(propiedad);
            }

            reader.Close();
        }

        private void MostrarDatos()
        {
            var lista = from p in propiedades
                        join pr in propietarios
                        on p.DpiDelDue equals pr.Dpi
                        select new
                        {
                            Nombre = pr.Nombre,
                            Apellido = pr.Apellido,
                            Casa = p.NumeroDeCasa,
                            Cuota = p.CuotaDeMantenimiento
                        };

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = lista.ToList();
        }

       

        private void buttonCargarDatos_Click(object sender, EventArgs e)
        {
            LeerPropietarios();
            LeerPropiedades();
            MostrarDatos();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LeerPropietarios();
            LeerPropiedades();
            MostrarDatos();
        }

        private void buttonOrdenar_Click(object sender, EventArgs e)
        {
            var lista = from p in propiedades
                        join pr in propietarios
                        on p.DpiDelDue equals pr.Dpi
                        orderby p.CuotaDeMantenimiento
                        select new
                        {
                            Nombre = pr.Nombre,
                            Apellido = pr.Apellido,
                            Casa = p.NumeroDeCasa,
                            Cuota = p.CuotaDeMantenimiento
                        };

            dataGridView1.DataSource = lista.ToList();
        }

        private void buttonCuotaAlta_Click(object sender, EventArgs e)
        {
            var lista = (from p in propiedades
                         join pr in propietarios
                         on p.DpiDelDue equals pr.Dpi
                         orderby p.CuotaDeMantenimiento descending
                         select new
                         {
                             Nombre = pr.Nombre,
                             Apellido = pr.Apellido,
                             Casa = p.NumeroDeCasa,
                             Cuota = p.CuotaDeMantenimiento
                         }).Take(3);

            dataGridView1.DataSource = lista.ToList();
        }

        private void buttonCuotasBajas_Click(object sender, EventArgs e)
        {
            var lista = (from p in propiedades
                         join pr in propietarios
                         on p.DpiDelDue equals pr.Dpi
                         orderby p.CuotaDeMantenimiento
                         select new
                         {
                             Nombre = pr.Nombre,
                             Apellido = pr.Apellido,
                             Casa = p.NumeroDeCasa,
                             Cuota = p.CuotaDeMantenimiento
                         }).Take(3);

            dataGridView1.DataSource = lista.ToList();
        }

        private void buttonMayorCuota_Click(object sender, EventArgs e)
        {
            var mayor = (from p in propiedades
                         join pr in propietarios
                         on p.DpiDelDue equals pr.Dpi
                         orderby p.CuotaDeMantenimiento descending
                         select new
                         {
                             Nombre = pr.Nombre,
                             Apellido = pr.Apellido,
                             Cuota = p.CuotaDeMantenimiento
                         }).First();

            MessageBox.Show("El propietario con mayor cuota es: "
                            + mayor.Nombre + " " + mayor.Apellido +
                            "\nDebe pagar: Q" + mayor.Cuota);
        }

    }


}