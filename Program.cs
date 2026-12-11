using MundoAnimal.Forms;
using MundoAnimal.Services;
using MundoAnimal.Servicios;

namespace MundoAnimal
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Prueba de flujo de datos
          // System.Diagnostics.Debug.WriteLine(
    //PruebaFlujo.ClasificarEspecie("Perro"));

           // System.Diagnostics.Debug.WriteLine(
               // "Especies: " +
//string.Join(", ", PruebaFlujo.ObtenerEspeciesRegistradas()));

         //   PruebaFlujo.ContarEspecies();




            // Prueba de eventos veterinarios
            //PruebaEventoVeterinario.Ejecutar();

            // Prueba de reflexión
            // PruebaReflexion.Ejecutar();

            // el usuario inicial (admin) 
            RepositorioUsuarios.CrearUsuarioInicial();

            // Login -> ventana principal. Si el usuario cierra sesión, vuelve al login.
            while (true)
            {
                frmLogin login = new frmLogin();
                DialogResult resultado = login.ShowDialog();
                if (resultado != DialogResult.OK)
                {
                    break;
                }

                frmPrincipal principal = new frmPrincipal();
                Application.Run(principal);

                bool cerroSesion = principal.CerrarSesion;
                Sesion.Actual = null;
                if (cerroSesion == false)
                {
                    break;
                }
            }
        }
    }
}
