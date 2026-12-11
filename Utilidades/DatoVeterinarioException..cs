using System;

namespace MundoAnimal.Utilidades
{
    public class DatoVeterinarioException : Exception
    {
        public DatoVeterinarioException(string mensaje)
            : base(mensaje)
        {
        }
    }
}
