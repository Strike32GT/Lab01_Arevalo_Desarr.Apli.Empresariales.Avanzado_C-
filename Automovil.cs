using System;
using System.Collections.Generic;
using System.Text;

namespace Laboratorio1
{
    internal class Automovil : Vehiculo
    {
        private string Combustible;

        public Automovil(string marca, string modelo, int anio, string combustible)
            : base(marca, modelo, anio)
        {
            Combustible = combustible;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Combustible: {Combustible}");
        }
    }
}
