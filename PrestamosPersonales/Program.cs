using PrestamosPersonales.Datos;
using PrestamosPersonales.Servicios;

namespace PrestamosPersonales;

public class Program
{
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            BaseDatos.Crear();

            ClienteRepositorio clienteRepo = new ClienteRepositorio();
            PrestamoRepositorio prestamoRepo = new PrestamoRepositorio(clienteRepo);
            PrestamoServicio servicio = new PrestamoServicio(clienteRepo, prestamoRepo);

            servicio.ActualizarEstados();
            Application.Run(new FormPrincipal(clienteRepo, prestamoRepo, servicio));
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo iniciar la aplicación: " + ex.Message, "Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
