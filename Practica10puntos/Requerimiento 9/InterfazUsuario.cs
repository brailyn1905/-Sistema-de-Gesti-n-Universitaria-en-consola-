using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SistemaGestionUniversitaria;

namespace SistemaGestionUniversitaria
{
    /// </summary>
    public class InterfazUsuario
    {
        private Repositorio<Estudiante> _repoEstudiantes;
        private Repositorio<Profesor> _repoProfesores;
        private Repositorio<Curso> _repoCursos;
        private GestorMatriculas _gestorMatriculas;

        public InterfazUsuario()
        {
            _repoEstudiantes = new Repositorio<Estudiante>();
            _repoProfesores = new Repositorio<Profesor>();
            _repoCursos = new Repositorio<Curso>();
            _gestorMatriculas = new GestorMatriculas();
        }

        /// <summary>
        /// Inicia el sistema y muestra el menú principal
        /// </summary>
        public void Iniciar()
        {
            MostrarBienvenida();

            // Autenticación básica
            bool autenticado = false;
            while (!autenticado)
            {
                autenticado = SistemaAutenticacion.Autenticar();
            }

            // Generar datos de prueba automáticamente
            GeneradorDatosPrueba.GenerarDatosPrueba(_repoEstudiantes, _repoProfesores, _repoCursos, _gestorMatriculas);

            bool salir = false;

            while (!salir)
            {
                try
                {
                    MostrarMenuPrincipal();
                    string opcion = Console.ReadLine();

                    Console.Clear();

                    switch (opcion)
                    {
                        case "1":
                            GestionarEstudiantes();
                            break;
                        case "2":
                            GestionarProfesores();
                            break;
                        case "3":
                            GestionarCursos();
                            break;
                        case "4":
                            MatricularEstudianteEnCurso();
                            break;
                        case "5":
                            RegistrarCalificaciones();
                            break;
                        case "6":
                            VerReportes();
                            break;
                        case "7":
                            AnalisisReflection();
                            break;
                        case "8":
                            Demostrador.DemostrarFuncionalidades(_repoEstudiantes, _repoProfesores, _repoCursos, _gestorMatriculas);
                            break;
                        case "9":
                            SistemaLogs.MostrarLogs();
                            EsperarTecla();
                            break;
                        case "0":
                            salir = true;
                            MostrarDespedida();
                            break;
                        default:
                            MostrarError("Opción no válida. Por favor, seleccione una opción del menú.");
                            EsperarTecla();
                            break;
                    }
                }
                catch (Exception ex)
                {
                    MostrarError($"Error: {ex.Message}");
                    EsperarTecla();
                }
            }
        }

       

        private void MostrarBienvenida()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║       SISTEMA DE GESTIÓN UNIVERSITARIA                       ║");
            Console.WriteLine("║       Versión 1.0                                            ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey(true);
        }

        private void MostrarMenuPrincipal()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    MENÚ PRINCIPAL                            ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();

            Console.WriteLine("\n1. Gestionar Estudiantes");
            Console.WriteLine("2. Gestionar Profesores");
            Console.WriteLine("3. Gestionar Cursos");
            Console.WriteLine("4. Matricular Estudiante en Curso");
            Console.WriteLine("5. Registrar Calificaciones");
            Console.WriteLine("6. Ver Reportes y Estadísticas");
            Console.WriteLine("7. Análisis con Reflection");
            Console.WriteLine("8. Demostración Automática de Funcionalidades");
            Console.WriteLine("9. Ver Logs del Sistema");
            Console.WriteLine("0. Salir");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("\nSeleccione una opción: ");
            Console.ResetColor();
        }

        private void MostrarDespedida()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("║         ¡Gracias por usar el Sistema Universitario!         ║");
            Console.WriteLine("║                                                              ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
            Console.ResetColor();
            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey(true);
        }

        

