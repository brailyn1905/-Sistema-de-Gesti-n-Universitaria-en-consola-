using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase abstracta base que representa una persona en el sistema universitario
    /// </summary>
    public abstract class Persona : IIdentificable
    {
        // Propiedades encapsuladas con validación
        private string _identificacion;
        private string _nombre;
        private string _apellido;
        private DateTime _fechaNacimiento;

      
        public string Identificacion
        {
            get => _identificacion;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La identificación no puede estar vacía");
                _identificacion = value;
            }
        }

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

        public string Apellido
        {
            get => _apellido;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El apellido no puede estar vacío");
                _apellido = value;
            }
        }

        public DateTime FechaNacimiento
        {
            get => _fechaNacimiento;
            set
            {
                if (value > DateTime.Now)
                    throw new ArgumentException("La fecha de nacimiento no puede ser futura");
                _fechaNacimiento = value;
            }
        }

        /// <summary>
        /// Propiedad calculada que retorna la edad actual de la persona
        /// </summary>
        public int Edad
        {
            get
            {
                int edad = DateTime.Now.Year - FechaNacimiento.Year;
                // Ajustar si aún no ha cumplido años este año
                if (DateTime.Now.DayOfYear < FechaNacimiento.DayOfYear)
                    edad--;
                return edad;
            }
        }

        /// <summary>
        /// Método abstracto que debe ser implementado por las clases derivadas
        /// </summary>
        public abstract string ObtenerRol();

        /// <summary>
        /// Sobrescritura del método ToString para mostrar información formateada
        /// </summary>
        public override string ToString()
        {
            return $"{ObtenerRol()}: {Nombre} {Apellido} (ID: {Identificacion}, Edad: {Edad} años)";
        }
    }
}