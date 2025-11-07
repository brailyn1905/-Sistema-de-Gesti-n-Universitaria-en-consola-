using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que representa un curso en el sistema
    /// </summary>
    public class Curso : IIdentificable
    {
        private string _codigo;
        private string _nombre;
        private int _creditos;

        
        public string Codigo
        {
            get => _codigo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código no puede estar vacío");
                _codigo = value;
            }
        }

        // Implementación de IIdentificable
        public string Identificacion => Codigo;

      
        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío");
                _nombre = value;
            }
        }

        [ValidacionRango(1, 10)]
        public int Creditos
        {
            get => _creditos;
            set
            {
                if (value < 1 || value > 10)
                    throw new ArgumentException("Los créditos deben estar entre 1 y 10");
                _creditos = value;
            }
        }

        public Profesor ProfesorAsignado { get; set; }

        public override string ToString()
        {
            string profesor = ProfesorAsignado != null ?
                ProfesorAsignado.Nombre + " " + ProfesorAsignado.Apellido : "Sin asignar";
            return $"Curso: {Nombre} ({Codigo}) - Créditos: {Creditos} - Profesor: {profesor}";
        }
    }
}
