using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Ticket del cobro de CAJAS PRESTADAS que el cliente ya no devolvió (se le cobraron).
    /// Se puede emitir al cobrar o reimprimir el último cobro de un cliente cuando sea.
    /// </summary>
    public static class TicketCajas
    {
        // Emite el ticket del cobro de cajas: SIEMPRE guarda una copia en Documentos\Tickets
        // (como comprobante) y, si el usuario quiere, además lo imprime.
        public static void Emitir(string cliente, int cajas, decimal precioUnit, decimal total, int restante, DateTime fecha)
        {
            try
            {
                DialogResult r = MessageBox.Show(
                    "¿Desea IMPRIMIR el ticket del cobro de cajas?\n\n(De todas formas se guarda una copia en Documentos\\Tickets)",
                    "Ticket de cajas", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // 1) Si pidió imprimir, mandar a la impresora (documento nuevo para no reusar settings).
                if (r == DialogResult.Yes)
                {
                    try
                    {
                        var docImp = new PrintDocument();
                        docImp.PrintPage += (s, e) => Dibujar(e, cliente, cajas, precioUnit, total, restante, fecha);
                        Impresion.ImprimirEnPrimeraImpresora(docImp);
                    }
                    catch { /* si falla la impresión, igual se guarda la copia abajo */ }
                }

                // 2) SIEMPRE guardar una copia en la carpeta de tickets (comprobante).
                var docPdf = new PrintDocument();
                docPdf.PrintPage += (s, e) => Dibujar(e, cliente, cajas, precioUnit, total, restante, fecha);
                string ruta = Impresion.GuardarTicketComoPdf(docPdf, Impresion.CarpetaTickets(), "cajasT");

                MessageBox.Show(
                    (r == DialogResult.Yes ? "Ticket enviado a imprimir.\n\n" : "") +
                    $"Copia guardada en:\n{ruta}",
                    "Ticket de cajas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Reimprime el ÚLTIMO cobro de cajas registrado para un cliente.
        public static void ReimprimirUltimo(long clienteId, string cliente)
        {
            var t = BaseDatos.Consultar(
                @"SELECT Cajas, PrecioUnit, Total, Restante, Fecha FROM CobrosCaja
                  WHERE ClienteId = @id ORDER BY Id DESC LIMIT 1;",
                new Dictionary<string, object> { { "@id", clienteId } });
            if (t.Rows.Count == 0)
            {
                MessageBox.Show($"El cliente \"{cliente}\" no tiene cobros de cajas registrados.",
                    "Ticket de cajas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DataRow r = t.Rows[0];
            int cajas = Convert.ToInt32(r["Cajas"]);
            decimal precio = Convert.ToDecimal(r["PrecioUnit"]);
            decimal total = Convert.ToDecimal(r["Total"]);
            int restante = Convert.ToInt32(r["Restante"]);
            DateTime fecha = DateTime.TryParse(r["Fecha"].ToString(), out DateTime dt) ? dt : DateTime.Now;
            Emitir(cliente, cajas, precio, total, restante, fecha);
        }

        private static void Dibujar(PrintPageEventArgs e, string cliente, int cajas, decimal precioUnit,
            decimal total, int restante, DateTime fecha)
        {
            Font fTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fChica = new Font("Courier New", 12, FontStyle.Bold);
            Brush negro = Brushes.Black;
            float y = 12, x = 10;

            e.Graphics.ScaleTransform(0.75f, 0.75f);
            string sep = new string('=', 32);
            string sepF = new string('-', 32);
            float ancho = e.Graphics.MeasureString(sep, fChica).Width;

            y = Recursos.DibujarEncabezadoTicket(e.Graphics, x, y, ancho);

            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;
            string titulo = "COBRO DE CAJAS";
            float wT = e.Graphics.MeasureString(titulo, fTitulo).Width;
            e.Graphics.DrawString(titulo, fTitulo, negro, x + (ancho - wT) / 2, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;

            e.Graphics.DrawString($"Cliente: {cliente}", fNormal, negro, x, y); y += 24;
            e.Graphics.DrawString($"Fecha: {fecha:dd/MM/yyyy HH:mm}", fChica, negro, x, y); y += 26;
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 24;

            e.Graphics.DrawString($"Cajas cobradas: {cajas}", fNormal, negro, x, y); y += 24;
            e.Graphics.DrawString($"Precio x caja:  ${precioUnit:F2}", fNormal, negro, x, y); y += 26;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;
            e.Graphics.DrawString($"TOTAL COBRADO: ${total:F2}", fTitulo, negro, x, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;
            e.Graphics.DrawString($"Cajas que aun debe: {restante}", fChica, negro, x, y); y += 26;

            string fin = restante == 0 ? "CAJAS SALDADAS" : "QUEDAN CAJAS PENDIENTES";
            float wF = e.Graphics.MeasureString(fin, fChica).Width;
            e.Graphics.DrawString(fin, fChica, negro, x + (ancho - wF) / 2, y);

            e.HasMorePages = false;
        }
    }
}
