using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class UsuarioValidator
    {
        public void Validar(Usuario usuario)
        {
            if (string.IsNullOrWhiteSpace(usuario.Nombre))
                throw new ArgumentException("El nombre no puede estar vacio");

            if (usuario.Edad < 0 || usuario.Edad > 120)
                throw new ArgumentException("La edad es invalida.");

            if (string.IsNullOrWhiteSpace(usuario.Email) || !usuario.Email.Contains("@"))
                throw new ArgumentException("El email es invalido");
        }
    }
}
