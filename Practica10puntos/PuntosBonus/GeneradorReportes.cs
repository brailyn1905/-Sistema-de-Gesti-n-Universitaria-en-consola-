using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Generador de reportes formateados en texto
    /// </summary>
    public class GeneradorReportes
    {
        /// <summary>
        /// Genera una tabla formateada con datos
        /// </summary>
        public static string GenerarTabla(string titulo, string[] columnas, List<string[]> filas)
        {
            StringBuilder tabla = new StringBuilder();
            // Calcular anchos de columnas
            int[] anchos = new int[columnas.Length];
            for (int i = 0; i < columnas.Length; i++)
            {
                anchos[i] = columnas[i].Length;
                foreach (var fila in filas)
                {
                    if (i < fila.Length && fila[i].Length > anchos[i])
                        anchos[i] = fila[i].Length;
                }
                anchos[i] += 2; // Padding
            }

            // Título
            int anchoTotal = anchos.Sum() + columnas.Length + 1;
            tabla.AppendLine(new string('=', anchoTotal));
            tabla.AppendLine(CentrarTexto(titulo, anchoTotal));
            tabla.AppendLine(new string('=', anchoTotal));

            // Encabezados
            tabla.Append("|");
            for (int i = 0; i < columnas.Length; i++)
            {
                tabla.Append($" {columnas[i].PadRight(anchos[i] - 1)}|");
            }
            tabla.AppendLine();
            tabla.AppendLine(new string('-', anchoTotal));

            // Filas
            foreach (var fila in filas)
            {
                tabla.Append("|");
                for (int i = 0; i < columnas.Length && i < fila.Length; i++)
                {
                    tabla.Append($" {fila[i].PadRight(anchos[i] - 1)}|");
                }
                tabla.AppendLine();
            }

            tabla.AppendLine(new string('=', anchoTotal));

            return tabla.ToString();
        }

        private static string CentrarTexto(string texto, int ancho)
        {
            if (texto.Length >= ancho)
                return texto;
            int espaciosIzq = (ancho - texto.Length) / 2;
            int espaciosDer = ancho - texto.Length - espaciosIzq;
            return new string(' ', espaciosIzq) + texto + new string(' ', espaciosDer);
        }
    }
}