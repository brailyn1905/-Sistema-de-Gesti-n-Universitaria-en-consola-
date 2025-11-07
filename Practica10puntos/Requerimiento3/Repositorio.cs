using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase genérica que funciona como repositorio para cualquier tipo que implemente IIdentificable
    /// </summary>
    public class Repositorio<T> where T : IIdentificable
    {
        // Almacenamiento interno usando Dictionary para búsquedas O(1)
        private Dictionary<string, T> _elementos;

        public Repositorio()
        {
            _elementos = new Dictionary<string, T>();
        }

        /// <summary>
        /// Agrega un elemento al repositorio
        /// </summary>
        public void Agregar(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));
            if (_elementos.ContainsKey(item.Identificacion))
                throw new InvalidOperationException($"Ya existe un elemento con ID: {item.Identificacion}");
            _elementos[item.Identificacion] = item;
        }

        /// <summary>
        /// Elimina un elemento por su identificación
        /// </summary>
        public bool Eliminar(string id)
        {
            return _elementos.Remove(id);
        }

        /// <summary>
        /// Busca un elemento por su identificación
        /// </summary>
        public T BuscarPorId(string id)
        {
            _elementos.TryGetValue(id, out T elemento);
            return elemento;
        }

        /// <summary>
        /// Retorna todos los elementos del repositorio
        /// </summary>
        public List<T> ObtenerTodos()
        {
            return _elementos.Values.ToList();
        }

        /// <summary>
        /// Busca elementos usando un predicado (delegate Func)
        /// </summary>
        public List<T> Buscar(Func<T, bool> predicado)
        {
            return _elementos.Values.Where(predicado).ToList();
        }

        /// <summary>
        /// Retorna la cantidad de elementos en el repositorio
        /// </summary>
        public int Cantidad => _elementos.Count;
    }
}