        private void GestionarEstudiantes()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║               GESTIÓN DE ESTUDIANTES                         ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine("\n1. Agregar Estudiante");
                Console.WriteLine("2. Listar Estudiantes");
                Console.WriteLine("3. Buscar Estudiante");
                Console.WriteLine("4. Eliminar Estudiante");
                Console.WriteLine("0. Volver al Menú Principal");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nSeleccione una opción: ");
                Console.ResetColor();

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        AgregarEstudiante();
                        break;
                    case "2":
                        ListarEstudiantes();
                        break;
                    case "3":
                        BuscarEstudiante();
                        break;
                    case "4":
                        EliminarEstudiante();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida");
                        EsperarTecla();
                        break;
                }
            }
        }

        private void AgregarEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== AGREGAR NUEVO ESTUDIANTE ===\n");
            Console.ResetColor();

            try
            {
                var estudiante = new Estudiante();

                Console.Write("Identificación: ");
                estudiante.Identificacion = Console.ReadLine();

                Console.Write("Nombre: ");
                estudiante.Nombre = Console.ReadLine();

                Console.Write("Apellido: ");
                estudiante.Apellido = Console.ReadLine();

                Console.Write("Fecha de Nacimiento (dd/MM/yyyy): ");
                estudiante.FechaNacimiento = DateTime.Parse(Console.ReadLine());

                Console.Write("Carrera: ");
                estudiante.Carrera = Console.ReadLine();

                Console.Write("Número de Matrícula: ");
                estudiante.NumeroMatricula = Console.ReadLine();

                // Validar edad
                estudiante.ValidarEdad();

                // Validar con atributos
                var errores = Validador.ValidarObjeto(estudiante);
                if (errores.Count > 0)
                {
                    MostrarError("Errores de validación:");
                    errores.ForEach(e => Console.WriteLine($"  - {e}"));
                }
                else
                {
                    _repoEstudiantes.Agregar(estudiante);
                    SistemaLogs.RegistrarLog("ESTUDIANTE AGREGADO", $"{estudiante.Nombre} {estudiante.Apellido}");
                    MostrarExito($"Estudiante {estudiante.Nombre} {estudiante.Apellido} agregado exitosamente");
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error al agregar estudiante: {ex.Message}");
            }

            EsperarTecla();
        }

        private void ListarEstudiantes()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== LISTA DE ESTUDIANTES ===\n");
            Console.ResetColor();

            var estudiantes = _repoEstudiantes.ObtenerTodos();

            if (estudiantes.Count == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
            }
            else
            {
                // Crear tabla formateada
                List<string[]> filas = new List<string[]>();
                foreach (var est in estudiantes)
                {
                    filas.Add(new string[] {
                        est.Identificacion,
                        est.Nombre + " " + est.Apellido,
                        est.Carrera,
                        est.NumeroMatricula,
                        est.Edad.ToString()
                    });
                }

                string tabla = GeneradorReportes.GenerarTabla(
                    "ESTUDIANTES REGISTRADOS",
                    new string[] { "ID", "Nombre", "Carrera", "Matrícula", "Edad" },
                    filas
                );

                Console.WriteLine(tabla);
            }

            EsperarTecla();
        }

        private void BuscarEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== BUSCAR ESTUDIANTE ===\n");
            Console.ResetColor();

            Console.Write("Ingrese la identificación del estudiante: ");
            string id = Console.ReadLine();

            var estudiante = _repoEstudiantes.BuscarPorId(id);

            if (estudiante == null)
            {
                MostrarError("Estudiante no encontrado");
            }
            else
            {
                Console.WriteLine($"\n{estudiante}");

                // Mostrar matrículas
                var matriculas = _gestorMatriculas.ObtenerMatriculasPorEstudiante(id);
                Console.WriteLine($"\nCursos matriculados: {matriculas.Count}");
            }

            EsperarTecla();
        }

        private void EliminarEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== ELIMINAR ESTUDIANTE ===\n");
            Console.ResetColor();

            Console.Write("Ingrese la identificación del estudiante: ");
            string id = Console.ReadLine();

            var estudiante = _repoEstudiantes.BuscarPorId(id);

            if (estudiante == null)
            {
                MostrarError("Estudiante no encontrado");
            }
            else
            {
                Console.WriteLine($"\n{estudiante}");
                Console.Write("\n¿Está seguro de eliminar este estudiante? (S/N): ");

                if (Console.ReadLine().ToUpper() == "S")
                {
                    _repoEstudiantes.Eliminar(id);
                    SistemaLogs.RegistrarLog("ESTUDIANTE ELIMINADO", $"{estudiante.Nombre} {estudiante.Apellido}");
                    MostrarExito("Estudiante eliminado exitosamente");
                }
            }

            EsperarTecla();
        }

       

        private void GestionarProfesores()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║               GESTIÓN DE PROFESORES                          ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine("\n1. Agregar Profesor");
                Console.WriteLine("2. Listar Profesores");
                Console.WriteLine("3. Buscar Profesor");
                Console.WriteLine("4. Eliminar Profesor");
                Console.WriteLine("0. Volver al Menú Principal");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nSeleccione una opción: ");
                Console.ResetColor();

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        AgregarProfesor();
                        break;
                    case "2":
                        ListarProfesores();
                        break;
                    case "3":
                        BuscarProfesor();
                        break;
                    case "4":
                        EliminarProfesor();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida");
                        EsperarTecla();
                        break;
                }
            }
        }

        private void AgregarProfesor()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== AGREGAR NUEVO PROFESOR ===\n");
            Console.ResetColor();

            try
            {
                var profesor = new Profesor();

                Console.Write("Identificación: ");
                profesor.Identificacion = Console.ReadLine();

                Console.Write("Nombre: ");
                profesor.Nombre = Console.ReadLine();

                Console.Write("Apellido: ");
                profesor.Apellido = Console.ReadLine();

                Console.Write("Fecha de Nacimiento (dd/MM/yyyy): ");
                profesor.FechaNacimiento = DateTime.Parse(Console.ReadLine());

                Console.Write("Departamento: ");
                profesor.Departamento = Console.ReadLine();

                Console.WriteLine("\nTipo de Contrato:");
                Console.WriteLine("0. Tiempo Completo");
                Console.WriteLine("1. Medio Tiempo");
                Console.WriteLine("2. Por Horas");
                Console.WriteLine("3. Visitante");
                Console.Write("Seleccione: ");
                profesor.TipoContrato = (TipoContrato)int.Parse(Console.ReadLine());

                Console.Write("Salario Base: ");
                profesor.SalarioBase = decimal.Parse(Console.ReadLine());

                // Validar edad
                profesor.ValidarEdad();

                _repoProfesores.Agregar(profesor);
                SistemaLogs.RegistrarLog("PROFESOR AGREGADO", $"{profesor.Nombre} {profesor.Apellido}");
                MostrarExito($"Profesor {profesor.Nombre} {profesor.Apellido} agregado exitosamente");
            }
            catch (Exception ex)
            {
                MostrarError($"Error al agregar profesor: {ex.Message}");
            }

            EsperarTecla();
        }

        private void ListarProfesores()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== LISTA DE PROFESORES ===\n");
            Console.ResetColor();

            var profesores = _repoProfesores.ObtenerTodos();

            if (profesores.Count == 0)
            {
                Console.WriteLine("No hay profesores registrados.");
            }
            else
            {
                List<string[]> filas = new List<string[]>();
                foreach (var prof in profesores)
                {
                    filas.Add(new string[] {
                        prof.Identificacion,
                        prof.Nombre + " " + prof.Apellido,
                        prof.Departamento,
                        prof.TipoContrato.ToString(),
                        prof.SalarioBase.ToString("C2")
                    });
                }

                string tabla = GeneradorReportes.GenerarTabla(
                    "PROFESORES REGISTRADOS",
                    new string[] { "ID", "Nombre", "Departamento", "Contrato", "Salario" },
                    filas
                );

                Console.WriteLine(tabla);
            }

            EsperarTecla();
        }

        private void BuscarProfesor()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== BUSCAR PROFESOR ===\n");
            Console.ResetColor();

            Console.Write("Ingrese la identificación del profesor: ");
            string id = Console.ReadLine();

            var profesor = _repoProfesores.BuscarPorId(id);

            if (profesor == null)
            {
                MostrarError("Profesor no encontrado");
            }
            else
            {
                Console.WriteLine($"\n{profesor}");
            }

            EsperarTecla();
        }

        private void EliminarProfesor()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== ELIMINAR PROFESOR ===\n");
            Console.ResetColor();

            Console.Write("Ingrese la identificación del profesor: ");
            string id = Console.ReadLine();

            var profesor = _repoProfesores.BuscarPorId(id);

            if (profesor == null)
            {
                MostrarError("Profesor no encontrado");
            }
            else
            {
                Console.WriteLine($"\n{profesor}");
                Console.Write("\n¿Está seguro de eliminar este profesor? (S/N): ");

                if (Console.ReadLine().ToUpper() == "S")
                {
                    _repoProfesores.Eliminar(id);
                    SistemaLogs.RegistrarLog("PROFESOR ELIMINADO", $"{profesor.Nombre} {profesor.Apellido}");
                    MostrarExito("Profesor eliminado exitosamente");
                }
            }

            EsperarTecla();
        }

       
        private void GestionarCursos()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║                GESTIÓN DE CURSOS                             ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine("\n1. Agregar Curso");
                Console.WriteLine("2. Listar Cursos");
                Console.WriteLine("3. Asignar Profesor a Curso");
                Console.WriteLine("0. Volver al Menú Principal");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nSeleccione una opción: ");
                Console.ResetColor();

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        AgregarCurso();
                        break;
                    case "2":
                        ListarCursos();
                        break;
                    case "3":
                        AsignarProfesorACurso();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida");
                        EsperarTecla();
                        break;
                }
            }
        }

        private void AgregarCurso()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== AGREGAR NUEVO CURSO ===\n");
            Console.ResetColor();

            try
            {
                var curso = new Curso();

                Console.Write("Código del Curso: ");
                curso.Codigo = Console.ReadLine();

                Console.Write("Nombre del Curso: ");
                curso.Nombre = Console.ReadLine();

                Console.Write("Créditos (1-10): ");
                curso.Creditos = int.Parse(Console.ReadLine());

                _repoCursos.Agregar(curso);
                SistemaLogs.RegistrarLog("CURSO AGREGADO", curso.Nombre);
                MostrarExito($"Curso {curso.Nombre} agregado exitosamente");
            }
            catch (Exception ex)
            {
                MostrarError($"Error al agregar curso: {ex.Message}");
            }

            EsperarTecla();
        }

        private void ListarCursos()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== LISTA DE CURSOS ===\n");
            Console.ResetColor();

            var cursos = _repoCursos.ObtenerTodos();

            if (cursos.Count == 0)
            {
                Console.WriteLine("No hay cursos registrados.");
            }
            else
            {
                List<string[]> filas = new List<string[]>();
                foreach (var curso in cursos)
                {
                    string profesor = curso.ProfesorAsignado != null ?
                        curso.ProfesorAsignado.Nombre + " " + curso.ProfesorAsignado.Apellido :
                        "Sin asignar";

                    var estudiantes = _gestorMatriculas.ObtenerEstudiantesPorCurso(curso.Codigo);

                    filas.Add(new string[] {
                        curso.Codigo,
                        curso.Nombre,
                        curso.Creditos.ToString(),
                        profesor,
                        estudiantes.Count.ToString()
                    });
                }

                string tabla = GeneradorReportes.GenerarTabla(
                    "CURSOS REGISTRADOS",
                    new string[] { "Código", "Nombre", "Créditos", "Profesor", "Estudiantes" },
                    filas
                );

                Console.WriteLine(tabla);
            }

            EsperarTecla();
        }

        private void AsignarProfesorACurso()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== ASIGNAR PROFESOR A CURSO ===\n");
            Console.ResetColor();

            try
            {
                Console.Write("Código del Curso: ");
                string codigoCurso = Console.ReadLine();

                var curso = _repoCursos.BuscarPorId(codigoCurso);
                if (curso == null)
                {
                    MostrarError("Curso no encontrado");
                    EsperarTecla();
                    return;
                }

                Console.Write("Identificación del Profesor: ");
                string idProfesor = Console.ReadLine();

                var profesor = _repoProfesores.BuscarPorId(idProfesor);
                if (profesor == null)
                {
                    MostrarError("Profesor no encontrado");
                    EsperarTecla();
                    return;
                }

                curso.ProfesorAsignado = profesor;
                SistemaLogs.RegistrarLog("PROFESOR ASIGNADO", $"{profesor.Nombre} a {curso.Nombre}");
                MostrarExito($"Profesor {profesor.Nombre} {profesor.Apellido} asignado a {curso.Nombre}");
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }

            EsperarTecla();
        }

        

        private void MatricularEstudianteEnCurso()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== MATRICULAR ESTUDIANTE EN CURSO ===\n");
            Console.ResetColor();

            try
            {
                Console.Write("Identificación del Estudiante: ");
                string idEstudiante = Console.ReadLine();

                var estudiante = _repoEstudiantes.BuscarPorId(idEstudiante);
                if (estudiante == null)
                {
                    MostrarError("Estudiante no encontrado");
                    EsperarTecla();
                    return;
                }

                Console.Write("Código del Curso: ");
                string codigoCurso = Console.ReadLine();

                var curso = _repoCursos.BuscarPorId(codigoCurso);
                if (curso == null)
                {
                    MostrarError("Curso no encontrado");
                    EsperarTecla();
                    return;
                }

                _gestorMatriculas.MatricularEstudiante(estudiante, curso);
                SistemaLogs.RegistrarLog("MATRÍCULA", $"{estudiante.Nombre} en {curso.Nombre}");
                MostrarExito($"Estudiante {estudiante.Nombre} {estudiante.Apellido} matriculado en {curso.Nombre}");
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }

            EsperarTecla();
        }

        private void RegistrarCalificaciones()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== REGISTRAR CALIFICACIONES ===\n");
            Console.ResetColor();

            try
            {
                Console.Write("Identificación del Estudiante: ");
                string idEstudiante = Console.ReadLine();

                var estudiante = _repoEstudiantes.BuscarPorId(idEstudiante);
                if (estudiante == null)
                {
                    MostrarError("Estudiante no encontrado");
                    EsperarTecla();
                    return;
                }

                // Mostrar cursos del estudiante
                var matriculas = _gestorMatriculas.ObtenerMatriculasPorEstudiante(idEstudiante);

                if (matriculas.Count == 0)
                {
                    MostrarError("El estudiante no tiene cursos matriculados");
                    EsperarTecla();
                    return;
                }

                Console.WriteLine($"\nCursos de {estudiante.Nombre} {estudiante.Apellido}:");
                for (int i = 0; i < matriculas.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {matriculas[i].Curso.Nombre} ({matriculas[i].Curso.Codigo})");
                }

                Console.Write("\nSeleccione el curso: ");
                int opcion = int.Parse(Console.ReadLine()) - 1;

                if (opcion < 0 || opcion >= matriculas.Count)
                {
                    MostrarError("Opción no válida");
                    EsperarTecla();
                    return;
                }

                var matriculaSeleccionada = matriculas[opcion];

                Console.Write("Ingrese la calificación (0-10): ");
                string entradaCalificacion = Console.ReadLine();

                var resultado = ManejadorTipos.ParsearCalificacion(entradaCalificacion);

                if (resultado.exito)
                {
                    _gestorMatriculas.AgregarCalificacion(
                        idEstudiante,
                        matriculaSeleccionada.Curso.Codigo,
                        resultado.valor);

                    SistemaLogs.RegistrarLog("CALIFICACIÓN", $"{estudiante.Nombre} - {matriculaSeleccionada.Curso.Nombre}: {resultado.valor}");
                    MostrarExito($"Calificación {resultado.valor} registrada exitosamente");
                }
                else
                {
                    MostrarError(resultado.mensaje);
                }
            }
            catch (Exception ex)
            {
                MostrarError($"Error: {ex.Message}");
            }

            EsperarTecla();
        }

      

        private void VerReportes()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║            REPORTES Y ESTADÍSTICAS                           ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine("\n1. Reporte de Estudiante");
                Console.WriteLine("2. Top 10 Estudiantes");
                Console.WriteLine("3. Estudiantes en Riesgo");
                Console.WriteLine("4. Cursos Más Populares");
                Console.WriteLine("5. Estadísticas por Carrera");
                Console.WriteLine("6. Promedio General del Sistema");
                Console.WriteLine("0. Volver al Menú Principal");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nSeleccione una opción: ");
                Console.ResetColor();

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        ReporteEstudiante();
                        break;
                    case "2":
                        ReporteTop10();
                        break;
                    case "3":
                        ReporteEstudiantesEnRiesgo();
                        break;
                    case "4":
                        ReporteCursosPopulares();
                        break;
                    case "5":
                        ReporteEstadisticasPorCarrera();
                        break;
                    case "6":
                        ReportePromedioGeneral();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida");
                        EsperarTecla();
                        break;
                }
            }
        }

        private void ReporteEstudiante()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== REPORTE DE ESTUDIANTE ===\n");
            Console.ResetColor();

            Console.Write("Identificación del Estudiante: ");
            string id = Console.ReadLine();

            Console.WriteLine();
            Console.WriteLine(_gestorMatriculas.GenerarReporteEstudiante(id));

            EsperarTecla();
        }

        private void ReporteTop10()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== TOP 10 ESTUDIANTES ===\n");
            Console.ResetColor();

            var top10 = _gestorMatriculas.ObtenerTop10Estudiantes();

            List<string[]> filas = new List<string[]>();
            int posicion = 1;

            foreach (var (estudiante, promedio) in top10)
            {
                filas.Add(new string[] {
                    posicion.ToString(),
                    estudiante.Nombre + " " + estudiante.Apellido,
                    estudiante.Carrera,
                    promedio.ToString("F2")
                });
                posicion++;
            }

            string tabla = GeneradorReportes.GenerarTabla(
                "TOP 10 MEJORES ESTUDIANTES",
                new string[] { "#", "Nombre", "Carrera", "Promedio" },
                filas
            );

            Console.WriteLine(tabla);
            EsperarTecla();
        }

        private void ReporteEstudiantesEnRiesgo()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("=== ESTUDIANTES EN RIESGO ACADÉMICO ===\n");
            Console.ResetColor();

            var enRiesgo = _gestorMatriculas.ObtenerEstudiantesEnRiesgo();

            if (enRiesgo.Count == 0)
            {
                MostrarExito("No hay estudiantes en riesgo académico");
            }
            else
            {
                List<string[]> filas = new List<string[]>();

                foreach (var (estudiante, promedio) in enRiesgo)
                {
                    filas.Add(new string[] {
                        estudiante.Identificacion,
                        estudiante.Nombre + " " + estudiante.Apellido,
                        estudiante.Carrera,
                        promedio.ToString("F2")
                    });
                }

                string tabla = GeneradorReportes.GenerarTabla(
                    "ESTUDIANTES EN RIESGO (Promedio < 7.0)",
                    new string[] { "ID", "Nombre", "Carrera", "Promedio" },
                    filas
                );

                Console.WriteLine(tabla);
            }

            EsperarTecla();
        }

        private void ReporteCursosPopulares()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CURSOS MÁS POPULARES ===\n");
            Console.ResetColor();

            var cursos = _gestorMatriculas.ObtenerCursosMasPopulares();

            List<string[]> filas = new List<string[]>();

            foreach (var (curso, cantidad) in cursos)
            {
                string profesor = curso.ProfesorAsignado != null ?
                    curso.ProfesorAsignado.Nombre + " " + curso.ProfesorAsignado.Apellido :
                    "Sin asignar";

                filas.Add(new string[] {
                    curso.Codigo,
                    curso.Nombre,
                    profesor,
                    cantidad.ToString()
                });
            }

            string tabla = GeneradorReportes.GenerarTabla(
                "CURSOS ORDENADOS POR POPULARIDAD",
                new string[] { "Código", "Nombre", "Profesor", "Estudiantes" },
                filas
            );

            Console.WriteLine(tabla);
            EsperarTecla();
        }

        private void ReporteEstadisticasPorCarrera()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== ESTADÍSTICAS POR CARRERA ===\n");
            Console.ResetColor();

            var estadisticas = _gestorMatriculas.ObtenerEstadisticasPorCarrera();

            List<string[]> filas = new List<string[]>();

            foreach (var (carrera, cantidad, promedio) in estadisticas)
            {
                filas.Add(new string[] {
                    carrera,
                    cantidad.ToString(),
                    promedio.ToString("F2")
                });
            }

            string tabla = GeneradorReportes.GenerarTabla(
                "ESTADÍSTICAS POR CARRERA",
                new string[] { "Carrera", "Estudiantes", "Promedio" },
                filas
            );

            Console.WriteLine(tabla);
            EsperarTecla();
        }

        private void ReportePromedioGeneral()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== PROMEDIO GENERAL DEL SISTEMA ===\n");
            Console.ResetColor();

            decimal promedioGeneral = _gestorMatriculas.ObtenerPromedioGeneral();

            Console.WriteLine($"Promedio General de todos los estudiantes: {promedioGeneral:F2}");
            Console.WriteLine($"Total de estudiantes: {_repoEstudiantes.Cantidad}");
            Console.WriteLine($"Total de cursos: {_repoCursos.Cantidad}");
            Console.WriteLine($"Total de matrículas: {_gestorMatriculas.ObtenerTodasLasMatriculas().Count}");

            EsperarTecla();
        }

      

        private void AnalisisReflection()
        {
            bool volver = false;

            while (!volver)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
                Console.WriteLine("║            ANÁLISIS CON REFLECTION                           ║");
                Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
                Console.ResetColor();

                Console.WriteLine("\n1. Analizar Clase Estudiante");
                Console.WriteLine("2. Analizar Clase Profesor");
                Console.WriteLine("3. Analizar Clase Curso");
                Console.WriteLine("4. Crear Objeto Dinámicamente");
                Console.WriteLine("5. Invocar Método Dinámicamente");
                Console.WriteLine("0. Volver al Menú Principal");

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nSeleccione una opción: ");
                Console.ResetColor();

                string opcion = Console.ReadLine();
                Console.Clear();

                switch (opcion)
                {
                    case "1":
                        AnalizadorReflection.MostrarPropiedades(typeof(Estudiante));
                        AnalizadorReflection.MostrarMetodos(typeof(Estudiante));
                        EsperarTecla();
                        break;
                    case "2":
                        AnalizadorReflection.MostrarPropiedades(typeof(Profesor));
                        AnalizadorReflection.MostrarMetodos(typeof(Profesor));
                        EsperarTecla();
                        break;
                    case "3":
                        AnalizadorReflection.MostrarPropiedades(typeof(Curso));
                        AnalizadorReflection.MostrarMetodos(typeof(Curso));
                        EsperarTecla();
                        break;
                    case "4":
                        CrearObjetoDinamico();
                        break;
                    case "5":
                        InvocarMetodoDinamico();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        MostrarError("Opción no válida");
                        EsperarTecla();
                        break;
                }
            }
        }

        private void CrearObjetoDinamico()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== CREAR OBJETO DINÁMICAMENTE ===\n");
            Console.ResetColor();

            Console.WriteLine("Creando un Estudiante usando Reflection...\n");

            var estudiante = AnalizadorReflection.CrearInstanciaDinamica(typeof(Estudiante));

            if (estudiante != null)
            {
                Console.WriteLine($"Tipo del objeto creado: {estudiante.GetType().Name}");
                Console.WriteLine($"Rol del objeto: {((Estudiante)estudiante).ObtenerRol()}");
            }

            EsperarTecla();
        }

        private void InvocarMetodoDinamico()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== INVOCAR MÉTODO DINÁMICAMENTE ===\n");
            Console.ResetColor();

            var estudiante = _repoEstudiantes.ObtenerTodos().FirstOrDefault();

            if (estudiante == null)
            {
                MostrarError("No hay estudiantes para demostrar");
                EsperarTecla();
                return;
            }

            Console.WriteLine($"Invocando métodos de: {estudiante.Nombre} {estudiante.Apellido}\n");

            // Invocar ObtenerRol
            var rol = AnalizadorReflection.InvocarMetodo(estudiante, "ObtenerRol");
            if (rol != null)
            {
                Console.WriteLine($"Resultado de ObtenerRol(): {rol}");
            }

            // Invocar ToString
            var texto = AnalizadorReflection.InvocarMetodo(estudiante, "ToString");
            if (texto != null)
            {
                Console.WriteLine($"Resultado de ToString(): {texto}");
            }

            EsperarTecla();
        }

        

        private void MostrarError(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n✗ {mensaje}");
            Console.ResetColor();
        }

        private void MostrarExito(string mensaje)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ {mensaje}");
            Console.ResetColor();
        }

        private void EsperarTecla()
        {
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ResetColor();
            Console.ReadKey(true);
        }

       
    }

}