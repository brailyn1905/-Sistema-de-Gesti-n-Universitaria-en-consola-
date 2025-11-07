using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Atributo para especificar el formato esperado de una propiedad string
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class FormatoAttribute : Attribute
    {
        public string Patron { get; set; }

        public FormatoAttribute(string patron)
        {
            Patron = patron;
        }
    }
}