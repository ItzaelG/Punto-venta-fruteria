using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Ticket de ESTADO DE PAGOS de una venta a crédito/abono: compra original,
    /// historial de TODOS los pagos, total pagado y deuda actual (o DEUDA SALDADA).
    /// Lo usa el botón TICKET de Abonos/Crédito.
    /// </summary>
    public static class TicketEstadoPagos
    {
        public static void Imprimir(long ventaId)
        {
            try
            {
                var v = BaseDatos.Consultar(
                    "SELECT Folio, Cliente, Fecha, Total, Pendiente FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });
                if (v.Rows.Count == 0)
                {
                    MessageBox.Show("No se encontró la venta seleccionada.", "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string folio = v.Rows[0]["Folio"].ToString();
                string cliente = v.Rows[0]["Cliente"].ToString();
                string fechaVenta = v.Rows[0]["Fecha"].ToString();
                decimal total = BaseDatos.ADecimal(v.Rows[0]["Total"].ToString());
                decimal pendiente = BaseDatos.ADecimal(v.Rows[0]["Pendiente"].ToString());

                var det = BaseDatos.Consultar(
                    @"SELECT Descripcion, PesoNeto, PrecioxKg, Subtotal
                      FROM VentaDetalle WHERE VentaId = @id ORDER BY Id ASC;",
                    new Dictionary<string, object> { { "@id", ventaId } });

                var pagos = BaseDatos.Consultar(
                    "SELECT Monto, Fecha FROM Pagos WHERE VentaId = @id ORDER BY Id ASC;",
                    new Dictionary<string, object> { { "@id", ventaId } });

                var doc = new PrintDocument();
                doc.PrintPage += (s, e) => Dibujar(e, folio, cliente, fechaVenta, total, pendiente, det, pagos);

                DialogResult r = MessageBox.Show(
                    "¿Desea imprimir el estado de pagos?\n\nSí = imprimir   •   No = guardar",
                    "Ticket de pagos", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                string aviso = Impresion.EmitirTicket(doc, r == DialogResult.Yes, Impresion.CarpetaTickets(), "abonoT");
                if (aviso != null)
                    MessageBox.Show(aviso, "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Dibujar(PrintPageEventArgs e, string folio, string cliente, string fechaVenta,
            decimal total, decimal pendiente, DataTable det, DataTable pagos)
        {
            Font fontTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fontNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fontPequena = new Font("Courier New", 12, FontStyle.Bold);
            Brush negro = Brushes.Black;
            float y = 12, x = 10;

            e.Graphics.ScaleTransform(0.75f, 0.75f);
            string sep = new string('=', 34);
            string sepF = new string('-', 34);
            float ancho = e.Graphics.MeasureString(sep, fontPequena).Width;

            y = Recursos.DibujarEncabezadoTicket(e.Graphics, x, y, ancho);

            e.Graphics.DrawString(sep, fontPequena, negro, x, y); y += 26;
            bool saldada = pendiente <= 0;
            string titulo = saldada ? "DEUDA SALDADA" : "ESTADO DE PAGOS";
            float wT = e.Graphics.MeasureString(titulo, fontTitulo).Width;
            e.Graphics.DrawString(titulo, fontTitulo, negro, x + (ancho - wT) / 2, y); y += 28;
            e.Graphics.DrawString(sep, fontPequena, negro, x, y); y += 26;

            e.Graphics.DrawString($"Folio: {folio}", fontNormal, negro, x, y); y += 24;
            e.Graphics.DrawString($"Cliente: {cliente}", fontNormal, negro, x, y); y += 24;
            e.Graphics.DrawString($"Venta: {fechaVenta}", fontPequena, negro, x, y); y += 23;
            e.Graphics.DrawString($"Impreso: {DateTime.Now:yyyy-MM-dd HH:mm}", fontPequena, negro, x, y); y += 26;

            e.Graphics.DrawString(sepF, fontPequena, negro, x, y); y += 24;
            e.Graphics.DrawString("COMPRA ORIGINAL:", fontTitulo, negro, x, y); y += 26;
            e.Graphics.DrawString(sepF, fontPequena, negro, x, y); y += 24;
            bool primero = true;
            foreach (DataRow d in det.Rows)
            {
                if (!primero) { e.Graphics.DrawString(sepF, fontPequena, negro, x, y); y += 24; }
                primero = false;
                decimal neto = BaseDatos.ADecimal(d["PesoNeto"].ToString());
                decimal precio = BaseDatos.ADecimal(d["PrecioxKg"].ToString());
                decimal sub = BaseDatos.ADecimal(d["Subtotal"].ToString());
                e.Graphics.DrawString($"PRODUCTO  {d["Descripcion"]}", fontNormal, negro, x, y); y += 24;
                e.Graphics.DrawString($"NETO {neto:0.##}kg  $/KG ${precio:F2}", fontPequena, negro, x, y); y += 23;
                e.Graphics.DrawString($"TOTAL     ${sub:F2}", fontPequena, negro, x, y); y += 24;
            }

            e.Graphics.DrawString(sep, fontPequena, negro, x, y); y += 26;
            e.Graphics.DrawString($"TOTAL VENTA:${total:F2}", fontNormal, negro, x, y); y += 26;
            e.Graphics.DrawString(sepF, fontPequena, negro, x, y); y += 24;
            e.Graphics.DrawString("HISTORIAL DE PAGOS:", fontNormal, negro, x, y); y += 24;

            decimal suma = 0; int n = 0;
            foreach (DataRow pg in pagos.Rows)
            {
                n++;
                decimal m = Convert.ToDecimal(pg["Monto"]);
                suma += m;
                string fC = DateTime.TryParse(pg["Fecha"].ToString(), out DateTime dt) ? dt.ToString("dd/MM HH:mm") : pg["Fecha"].ToString();
                // Monto negativo = efectivo regresado al cliente en una devolución
                string linea = m < 0 ? $"{n}) {fC} -${-m:F2} devuelto" : $"{n}) {fC}  ${m:F2}";
                e.Graphics.DrawString(linea, fontPequena, negro, x, y); y += 22;
            }
            if (n == 0) { e.Graphics.DrawString("(sin pagos todavia)", fontPequena, negro, x, y); y += 22; }

            e.Graphics.DrawString(sepF, fontPequena, negro, x, y); y += 24;
            e.Graphics.DrawString($"PAGADO TOTAL:${suma:F2}", fontNormal, negro, x, y); y += 26;
            e.Graphics.DrawString(sep, fontPequena, negro, x, y); y += 26;
            e.Graphics.DrawString($"DEUDA:${Math.Max(0, pendiente):F2}", fontTitulo, negro, x, y); y += 28;
            e.Graphics.DrawString(sep, fontPequena, negro, x, y); y += 26;

            string fin = saldada ? "¡GRACIAS POR SU PAGO!" : "PAGO PENDIENTE";
            float wF = e.Graphics.MeasureString(fin, fontNormal).Width;
            e.Graphics.DrawString(fin, fontNormal, negro, x + (ancho - wF) / 2, y);

            e.HasMorePages = false;
        }
    }
}
