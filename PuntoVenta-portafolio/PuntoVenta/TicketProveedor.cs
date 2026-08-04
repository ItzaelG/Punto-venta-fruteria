using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Ticket del pago hecho a un PROVEEDOR para saldar (total o parcial) la deuda de un lote.
    /// </summary>
    public static class TicketProveedor
    {
        public static void Emitir(string proveedor, string producto, decimal monto,
            decimal deudaAntes, decimal deudaDespues, DateTime fecha)
        {
            try
            {
                var doc = new PrintDocument();
                doc.PrintPage += (s, e) => Dibujar(e, proveedor, producto, monto, deudaAntes, deudaDespues, fecha);

                DialogResult r = MessageBox.Show(
                    "¿Desea imprimir el ticket del pago al proveedor?\n\nSí = imprimir   •   No = guardar",
                    "Ticket de proveedor", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                string aviso = Impresion.EmitirTicket(doc, r == DialogResult.Yes, Impresion.CarpetaTickets(), "proveedorT");
                if (aviso != null)
                    MessageBox.Show(aviso, "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el ticket: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Resumen del lote para mostrárselo al proveedor.
        public static void EmitirResumen(string proveedor, string producto, string lote, string fecha,
            decimal peso, decimal segundas, decimal desperdicio, decimal precio, decimal abono)
        {
            try
            {
                var doc = new PrintDocument();
                doc.PrintPage += (s, e) => DibujarResumen(e, proveedor, producto, lote, fecha, peso, segundas, desperdicio, precio, abono);

                DialogResult r = MessageBox.Show(
                    "¿Desea imprimir el resumen del lote?\n\nSí = imprimir   •   No = guardar",
                    "Resumen de lote", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                string aviso = Impresion.EmitirTicket(doc, r == DialogResult.Yes, Impresion.CarpetaTickets(), "loteProvT");
                if (aviso != null)
                    MessageBox.Show(aviso, "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el resumen: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void DibujarResumen(PrintPageEventArgs e, string proveedor, string producto, string lote,
            string fecha, decimal peso, decimal segundas, decimal desperdicio, decimal precio, decimal abono)
        {
            Font fTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fNormal = new Font("Courier New", 13, FontStyle.Bold);
            Font fChica = new Font("Courier New", 11, FontStyle.Bold);
            Brush negro = Brushes.Black;
            float y = 12, x = 10;

            e.Graphics.ScaleTransform(0.75f, 0.75f);
            string sep = new string('=', 34);
            string sepF = new string('-', 34);
            float ancho = e.Graphics.MeasureString(sep, fChica).Width;

            y = Recursos.DibujarEncabezadoTicket(e.Graphics, x, y, ancho);

            decimal segDesp = segundas + desperdicio;
            decimal subtotal = peso - segDesp;
            decimal efectivo = subtotal * precio;
            decimal reembolso = desperdicio * precio;

            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;
            string titulo = "RESUMEN DE LOTE";
            float wT = e.Graphics.MeasureString(titulo, fTitulo).Width;
            e.Graphics.DrawString(titulo, fTitulo, negro, x + (ancho - wT) / 2, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;

            e.Graphics.DrawString($"Proveedor: {proveedor}", fNormal, negro, x, y); y += 22;
            e.Graphics.DrawString($"Producto: {producto}", fChica, negro, x, y); y += 21;
            if (!string.IsNullOrWhiteSpace(lote)) { e.Graphics.DrawString($"Lote: {lote}", fChica, negro, x, y); y += 21; }
            e.Graphics.DrawString($"Fecha: {fecha}", fChica, negro, x, y); y += 24;
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 22;

            void Fila(string etq, string val)
            {
                e.Graphics.DrawString($"{etq,-14}{val,10}", fNormal, negro, x, y);
                y += 22;
            }
            Fila("PESO", $"{peso:0.##} kg");
            Fila("SEG + DESP", $"{segDesp:0.##} kg");
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 22;
            Fila("SUBTOTAL", $"{subtotal:0.##} kg");
            Fila("PRECIO/KG", $"${precio:F2}");
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 24;

            e.Graphics.DrawString($"EFECTIVO: ${efectivo:F2}", fTitulo, negro, x, y); y += 28;
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 22;
            Fila("ABONO (debe)", abono > 0 ? $"${abono:F2}" : "PAGADO");
            Fila("REEMBOLSO", $"${reembolso:F2}");
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;

            string fin = "GRACIAS POR SU PRODUCTO";
            float wF = e.Graphics.MeasureString(fin, fChica).Width;
            e.Graphics.DrawString(fin, fChica, negro, x + (ancho - wF) / 2, y);

            e.HasMorePages = false;
        }

        private static void Dibujar(PrintPageEventArgs e, string proveedor, string producto,
            decimal monto, decimal deudaAntes, decimal deudaDespues, DateTime fecha)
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
            string titulo = "PAGO A PROVEEDOR";
            float wT = e.Graphics.MeasureString(titulo, fTitulo).Width;
            e.Graphics.DrawString(titulo, fTitulo, negro, x + (ancho - wT) / 2, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;

            e.Graphics.DrawString($"Proveedor: {proveedor}", fNormal, negro, x, y); y += 24;
            e.Graphics.DrawString($"Producto: {producto}", fChica, negro, x, y); y += 23;
            e.Graphics.DrawString($"Fecha: {fecha:dd/MM/yyyy HH:mm}", fChica, negro, x, y); y += 26;
            e.Graphics.DrawString(sepF, fChica, negro, x, y); y += 24;

            e.Graphics.DrawString($"Deuda anterior: ${deudaAntes:F2}", fNormal, negro, x, y); y += 24;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;
            e.Graphics.DrawString($"PAGADO: ${monto:F2}", fTitulo, negro, x, y); y += 28;
            e.Graphics.DrawString(sep, fChica, negro, x, y); y += 26;
            e.Graphics.DrawString($"Deuda restante: ${deudaDespues:F2}", fNormal, negro, x, y); y += 26;

            string fin = deudaDespues <= 0 ? "DEUDA SALDADA" : "QUEDA DEUDA PENDIENTE";
            float wF = e.Graphics.MeasureString(fin, fChica).Width;
            e.Graphics.DrawString(fin, fChica, negro, x + (ancho - wF) / 2, y);

            e.HasMorePages = false;
        }
    }
}
