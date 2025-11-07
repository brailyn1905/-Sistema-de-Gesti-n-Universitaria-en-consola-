using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;

namespace SistemaGestionUniversitaria
{
    public class SistemaAutenticacion
    {
        private static readonly Dictionary<string, string> _usuarios = new Dictionary<string, string>
        {
            { "admin", "1234" },
            { "profesor", "abcd" },
            { "estudiante", "pass" }
        };

        public static bool Autenticar()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=================================");
            Console.WriteLine("    SISTEMA DE AUTENTICACIÓN     ");
            Console.WriteLine("=================================");
            Console.ResetColor();

            Console.Write("\nUsuario: ");
            string usuario = Console.ReadLine();

            Console.Write("Contraseña: ");
            string contrasena = LeerContrasena();

            if (_usuarios.TryGetValue(usuario, out string claveCorrecta) && contrasena == claveCorrecta)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n✓ Acceso concedido. ¡Bienvenido al sistema!");
                Console.ResetColor();
                Thread.Sleep(1000);
                return true;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n✗ Credenciales incorrectas. Intente nuevamente.");
            Console.ResetColor();
            Thread.Sleep(1500);
            return false;
        }

        private static string LeerContrasena()
        {
            StringBuilder sb = new StringBuilder();
            ConsoleKeyInfo key;

            while ((key = Console.ReadKey(true)).Key != ConsoleKey.Enter)
            {
                if (key.Key == ConsoleKey.Backspace && sb.Length > 0)
                {
                    sb.Length--;
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    sb.Append(key.KeyChar);
                    Console.Write("*");
                }
            }

            Console.WriteLine();
            return sb.ToString();
        }
    }
}