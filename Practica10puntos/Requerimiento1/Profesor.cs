using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace SistemaGestionUniversitaria
{
    public class Profesor : Persona
    {
        private string _departamento;
        private decimal _salarioBase;

        public string Departamento
        {
            get => _departamento;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El departamento no puede estar vacío");
                _departamento = value;
            }
        }

        public TipoContrato TipoContrato { get; set; }

        [ValidacionRango(0, 1000000)]
        public decimal SalarioBase
        {
            get => _salarioBase;
            set
            {
                if (value < 0)
                    throw new ArgumentException("El salario no puede ser negativo");
                _salarioBase = value;
            }
        }

        public Profesor()
        {
        }

       
        /// Valida que el profesor tenga al menos 25 años
      
        public void ValidarEdad()
        {
            if (Edad < 25)
                throw new InvalidOperationException("El profesor debe tener al menos 25 años");
        }

        public override string ObtenerRol()
        {
            return "Profesor";
        }

        public override string ToString()
        {
            return base.ToString() + $" - Departamento: {Departamento}, Contrato: {TipoContrato}";
        }
    }
}
