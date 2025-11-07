using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase que usa Reflection para analizar tipos en tiempo de ejecución
    /// </summary>
    public class AnalizadorReflection
    {
        /// <summary>
        /// Muestra todas las propiedades de un tipo con su tipo de dato
        /// </summary>
        public static void MostrarPropiedades(Type tipo)
        {
            Console.WriteLine($"\n=== PROPIEDADES DE {tipo.Name} ===");
            PropertyInfo[] propiedades = tipo.GetProperties(BindingFlags.Public | BindingFlags.Instance);

            foreach (var prop in propiedades)
            {
                string tipoPropiedad = prop.PropertyType.Name;
                string acceso = "";

                if (prop.CanRead && prop.CanWrite)
                    acceso = "get; set;";
                else if (prop.CanRead)
                    acceso = "get;";
                else if (prop.CanWrite)
                    acceso = "set;";

                Console.WriteLine($"  {tipoPropiedad} {prop.Name} {{ {acceso} }}");

                // Mostrar atributos personalizados si existen
                var atributos = prop.GetCustomAttributes(true);
                foreach (var attr in atributos)
                {
                    // Evitar mostrar atributos de compilación interna
                    if (attr.GetType().Namespace == typeof(RequeridoAttribute).Namespace)
                        Console.WriteLine($"    └─ [{attr.GetType().Name}]");
                }
            }
        }

        /// <summary>
        /// Muestra todos los métodos públicos de un tipo
        /// </summary>
        public static void MostrarMetodos(Type tipo)
        {
            Console.WriteLine($"\n=== MÉTODOS DE {tipo.Name} ===");
            MethodInfo[] metodos = tipo.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly);

            foreach (var metodo in metodos)
            {
                // Obtener parámetros
                var parametros = metodo.GetParameters();
                string listaParametros = string.Join(", ", parametros.Select(p => $"{p.ParameterType.Name} {p.Name}"));

                Console.WriteLine($"  {metodo.ReturnType.Name} {metodo.Name}({listaParametros})");
            }
        }

        /// <summary>
        /// Crea una instancia de un tipo dinámicamente usando Reflection
        /// </summary>
        public static object CrearInstanciaDinamica(Type tipo, params object[] parametros)
        {
            try
            {
                // Buscar constructor que coincida con los parámetros
                object instancia = Activator.CreateInstance(tipo, parametros);
                Console.WriteLine($"✓ Instancia de {tipo.Name} creada exitosamente usando Reflection");
                return instancia;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al crear instancia de {tipo.Name}: {ex.InnerException?.Message ?? ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Invoca un método de una instancia usando Reflection
        /// </summary>
        public static object InvocarMetodo(object instancia, string nombreMetodo, params object[] parametros)
        {
            try
            {
                Type tipo = instancia.GetType();
                MethodInfo metodo = tipo.GetMethod(nombreMetodo);
                if (metodo == null)
                {
                    Console.WriteLine($"✗ Método '{nombreMetodo}' no encontrado en {tipo.Name}");
                    return null;
                }

                object resultado = metodo.Invoke(instancia, parametros);
                Console.WriteLine($"✓ Método '{nombreMetodo}' ejecutado exitosamente");
                return resultado;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Error al invocar método '{nombreMetodo}': {ex.InnerException?.Message ?? ex.Message}");
                return null;
            }
        }
    }
}