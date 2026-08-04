using System;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.Text.RegularExpressions;

namespace PuntoVenta
{
    /// <summary>
    /// Impresión de tickets sin diálogos: imprime directo en la primera impresora,
    /// o guarda el ticket como PDF con nombre correlativo (ventasT1, ventasT2, ...).
    /// </summary>
    public static class Impresion
    {
        /// <summary>
        /// Emite el ticket a prueba de fallos: si <paramref name="imprimir"/> es true intenta la
        /// impresora física; si no hay o falla, guarda el ticket como PDF (o imagen). NUNCA lanza
        /// excepción. Devuelve null si se imprimió bien, o un mensaje para el usuario (ruta guardada
        /// o error) en cualquier otro caso.
        /// </summary>
        public static string EmitirTicket(PrintDocument doc, bool imprimir, string carpeta, string prefijo)
        {
            if (imprimir)
            {
                try
                {
                    string fisica = MejorImpresoraFisica();
                    if (fisica != null)
                    {
                        doc.PrinterSettings = new PrinterSettings { PrinterName = fisica, PrintToFile = false };
                        doc.PrintController = new StandardPrintController();
                        doc.Print();
                        return null; // impreso OK, sin mensaje
                    }
                }
                catch { /* cae al guardado */ }
            }

            // Guardar como archivo (PDF; si no hay impresora PDF o falla, imagen PNG).
            try
            {
                string ruta = GuardarTicketComoPdf(doc, carpeta, prefijo);
                return imprimir
                    ? $"No se encontró impresora física.\nEl ticket se guardó en:\n{ruta}"
                    : $"Ticket guardado en:\n{ruta}";
            }
            catch
            {
                try { return $"Ticket guardado como imagen en:\n{GuardarTicketComoImagen(doc, carpeta, prefijo)}"; }
                catch (Exception ex) { return $"No se pudo imprimir ni guardar el ticket.\n{ex.Message}"; }
            }
        }

        // Imprime directo (sin ventanas) en la impresora real elegida (predeterminada si es física).
        public static void ImprimirEnPrimeraImpresora(PrintDocument doc)
        {
            var settings = new PrinterSettings(); // apunta a la impresora predeterminada

            string mejor = MejorImpresoraFisica();
            if (mejor != null) settings.PrinterName = mejor;

            doc.PrinterSettings = settings;
            doc.PrinterSettings.PrintToFile = false;
            doc.PrintController = new StandardPrintController(); // sin ventana de estado
            doc.Print();
        }

        // ¿Es una impresora virtual (no imprime en papel)?
        private static bool EsVirtual(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return true;
            string n = nombre.ToLowerInvariant();
            return n.Contains("onenote") || n.Contains("pdf") || n.Contains("xps")
                || n.Contains("fax") || n.Contains("send to") || n.Contains("microsoft print");
        }

        // ¿Existe una impresora instalada con ese nombre exacto?
        private static bool ImpresoraExiste(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) return false;
            foreach (string p in PrinterSettings.InstalledPrinters)
                if (string.Equals(p, nombre, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }

        // ¿Es una COPIA duplicada que crea Windows al reconectar (termina en "(1)", "(2)", ...)?
        // Esas copias suelen quedar sin puerto y NO imprimen; hay que evitarlas.
        private static bool EsCopiaDuplicada(string nombre)
        {
            return !string.IsNullOrEmpty(nombre) && Regex.IsMatch(nombre, @"\(\s*\d+\s*\)\s*$");
        }

        // Elige la mejor impresora FÍSICA para imprimir tickets:
        //   1) La PREDETERMINADA del sistema si es física (lo que el usuario configuró; ej. POS-80).
        //   2) Si no, la primera física que NO sea una copia duplicada "(1)".
        //   3) En último caso, cualquier física (aunque sea copia), o null si no hay ninguna.
        private static string MejorImpresoraFisica()
        {
            // 1) Predeterminada, si es física y existe.
            try
            {
                string predet = new PrinterSettings().PrinterName;
                if (!EsVirtual(predet) && ImpresoraExiste(predet))
                    return predet;
            }
            catch { /* seguimos con la lista */ }

            // 2) y 3) Recorrer las instaladas: preferir física NO duplicada.
            string primeraFisica = null;
            foreach (string p in PrinterSettings.InstalledPrinters)
            {
                if (EsVirtual(p)) continue;
                if (primeraFisica == null) primeraFisica = p;   // respaldo
                if (!EsCopiaDuplicada(p)) return p;             // la buena (sin "(1)")
            }
            return primeraFisica;
        }

        // Guarda el ticket como PDF con nombre correlativo, sin límite. Devuelve la ruta.
        public static string GuardarTicketComoPdf(PrintDocument doc, string carpeta, string prefijo)
        {
            Directory.CreateDirectory(carpeta);

            // Buscar una impresora de PDF (normalmente "Microsoft Print to PDF")
            string impresoraPdf = null;
            foreach (string p in PrinterSettings.InstalledPrinters)
            {
                if (p.IndexOf("PDF", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    impresoraPdf = p;
                    break;
                }
            }

            // Si no hay impresora de PDF, guardar como imagen (respaldo)
            if (impresoraPdf == null)
                return GuardarTicketComoImagen(doc, carpeta, prefijo);

            string ruta = SiguienteRuta(carpeta, prefijo, ".pdf");

            try
            {
                doc.PrinterSettings = new PrinterSettings
                {
                    PrinterName = impresoraPdf,
                    PrintToFile = true,
                    PrintFileName = ruta
                };
                doc.PrintController = new StandardPrintController(); // sin ventanas
                doc.Print();
                return ruta;
            }
            catch
            {
                // Si la impresora PDF falla, respaldo como imagen.
                return GuardarTicketComoImagen(doc, carpeta, prefijo);
            }
        }

        // Respaldo: guarda el ticket como imagen PNG (si no hay impresora de PDF).
        public static string GuardarTicketComoImagen(PrintDocument doc, string carpeta, string prefijo)
        {
            Directory.CreateDirectory(carpeta);
            string ruta = SiguienteRuta(carpeta, prefijo, ".png");

            var controllerAnterior = doc.PrintController;
            try
            {
                var preview = new PreviewPrintController();
                doc.PrintController = preview;
                doc.Print(); // no imprime en papel: renderiza en memoria
                var paginas = preview.GetPreviewPageInfo();
                if (paginas.Length > 0)
                    paginas[0].Image.Save(ruta, ImageFormat.Png);
            }
            finally
            {
                doc.PrintController = controllerAnterior;
            }
            return ruta;
        }

        // Devuelve la siguiente ruta libre: prefijo1, prefijo2, ... (sin límite)
        private static string SiguienteRuta(string carpeta, string prefijo, string extension)
        {
            int n = 1;
            string ruta;
            do
            {
                ruta = Path.Combine(carpeta, $"{prefijo}{n}{extension}");
                n++;
            } while (File.Exists(ruta));
            return ruta;
        }

        // Carpeta de tickets dentro de "Documentos" del usuario (se crea si no existe).
        public static string CarpetaTickets()
        {
            string documentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            return Path.Combine(documentos, "Tickets");
        }
    }
}
