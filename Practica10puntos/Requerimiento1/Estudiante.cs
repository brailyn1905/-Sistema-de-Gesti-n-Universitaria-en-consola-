using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaGestionUniversitaria
{
    public class Estudiante : Persona
    {
        private string _carrera;
        private string _numeroMatricula;

        
        public string Carrera
        {
            get => _carrera;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La carrera no puede estar vacía");
                _carrera = value;
            }
        }

        
        public string NumeroMatricula
        {
            get => _numeroMatricula;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de matrícula no puede estar vacío");
                _numeroMatricula = value;
            }
        }

        public Estudiante()
        {
        }

        /// <summary>
        /// Valida que el estudiante tenga al menos 15 años
        /// </summary>
        public void ValidarEdad()
        {
            if (Edad < 15)
                throw new InvalidOperationException("El estudiante debe tener al menos 15 años");
        }

        public override string ObtenerRol()
        {
            return "Estudiante";
        }

        public override string ToString()
        {
            return base.ToString() + $" - Carrera: {Carrera}, Matrícula: {NumeroMatricula}";
        }
    }
}
