using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Interfaz para objetos que pueden ser evaluados con calificaciones
    /// </summary>
    public interface IEvaluable
    {
        void AgregarCalificacion(decimal calificacion);
        decimal ObtenerPromedio();
        bool HaAprobado();
    }
}
