using System;
using System.Collections.Generic;
using System.Text;

namespace Laboratorio1
{
    internal class Camion : Vehiculo
    {
        private double CapacidadCarga;
        public Camion(string marca, string modelo, int anio, double capacidadCarga)
            : base(marca, modelo, anio)
        {
            CapacidadCarga = capacidadCarga;
        }

        public override void MostrarInformacion()
        {
            base.MostrarInformacion();
            Console.WriteLine($"Capacidad de Carga: {CapacidadCarga} toneladas");
        }
    }
}
