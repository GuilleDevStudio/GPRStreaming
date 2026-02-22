using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GPRWeb.Controlador
{
    public class Validator
    {
        public Validator() 
        {
            
        }

        public bool IsValidEmail(string email)
        {
            if (email == null) { return false; }

            // Expresión regular para validar un correo electrónico
            string pattern = @"^[a-zA-Z0-9_.+-]+@[a-zA-Z0-9-]+\.[a-zA-Z0-9-.]+$";

            return Regex.IsMatch(email, pattern);
        }

        public bool IsValidUsername(string username)
        {
            // Verificar que el usuario tenga al menos 5 caracteres
            if (username == null || username.Length < 5)
            {
                return false;
            }
            // Expresión regular para validar que el usuario solo contenga letras y números
            string pattern = @"^[a-zA-Z0-9]+$";

            return Regex.IsMatch(username, pattern);
        }

        public bool IsValidPassword(string password)
        {
            // Verificar que la contraseña tenga al menos 6 caracteres
            if (password == null || password.Length < 6)
            {
                return false;
            }

            // Verificar que la contraseña contenga al menos una letra mayúscula
            if (!Regex.IsMatch(password, "[A-Z]"))
            {
                return false;
            }

            // Verificar que la contraseña contenga al menos una letra minúscula
            if (!Regex.IsMatch(password, "[a-z]"))
            {
                return false;
            }

            // Verificar que la contraseña contenga al menos un número
            if (!Regex.IsMatch(password, "[0-9]"))
            {
                return false;
            }

            // Si pasa todas las validaciones, la contraseña es válida
            return true;
        }

        public bool IsEqualPassword(string password, string password2)
        {
            return string.Equals(password,password2);
        }

        public bool IsValidEnter()
        {
            return Sesion.Terminos && Sesion.reCaptcha;
        }
    }
}
