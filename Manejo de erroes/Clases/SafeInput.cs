using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class SafeInput
    {
        public static string GetString(string mensaje)
        {
            Console.Write(mensaje);
            return Console.ReadLine() ?? "";
        }

        public static int GetInt(string mensaje)
        {
            while (true)
            {
                {
                    Console.Write(mensaje);
                    var input = Console.ReadLine();
                    if (int.TryParse(input, out int valor))
                        return valor;

                    Console.Write("Ingrese un numero valido.");
                }
            }
        }

        public static DateTime GetDate(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                var input = Console.ReadLine();
                if (DateTime.TryParse(input, out DateTime fecha))
                    return fecha;

                Console.WriteLine("Ingrese una fecha valida");
            }
        }

    }
}
