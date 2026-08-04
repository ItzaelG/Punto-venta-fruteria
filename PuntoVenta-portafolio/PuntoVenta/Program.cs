using System.Threading;

namespace PuntoVenta
{
    internal static class Program
    {
        // Identificador único de la aplicación (para permitir una sola instancia).
        private static Mutex _mutex;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Una sola instancia: si ya hay un programa abierto, avisar y salir.
            _mutex = new Mutex(true, "MyBusinessPOS_UnicaInstancia", out bool esNueva);
            if (!esNueva)
            {
                MessageBox.Show(
                    "El programa ya se está ejecutando.",
                    "MyBusiness POS",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            BaseDatos.Inicializar();
            Application.AddMessageFilter(new NavegadorTeclado());
            Application.Run(new Shell());

            GC.KeepAlive(_mutex); // mantener el mutex vivo mientras corre la app
        }
    }
}
