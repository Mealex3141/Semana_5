using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana5
{
    public class Cellphone
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public string Color { get; set; }
        public int RamGb { get; set; }
        public string CamaraPrincipal { get; set; }
        public string Bateria { get; set; }
        public double VelocidadProcesadorGhz { get; set; }

        public override string ToString()
        {
            return $"{Marca} {Modelo} ({Color}) - {RamGb}GB RAM - {CamaraPrincipal} - {Bateria} - {VelocidadProcesadorGhz}GHz";
        }
    }
}
