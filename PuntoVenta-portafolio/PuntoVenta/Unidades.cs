namespace PuntoVenta
{
    /// <summary>
    /// Manejo de unidades de producto. La cantidad SIEMPRE se almacena en kilos
    /// (excepto Piezas), y la unidad guardada siempre es "Kilos" o "Piezas".
    /// Gramos y Toneladas son solo comodidad de captura: se convierten a kilos.
    /// </summary>
    public static class Unidades
    {
        /// <summary>Convierte una cantidad a kilos según la unidad de captura.</summary>
        public static decimal AKilos(decimal cantidad, string unidad) => unidad switch
        {
            "Gramos" => cantidad / 1000m,      // 1000 g = 1 kg
            "Toneladas" => cantidad * 1000m,   // 1 ton = 1000 kg
            _ => cantidad                      // Kilos y Piezas quedan igual
        };

        /// <summary>Unidad con la que se guarda: todo lo de peso queda como "Kilos"; solo Piezas se conserva.</summary>
        public static string Normalizar(string unidad) => unidad == "Piezas" ? "Piezas" : "Kilos";
    }
}
