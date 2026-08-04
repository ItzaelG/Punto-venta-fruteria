using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.Data.Sqlite;

namespace PuntoVenta
{
    public partial class Form_ReembolsoVentas : Form
    {
        private DataGridView dgvProductos;
        private Label labelTotalDevolver;
        private Label labelYaDevuelto;      // acumulado ya reembolsado de esta venta
        private Label labelEstadoDevolucion;
        private Label labelInfo;
        private ComboBox cmbMotivo;
        private CheckBox chkDesperdicio;
        private PrintDocument printDocument = new PrintDocument();

        private long ventaIdSeleccionada = -1;
        private string folioSeleccionado = "";
        private string clienteSeleccionado = "";
        private string fechaVentaSeleccionada = "";
        private decimal totalVentaSeleccionada = 0;
        private decimal deudaAntes = 0;    // deuda pendiente antes del reembolso (modo crédito)
        private decimal deudaDespues = 0;  // deuda tras reducirla (modo crédito)
        private decimal efectivoDevueltoCredito = 0; // si lo devuelto supera la deuda, ese excedente se regresa en efectivo
        private bool ventaSeleccionada = false;
        private List<dynamic> devolucionesPorProducto = new List<dynamic>();
        private decimal totalDevuelto = 0;
        private string motivoDevolucion = "";
        private DataTable detalleVenta;   // líneas de la venta original (para el ticket)
        private bool modoCredito = false; // true = reduce la deuda (crédito/abono); false = devuelve efectivo

