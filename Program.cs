using System;

namespace LenguajeProgramacion2
{
    class Program
    {
        static void Main(string[] args)
        {
            // Asignación de datos personales
            string nombre = "Neifry Dariell";
            string apellido = "Terrero Arache";
            int edad = 20;
            double altura = 5.6;

            // Mostrar información en consola
            Console.WriteLine("----- Datos Personales -----");
            Console.WriteLine("Hola, mi nombre es Neifry Dariell Terrero Arache");
            Console.WriteLine("Tengo 20 años");
            Console.WriteLine("Mi altura es 5.6");

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}

