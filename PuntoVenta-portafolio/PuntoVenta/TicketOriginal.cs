using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Reimprime el TICKET ORIGINAL de una venta reconstruyéndolo desde la base de datos.
    /// Reproduce exactamente el formato del ticket que se emite al realizar la venta
    /// (mismo diseño compacto a 0.75). Reutilizable desde Ver Ventas, Reembolsos y Abonos/Crédito.
    /// </summary>
    public static class TicketOriginal
    {
        // Una línea de producto del ticket
        private struct LineaTicket
        {
            public string descripcion;
            public decimal pesoBruto;
            public decimal tara;
            public decimal pesoNeto;
            public decimal precio;
            public decimal total;
        }

        /// <summary>
        /// Reconstruye el ticket original de la venta indicada y pregunta si se imprime
        /// (Sí = imprime en la impresora; No = lo guarda como PDF en Documentos\Tickets).
        /// </summary>
        public static void Reimprimir(long ventaId)
        {
            try
            {
                // Encabezado de la venta
                var v = BaseDatos.Consultar(
                    "SELECT Folio, Cliente, Fecha, FormaPago, Total FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });
                if (v.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró la venta seleccionada.",
                        "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string folio = v.Rows[0]["Folio"].ToString();
                string cliente = v.Rows[0]["Cliente"].ToString();
                string fecha = v.Rows[0]["Fecha"].ToString();
                string formaPago = v.Rows[0]["FormaPago"].ToString();
                decimal total = BaseDatos.ADecimal(v.Rows[0]["Total"].ToString());

                // Productos de la venta
                var det = BaseDatos.Consultar(
                    @"SELECT Descripcion, PesoBruto, TaraTotal, PesoNeto, PrecioxKg, Subtotal
                      FROM VentaDetalle WHERE VentaId = @id ORDER BY Id ASC;",
                    new Dictionary<string, object> { { "@id", ventaId } });

                var items = new List<LineaTicket>();
                foreach (DataRow d in det.Rows)
                {
                    items.Add(new LineaTicket
                    {
                        descripcion = d["Descripcion"].ToString(),
                        pesoBruto = BaseDatos.ADecimal(d["PesoBruto"].ToString()),
                        tara = BaseDatos.ADecimal(d["TaraTotal"].ToString()),
                        pesoNeto = BaseDatos.ADecimal(d["PesoNeto"].ToString()),
                        precio = BaseDatos.ADecimal(d["PrecioxKg"].ToString()),
                        total = BaseDatos.ADecimal(d["Subtotal"].ToString())
                    });
                }

                // Para Abono: monto pagado inicial = primer pago registrado en la venta
                decimal montoPagadoInicial = 0;
                if (formaPago == "Abono")
                {
                    object m = BaseDatos.EjecutarEscalar(
                        "SELECT Monto FROM Pagos WHERE VentaId = @id ORDER BY Id ASC LIMIT 1;",
                        new Dictionary<string, object> { { "@id", ventaId } });
                    if (m != null && m != DBNull.Value)
                        montoPagadoInicial = Convert.ToDecimal(m);
                }

                // Construir el documento con el mismo diseño del ticket de venta
                var doc = new PrintDocument();
                doc.PrintPage += (s, e) => DibujarTicket(e, folio, cliente, fecha, formaPago, items, total, montoPagadoInicial);

                DialogResult r = MessageBox.Show(
                    "¿Desea imprimir el ticket original de esta venta?",
                    "Imprimir ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (r == DialogResult.Yes)
                    Impresion.ImprimirEnPrimeraImpresora(doc);
                else
                    Impresion.GuardarTicketComoPdf(doc, Impresion.CarpetaTickets(), "ventasT");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al reimprimir el ticket: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Mismo dibujo que Form_RealizarVentas.PrintDocument_PrintPage (formato original de venta)
        private static void DibujarTicket(PrintPageEventArgs e, string folio, string cliente,
            string fecha, string formaPago, List<LineaTicket> items, decimal total, decimal montoPagadoInicial)
        {
            Font fontTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fontNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fontPequena = new Font("Courier New", 12, FontStyle.Bold);
            Brush brushNegro = Brushes.Black;

            float yPos = 12;
            float margenIzquierdo = 10;

            // Compacta TODO el ticket al ~75% para impresora de tickets
            e.Graphics.ScaleTransform(0.75f, 0.75f);

            string separador = new string('=', 32);
            string separadorFino = new string('-', 32);
            float anchoTicket = e.Graphics.MeasureString(separador, fontPequena).Width;

            // Logo del negocio (logo2.png) arriba del ticket
            yPos = Recursos.DibujarEncabezadoTicket(e.Graphics, margenIzquierdo, yPos, anchoTicket);

            // Encabezado
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            string titulo = "PUNTO DE VENTA";
            float anchoTitulo = e.Graphics.MeasureString(titulo, fontTitulo).Width;
            e.Graphics.DrawString(titulo, fontTitulo, brushNegro, margenIzquierdo + (anchoTicket - anchoTitulo) / 2, yPos);
            yPos += 28;

            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // Folio, Cliente, Fecha, Forma
            e.Graphics.DrawString($"Folio: {folio}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Cliente: {cliente}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Fecha: {fecha}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 23;
            e.Graphics.DrawString($"Forma: {formaPago}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // Productos
            foreach (var item in items)
            {
                string bruto = ConvertirAKilosGramosCompacto(item.pesoBruto);
                string tara = ConvertirAKilosGramosCompacto(item.tara);
                string neto = ConvertirAKilosGramosCompacto(item.pesoNeto);

                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"PRODUCTO  {item.descripcion}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"BRUTO     {bruto}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"TARA      {tara}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"NETO      {neto}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"$/KG      ${item.precio:F2}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"TOTAL     ${item.total:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                yPos += 28;
            }

            // Suma de subtotales (con 2+ productos)
            if (items.Count > 1)
            {
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                string sumandos = "";
                foreach (var it in items)
                    sumandos += (sumandos.Length > 0 ? " + " : "") + string.Format("${0:F2}", it.total);
                e.Graphics.DrawString($"SUMA: {sumandos}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
            }

            // Total final
            yPos += 4;
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            string etiquetaTotal = (formaPago == "Crédito") ? "DEUDA A PAGAR:" : "TOTAL A PAGAR:";
            e.Graphics.DrawString($"{etiquetaTotal.PadRight(16)}${total:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
            yPos += 28;

            // Si es ABONO, mostrar monto pagado y saldo
            if (formaPago == "Abono")
            {
                e.Graphics.DrawString($"{"MONTO PAGADO:".PadRight(16)}${montoPagadoInicial:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                decimal saldoPendiente = total - montoPagadoInicial;
                e.Graphics.DrawString($"{"SALDO PENDIENTE:".PadRight(16)}${saldoPendiente:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
            }

            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            string gracias = "GRACIAS POR SU COMPRA";
            float anchoGracias = e.Graphics.MeasureString(gracias, fontNormal).Width;
            e.Graphics.DrawString(gracias, fontNormal, brushNegro, margenIzquierdo + (anchoTicket - anchoGracias) / 2, yPos);

            e.HasMorePages = false;
        }

        private static string ConvertirAKilosGramosCompacto(decimal kilos)
        {
            int kilosEnteros = (int)kilos;
            int gramos = (int)((kilos - kilosEnteros) * 1000);

            if (gramos == 0)
                return $"{kilosEnteros}kg";
            else
                return $"{kilosEnteros}k{gramos}g";
        }
    }
}
