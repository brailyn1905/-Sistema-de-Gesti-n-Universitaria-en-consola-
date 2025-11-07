using System;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase principal del programa - Punto de entrada
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Crear e iniciar la interfaz de usuario
                InterfazUsuario interfaz = new InterfazUsuario();
                interfaz.Iniciar();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\nError crítico en el sistema: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine("\nPresione cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}