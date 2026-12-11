
using System;
using MundoAnimal.Models;
using MundoAnimal.Servicios;

namespace MundoAnimal.Utilidades
{
    public static class PruebaEventoVeterinario
    {
        public static void Ejecutar()
        {
            NotificadorVeterinario notificador =
                new NotificadorVeterinario();

            SuscriptoresVeterinarios suscriptores =
                new SuscriptoresVeterinarios();

            suscriptores.Suscribir(notificador);

            notificador.RegistrarCambio(
                "Se registró una consulta veterinaria.");
        }
    }
}
