using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Estado de cuenta GENERAL de un cliente: un solo ticket con TODAS sus deudas
    /// activas (crédito/abono con saldo pendiente), mostrando por cada una cuánto fue,
    /// cuánto ha pagado y cuánto debe, más los totales generales.
    /// </summary>
    public static class TicketDeudaCliente
    {
        private struct Deuda
        {
            public string folio, fecha, forma;
            public decimal total, pagado, pendiente;
        }

        public static void Imprimir(string cliente)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cliente))
                {
                    MessageBox.Show("Selecciona un cliente de la lista.", "Estado de cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var t = BaseDatos.Consultar(
                    @"SELECT Folio, date(Fecha) AS F, FormaPago, Total, Pagado, Pendiente
                      FROM Ventas
                      WHERE Cliente = @cli AND FormaPago IN ('Abono','Crédito') AND Pendiente > 0
                      ORDER BY Fecha ASC, Id ASC;",
                    new Dictionary<string, object> { { "@cli", cliente } });

                if (t.Rows.Count == 0)
                {
                    MessageBox.Show($"El cliente \"{cliente}\" no tiene deudas activas.", "Estado de cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                var deudas = new List<Deuda>();
                decimal totTotal = 0, totPagado = 0, totPendiente = 0;
                foreach (DataRow r in t.Rows)
                {
                    var d = new Deuda
                    {
                        folio = r["Folio"].ToString(),
                        fecha = r["F"].ToString(),
                        forma = r["FormaPago"].ToString(),
                        total = BaseDatos.ADecimal(r["Total"]),
                        pagado = BaseDatos.ADecimal(r["Pagado"]),
                        pendiente = BaseDatos.ADecimal(r["Pendiente"])
                    };
                    deudas.Add(d);
                    totTotal += d.total; totPagado += d.pagado; totPendiente += d.pendiente;
                }

                DialogResult r2 = MessageBox.Show(
                    $"Estado de cuenta de {cliente}:\n\n" +
                    $"Deudas activas: {deudas.Count}\nTOTAL QUE DEBE: ${totPendiente:F2}\n\n" +
                    "¿Desea IMPRIMIRLO?\n(De todas formas se guarda una copia en Documentos\\Tickets)",
                    "Estado de cuenta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                // Si pide imprimir, mandar a la impresora.
                if (r2 == DialogResult.Yes)
                {
                    try
                    {
                        var docImp = new PrintDocument();
                        docImp.PrintPage += (s, e) => Dibujar(e, cliente, deudas, totTotal, totPagado, totPendiente);
                        Impresion.ImprimirEnPrimeraImpresora(docImp);
                    }
                    catch { }
                }

                // Siempre guardar una copia.
                var docPdf = new PrintDocument();
                docPdf.PrintPage += (s, e) => Dibujar(e, cliente, deudas, totTotal, totPagado, totPendiente);
                string ruta = Impresion.GuardarTicketComoPdf(docPdf, Impresion.CarpetaTickets(), "estadoCuenta");

                MessageBox.Show(
                    (r2 == DialogResult.Yes ? "Estado de cuenta enviado a imprimir.\n\n" : "") + $"Copia guardada en:\n{ruta}",
                    "Estado de cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el estado de cuenta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void Dibujar(PrintPageEventArgs e, string cliente, List<Deuda> deudas,
            decimal totTotal, decimal totPagado, decimal totPendiente)
        {
            Font fTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fChica = new Font("Courier New", 11, FontStyle.Bold);
            Brush negro = Brushes.Black;
            float y = 12, x = 10;

            e.Graphics.ScaleTransform(0.75f, 0.75f);
            string sep = new string('=', 34);
            string sepF = new string('-', 34);
            float ancho = e.Graphics.MeasureString(sep, fChica).Width;

            y = Recursos.DibujarEncabezadoTicket(e.Graphics, x, y, ancho);

            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 22;
            string titulo = "ESTADO DE CUENTA";
            float wT = e.Graphics.MeasureString(titulo, fTitulo).Width;
            e.Graphics.DrawString(titulo, fTitulo, negro, x + (ancho - wT) / 2, y); y += 26;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 22;

            e.Graphics.DrawString($"Cliente: {cliente}", fNormal, negro, x, y); y += 22;
            e.Graphics.DrawString($"Fecha: {DateTime.Now:dd/MM/yyyy HH:mm}", fChica, negro, x, y); y += 22;
            e.Graphics.DrawString($"Deudas activas: {deudas.Count}", fChica, negro, x, y); y += 22;
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 22;
            e.Graphics.DrawString("DETALLE DE CADA DEUDA:", fNormal, negro, x, y); y += 22;

            int n = 0;
            foreach (var d in deudas)
            {
                n++;
                e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 20;
                e.Graphics.DrawString($"{n}) Folio {d.folio}  {d.fecha}  [{d.forma}]", fChica, negro, x, y); y += 20;
                e.Graphics.DrawString($"   Total:  ${d.total:F2}", fChica, negro, x, y); y += 20;
                e.Graphics.DrawString($"   Pagado: ${d.pagado:F2}", fChica, negro, x, y); y += 20;
                e.Graphics.DrawString($"   DEBE:   ${d.pendiente:F2}", fNormal, negro, x, y); y += 22;
            }

            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;
            e.Graphics.DrawString($"TOTAL VENDIDO: ${totTotal:F2}", fNormal, negro, x, y); y += 22;
            e.Graphics.DrawString($"TOTAL PAGADO:  ${totPagado:F2}", fNormal, negro, x, y); y += 22;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;
            e.Graphics.DrawString($"TOTAL QUE DEBE: ${totPendiente:F2}", fTitulo, negro, x, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;

            string fin = "GRACIAS POR SU PREFERENCIA";
            float wF = e.Graphics.MeasureString(fin, fChica).Width;
            e.Graphics.DrawString(fin, fChica, negro, x + (ancho - wF) / 2, y);

            e.HasMorePages = false;
        }
    }
}
