using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Interfaz que define el contrato para objetos identificables
    /// </summary>
    public interface IIdentificable
    {
        string Identificacion { get; }
    }
}