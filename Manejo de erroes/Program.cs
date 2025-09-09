using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Manejo_de_erroes
{
    public class Program
    {
        static void Main(string[] args)
        {
            var usuarios = new List<Usuario>();
            var builder = new UsuarioBuilder();


            try

            {
                string nombre = SafeInput.GetString("Nombre: ");
                int edad = SafeInput.GetInt("Edad: ");
                string email = SafeInput.GetString("Email: ");

                var usuario = builder.Construir(nombre, edad, email);

                usuarios.Add(usuario);
                Console.Write("Usuario registrado correctamente.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            //Simulacro de lectura del archivo
            string contenido = Archivos.LeerArchivoSeguro("datos.txt");
            if (!string.IsNullOrEmpty(contenido))
                Console.WriteLine("Contenido del archivo: " + contenido);
        }
    }
}
                    

