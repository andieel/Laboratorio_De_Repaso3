using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laboratorio_De_Repaso3
{
    internal class Propiedad
    {

        int numeroDeCasa;
        int dpiDelDue;
        double cuotaDeMantenimiento;

        public int NumeroDeCasa { get => numeroDeCasa; set => numeroDeCasa = value; }
        public int DpiDelDue { get => dpiDelDue; set => dpiDelDue = value; }
        public double CuotaDeMantenimiento { get => cuotaDeMantenimiento; set => cuotaDeMantenimiento = value; }
    }
}
