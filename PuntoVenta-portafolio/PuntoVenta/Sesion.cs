namespace PuntoVenta
{
    /// <summary>
    /// Guarda los datos del usuario que inició sesión, disponibles en toda la app.
    /// Se establece en Form_Login al autenticar correctamente.
    /// </summary>
    public static class Sesion
    {
        public static long UsuarioId { get; set; }
        public static string Usuario { get; set; } = "";
        public static string Nombre { get; set; } = "";
        public static string Tipo { get; set; } = "";
    }
}
