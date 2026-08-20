using System;
using System.Collections.Generic;
using System.Text;

namespace Laboratorio1
{
    internal class Vehiculo
    {
        private string Marca;
        private string Modelo;
        private int Anio;

        public Vehiculo(string marca, string modelo, int anio)
        {
            Marca = marca;
            Modelo = modelo;
            Anio = anio;
        }

        public virtual void MostrarInformacion()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Año: {Anio}");
        }

        public string GetMarca() => Marca;
        public string GetModelo() => Modelo;
        public int GetAnio() => Anio;
    }
}
