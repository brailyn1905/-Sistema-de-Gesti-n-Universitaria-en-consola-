using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.IO;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Sistema simple de logging para registrar operaciones importantes
    /// </summary>
    public class SistemaLogs
    {
        private static List<string> _logs = new List<string>();
        private const string ARCHIVO_LOG = "sistema_universitario.log";

        /// <summary>
        /// Registra una operación en el sistema de logs
        /// </summary>
        public static void RegistrarLog(string operacion, string detalle = "")
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string mensaje = $"[{timestamp}] {operacion}";

            if (!string.IsNullOrEmpty(detalle))
                mensaje += $" - {detalle}";

            _logs.Add(mensaje);

            // Guardar en archivo
            try
            {
                File.AppendAllText(ARCHIVO_LOG, mensaje + Environment.NewLine);
            }
            catch { } // Ignorar errores de escritura
        }

        /// <summary>
        /// Muestra todos los logs registrados
        /// </summary>
        public static void MostrarLogs()
        {
            Console.WriteLine("\n=== REGISTRO DE OPERACIONES (LOGS) ===");
            foreach (var log in _logs)
            {
                Console.WriteLine(log);
            }
        }
    }
}