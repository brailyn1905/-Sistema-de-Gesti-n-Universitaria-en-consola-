using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que demuestra el uso de boxing, unboxing y conversiones de tipos
    /// </summary>
    public static class ManejadorTipos
    {
        /// <summary>
        /// Convierte diferentes tipos de datos usando pattern matching
        /// </summary>
        public static string ConvertirDatos(object dato)
        {
            // Pattern matching con switch expression (C# 8.0+)
            return dato switch
            {
                int entero => $"Número entero: {entero:N0}",
                double doble => $"Número decimal: {doble:F2}",
                decimal dec => $"Decimal: {dec:C2}",
                string texto => $"Texto: '{texto}'",
                DateTime fecha => $"Fecha: {fecha:dd/MM/yyyy HH:mm:ss}",
                bool booleano => $"Booleano: {(booleano ? "Sí" : "No")}",
                null => "Valor nulo",
                _ => $"Tipo no reconocido: {dato.GetType().Name}"
            };
        }

        /// <summary>
        /// Parsea una cadena a decimal de forma segura usando TryParse
        /// </summary>
        public static (bool exito, decimal valor, string mensaje) ParsearCalificacion(string entrada)
        {
            // Intentar parsear de forma segura
            if (decimal.TryParse(entrada, out decimal resultado))
            {
                // Validar rango
                if (resultado >= 0 && resultado <= 10)
                {
                    return (true, resultado, "Calificación válida");
                }
                else
                {
                    return (false, 0, "La calificación debe estar entre 0 y 10");
                }
            }

            return (false, 0, $"No se pudo convertir '{entrada}' a un número decimal");
        }

        /// <summary>
        /// Demuestra boxing y unboxing con calificaciones
        /// </summary>
        public static void DemostrarBoxingUnboxing()
        {
            Console.WriteLine("\n=== DEMOSTRACIÓN DE BOXING Y UNBOXING ===");
            // Boxing: convertir value type (decimal) a reference type (object)
            decimal calificacion = 8.5m;
            object calificacionBoxed = calificacion; // Boxing
            Console.WriteLine($"Boxing: decimal {calificacion} -> object");
            Console.WriteLine($"Tipo de calificacionBoxed: {calificacionBoxed.GetType().Name}");

            // Unboxing: convertir reference type (object) de vuelta a value type (decimal)
            decimal calificacionUnboxed = (decimal)calificacionBoxed;
            Console.WriteLine($"Unboxing: object -> decimal {calificacionUnboxed}");

            // Demostrar conversión de datos con diferentes tipos
            Console.WriteLine("\n--- Conversión de diferentes tipos ---");
            object[] datos = { 42, 3.14159, 95.5m, "Aprobado", DateTime.Now, true };
            foreach (var dato in datos)
            {
                // Cada elemento en el array causa boxing al almacenarse como object
                Console.WriteLine(ConvertirDatos(dato));
            }
        }
    }
}