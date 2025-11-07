using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que demuestra todas las funcionalidades del sistema
    /// </summary>
    public class Demostrador
    {
        public static void DemostrarFuncionalidades(
            Repositorio<Estudiante> repoEstudiantes,
            Repositorio<Profesor> repoProfesores,
            Repositorio<Curso> repoCursos,
            GestorMatriculas gestorMatriculas)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=================================================");
            Console.WriteLine("         DEMOSTRACIÓN DE FUNCIONALIDADES         ");
            Console.WriteLine("=================================================");
            Console.ResetColor();

            // 1. Demostrar Boxing y Unboxing (Requerimiento 5)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n1. BOXING Y UNBOXING Y CONVERSIÓN DE TIPOS (Requerimiento 5)");
            Console.ResetColor();
            ManejadorTipos.DemostrarBoxingUnboxing();
            Console.WriteLine(ManejadorTipos.ConvertirDatos(DateTime.Now));
            EsperarTecla();

            // 2. Demostrar Reflection - Análisis de Clases (Requerimiento 6)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n2. ANÁLISIS CON REFLECTION (Requerimiento 6)");
            Console.ResetColor();
            AnalizadorReflection.MostrarPropiedades(typeof(Estudiante));
            AnalizadorReflection.MostrarMetodos(typeof(GestorMatriculas));
            EsperarTecla();

            // 3. Demostrar creación dinámica con Reflection (Requerimiento 6)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n3. CREACIÓN DINÁMICA DE OBJETOS CON REFLECTION (Requerimiento 6)");
            Console.ResetColor();
            // Crear instancia de curso (asumiendo constructor sin parámetros)
            object cursoDinamico = AnalizadorReflection.CrearInstanciaDinamica(typeof(Curso));
            EsperarTecla();

            // 4. Demostrar Validación con Atributos (Requerimiento 7)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n4. VALIDACIÓN CON ATRIBUTOS PERSONALIZADOS (Requerimiento 7)");
            Console.ResetColor();

            // Objeto de prueba con errores
            Profesor profesorError = new Profesor { Nombre = "", Apellido = "Test", Identificacion = "XX", SalarioBase = -100 };
            List<string> errores = Validador.ValidarObjeto(profesorError);
            if (errores.Any())
            {
                Console.WriteLine("Errores de validación encontrados:");
                foreach (var err in errores)
                {
                    Console.WriteLine($"  - {err}");
                }
            }
            EsperarTecla();

            // 5. Consultas LINQ (Requerimiento 8)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n5. CONSULTAS LINQ (Requerimiento 8)");
            Console.ResetColor();

            var topEstudiantes = gestorMatriculas.ObtenerTop10Estudiantes();
            Console.WriteLine("\n- Top 10 Estudiantes por Promedio:");
            foreach (var item in topEstudiantes.Take(3))
            {
                Console.WriteLine($"  {item.promedio:F2} - {item.estudiante.Nombre} {item.estudiante.Apellido}");
            }

            var cursosPopulares = gestorMatriculas.ObtenerCursosMasPopulares();
            Console.WriteLine("\n- Cursos Más Populares:");
            foreach (var item in cursosPopulares.Take(3))
            {
                Console.WriteLine($"  {item.cantidadEstudiantes} estudiantes - {item.curso.Nombre}");
            }

            var statsCarrera = gestorMatriculas.ObtenerEstadisticasPorCarrera();
            Console.WriteLine("\n- Estadísticas por Carrera:");
            foreach (var item in statsCarrera.Take(3))
            {
                Console.WriteLine($"  {item.carrera}: {item.cantidad} estudiantes, Promedio: {item.promedioGeneral:F2}");
            }
            EsperarTecla();

            // 6. Lambdas Adicionales (Requerimiento 8 - Búsqueda Flexible)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n6. BÚSQUEDA FLEXIBLE CON PREDICADO (LAMBDA)");
            Console.ResetColor();

            // Lambda 1: Estudiantes de "Ingeniería Informática"
            var ingInf = gestorMatriculas.BuscarEstudiantes(e => e.Carrera == "Ingeniería Informática");
            Console.WriteLine($"- Estudiantes en Ingeniería Informática ({ingInf.Count()}): {string.Join(", ", ingInf.Select(e => e.Nombre))}");

            // Lambda 2: Profesores con Contrato de Tiempo Completo
            var tiempoCompleto = repoProfesores.Buscar(p => p.TipoContrato == TipoContrato.TiempoCompleto);
            Console.WriteLine($"- Profesores TC ({tiempoCompleto.Count()}): {string.Join(", ", tiempoCompleto.Select(p => p.Nombre))}");
            EsperarTecla();

            // 7. Generar Reporte de Estudiante (Requerimiento 4)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n7. GENERACIÓN DE REPORTE INDIVIDUAL (Requerimiento 4)");
            Console.ResetColor();
            string idEst = repoEstudiantes.ObtenerTodos().First().Identificacion;
            Console.WriteLine(gestorMatriculas.GenerarReporteEstudiante(idEst));
            EsperarTecla();

            // 8. Tabla Formateada (BONUS)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("\n8. TABLA FORMATEADA (BONUS)");
            Console.ResetColor();

            var topData = topEstudiantes.Select(t => new string[] { t.estudiante.Nombre + " " + t.estudiante.Apellido, t.promedio.ToString("F2") }).ToList();
            string tabla = GeneradorReportes.GenerarTabla("TOP 3 ESTUDIANTES", new[] { "NOMBRE", "PROMEDIO" }, topData.Take(3).ToList());
            Console.WriteLine(tabla);
            EsperarTecla();


            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n✓ DEMOSTRACIÓN COMPLETADA");
            Console.ResetColor();
        }

        private static void EsperarTecla()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nPresiona cualquier tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey(true);
        }
    }
}