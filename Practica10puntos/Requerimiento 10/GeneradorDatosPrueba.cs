using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;




namespace SistemaGestionUniversitaria
{
    /// <summary>
    /// Clase para generar datos de prueba del sistema
    /// </summary>
    public class GeneradorDatosPrueba
    {
        private static Random _random = new Random();

        /// <summary>
        /// Genera todos los datos de prueba necesarios para demostrar el sistema
        /// </summary>
        public static void GenerarDatosPrueba(
            Repositorio<Estudiante> repoEstudiantes,
            Repositorio<Profesor> repoProfesores,
            Repositorio<Curso> repoCursos,
            GestorMatriculas gestorMatriculas)
        {
            // Datos de ejemplo
            string[] nombres = { "Ana", "Luis", "Sofía", "Javier", "Elena", "Carlos", "María", "David", "Laura", "Pedro" };
            string[] apellidos = { "García", "Rodríguez", "Martínez", "López", "Pérez", "Gómez", "Sánchez", "Fernández", "Díaz", "Ruiz" };
            string[] carreras = { "Ingeniería Informática", "Derecho", "Medicina", "Arquitectura", "Administración" };
            string[] departamentos = { "Tecnología", "Humanidades", "Ciencias", "Diseño" };

            Console.WriteLine("Generando datos de prueba...");
            SistemaLogs.RegistrarLog("INICIO", "Generación de datos de prueba");

            // 1. Generar 15 estudiantes
            for (int i = 0; i < 15; i++)
            {
                Estudiante e = new Estudiante
                {
                    Identificacion = $"E{100 + i}",
                    Nombre = nombres[_random.Next(nombres.Length)],
                    Apellido = apellidos[_random.Next(apellidos.Length)],
                    FechaNacimiento = DateTime.Now.AddYears(-18).AddDays(-_random.Next(365 * 5)),
                    Carrera = carreras[_random.Next(carreras.Length)],
                    NumeroMatricula = $"{_random.Next(100, 999)}-{_random.Next(10000, 99999)}"
                };
                repoEstudiantes.Agregar(e);
            }

            // 2. Generar 5 profesores
            for (int i = 0; i < 5; i++)
            {
                Profesor p = new Profesor
                {
                    Identificacion = $"P{20 + i}",
                    Nombre = nombres[_random.Next(nombres.Length)],
                    Apellido = apellidos[_random.Next(apellidos.Length)],
                    FechaNacimiento = DateTime.Now.AddYears(-30).AddDays(-_random.Next(365 * 10)),
                    Departamento = departamentos[_random.Next(departamentos.Length)],
                    TipoContrato = (TipoContrato)_random.Next(4),
                    SalarioBase = _random.Next(30000, 80000)
                };
                repoProfesores.Agregar(p);
            }

            // 3. Generar 10 cursos
            List<Profesor> profesores = repoProfesores.ObtenerTodos();
            for (int i = 0; i < 10; i++)
            {
                Curso c = new Curso
                {
                    Codigo = $"CS{1000 + i}",
                    Nombre = $"Curso Avanzado de {departamentos[_random.Next(departamentos.Length)]} {i + 1}",
                    Creditos = _random.Next(3, 6),
                    ProfesorAsignado = profesores[_random.Next(profesores.Count)]
                };
                repoCursos.Agregar(c);
            }

            // 4. Realizar 30 matrículas
            List<Estudiante> estudiantes = repoEstudiantes.ObtenerTodos();
            List<Curso> cursos = repoCursos.ObtenerTodos();
            int matriculasRealizadas = 0;
            while (matriculasRealizadas < 30)
            {
                try
                {
                    Estudiante e = estudiantes[_random.Next(estudiantes.Count)];
                    Curso c = cursos[_random.Next(cursos.Count)];
                    gestorMatriculas.MatricularEstudiante(e, c);
                    matriculasRealizadas++;
                }
                catch (InvalidOperationException)
                {
                    // Si ya estaba matriculado, simplemente se ignora e intenta otra
                }
            }

            // 5. Registrar calificaciones (3-4 por matrícula)
            foreach (var matricula in gestorMatriculas.ObtenerTodasLasMatriculas())
            {
                int numCalificaciones = _random.Next(3, 5);
                for (int i = 0; i < numCalificaciones; i++)
                {
                    // Generar una calificación entre 5.0 y 9.5
                    decimal calificacion = (decimal)(_random.NextDouble() * 4.5 + 5.0);
                    // Asegurar que algunas fallen para tener reprobados
                    if (_random.Next(10) == 0) calificacion = (decimal)(_random.NextDouble() * 5.0);

                    matricula.AgregarCalificacion(calificacion);
                }
            }

            SistemaLogs.RegistrarLog("FIN", "Datos de prueba generados");
        }
    }
}
