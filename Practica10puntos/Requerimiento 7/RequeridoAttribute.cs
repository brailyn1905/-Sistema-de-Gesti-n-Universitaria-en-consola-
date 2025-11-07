using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Atributo para indicar que una propiedad es requerida (no puede ser null o vacía)
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class RequeridoAttribute : Attribute
    {
    }
}