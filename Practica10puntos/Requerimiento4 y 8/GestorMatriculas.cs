using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que gestiona todas las operaciones relacionadas con matrículas
    /// </summary>
    public class GestorMatriculas
    {
        private List<Matricula> _matriculas;

        public GestorMatriculas()
        {
            _matriculas = new List<Matricula>();
        }

        /// <summary>
        /// Matricula un estudiante en un curso, validando que no esté ya matriculado
        /// </summary>
        public void MatricularEstudiante(Estudiante estudiante, Curso curso)
        {
            // Validar que el estudiante no esté ya matriculado en el curso
            bool yaMatriculado = _matriculas.Any(m =>
                m.Estudiante.Identificacion == estudiante.Identificacion &&
                m.Curso.Codigo == curso.Codigo);
            if (yaMatriculado)
                throw new InvalidOperationException(
                    $"El estudiante {estudiante.Nombre} ya está matriculado en {curso.Nombre}");

            Matricula nuevaMatricula = new Matricula
            {
                Estudiante = estudiante,
                Curso = curso
            };
            _matriculas.Add(nuevaMatricula);
        }

        /// <summary>
        /// Agrega una calificación a la matrícula de un estudiante en un curso específico
        /// </summary>
        public void AgregarCalificacion(string idEstudiante, string codigoCurso, decimal calificacion)
        {
            // Validar rango de calificación
            if (calificacion < 0 || calificacion > 10)
                throw new ArgumentException("La calificación debe estar entre 0 y 10");

            // Buscar la matrícula
            Matricula matricula = _matriculas.FirstOrDefault(m =>
                m.Estudiante.Identificacion == idEstudiante &&
                m.Curso.Codigo == codigoCurso);
            if (matricula == null)
                throw new InvalidOperationException("No se encontró la matrícula especificada");

            matricula.AgregarCalificacion(calificacion);
        }

        /// <summary>
        /// Obtiene todas las matrículas de un estudiante
        /// </summary>
        public List<Matricula> ObtenerMatriculasPorEstudiante(string idEstudiante)
        {
            return _matriculas.Where(m => m.Estudiante.Identificacion == idEstudiante).ToList();
        }

        /// <summary>
        /// Obtiene todos los estudiantes matriculados en un curso
        /// </summary>
        public List<Estudiante> ObtenerEstudiantesPorCurso(string codigoCurso)
        {
            return _matriculas
                .Where(m => m.Curso.Codigo == codigoCurso)
                .Select(m => m.Estudiante)
                .ToList();
        }

        /// <summary>
        /// Genera un reporte completo de un estudiante con todas sus matrículas
        /// </summary>
        public string GenerarReporteEstudiante(string idEstudiante)
        {
            var matriculas = ObtenerMatriculasPorEstudiante(idEstudiante);
            if (matriculas.Count == 0)
                return "El estudiante no tiene matrículas registradas";

            StringBuilder reporte = new StringBuilder();
            Estudiante estudiante = matriculas.First().Estudiante;

            reporte.AppendLine($"=== REPORTE DE ESTUDIANTE ===");
            reporte.AppendLine($"Nombre: {estudiante.Nombre} {estudiante.Apellido}");
            reporte.AppendLine($"ID: {estudiante.Identificacion}");
            reporte.AppendLine($"Carrera: {estudiante.Carrera}");
            reporte.AppendLine($"Matrícula: {estudiante.NumeroMatricula}");
            reporte.AppendLine($"\nCursos Matriculados: {matriculas.Count}");
            reporte.AppendLine(new string('-', 80));

            foreach (var matricula in matriculas)
            {
                reporte.AppendLine($"\nCurso: {matricula.Curso.Nombre} ({matricula.Curso.Codigo})");
                reporte.AppendLine($"Créditos: {matricula.Curso.Creditos}");
                reporte.AppendLine($"Calificaciones: {string.Join(", ", matricula.Calificaciones.Select(c => c.ToString("F2")))}");
                reporte.AppendLine($"Promedio: {matricula.ObtenerPromedio():F2}");
                reporte.AppendLine($"Estado: {matricula.ObtenerEstado()}");
            }

            // Calcular promedio general
            decimal promedioGeneral = matriculas.Average(m => m.ObtenerPromedio());
            reporte.AppendLine(new string('-', 80));
            reporte.AppendLine($"\nPROMEDIO GENERAL: {promedioGeneral:F2}");

            return reporte.ToString();
        }

        #region Consultas LINQ (Requerimiento 8)

        /// <summary>
        /// Obtiene los 10 estudiantes con mejor promedio general
        /// </summary>
        public List<(Estudiante estudiante, decimal promedio)> ObtenerTop10Estudiantes()
        {
            return _matriculas
                .GroupBy(m => m.Estudiante)
                .Select(g => new
                {
                    Estudiante = g.Key,
                    Promedio = g.Average(m => m.ObtenerPromedio())
                })
                .OrderByDescending(x => x.Promedio)
                .Take(10)
                .Select(x => (x.Estudiante, x.Promedio))
                .ToList();
        }

        /// <summary>
        /// Obtiene estudiantes con promedio menor a 7.0 (en riesgo académico)
        /// </summary>
        public List<(Estudiante estudiante, decimal promedio)> ObtenerEstudiantesEnRiesgo()
        {
            return _matriculas
                .GroupBy(m => m.Estudiante)
                .Select(g => new
                {
                    Estudiante = g.Key,
                    Promedio = g.Average(m => m.ObtenerPromedio())
                })
                .Where(x => x.Promedio < 7.0m)
                .Select(x => (x.Estudiante, x.Promedio))
                .ToList();
        }

        /// <summary>
        /// Obtiene los cursos más populares ordenados por cantidad de estudiantes
        /// </summary>
        public List<(Curso curso, int cantidadEstudiantes)> ObtenerCursosMasPopulares()
        {
            return _matriculas
                .GroupBy(m => m.Curso)
                .Select(g => (curso: g.Key, cantidad: g.Count()))
                .OrderByDescending(x => x.cantidad)
                .ToList();
        }

        /// <summary>
        /// Calcula el promedio general de todos los estudiantes
        /// </summary>
        public decimal ObtenerPromedioGeneral()
        {
            if (_matriculas.Count == 0)
                return 0;
            return _matriculas
                .GroupBy(m => m.Estudiante)
                .Average(g => g.Average(m => m.ObtenerPromedio()));
        }

        /// <summary>
        /// Obtiene estadísticas agrupadas por carrera
        /// </summary>
        public List<(string carrera, int cantidad, decimal promedioGeneral)> ObtenerEstadisticasPorCarrera()
        {
            return _matriculas
                .GroupBy(m => m.Estudiante.Carrera)
                .Select(g => (
                    carrera: g.Key,
                    cantidad: g.Select(m => m.Estudiante).Distinct().Count(),
                    promedioGeneral: g.Average(m => m.ObtenerPromedio())
                ))
                .OrderByDescending(x => x.cantidad)
                .ToList();
        }

        /// <summary>
        /// Búsqueda flexible de estudiantes usando un predicado personalizado
        /// </summary>
        public List<Estudiante> BuscarEstudiantes(Func<Estudiante, bool> criterio)
        {
            return _matriculas
                .Select(m => m.Estudiante)
                .Distinct()
                .Where(criterio)
                .ToList();
        }

        public List<Matricula> ObtenerTodasLasMatriculas()
        {
            return _matriculas.ToList();
        }

        #endregion
    }
}