using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que representa la matrícula de un estudiante en un curso
    /// Implementa IEvaluable para poder agregar calificaciones
    /// </summary>
    public class Matricula : IEvaluable
    {
        private const decimal CALIFICACION_MINIMA_APROBACION = 7.0m;
        public Estudiante Estudiante { get; set; }
        public Curso Curso { get; set; }
        public DateTime FechaMatricula { get; set; }

        // Lista para almacenar todas las calificaciones
        private List<decimal> _calificaciones;
        public List<decimal> Calificaciones => _calificaciones;

        public Matricula()
        {
            _calificaciones = new List<decimal>();
            FechaMatricula = DateTime.Now;
        }

        /// <summary>
        /// Agrega una calificación validando que esté en el rango 0-10
        /// </summary>
        public void AgregarCalificacion(decimal calificacion)
        {
            if (calificacion < 0 || calificacion > 10)
                throw new ArgumentException("La calificación debe estar entre 0 y 10");

            _calificaciones.Add(calificacion);
        }

        /// <summary>
        /// Calcula el promedio de todas las calificaciones
        /// </summary>
        public decimal ObtenerPromedio()
        {
            if (_calificaciones.Count == 0)
                return 0;
            return _calificaciones.Average();
        }

        /// <summary>
        /// Determina si el estudiante ha aprobado el curso (promedio >= 7.0)
        /// </summary>
        public bool HaAprobado()
        {
            return ObtenerPromedio() >= CALIFICACION_MINIMA_APROBACION;
        }

        /// <summary>
        /// Retorna el estado actual de la matrícula
        /// </summary>
        public string ObtenerEstado()
        {
            if (_calificaciones.Count == 0)
                return "En Curso";
            return HaAprobado() ? "Aprobado" : "Reprobado";
        }

        public override string ToString()
        {
            return $"{Estudiante.Nombre} {Estudiante.Apellido} - {Curso.Nombre} | " +
                   $"Promedio: {ObtenerPromedio():F2} - Estado: {ObtenerEstado()}";
        }
    }
}