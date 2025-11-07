using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Atributo para validar que una propiedad numérica esté dentro de un rango
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class ValidacionRangoAttribute : Attribute
    {
        public double Min { get; set; }
        public double Max { get; set; }

        public ValidacionRangoAttribute(double min, double max)
        {
            Min = min;
            Max = max;
        }
    }
}
