using System;
using System.Collections.Generic;

namespace Laboratorio1
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Vehiculo> vehiculos = new List<Vehiculo>();

            Automovil auto1 = new Automovil("Toyota", "Corolla", 2022, "Gasolina");
            Camion camion1 = new Camion("Volvo", "FH16", 2021, 18.5);

            vehiculos.Add(auto1);
            vehiculos.Add(camion1);

            Flota flota = new Flota();
            flota.AgregarVehiculo(auto1);
            flota.AgregarVehiculo(camion1);

            int opcion = 0;

            do
            {
                Console.WriteLine("\n=== MENU ===");
                Console.WriteLine("1. Mostrar informacion de vehiculos");
                Console.WriteLine("2. Calcular costo de viaje");
                Console.WriteLine("3. Salir");

                bool opcionValida = false;
                while (!opcionValida)
                {
                    try
                    {
                        Console.Write("Seleccione una opcion: ");
                        opcion = int.Parse(Console.ReadLine());
                        opcionValida = true;
                    }
                    catch
                    {
                        Console.WriteLine("Error: Ingrese un valor numerico valido.");
                    }
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n--- Usando Flota ---");
                        flota.MostrarFlota();

                        Console.WriteLine("\n--- Usando Lista de Vehiculos ---");
                        foreach (Vehiculo v in vehiculos)
                        {
                            Console.WriteLine("-------------------");
                            v.MostrarInformacion();
                        }
                        Console.WriteLine("-------------------");
                        break;

                    case 2:
                        Console.WriteLine("\nVehiculos disponibles:");
                        for (int i = 0; i < vehiculos.Count; i++)
                        {
                            Console.Write($"{i + 1}. ");
                            vehiculos[i].MostrarInformacion();
                            Console.WriteLine();
                        }

                        int index = -1;
                        bool indexValido = false;
                        while (!indexValido)
                        {
                            try
                            {
                                Console.Write("Seleccione el numero del vehiculo: ");
                                index = int.Parse(Console.ReadLine()) - 1;
                                indexValido = true;
                            }
                            catch
                            {
                                Console.WriteLine("Error: Ingrese un valor numerico valido.");
                            }
                        }

                        if (index >= 0 && index < vehiculos.Count)
                        {
                            double distancia = 0;
                            bool distanciaValida = false;
                            while (!distanciaValida)
                            {
                                try
                                {
                                    Console.Write("Ingrese la distancia del viaje (km): ");
                                    distancia = double.Parse(Console.ReadLine());
                                    distanciaValida = true;
                                }
                                catch
                                {
                                    Console.WriteLine("Error: Ingrese un valor numerico valido.");
                                }
                            }

                            double costoPorKm = 1.5;
                            double costoTotal = distancia * costoPorKm;

                            Console.WriteLine($"\nVehiculo: {vehiculos[index].GetMarca()} {vehiculos[index].GetModelo()}");
                            Console.WriteLine($"Distancia: {distancia} km");
                            Console.WriteLine($"Costo del viaje: S/. {costoTotal:F2}");
                        }
                        else
                        {
                            Console.WriteLine("Numero de vehiculo invalido.");
                        }
                        break;

                    case 3:
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion no valida.");
                        break;
                }

            } while (opcion != 3);
        }
    }
}