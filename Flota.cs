using System;
using System.Collections.Generic;
using System.Text;

namespace Laboratorio1
{
    internal class Flota
    {
        private List<Vehiculo> ListaVehiculos = new List<Vehiculo>();
        public void AgregarVehiculo(Vehiculo vehiculo)
        {
            ListaVehiculos.Add(vehiculo);
        }
        public void MostrarFlota()
        {
            Console.WriteLine("=== Informacion de la Flota ===");
            foreach (Vehiculo v in ListaVehiculos)
            {
                Console.WriteLine("-------------------");
                v.MostrarInformacion();
            }
            Console.WriteLine("-------------------");
        }
    }
}
