using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class UsuarioBuilder
    {
        private readonly UsuarioValidator _validator = new UsuarioValidator();

        public Usuario Construir(string nombre, int edad, string email)
        {
            var usuario = new Usuario(nombre, edad, email);
            _validator.Validar(usuario);
            return usuario;
        }
    }
}
