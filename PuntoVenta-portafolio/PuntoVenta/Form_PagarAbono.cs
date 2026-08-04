using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.Data.Sqlite;

namespace PuntoVenta
{
    public partial class Form_PagarAbono : Form
    {
        private long ventaId;
        private string folio;
        private string cliente;
        private decimal totalOriginal;
        private decimal pendiente;
        private string fechaVenta;
        private string formaPago;
        private DataTable productosVenta;
        private PrintDocument printDocument = new PrintDocument();
        private decimal ultimoPagoRealizado = 0;
        private decimal ultimoEfectivoRecibido = 0;   // con cuánto pagó el cliente
        private decimal ultimoCambio = 0;             // cambio entregado
        private bool esDeudaSaldada = false;

        public Form_PagarAbono(long idVenta)
        {
            InitializeComponent();
            ventaId = idVenta;
            CargarDatosVenta();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        private void CargarDatosVenta()
        {
            try
            {
                var venta = BaseDatos.Consultar(
                    "SELECT Folio, Cliente, Total, Pendiente, Fecha, FormaPago FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });

                if (venta.Rows.Count == 0) return;

                folio = venta.Rows[0]["Folio"].ToString();
                cliente = venta.Rows[0]["Cliente"].ToString();
                totalOriginal = BaseDatos.ADecimal(venta.Rows[0]["Total"].ToString());
                pendiente = BaseDatos.ADecimal(venta.Rows[0]["Pendiente"].ToString());
                fechaVenta = venta.Rows[0]["Fecha"].ToString();
                formaPago = venta.Rows[0]["FormaPago"].ToString();

                // Productos de la venta original (para el ticket "COMPRA ORIGINAL")
                productosVenta = BaseDatos.Consultar(
                    "SELECT Descripcion, PesoBruto, TaraTotal, PesoNeto, PrecioxKg, Subtotal FROM VentaDetalle WHERE VentaId = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarEstilos()
        {
            // Ventana - ACTUALIZADA
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = $"Pagar {formaPago}";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;

            try
            {
                this.Icon = new Icon("papaya.ico");
            }
            catch { }

            // Panel principal
            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Size = new Size(600, 500);
            panelPrincipal.Location = new Point(340, 110);
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            // Título - ACTUALIZADO
            Label labelTitulo = new Label();
            labelTitulo.Text = $"PAGAR {formaPago.ToUpper()}";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 20, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(120, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(300, 4);
            lineaDecoración.Location = new Point(150, 55);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Folio
            Label labelFolio = new Label();
            labelFolio.Text = "Folio:";
            labelFolio.ForeColor = Color.White;
            labelFolio.Location = new Point(30, 90);
            labelFolio.Font = new Font("Arial", 12, FontStyle.Bold);
            labelFolio.AutoSize = true;
            panelPrincipal.Controls.Add(labelFolio);

            Label valorFolio = new Label();
            valorFolio.Text = folio;
            valorFolio.ForeColor = Color.FromArgb(100, 200, 255);
            valorFolio.Location = new Point(150, 90);
            valorFolio.Font = new Font("Arial", 12, FontStyle.Bold);
            valorFolio.AutoSize = true;
            panelPrincipal.Controls.Add(valorFolio);

            // Label Cliente
            Label labelCliente = new Label();
            labelCliente.Text = "Cliente:";
            labelCliente.ForeColor = Color.White;
            labelCliente.Location = new Point(30, 130);
            labelCliente.Font = new Font("Arial", 12, FontStyle.Bold);
            labelCliente.AutoSize = true;
            panelPrincipal.Controls.Add(labelCliente);

            Label valorCliente = new Label();
            valorCliente.Text = cliente;
            valorCliente.ForeColor = Color.FromArgb(100, 200, 255);
            valorCliente.Location = new Point(150, 130);
            valorCliente.Font = new Font("Arial", 12, FontStyle.Bold);
            valorCliente.AutoSize = true;
            panelPrincipal.Controls.Add(valorCliente);

            // Label Total Original
            Label labelTotalOriginal = new Label();
            labelTotalOriginal.Text = "Total Original:";
            labelTotalOriginal.ForeColor = Color.White;
            labelTotalOriginal.Location = new Point(30, 170);
            labelTotalOriginal.Font = new Font("Arial", 12, FontStyle.Bold);
            labelTotalOriginal.AutoSize = true;
            panelPrincipal.Controls.Add(labelTotalOriginal);

            Label valorTotalOriginal = new Label();
            valorTotalOriginal.Text = $"${totalOriginal:F2}";
            valorTotalOriginal.ForeColor = Color.FromArgb(100, 200, 255);
            valorTotalOriginal.Location = new Point(200, 170);
            valorTotalOriginal.Font = new Font("Arial", 12, FontStyle.Bold);
            valorTotalOriginal.AutoSize = true;
            panelPrincipal.Controls.Add(valorTotalOriginal);

            // Label Pendiente
            Label labelPendiente = new Label();
            labelPendiente.Text = "Saldo Pendiente:";
            labelPendiente.ForeColor = Color.White;
            labelPendiente.Location = new Point(30, 210);
            labelPendiente.Font = new Font("Arial", 12, FontStyle.Bold);
            labelPendiente.AutoSize = true;
            panelPrincipal.Controls.Add(labelPendiente);

            Label valorPendiente = new Label();
            valorPendiente.Name = "valorPendiente";
            valorPendiente.Text = $"${pendiente:F2}";
            valorPendiente.ForeColor = Color.FromArgb(255, 200, 100);
            valorPendiente.Location = new Point(200, 210);
            valorPendiente.Font = new Font("Arial", 12, FontStyle.Bold);
            valorPendiente.AutoSize = true;
            panelPrincipal.Controls.Add(valorPendiente);

            // Separador
            Label separador = new Label();
            separador.BackColor = Color.FromArgb(80, 140, 210);
            separador.Size = new Size(500, 2);
            separador.Location = new Point(30, 260);
            panelPrincipal.Controls.Add(separador);

            // Label Monto a Pagar
            Label labelMonto = new Label();
            labelMonto.Text = "Monto a Pagar:";
            labelMonto.ForeColor = Color.White;
            labelMonto.Location = new Point(30, 290);
            labelMonto.Font = new Font("Arial", 12, FontStyle.Bold);
            labelMonto.AutoSize = true;
            panelPrincipal.Controls.Add(labelMonto);

            // TextBox Monto
            TextBox txtMonto = new TextBox();
            txtMonto.Name = "txtMonto";
            txtMonto.BackColor = Color.FromArgb(70, 130, 220);
            txtMonto.ForeColor = Color.White;
            txtMonto.BorderStyle = BorderStyle.FixedSingle;
            txtMonto.Size = new Size(300, 40);
            txtMonto.Location = new Point(30, 320);
            txtMonto.Font = new Font("Arial", 13);
            txtMonto.Padding = new Padding(5);
            txtMonto.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(txtMonto);

            // Botón Pagar
            Button btnPagar = new Button();
            btnPagar.Text = "PAGAR";
            btnPagar.BackColor = Color.FromArgb(50, 150, 255);
            btnPagar.ForeColor = Color.White;
            btnPagar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnPagar.Size = new Size(120, 40);
            btnPagar.Location = new Point(80, 410);
            btnPagar.FlatStyle = FlatStyle.Flat;
            btnPagar.FlatAppearance.BorderSize = 0;
            btnPagar.Cursor = Cursors.Hand;
            btnPagar.Click += (sender, e) => ProcesarPago(txtMonto, valorPendiente);
            AgregarEfecto3D(btnPagar);
            panelPrincipal.Controls.Add(btnPagar);

            // Botón Cancelar
            Button btnCancelar = new Button();
            btnCancelar.Text = "CANCELAR";
            btnCancelar.BackColor = Color.FromArgb(255, 100, 100);
            btnCancelar.ForeColor = Color.White;
            btnCancelar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCancelar.Size = new Size(120, 40);
            btnCancelar.Location = new Point(320, 410);
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Click += (sender, e) => Shell.Instancia.Navegar(new Form_ListaAbonos());
            AgregarEfecto3D(btnCancelar);
            panelPrincipal.Controls.Add(btnCancelar);

            // Atajos: F1 Monto, F9 Pagar
            Atajos.Configurar(this, new Control[] { txtMonto }, btnPagar);
        }

        private void AgregarEfecto3D(Button btn)
        {
            Color colorOriginal = btn.BackColor;
            Color colorClaro = ControlPaint.Light(colorOriginal, 0.3f);
            Color colorOscuro = ControlPaint.Dark(colorOriginal, 0.3f);

            btn.MouseEnter += (sender, e) =>
            {
                btn.BackColor = colorClaro;
                btn.Location = new Point(btn.Location.X - 3, btn.Location.Y - 3);
                btn.Size = new Size(btn.Width + 6, btn.Height + 6);
            };

            btn.MouseLeave += (sender, e) =>
            {
                btn.BackColor = colorOriginal;
                btn.Location = new Point(btn.Location.X + 3, btn.Location.Y + 3);
                btn.Size = new Size(btn.Width - 6, btn.Height - 6);
            };

            btn.MouseDown += (sender, e) =>
            {
                btn.BackColor = colorOscuro;
                btn.Location = new Point(btn.Location.X + 2, btn.Location.Y + 2);
                btn.Size = new Size(btn.Width - 4, btn.Height - 4);
            };

            btn.MouseUp += (sender, e) =>
            {
                btn.BackColor = colorClaro;
                btn.Location = new Point(btn.Location.X - 2, btn.Location.Y - 2);
                btn.Size = new Size(btn.Width + 4, btn.Height + 4);
            };
        }

        private void ProcesarPago(TextBox txtMonto, Label valorPendiente)
        {
            string montoStr = txtMonto.Text.Trim();

            if (string.IsNullOrEmpty(montoStr) || !decimal.TryParse(montoStr, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (monto > pendiente)
            {
                MessageBox.Show($"El monto no puede ser mayor al saldo pendiente (${pendiente:F2})", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Preguntar con cuánto paga el cliente y calcular el cambio (el pago es en efectivo).
            if (!Cobro.PedirEfectivo(this, monto, "Cobro de pago", out decimal recibido, out decimal cambio))
                return; // canceló
            ultimoEfectivoRecibido = recibido;
            ultimoCambio = cambio;

            try
            {
                decimal nuevoPendiente = pendiente - monto;
                string fechaPago = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                // Transacción: actualizar saldos de la venta + registrar el pago (todo o nada)
                using (var conexion = BaseDatos.ObtenerConexion())
                using (var transaccion = conexion.BeginTransaction())
                {
                    decimal pagadoActual;
                    using (var cmdGet = conexion.CreateCommand())
                    {
                        cmdGet.Transaction = transaccion;
                        cmdGet.CommandText = "SELECT Pagado FROM Ventas WHERE Id = @id;";
                        cmdGet.Parameters.AddWithValue("@id", ventaId);
                        pagadoActual = Convert.ToDecimal(cmdGet.ExecuteScalar());
                    }
                    decimal nuevoPagado = pagadoActual + monto;

                    using (var cmdUpd = conexion.CreateCommand())
                    {
                        cmdUpd.Transaction = transaccion;
                        cmdUpd.CommandText = "UPDATE Ventas SET Pendiente = @pend, Pagado = @pag WHERE Id = @id;";
                        cmdUpd.Parameters.AddWithValue("@pend", nuevoPendiente);
                        cmdUpd.Parameters.AddWithValue("@pag", nuevoPagado);
                        cmdUpd.Parameters.AddWithValue("@id", ventaId);
                        cmdUpd.ExecuteNonQuery();
                    }

                    using (var cmdPago = conexion.CreateCommand())
                    {
                        cmdPago.Transaction = transaccion;
                        cmdPago.CommandText =
                            @"INSERT INTO Pagos (VentaId, Monto, Fecha, SaldoPendiente, FormaPago)
                              VALUES (@id, @monto, @fecha, @saldo, 'Efectivo');";
                        cmdPago.Parameters.AddWithValue("@id", ventaId);
                        cmdPago.Parameters.AddWithValue("@monto", monto);
                        cmdPago.Parameters.AddWithValue("@fecha", fechaPago);
                        cmdPago.Parameters.AddWithValue("@saldo", nuevoPendiente);
                        cmdPago.ExecuteNonQuery();
                    }

                    transaccion.Commit();
                }

                // Actualizar interfaz
                pendiente = nuevoPendiente;
                ultimoPagoRealizado = monto;
                valorPendiente.Text = $"${pendiente:F2}";
                txtMonto.Clear();

                esDeudaSaldada = (nuevoPendiente == 0);

                // Aviso grande del cambio a entregar
                MessageBox.Show(
                    $"PAGO:     ${monto:F2}\n" +
                    $"RECIBIDO: ${ultimoEfectivoRecibido:F2}\n\n" +
                    $"CAMBIO A ENTREGAR:  ${ultimoCambio:F2}",
                    "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Sí = imprime directo en la primera impresora; No = guarda el ticket como imagen
                DialogResult resultadoTicket = MessageBox.Show("¿Desea imprimir el ticket de pago?",
                    "Imprimir Ticket", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                string avisoTk = Impresion.EmitirTicket(printDocument, resultadoTicket == DialogResult.Yes, Impresion.CarpetaTickets(), "abonoT");
                if (avisoTk != null)
                    MessageBox.Show(avisoTk, "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Si la deuda quedó saldada, regresar a la lista de abonos (misma ventana)
                if (esDeudaSaldada)
                    Shell.Instancia.Navegar(new Form_ListaAbonos());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar pago: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ImprimirTicketSaldado()
        {
            try
            {
                PrintDialog printDialog = new PrintDialog();
                printDialog.Document = printDocument;

                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    printDocument.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Fuentes grandes (consistente con los demás tickets)
            Font fontTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fontNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fontPequena = new Font("Courier New", 12, FontStyle.Bold);
            Brush brushNegro = Brushes.Black;

            float yPos = 12;
            float margenIzquierdo = 10;

            // Compacta TODO el ticket (fuentes + posiciones) al ~75% para impresora de tickets
            e.Graphics.ScaleTransform(0.75f, 0.75f);

            string separador = new string('=', 34);
            string separadorFino = new string('-', 34);
            float anchoTicket = e.Graphics.MeasureString(separador, fontPequena).Width;

            // Logo del negocio (logo2.png) arriba del ticket
            yPos = Recursos.DibujarEncabezadoTicket(e.Graphics, margenIzquierdo, yPos, anchoTicket);

            // ===== ENCABEZADO =====
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            string titulo = esDeudaSaldada ? "DEUDA SALDADA" : "RECIBO DE PAGO";
            float anchoTitulo = e.Graphics.MeasureString(titulo, fontTitulo).Width;
            e.Graphics.DrawString(titulo, fontTitulo, brushNegro, margenIzquierdo + (anchoTicket - anchoTitulo) / 2, yPos);
            yPos += 28;

            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // ===== INFORMACIÓN GENERAL =====
            e.Graphics.DrawString($"Folio: {folio}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Cliente: {cliente}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Venta: {fechaVenta}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 23;
            e.Graphics.DrawString($"Pago: {DateTime.Now:yyyy-MM-dd HH:mm}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 28;

            // ===== COMPRA ORIGINAL (con separación si son 2+) =====
            e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString("COMPRA ORIGINAL:", fontTitulo, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 24;

            bool primero = true;
            if (productosVenta != null)
            {
                foreach (DataRow producto in productosVenta.Rows)
                {
                    if (!primero)
                    {
                        e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                        yPos += 24;
                    }
                    primero = false;

                    decimal pesoBruto = BaseDatos.ADecimal(producto["PesoBruto"].ToString());
                    decimal tara = BaseDatos.ADecimal(producto["TaraTotal"].ToString());
                    decimal pesoNeto = BaseDatos.ADecimal(producto["PesoNeto"].ToString());
                    decimal precio = BaseDatos.ADecimal(producto["PrecioxKg"].ToString());
                    decimal subtotal = BaseDatos.ADecimal(producto["Subtotal"].ToString());

                    e.Graphics.DrawString($"PRODUCTO  {producto["Descripcion"]}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString($"BRUTO     {ConvertirAKilosGramosCompacto(pesoBruto)}", fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 23;
                    e.Graphics.DrawString($"TARA      {ConvertirAKilosGramosCompacto(tara)}", fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 23;
                    e.Graphics.DrawString($"NETO      {ConvertirAKilosGramosCompacto(pesoNeto)}", fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 23;
                    e.Graphics.DrawString($"$/KG      ${precio:F2}", fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 23;
                    e.Graphics.DrawString($"TOTAL     ${subtotal:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                    yPos += 26;
                }
            }

            // ===== RESUMEN DEL PAGO: total, historial de cada abono, y la deuda que queda =====
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            e.Graphics.DrawString($"TOTAL VENTA:${totalOriginal:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString("HISTORIAL DE PAGOS:", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;

            // Cada abono realizado sobre esta venta (el pago de hoy ya quedó guardado antes de imprimir).
            decimal sumaPagos = 0;
            try
            {
                var pagos = BaseDatos.Consultar(
                    "SELECT Monto, Fecha FROM Pagos WHERE VentaId = @id ORDER BY Id ASC;",
                    new Dictionary<string, object> { { "@id", ventaId } });
                int n = 0;
                foreach (DataRow pg in pagos.Rows)
                {
                    n++;
                    decimal m = Convert.ToDecimal(pg["Monto"]);
                    sumaPagos += m;
                    string fCorta = DateTime.TryParse(pg["Fecha"].ToString(), out DateTime dt)
                        ? dt.ToString("dd/MM HH:mm") : pg["Fecha"].ToString();
                    bool esUltimo = (n == pagos.Rows.Count);
                    // Monto negativo = efectivo regresado al cliente en una devolución
                    string linea = (m < 0 ? $"{n}) {fCorta} -${-m:F2} devuelto" : $"{n}) {fCorta}  ${m:F2}")
                        + (esUltimo ? "  <-hoy" : "");
                    e.Graphics.DrawString(linea, fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 22;
                }
            }
            catch { }

            e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"PAGADO TOTAL:${sumaPagos:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            e.Graphics.DrawString($"DEUDA NUEVA:${pendiente:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
            yPos += 28;
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // Efectivo recibido y cambio de este pago
            if (ultimoEfectivoRecibido > 0)
            {
                e.Graphics.DrawString($"{"PAGO DE HOY:".PadRight(16)}${ultimoPagoRealizado:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"{"EFECTIVO:".PadRight(16)}${ultimoEfectivoRecibido:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"{"CAMBIO:".PadRight(16)}${ultimoCambio:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
                e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
            }

            string mensajeFinal = esDeudaSaldada ? "¡GRACIAS POR SU PAGO!" : "PAGO REGISTRADO";
            float anchoMensaje = e.Graphics.MeasureString(mensajeFinal, fontNormal).Width;
            e.Graphics.DrawString(mensajeFinal, fontNormal, brushNegro, margenIzquierdo + (anchoTicket - anchoMensaje) / 2, yPos);

            e.HasMorePages = false;
        }

        private string ConvertirAKilosGramosCompacto(decimal kilos)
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