        // ===== Punto de entrada desde el MENÚ (botón REEMBOLSO) =====
        // Busca las ventas en EFECTIVO pendientes de reembolsar; si hay una sola la abre,
        // si hay varias deja elegir cuál, y si no hay ninguna avisa. Misma interfaz que
        // tenía el botón general de Ver Ventas.
        public static void SeleccionarYAbrir()
        {
            var elegibles = BaseDatos.Consultar(
                @"SELECT v.Id, v.Folio, v.Cliente, v.Total,
                         COALESCE((SELECT SUM(r.MontoReembolsado) FROM Reembolsos r WHERE r.VentaId = v.Id), 0) AS Reemb
                  FROM Ventas v
                  WHERE LOWER(TRIM(v.FormaPago)) = 'efectivo'
                  ORDER BY v.Id DESC;");

            var lista = new List<(long id, string folio, string cliente, decimal total)>();
            foreach (DataRow r in elegibles.Rows)
            {
                decimal total = BaseDatos.ADecimal(r["Total"].ToString());
                decimal reemb = BaseDatos.ADecimal(r["Reemb"].ToString());
                if (total > 0 && reemb >= total) continue;   // ya reembolsada por completo
                lista.Add((Convert.ToInt64(r["Id"]), r["Folio"].ToString(), r["Cliente"].ToString(), total));
            }

            if (lista.Count == 0)
            {
                MessageBox.Show("No hay ventas en EFECTIVO pendientes de reembolsar.\n\n" +
                    "Las de crédito o abono se manejan en VER VENTAS con el botón ABONOS/CRÉDITO.",
                    "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            long id;
            if (lista.Count == 1)
            {
                id = lista[0].id;
            }
            else
            {
                long? elegido = ElegirVentaEfectivo(lista);
                if (!elegido.HasValue) return;
                id = elegido.Value;
            }

            Shell.Instancia.Navegar(new Form_ReembolsoVentas(id, false));
        }

        // Diálogo para escoger cuál venta en efectivo reembolsar (cuando hay varias).
        private static long? ElegirVentaEfectivo(List<(long id, string folio, string cliente, decimal total)> lista)
        {
            Form f = new Form
            {
                Text = "Elegir venta a reembolsar",
                Size = new Size(460, 200),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White
            };

            f.Controls.Add(new Label { Text = "Venta en EFECTIVO a reembolsar:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 20) });

            ComboBox cmb = new ComboBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Font = new Font("Arial", 11), Size = new Size(400, 30), Location = new Point(25, 55), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var v in lista) cmb.Items.Add($"{v.folio} — {v.cliente} — ${v.total:F2}");
            cmb.SelectedIndex = 0;
            f.Controls.Add(cmb);

            Button ok = new Button { Text = "REEMBOLSAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(200, 45), Location = new Point(25, 105), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            ok.FlatAppearance.BorderSize = 0;
            ok.Click += (s, e) => { f.DialogResult = DialogResult.OK; f.Close(); };
            Button cancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(120, 120, 120), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(180, 45), Location = new Point(240, 105), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(ok);
            f.Controls.Add(cancelar);
            f.AcceptButton = ok;
            f.CancelButton = cancelar;

            if (f.ShowDialog() != DialogResult.OK) return null;
            int idx = cmb.SelectedIndex;
            return (idx >= 0 && idx < lista.Count) ? lista[idx].id : (long?)null;
        }

        // Va directo a UNA venta (sin lista): efectivo desde Ver Ventas, o crédito/abono desde Abonos.
        public Form_ReembolsoVentas(long ventaId, bool credito = false)
        {
            InitializeComponent();
            modoCredito = credito;
            ventaIdSeleccionada = ventaId;
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            printDocument.PrintPage += PrintDocument_PrintPage;
            CargarProductosDeVenta(ventaId);
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "Procesar Reembolso";

            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(20);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = modoCredito ? "REEMBOLSO A CRÉDITO — REDUCE LA DEUDA" : "PROCESAR REEMBOLSO";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 22, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(40, 15);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa
            Label linea = new Label();
            linea.BackColor = Color.White;
            linea.Size = new Size(1200, 3);
            linea.Location = new Point(40, 58);
            panelPrincipal.Controls.Add(linea);

            // Datos de la venta
            labelInfo = new Label();
            labelInfo.ForeColor = Color.White;
            labelInfo.Font = new Font("Arial", 11, FontStyle.Bold);
            labelInfo.Location = new Point(40, 70);
            labelInfo.AutoSize = true;
            panelPrincipal.Controls.Add(labelInfo);

            // Estado actual (devuelto / pendiente)
            labelEstadoDevolucion = new Label();
            labelEstadoDevolucion.ForeColor = Color.FromArgb(255, 200, 100);
            labelEstadoDevolucion.Font = new Font("Arial", 11, FontStyle.Bold);
            labelEstadoDevolucion.Location = new Point(40, 96);
            labelEstadoDevolucion.AutoSize = true;
            panelPrincipal.Controls.Add(labelEstadoDevolucion);

            // Instrucción
            Label labelInstruccion = new Label();
            labelInstruccion.Text = modoCredito
                ? "Escribe los kilos a devolver en cada producto y presiona PROCESAR para reducir la deuda."
                : "Escribe los kilos a devolver en la columna \"Devolver Ahora\" y presiona PROCESAR.";
            labelInstruccion.ForeColor = Color.FromArgb(200, 210, 240);
            labelInstruccion.Font = new Font("Arial", 9, FontStyle.Italic);
            labelInstruccion.AutoSize = true;
            labelInstruccion.Location = new Point(40, 122);
            panelPrincipal.Controls.Add(labelInstruccion);

            // ===== ÚNICA TABLA: productos de la venta =====
            dgvProductos = new DataGridView();
            dgvProductos.BackColor = Color.FromArgb(70, 130, 220);
            dgvProductos.ForeColor = Color.White;
            dgvProductos.Size = new Size(1200, 340);
            dgvProductos.Location = new Point(40, 150);
            dgvProductos.Font = new Font("Arial", 10);
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.CellSelect;
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvProductos.GridColor = Color.FromArgb(50, 110, 190);
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.RowTemplate.Height = 30;

            dgvProductos.Columns.Add("Cliente", "Cliente");
            dgvProductos.Columns.Add("Producto", "Producto");
            dgvProductos.Columns.Add("CompradoKg", "Comprado (kg)");
            dgvProductos.Columns.Add("YaDevueltoKg", "Ya Devuelto (kg)");
            dgvProductos.Columns.Add("PendienteKg", "Pendiente (kg)");
            dgvProductos.Columns.Add("Precio", "Precio/kg");
            dgvProductos.Columns.Add("DevolucionKg", "Devolver Ahora (kg)");

            // Solo "Devolver Ahora" (índice 6) es editable; el total se recalcula al escribir
            for (int i = 0; i < dgvProductos.Columns.Count; i++) dgvProductos.Columns[i].ReadOnly = true;
            dgvProductos.Columns[6].ReadOnly = false;
            dgvProductos.Columns[6].DefaultCellStyle.BackColor = Color.FromArgb(90, 160, 240);
            dgvProductos.CellEndEdit += (sender, e) => CalcularTotal();

            panelPrincipal.Controls.Add(dgvProductos);

            // Total a devolver (suma de lo escrito en "Devolver Ahora")
            labelTotalDevolver = new Label();
            labelTotalDevolver.Text = "TOTAL A DEVOLVER: $0.00";
            labelTotalDevolver.ForeColor = Color.FromArgb(255, 200, 100);
            labelTotalDevolver.Font = new Font("Arial", 15, FontStyle.Bold);
            labelTotalDevolver.Location = new Point(40, 500);
            labelTotalDevolver.AutoSize = true;
            panelPrincipal.Controls.Add(labelTotalDevolver);

            // Acumulado ya devuelto de esta venta (al final, junto al total a devolver).
            labelYaDevuelto = new Label();
            labelYaDevuelto.Text = "Ya devuelto de esta venta: $0.00";
            labelYaDevuelto.ForeColor = Color.FromArgb(255, 170, 170);
            labelYaDevuelto.Font = new Font("Arial", 12, FontStyle.Bold);
            labelYaDevuelto.Location = new Point(430, 505);
            labelYaDevuelto.AutoSize = true;
            panelPrincipal.Controls.Add(labelYaDevuelto);

            // Motivo
            Label labelMotivo = new Label();
            labelMotivo.Text = "Motivo:";
            labelMotivo.ForeColor = Color.White;
            labelMotivo.Font = new Font("Arial", 11, FontStyle.Bold);
            labelMotivo.Location = new Point(40, 540);
            labelMotivo.AutoSize = true;
            panelPrincipal.Controls.Add(labelMotivo);

            cmbMotivo = new ComboBox();
            cmbMotivo.BackColor = Color.FromArgb(70, 130, 220);
            cmbMotivo.ForeColor = Color.White;
            cmbMotivo.Font = new Font("Arial", 11);
            cmbMotivo.Size = new Size(320, 32);
            cmbMotivo.Location = new Point(130, 537);
            cmbMotivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMotivo.Items.AddRange(new[] { "Fruta Podrida", "Daño Físico", "Cliente Insatisfecho", "Otro" });
            cmbMotivo.SelectedIndex = 0;
            panelPrincipal.Controls.Add(cmbMotivo);

            // Checkbox: marca la devolución como DESPERDICIO (no regresa a stock; suma a "Desperdicio").
            chkDesperdicio = new CheckBox();
            chkDesperdicio.Text = "Es desperdicio (no regresa a stock; suma a Desperdicio)";
            chkDesperdicio.ForeColor = Color.White;
            chkDesperdicio.Font = new Font("Arial", 10, FontStyle.Bold);
            chkDesperdicio.AutoSize = true;
            chkDesperdicio.Location = new Point(470, 543);
            panelPrincipal.Controls.Add(chkDesperdicio);

            // ===== Botones: PROCESAR al lado de VOLVER =====
            Button btnProcesar = new Button();
            btnProcesar.Text = "PROCESAR REEMBOLSO";
            btnProcesar.BackColor = Color.FromArgb(50, 150, 255);
            btnProcesar.ForeColor = Color.White;
            btnProcesar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnProcesar.Size = new Size(300, 55);
            btnProcesar.Location = new Point(40, 585);
            btnProcesar.FlatStyle = FlatStyle.Flat;
            btnProcesar.FlatAppearance.BorderSize = 0;
            btnProcesar.Cursor = Cursors.Hand;
            btnProcesar.Click += (sender, e) => ProcesarDevolucion();
            AgregarEfecto3D(btnProcesar);
            panelPrincipal.Controls.Add(btnProcesar);

            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVolver.Size = new Size(220, 55);
            btnVolver.Location = new Point(360, 585);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) =>
                Shell.Instancia.Navegar(modoCredito ? (Form)new Form_ListaAbonos() : new Form_VerVentas());
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Botón TICKET (verde): reimprime el ticket original de esta venta.
            // Alineado al extremo derecho (al final de la tabla).
            Button btnTicket = new Button();
            btnTicket.Text = "TICKET";
            btnTicket.BackColor = Color.FromArgb(60, 180, 90);
            btnTicket.ForeColor = Color.White;
            btnTicket.Font = new Font("Arial", 12, FontStyle.Bold);
            btnTicket.Size = new Size(220, 55);
            btnTicket.Location = new Point(1020, 585);
            btnTicket.FlatStyle = FlatStyle.Flat;
            btnTicket.FlatAppearance.BorderSize = 0;
            btnTicket.Cursor = Cursors.Hand;
            btnTicket.Click += (sender, e) =>
            {
                if (ventaIdSeleccionada > 0)
                    TicketOriginal.Reimprimir(ventaIdSeleccionada);
            };
            AgregarEfecto3D(btnTicket);
            panelPrincipal.Controls.Add(btnTicket);

            // Botón de ayuda "?" (arriba a la derecha)
            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Reembolsos",
                "REEMBOLSOS - ¿Cómo funciona?\r\n\r\n" +
                "Muestra los productos de la venta seleccionada.\r\n\r\n" +
                "DEVOLVER AHORA: escribe los kilos a devolver de cada producto.\r\n" +
                "PROCESAR REEMBOLSO: registra la devolución.\r\n" +
                "   - En efectivo: se devuelve el dinero.\r\n" +
                "   - En crédito/abono: se reduce la deuda.\r\n" +
                "MOTIVO: razón de la devolución (fruta podrida, daño, etc.).\r\n" +
                "TICKET: reimprime el ticket original de la venta.\r\n" +
                "VOLVER: regresa a la pantalla anterior.\r\n\r\n" +
                "La mercancía devuelta regresa al inventario. " +
                "Se puede devolver en partes (parcial) o todo.");

            // Atajos: F1 tabla de productos, F2 Motivo, F9 Procesar reembolso
            Atajos.Configurar(this, new Control[] { dgvProductos, cmbMotivo }, btnProcesar);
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

        private void CargarProductosDeVenta(long ventaId)
        {
            try
            {
                ventaIdSeleccionada = ventaId;

                // Datos de la venta original
                var v = BaseDatos.Consultar(
                    "SELECT Folio, Cliente, Fecha, Total FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaIdSeleccionada } });
                if (v.Rows.Count == 0) return;

                folioSeleccionado = v.Rows[0]["Folio"].ToString();
                clienteSeleccionado = v.Rows[0]["Cliente"].ToString();
                fechaVentaSeleccionada = v.Rows[0]["Fecha"].ToString();
                totalVentaSeleccionada = BaseDatos.ADecimal(v.Rows[0]["Total"].ToString());

                labelInfo.Text = $"Venta: {folioSeleccionado}    Cliente: {clienteSeleccionado}    Fecha: {fechaVentaSeleccionada}";

                // Total ya devuelto de la venta (suma de reembolsos)
                decimal totalDevueltoVenta = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT COALESCE(SUM(MontoReembolsado),0) FROM Reembolsos WHERE VentaId = @id;",
                    new Dictionary<string, object> { { "@id", ventaIdSeleccionada } }));
                decimal pendienteVenta = totalVentaSeleccionada - totalDevueltoVenta;

                string estado = (totalVentaSeleccionada > 0 && totalDevueltoVenta >= totalVentaSeleccionada) ? "Total"
                              : (totalDevueltoVenta > 0 ? "Parcial" : "Sin devolver");
                labelEstadoDevolucion.Text = $"Estado: {estado}  |  Devuelto: ${totalDevueltoVenta:F2}  |  Pendiente: ${pendienteVenta:F2}";

                // Mismo dato repetido al final de la tabla, para verlo junto al total a devolver.
                if (labelYaDevuelto != null)
                    labelYaDevuelto.Text = $"Ya devuelto de esta venta: ${totalDevueltoVenta:F2}   (de ${totalVentaSeleccionada:F2})";

                // Detalle: líneas de la venta con lo ya devuelto por línea
                detalleVenta = BaseDatos.Consultar(
                    @"SELECT d.Id AS DetalleId, d.Descripcion, d.PesoBruto, d.TaraTotal, d.PesoNeto, d.PrecioxKg, d.Subtotal,
                             COALESCE((SELECT SUM(rd.CantidadDevuelta) FROM ReembolsoDetalle rd WHERE rd.VentaDetalleId = d.Id), 0) AS YaDevuelto
                      FROM VentaDetalle d
                      WHERE d.VentaId = @id;",
                    new Dictionary<string, object> { { "@id", ventaIdSeleccionada } });

                dgvProductos.Rows.Clear();
                foreach (DataRow prod in detalleVenta.Rows)
                {
                    decimal comprado = BaseDatos.ADecimal(prod["PesoNeto"].ToString());
                    decimal yaDevuelto = BaseDatos.ADecimal(prod["YaDevuelto"].ToString());
                    decimal pendienteKg = comprado - yaDevuelto;
                    decimal precio = BaseDatos.ADecimal(prod["PrecioxKg"].ToString());

                    int filaIndex = dgvProductos.Rows.Add(
                        clienteSeleccionado,
                        prod["Descripcion"].ToString(),
                        $"{comprado:F2}",
                        $"{yaDevuelto:F2}",
                        $"{pendienteKg:F2}",
                        $"${precio:F2}",
                        "0"
                    );

                    // Guardar el Id de la línea de venta para enlazar el reembolso
                    dgvProductos.Rows[filaIndex].Tag = Convert.ToInt64(prod["DetalleId"]);

                    // Si no hay pendiente, deshabilitar la fila
                    if (pendienteKg <= 0)
                    {
                        dgvProductos.Rows[filaIndex].DefaultCellStyle.BackColor = Color.FromArgb(80, 80, 80);
                        dgvProductos.Rows[filaIndex].DefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
                        dgvProductos.Rows[filaIndex].Cells[6].ReadOnly = true;
                    }
                }

                ventaSeleccionada = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Recorre la tabla y suma lo escrito en "Devolver Ahora" de cada producto
        private void CalcularTotal()
        {
            totalDevuelto = 0;
            devolucionesPorProducto.Clear();

            try
            {
                for (int i = 0; i < dgvProductos.Rows.Count; i++)
                {
                    string cantidadStr = (dgvProductos.Rows[i].Cells[6].Value?.ToString() ?? "0").Trim();

                    if (decimal.TryParse(cantidadStr, out decimal cantidad) && cantidad > 0)
                    {
                        decimal pendiente = BaseDatos.ADecimal(dgvProductos.Rows[i].Cells[4].Value.ToString());

                        if (cantidad > pendiente)
                        {
                            MessageBox.Show($"No puede devolver {cantidad}kg de {dgvProductos.Rows[i].Cells[1].Value}. Solo hay {pendiente}kg pendientes.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dgvProductos.Rows[i].Cells[6].Value = "0";
                            return;
                        }

                        decimal precioUnitario = BaseDatos.ADecimal(dgvProductos.Rows[i].Cells[5].Value.ToString().Replace("$", ""));
                        decimal montoDevolucion = cantidad * precioUnitario;
                        totalDevuelto += montoDevolucion;

                        devolucionesPorProducto.Add(new
                        {
                            ventaDetalleId = Convert.ToInt64(dgvProductos.Rows[i].Tag),
                            producto = dgvProductos.Rows[i].Cells[1].Value.ToString(),
                            cantidadDevolucion = cantidad,
                            precioUnitario = precioUnitario,
                            montoDevolucion = montoDevolucion
                        });
                    }
                }

                labelTotalDevolver.Text = $"TOTAL A DEVOLVER: ${totalDevuelto:F2}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Procesa de una sola vez todos los productos con cantidad a devolver
        private void ProcesarDevolucion()
        {
            if (!ventaSeleccionada) return;

            // IMPORTANTE: confirmar la celda que se está editando (si el usuario tecleó los kg
            // y dio clic en PROCESAR sin salir de la celda, el valor aún no estaba guardado).
            try { dgvProductos.EndEdit(); } catch { }

            CalcularTotal();

            if (devolucionesPorProducto.Count == 0)
            {
                MessageBox.Show("Escribe los kilos a devolver en la columna \"Devolver Ahora\" de al menos un producto.",
                    "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // En crédito la devolución SÍ puede superar la deuda pendiente (p. ej. si el
            // cliente ya había dejado un adelanto): primero se salda la deuda y el
            // excedente se le regresa EN EFECTIVO (era dinero que ya había pagado).
            if (modoCredito)
            {
                decimal pendienteDeuda = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT Pendiente FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaIdSeleccionada } }));
                deudaAntes = pendienteDeuda; // para el ticket (resta de la deuda)
                efectivoDevueltoCredito = Math.Max(0, totalDevuelto - pendienteDeuda);

                if (efectivoDevueltoCredito > 0)
                {
                    DialogResult conf = MessageBox.Show(
                        $"El valor a devolver (${totalDevuelto:F2}) supera la deuda pendiente (${pendienteDeuda:F2}).\n\n" +
                        $"La deuda queda SALDADA y además debes regresar ${efectivoDevueltoCredito:F2} EN EFECTIVO\n" +
                        "al cliente (es la parte que ya había adelantado).\n\n¿Continuar?",
                        "Devolver también el adelanto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (conf != DialogResult.Yes) return;
                }
            }

            motivoDevolucion = cmbMotivo.SelectedItem.ToString();

            // Se da por hecho que la mercancía devuelta siempre regresa al inventario
            bool agregarAlInventario = true;
            bool esDesperdicio = chkDesperdicio != null && chkDesperdicio.Checked;

            try
            {
                RegistrarDevolucion(agregarAlInventario, esDesperdicio);

                // En crédito: deuda nueva tras reducirla (para el ticket; nunca negativa,
                // el excedente ya quedó en efectivoDevueltoCredito)
                deudaDespues = Math.Max(0, deudaAntes - totalDevuelto);

                // Aviso grande en pantalla del DINERO A ENTREGAR al cliente
                if (modoCredito)
                {
                    string msg = $"DEVOLUCIÓN:  ${totalDevuelto:F2}\n" +
                                 $"DEUDA ANTES: ${deudaAntes:F2}\n" +
                                 $"DEUDA NUEVA: ${deudaDespues:F2}\n\n" +
                                 (efectivoDevueltoCredito > 0
                                    ? $"EFECTIVO A ENTREGAR AL CLIENTE:  ${efectivoDevueltoCredito:F2}"
                                    : "No se entrega efectivo (todo se aplicó a la deuda).");
                    MessageBox.Show(msg, "Devolución", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        $"EFECTIVO A DEVOLVER AL CLIENTE:  ${totalDevuelto:F2}",
                        "Devolución", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                // Única pregunta: Sí = imprime; No = guarda el ticket como PDF en Documentos\Tickets
                DialogResult resultadoTicket = MessageBox.Show(
                    "¿Desea imprimir el ticket de devolución?",
                    "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                string avisoTk = Impresion.EmitirTicket(printDocument, resultadoTicket == DialogResult.Yes, Impresion.CarpetaTickets(), "reembolsoT");
                if (avisoTk != null)
                    MessageBox.Show(avisoTk, "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recargar la misma venta para reflejar lo ya devuelto (permite seguir con parciales)
                totalDevuelto = 0;
                devolucionesPorProducto.Clear();
                labelTotalDevolver.Text = "TOTAL A DEVOLVER: $0.00";
                if (chkDesperdicio != null) chkDesperdicio.Checked = false;
                CargarProductosDeVenta(ventaIdSeleccionada);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al procesar devolución: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarDevolucion(bool agregarAlInventario, bool esDesperdicio)
        {
            using var conexion = BaseDatos.ObtenerConexion();
            using var transaccion = conexion.BeginTransaction();

            // Número de reembolso para esta venta (1, 2, 3, ...)
            long numeroReembolso;
            using (var cmd = conexion.CreateCommand())
            {
                cmd.Transaction = transaccion;
                cmd.CommandText = "SELECT COUNT(*) FROM Reembolsos WHERE VentaId = @id;";
                cmd.Parameters.AddWithValue("@id", ventaIdSeleccionada);
                numeroReembolso = (long)cmd.ExecuteScalar() + 1;
            }

            // Insertar el reembolso (encabezado) y obtener su Id
            long reembolsoId;
            using (var cmd = conexion.CreateCommand())
            {
                cmd.Transaction = transaccion;
                cmd.CommandText =
                    @"INSERT INTO Reembolsos (VentaId, NumeroReembolso, Fecha, Motivo, MontoReembolsado, AgregarInventario)
                      VALUES (@ventaId, @num, @fecha, @motivo, @monto, @agregar);
                      SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@ventaId", ventaIdSeleccionada);
                cmd.Parameters.AddWithValue("@num", numeroReembolso);
                cmd.Parameters.AddWithValue("@fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.Parameters.AddWithValue("@motivo", motivoDevolucion);
                cmd.Parameters.AddWithValue("@monto", totalDevuelto);
                cmd.Parameters.AddWithValue("@agregar", agregarAlInventario ? 1 : 0);
                reembolsoId = (long)cmd.ExecuteScalar();
            }

            // Insertar el detalle del reembolso y, si aplica, reponer el inventario
            foreach (var dev in devolucionesPorProducto)
            {
                using (var cmd = conexion.CreateCommand())
                {
                    cmd.Transaction = transaccion;
                    cmd.CommandText =
                        @"INSERT INTO ReembolsoDetalle (ReembolsoId, VentaDetalleId, Descripcion, CantidadDevuelta, Monto)
                          VALUES (@reembolsoId, @detalleId, @desc, @cant, @monto);";
                    cmd.Parameters.AddWithValue("@reembolsoId", reembolsoId);
                    cmd.Parameters.AddWithValue("@detalleId", (long)dev.ventaDetalleId);
                    cmd.Parameters.AddWithValue("@desc", (string)dev.producto);
                    cmd.Parameters.AddWithValue("@cant", (decimal)dev.cantidadDevolucion);
                    cmd.Parameters.AddWithValue("@monto", (decimal)dev.montoDevolucion);
                    cmd.ExecuteNonQuery();
                }

                if (agregarAlInventario)
                {
                    // Leer el tipo y kg de la línea original para bajar ese tipo en proporción.
                    long prodId = 0;
                    decimal lneto = 0, lTipoKg = 0;
                    string lTipo = "";
                    using (var cmdSel = conexion.CreateCommand())
                    {
                        cmdSel.Transaction = transaccion;
                        cmdSel.CommandText =
                            "SELECT ProductoId, PesoNeto, IFNULL(TipoVendido,'') AS TipoVendido, IFNULL(TipoKg,0) AS TipoKg FROM VentaDetalle WHERE Id = @detalleId;";
                        cmdSel.Parameters.AddWithValue("@detalleId", (long)dev.ventaDetalleId);
                        using var r = cmdSel.ExecuteReader();
                        if (r.Read())
                        {
                            prodId = r.IsDBNull(0) ? 0 : Convert.ToInt64(r.GetValue(0));
                            lneto = Convert.ToDecimal(r.GetValue(1));
                            lTipo = r.GetValue(2).ToString();
                            lTipoKg = Convert.ToDecimal(r.GetValue(3));
                        }
                    }

                    decimal cant = (decimal)dev.cantidadDevolucion;
                    decimal frac = lneto > 0 ? cant / lneto : 0; // proporción devuelta de la línea
                    // La venta bajó el general por el BRUTO efectivo (guardado en TipoKg). Se restaura en proporción.
                    decimal devInv = lTipoKg > 0 ? lTipoKg * frac : cant;

                    if (esDesperdicio)
                    {
                        // Devuelto como DESPERDICIO: NO regresa al general; se acumula en "Desperdicio" (merma).
                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText =
                                @"INSERT INTO ProductoTipos (ProductoId, Tipo, Kg) VALUES (@prodId, 'Desperdicio', @kg)
                                  ON CONFLICT(ProductoId, Tipo) DO UPDATE SET Kg = Kg + @kg;";
                            cmd.Parameters.AddWithValue("@prodId", prodId);
                            cmd.Parameters.AddWithValue("@kg", devInv);
                            cmd.ExecuteNonQuery();
                        }
                        // Bitácora de desperdicio (para el Corte de Caja por periodo).
                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText =
                                @"INSERT INTO Desperdicios (ProductoId, Descripcion, Kg, Origen, Fecha)
                                  VALUES (@prodId, (SELECT Descripcion FROM Productos WHERE Id = @prodId), @kg, 'Reembolso', datetime('now','localtime'));";
                            cmd.Parameters.AddWithValue("@prodId", prodId);
                            cmd.Parameters.AddWithValue("@kg", devInv);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        // Devolución normal: el general sube por lo devuelto.
                        using (var cmd = conexion.CreateCommand())
                        {
                            cmd.Transaction = transaccion;
                            cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad + @cant WHERE Id = @prodId;";
                            cmd.Parameters.AddWithValue("@cant", devInv);
                            cmd.Parameters.AddWithValue("@prodId", prodId);
                            cmd.ExecuteNonQuery();
                        }
                        // Y el TIPO acumulado (incluida Primera) baja en su proporción (inverso a la venta).
                        if (!string.IsNullOrWhiteSpace(lTipo))
                        {
                            using (var cmd = conexion.CreateCommand())
                            {
                                cmd.Transaction = transaccion;
                                cmd.CommandText = "UPDATE ProductoTipos SET Kg = MAX(0, Kg - @r) WHERE ProductoId = @prodId AND LOWER(Tipo) = LOWER(@t);";
                                cmd.Parameters.AddWithValue("@r", devInv);
                                cmd.Parameters.AddWithValue("@prodId", prodId);
                                cmd.Parameters.AddWithValue("@t", lTipo);
                                cmd.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }

            // En modo crédito, la devolución primero reduce (salda) la deuda pendiente.
            // Si lo devuelto supera la deuda —el cliente ya había adelantado dinero—,
            // el excedente se le regresa en efectivo: baja también lo Pagado.
            if (modoCredito)
            {
                decimal reduceDeuda = Math.Min(totalDevuelto, deudaAntes);
                decimal regresaEfectivo = totalDevuelto - reduceDeuda;
                using (var cmd = conexion.CreateCommand())
                {
                    cmd.Transaction = transaccion;
                    cmd.CommandText = @"UPDATE Ventas SET
                                            Pendiente = ROUND(MAX(0, Pendiente - @deuda), 2),
                                            Pagado    = ROUND(MAX(0, Pagado - @efec), 2)
                                        WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@deuda", reduceDeuda);
                    cmd.Parameters.AddWithValue("@efec", regresaEfectivo);
                    cmd.Parameters.AddWithValue("@id", ventaIdSeleccionada);
                    cmd.ExecuteNonQuery();
                }

                // Dejar rastro en el historial de pagos del efectivo regresado (monto negativo),
                // así el ticket de "estado de pagos" siempre cuadra con lo realmente pagado.
                if (regresaEfectivo > 0)
                {
                    using (var cmdPg = conexion.CreateCommand())
                    {
                        cmdPg.Transaction = transaccion;
                        cmdPg.CommandText = @"INSERT INTO Pagos (VentaId, Monto, Fecha, SaldoPendiente, FormaPago)
                                              VALUES (@vid, @monto, @fecha, 0, 'Devolución');";
                        cmdPg.Parameters.AddWithValue("@vid", ventaIdSeleccionada);
                        cmdPg.Parameters.AddWithValue("@monto", -regresaEfectivo);
                        cmdPg.Parameters.AddWithValue("@fecha", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmdPg.ExecuteNonQuery();
                    }
                }
            }

            transaccion.Commit();
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                // Fuentes más grandes (números incluidos)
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

                string titulo = "RECIBO DE DEVOLUCIÓN";
                float anchoTitulo = e.Graphics.MeasureString(titulo, fontTitulo).Width;
                e.Graphics.DrawString(titulo, fontTitulo, brushNegro, margenIzquierdo + (anchoTicket - anchoTitulo) / 2, yPos);
                yPos += 28;

                e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 26;

                // ===== INFORMACIÓN GENERAL =====
                e.Graphics.DrawString($"Folio: {folioSeleccionado}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"Cliente: {clienteSeleccionado}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"Venta: {fechaVentaSeleccionada}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"Devolución: {DateTime.Now:yyyy-MM-dd HH:mm}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 28;

                // Solo se muestran los productos que SÍ se devolvieron
                var idsDevueltos = new HashSet<long>();
                foreach (var dev in devolucionesPorProducto) idsDevueltos.Add((long)dev.ventaDetalleId);

                // ===== COMPRA ORIGINAL (solo productos devueltos, con separación si son 2+) =====
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString("COMPRA ORIGINAL:", fontTitulo, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;

                bool primeroCompra = true;
                if (detalleVenta != null)
                {
                    foreach (DataRow prod in detalleVenta.Rows)
                    {
                        long detalleId = Convert.ToInt64(prod["DetalleId"]);
                        if (!idsDevueltos.Contains(detalleId)) continue; // no mostrar lo que NO se devuelve

                        // Separación entre productos (cuando hay 2 o más)
                        if (!primeroCompra)
                        {
                            e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                            yPos += 24;
                        }
                        primeroCompra = false;

                        decimal pesoBruto = BaseDatos.ADecimal(prod["PesoBruto"].ToString());
                        decimal tara = BaseDatos.ADecimal(prod["TaraTotal"].ToString());
                        decimal pesoNeto = BaseDatos.ADecimal(prod["PesoNeto"].ToString());
                        decimal precio = BaseDatos.ADecimal(prod["PrecioxKg"].ToString());
                        decimal subtotal = BaseDatos.ADecimal(prod["Subtotal"].ToString());

                        e.Graphics.DrawString($"PRODUCTO  {prod["Descripcion"]}", fontNormal, brushNegro, margenIzquierdo, yPos);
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

                // ===== TOTAL ORIGINAL: solo en efectivo, debajo de los productos =====
                // (en crédito la referencia es la DEUDA, que va en la resta del final)
                if (!modoCredito)
                {
                    e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 26;
                    e.Graphics.DrawString($"{"TOTAL ORIGINAL:".PadRight(16)}${totalVentaSeleccionada:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                    yPos += 28;
                }

                // ===== DEVOLUCIÓN (lo que se devuelve ahora, con separación si son 2+) =====
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString("DEVOLUCIÓN:", fontTitulo, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
                e.Graphics.DrawString($"Motivo: {motivoDevolucion}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;

                bool primeroDev = true;
                foreach (var dev in devolucionesPorProducto)
                {
                    // Separación entre productos (cuando hay 2 o más)
                    if (!primeroDev)
                    {
                        e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                        yPos += 24;
                    }
                    primeroDev = false;

                    e.Graphics.DrawString($"{dev.producto}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString($"Devuelto: {dev.cantidadDevolucion:F2} kg", fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 23;
                    e.Graphics.DrawString($"Monto:    ${dev.montoDevolucion:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 26;
                }

                // ===== AL FINAL =====
                e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 26;

                if (modoCredito)
                {
                    // Crédito/Abono: se especifica el abono inicial, la deuda que quedaba y cómo baja al devolver.
                    //   TOTAL VENTA - ABONO INICIAL = DEUDA ANTERIOR
                    //   DEUDA ANTERIOR - DEVUELTO   = DEUDA A PAGAR
                    decimal abonoInicial = totalVentaSeleccionada - deudaAntes;

                    e.Graphics.DrawString($"{"TOTAL VENTA:".PadRight(16)}${totalVentaSeleccionada:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString($"{"ABONO INICIAL:".PadRight(16)}${abonoInicial:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString($"{"DEUDA ANTERIOR:".PadRight(16)}${deudaAntes:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 24;
                    e.Graphics.DrawString($"{"DEVUELTO:".PadRight(16)}${totalDevuelto:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                    yPos += 26;
                    e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                    yPos += 26;
                    e.Graphics.DrawString($"{"DEUDA A PAGAR:".PadRight(16)}${deudaDespues:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                    yPos += 28;

                    // Si lo devuelto superó la deuda, se regresa en efectivo el adelanto del cliente
                    if (efectivoDevueltoCredito > 0)
                    {
                        e.Graphics.DrawString($"{"EFECTIVO DEVUELTO:".PadRight(18)}${efectivoDevueltoCredito:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                        yPos += 24;
                        e.Graphics.DrawString("(adelanto regresado al cliente)", fontPequena, brushNegro, margenIzquierdo, yPos);
                        yPos += 24;
                    }
                }
                else
                {
                    // Efectivo: el total a devolver como SUMA de lo devuelto (no una resta)
                    if (devolucionesPorProducto.Count > 1)
                    {
                        string sumandos = "";
                        foreach (var d in devolucionesPorProducto)
                            sumandos += (sumandos.Length > 0 ? " + " : "") + string.Format("${0:F2}", (decimal)d.montoDevolucion);
                        e.Graphics.DrawString($"SE DEVUELVE: {sumandos}", fontNormal, brushNegro, margenIzquierdo, yPos);
                        yPos += 24;
                    }

                    e.Graphics.DrawString($"{"TOTAL A DEVOLVER:".PadRight(18)}${totalDevuelto:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                    yPos += 28;
                }

                e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 26;

                string gracias = "GRACIAS POR SU PREFERENCIA";
                float anchoGracias = e.Graphics.MeasureString(gracias, fontNormal).Width;
                e.Graphics.DrawString(gracias, fontNormal, brushNegro, margenIzquierdo + (anchoTicket - anchoGracias) / 2, yPos);

                e.HasMorePages = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
