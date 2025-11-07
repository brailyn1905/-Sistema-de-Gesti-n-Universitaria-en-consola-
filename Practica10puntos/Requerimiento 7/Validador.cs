using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que valida objetos usando los atributos personalizados mediante Reflection
    /// </summary>
    public class Validador
    {
        /// <summary>
        /// Valida un objeto según sus atributos personalizados
        /// </summary>
        public static List<string> ValidarObjeto(object obj)
        {
            List<string> errores = new List<string>();
            if (obj == null)
            {
                errores.Add("El objeto es nulo");
                return errores;
            }

            Type tipo = obj.GetType();
            PropertyInfo[] propiedades = tipo.GetProperties();

            foreach (var propiedad in propiedades)
            {
                // Obtener el valor de la propiedad
                object valor = propiedad.GetValue(obj);

                // Verificar atributo Requerido
                var atributoRequerido = propiedad.GetCustomAttribute<RequeridoAttribute>();
                if (atributoRequerido != null)
                {
                    if (valor == null || (valor is string str && string.IsNullOrWhiteSpace(str)))
                    {
                        errores.Add($"La propiedad '{propiedad.Name}' es requerida");
                    }
                }

                // Verificar atributo ValidacionRango
                var atributoRango = propiedad.GetCustomAttribute<ValidacionRangoAttribute>();
                if (atributoRango != null && valor != null)
                {
                    double valorNumerico = Convert.ToDouble(valor);
                    if (valorNumerico < atributoRango.Min || valorNumerico > atributoRango.Max)
                    {
                        errores.Add($"La propiedad '{propiedad.Name}' debe estar entre {atributoRango.Min} y {atributoRango.Max}");
                    }
                }

                // Verificar atributo Formato
                var atributoFormato = propiedad.GetCustomAttribute<FormatoAttribute>();
                if (atributoFormato != null && valor is string valorStr && !string.IsNullOrEmpty(valorStr))
                {
                    // Verificación simple del patrón (se puede mejorar con Regex)
                    string patron = atributoFormato.Patron;
                    if (patron == "XXX-XXXXX" && valorStr.Length != 9 && !valorStr.Contains("-"))
                    {
                        errores.Add($"La propiedad '{propiedad.Name}' debe seguir el formato {patron}");
                    }
                }
            }

            return errores;
        }
    }
}