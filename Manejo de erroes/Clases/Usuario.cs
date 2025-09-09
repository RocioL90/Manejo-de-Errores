using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Usuario
    {
        public string Nombre { get;}
        public int Edad {  get;}
        public string Email { get;}

        public Usuario(string nombre, int edad, string email)
        {
            Nombre = nombre;
            Edad = edad;
            Email = email;
        }
    }

    
}
