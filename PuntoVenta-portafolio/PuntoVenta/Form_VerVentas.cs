using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_VerVentas : Form
    {
        // Totales de lo que se está mostrando en la tabla (se recalcula en cada búsqueda).
        private Label lblTotalMostrado;

        public Form_VerVentas()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarVentas();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Ver Ventas";
            this.Size = new Size(1400, 800);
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
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "VER VENTAS";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(550, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(300, 4);
            lineaDecoración.Location = new Point(550, 60);
            panelPrincipal.Controls.Add(lineaDecoración);

            // ===== PANEL DE FILTROS =====
            Panel panelFiltros = new Panel();
            panelFiltros.BackColor = Color.FromArgb(30, 100, 200);
            panelFiltros.Size = new Size(1220, 80);
            panelFiltros.Location = new Point(30, 90);
            panelPrincipal.Controls.Add(panelFiltros);

            // Label Buscar Cliente/Folio
            Label labelBuscar = new Label();
            labelBuscar.Text = "Cliente o Folio:";
            labelBuscar.ForeColor = Color.White;
            labelBuscar.Location = new Point(30, 15);
            labelBuscar.Font = new Font("Arial", 10);
            labelBuscar.AutoSize = true;
            panelFiltros.Controls.Add(labelBuscar);

            // TextBox Buscar
            TextBox txtBuscar = new TextBox();
            txtBuscar.Name = "txtBuscar";
            txtBuscar.BackColor = Color.FromArgb(70, 130, 220);
            txtBuscar.ForeColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Size = new Size(250, 36);
            txtBuscar.Location = new Point(30, 40);
            txtBuscar.Font = new Font("Arial", 11);
            panelFiltros.Controls.Add(txtBuscar);

            // Label Desde
            Label labelDesde = new Label();
            labelDesde.Text = "Desde:";
            labelDesde.ForeColor = Color.White;
            labelDesde.Location = new Point(330, 15);
            labelDesde.Font = new Font("Arial", 10);
            labelDesde.AutoSize = true;
            panelFiltros.Controls.Add(labelDesde);

            // DateTimePicker Desde
            DateTimePicker dtpDesde = new DateTimePicker();
            dtpDesde.Name = "dtpDesde";
            dtpDesde.BackColor = Color.FromArgb(70, 130, 220);
            dtpDesde.ForeColor = Color.White;
            dtpDesde.Size = new Size(200, 36);
            dtpDesde.Location = new Point(330, 40);
            dtpDesde.Font = new Font("Arial", 11);
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpDesde.Format = DateTimePickerFormat.Short;
            panelFiltros.Controls.Add(dtpDesde);

            // Label Hasta
            Label labelHasta = new Label();
            labelHasta.Text = "Hasta:";
            labelHasta.ForeColor = Color.White;
            labelHasta.Location = new Point(570, 15);
            labelHasta.Font = new Font("Arial", 10);
            labelHasta.AutoSize = true;
            panelFiltros.Controls.Add(labelHasta);

            // DateTimePicker Hasta
            DateTimePicker dtpHasta = new DateTimePicker();
            dtpHasta.Name = "dtpHasta";
            dtpHasta.BackColor = Color.FromArgb(70, 130, 220);
            dtpHasta.ForeColor = Color.White;
            dtpHasta.Size = new Size(200, 36);
            dtpHasta.Location = new Point(570, 40);
            dtpHasta.Font = new Font("Arial", 11);
            dtpHasta.Value = DateTime.Now;
            dtpHasta.Format = DateTimePickerFormat.Short;
            panelFiltros.Controls.Add(dtpHasta);

            // Botón Buscar (azul)
            Button btnBuscar = new Button();
            btnBuscar.Text = "BUSCAR";
            btnBuscar.BackColor = Color.FromArgb(50, 150, 255);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnBuscar.Size = new Size(120, 36);
            btnBuscar.Location = new Point(820, 40);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.Click += (sender, e) => BuscarVentas(txtBuscar, dtpDesde, dtpHasta);
            AgregarEfecto3DPequeño(btnBuscar);
            panelFiltros.Controls.Add(btnBuscar);

            // Filtra en vivo conforme se escribe (además del botón BUSCAR).
            txtBuscar.TextChanged += (sender, e) => BuscarVentas(txtBuscar, dtpDesde, dtpHasta);
            txtBuscar.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true; e.SuppressKeyPress = true;
                    BuscarVentas(txtBuscar, dtpDesde, dtpHasta);
                }
            };

            // Botón Limpiar (gris)
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(150, 150, 150);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnLimpiar.Size = new Size(120, 36);
            btnLimpiar.Location = new Point(990, 40);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) =>
            {
                txtBuscar.Clear();
                dtpDesde.Value = DateTime.Now.AddMonths(-1);
                dtpHasta.Value = DateTime.Now;
                CargarVentas();
            };
            AgregarEfecto3DPequeño(btnLimpiar);
            panelFiltros.Controls.Add(btnLimpiar);

            // DataGridView Ventas
            DataGridView dgvVentas = new DataGridView();
            dgvVentas.Name = "dgvVentas";
            dgvVentas.BackColor = Color.FromArgb(70, 130, 220);
            dgvVentas.ForeColor = Color.White;
            dgvVentas.Size = new Size(1220, 360);
            dgvVentas.Location = new Point(30, 190);
            dgvVentas.Font = new Font("Arial", 10);
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvVentas.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvVentas.DefaultCellStyle.ForeColor = Color.White;
            dgvVentas.GridColor = Color.FromArgb(50, 110, 190);
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.RowTemplate.Height = 25;
            dgvVentas.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvVentas.Columns.Add("Folio", "Folio");
            dgvVentas.Columns.Add("Cliente", "Cliente");
            dgvVentas.Columns.Add("Fecha", "Fecha");
            dgvVentas.Columns.Add("Producto", "Producto");
            dgvVentas.Columns.Add("Total", "Total");
            dgvVentas.Columns.Add("Pagado", "Pagado");
            dgvVentas.Columns.Add("Pendiente", "Pendiente");
            dgvVentas.Columns.Add("FormaPago", "Forma Pago");
            dgvVentas.Columns.Add("Estado", "Estado");
            dgvVentas.Columns.Add("Reembolso", "");  // botón por venta EN EFECTIVO para reembolsar esa venta
            dgvVentas.Columns.Add("Ticket", "");   // botón por venta para reimprimir/guardar el ticket
            // Sin ordenamiento para no romper el agrupado por venta
            foreach (DataGridViewColumn c in dgvVentas.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Doble clic en una venta = ver el detalle de sus productos
            dgvVentas.CellDoubleClick += DgvVentas_CellDoubleClick;
            // Clic en la columna Ticket = reimprimir/guardar el ticket de esa venta
            dgvVentas.CellClick += DgvVentas_CellClick;

            panelPrincipal.Controls.Add(dgvVentas);

            // (El botón "TOTAL DE INGRESOS" se movió a "CORTE DE CAJA" en el menú de admin.)

            // Total de las ventas mostradas (debajo de la tabla).
            lblTotalMostrado = new Label
            {
                Text = "TOTAL MOSTRADO: $0.00",
                ForeColor = Color.FromArgb(255, 215, 110),
                Font = new Font("Arial", 15, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 556)
            };
            panelPrincipal.Controls.Add(lblTotalMostrado);

            // Botón Abonos/Crédito (azul): muestra las ventas de crédito/abono y sus reembolsos.
            // (El reembolso de EFECTIVO se hace por fila, o desde el botón REEMBOLSO del menú.)
            Button btnAbonosCredito = new Button();
            btnAbonosCredito.Text = "ABONOS/CRÉDITO";
            btnAbonosCredito.BackColor = Color.FromArgb(50, 150, 255);
            btnAbonosCredito.ForeColor = Color.White;
            btnAbonosCredito.Font = new Font("Arial", 11, FontStyle.Bold);
            btnAbonosCredito.Size = new Size(220, 45);
            btnAbonosCredito.Location = new Point(360, 580);
            btnAbonosCredito.FlatStyle = FlatStyle.Flat;
            btnAbonosCredito.FlatAppearance.BorderSize = 0;
            btnAbonosCredito.Cursor = Cursors.Hand;
            btnAbonosCredito.Click += (sender, e) => Shell.Instancia.Navegar(new Form_ListaAbonos());
            AgregarEfecto3D(btnAbonosCredito);
            panelPrincipal.Controls.Add(btnAbonosCredito);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 11, FontStyle.Bold);
            btnVolver.Size = new Size(150, 45);
            btnVolver.Location = new Point(720, 580);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Botón de ayuda "?" (arriba a la derecha)
            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Ver Ventas",
                "VER VENTAS - ¿Cómo funciona?\r\n\r\n" +
                "Muestra SOLO las ventas en EFECTIVO. Cada producto aparece en su propia fila, " +
                "agrupado por venta (mismo folio).\r\n\r\n" +
                "BUSCAR: filtra por cliente o folio, y por rango de fechas.\r\n" +
                "DOBLE CLIC en una venta: muestra el detalle de sus productos.\r\n\r\n" +
                "REEMBOLSO (columna roja): devuelve esa venta en efectivo. " +
                "También está el botón REEMBOLSO en el menú principal.\r\n" +
                "ABONOS/CRÉDITO: muestra las ventas de crédito/abono (pagar o reembolsar esas).\r\n" +
                "TICKET (columna): reimprime o guarda el ticket original de esa venta.\r\n" +
                "VOLVER AL MENÚ: regresa al menú.\r\n\r\n" +
                "Colores: gris = reembolsada, naranja = reembolso parcial.");

            // Atajo: F1 = campo Buscar (esta pantalla es de consulta, no tiene operación que validar)
            Atajos.Configurar(this, new Control[] { txtBuscar }, null);
        }

        private void AgregarEfecto3D(Button btn)
        {
            Color colorOriginal = btn.BackColor;
            Color colorClaro = ControlPaint.Light(colorOriginal, 0.3f);
            Color colorOscuro = ControlPaint.Dark(colorOriginal, 0.3f);

            btn.MouseEnter += (sender, e) =>
            {
                btn.BackColor = colorClaro;
                btn.Location = new Point(btn.Location.X - 5, btn.Location.Y - 5);
                btn.Size = new Size(btn.Width + 10, btn.Height + 10);
            };

            btn.MouseLeave += (sender, e) =>
            {
                btn.BackColor = colorOriginal;
                btn.Location = new Point(btn.Location.X + 5, btn.Location.Y + 5);
                btn.Size = new Size(btn.Width - 10, btn.Height - 10);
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

        private void AgregarEfecto3DPequeño(Button btn)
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

        // Consulta base: incluye el nombre del usuario y cuánto se ha reembolsado de cada venta.
        // Esta pantalla muestra SOLO las ventas en EFECTIVO; las de crédito/abono se ven
        // con el botón ABONOS/CRÉDITO (así se diferencian mejor).
        private const string SqlVentas =
            @"SELECT v.Id, v.Folio, v.Cliente, v.Fecha, v.Total, v.Pagado, v.Pendiente, v.FormaPago,
                     COALESCE(u.Nombre, 'No registrado') AS Usuario,
                     COALESCE((SELECT SUM(r.MontoReembolsado) FROM Reembolsos r WHERE r.VentaId = v.Id), 0) AS Reembolsado,
                     d.Id AS DetalleId, d.Descripcion AS Producto
              FROM Ventas v
              LEFT JOIN Usuarios u ON u.Id = v.UsuarioId
              LEFT JOIN VentaDetalle d ON d.VentaId = v.Id
              WHERE LOWER(TRIM(v.FormaPago)) = 'efectivo'";

        private void CargarVentas()
        {
            try
            {
                var tabla = BaseDatos.Consultar(SqlVentas + " ORDER BY v.Id DESC, d.Id ASC;");
                RenderVentas(tabla);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ventas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pinta las filas de ventas y calcula el estado a partir de los datos reales.
        private void RenderVentas(DataTable tabla)
        {
            Panel panelPrincipal = this.Controls[0] as Panel;
            DataGridView dgvVentas = panelPrincipal.Controls.Find("dgvVentas", true)[0] as DataGridView;
            dgvVentas.Rows.Clear();

            long ventaAnterior = long.MinValue;
            decimal sumaTotal = 0, sumaReembolsado = 0;   // totales de lo mostrado

            foreach (DataRow v in tabla.Rows)
            {
                long ventaId = Convert.ToInt64(v["Id"]);
                bool primeraFila = ventaId != ventaAnterior;   // primer producto de esta venta
                ventaAnterior = ventaId;

                string folio = v["Folio"].ToString();
                string cliente = v["Cliente"].ToString();
                string fecha = v["Fecha"].ToString();
                decimal total = BaseDatos.ADecimal(v["Total"].ToString());
                decimal pagado = BaseDatos.ADecimal(v["Pagado"].ToString());
                decimal pendiente = BaseDatos.ADecimal(v["Pendiente"].ToString());
                string formaPago = v["FormaPago"].ToString();
                decimal reembolsado = BaseDatos.ADecimal(v["Reembolsado"].ToString());
                string producto = v["Producto"] == DBNull.Value ? "" : v["Producto"].ToString();

                // Estado calculado (sin campos que se desincronicen)
                string estado;
                if (formaPago == "Efectivo")
                {
                    if (total > 0 && reembolsado >= total) estado = "REEMBOLSADA";
                    else if (reembolsado > 0) estado = "REEMB. PARCIAL";
                    else estado = "Activo";
                }
                else // Crédito / Abono
                {
                    estado = pendiente == 0 ? "PAGADO" : "PENDIENTE";
                }

                // El botón REEMBOLSO solo aparece en ventas EN EFECTIVO que aún no están
                // totalmente reembolsadas. Las de crédito/abono se manejan en ABONOS/CRÉDITO.
                bool esEfectivo = formaPago.Trim().Equals("Efectivo", StringComparison.OrdinalIgnoreCase);
                bool totalmenteReembolsada = total > 0 && reembolsado >= total;
                string textoReembolso = (esEfectivo && !totalmenteReembolsada) ? "REEMBOLSO" : "";

                // Solo se suma una vez por venta (las filas de continuación repiten los datos).
                if (primeraFila) { sumaTotal += total; sumaReembolsado += reembolsado; }

                int filaIndex;
                if (primeraFila)
                {
                    // Fila principal de la venta: todos los datos + botones Reembolso/Ticket
                    filaIndex = dgvVentas.Rows.Add(
                        folio, cliente, fecha, producto,
                        $"${total:F2}", $"${pagado:F2}", $"${pendiente:F2}",
                        formaPago, estado, textoReembolso, "TICKET");
                }
                else
                {
                    // Fila de continuación (mismo folio): solo el producto, el resto vacío
                    filaIndex = dgvVentas.Rows.Add("", "", "", producto, "", "", "", "", "", "", "");
                }

                // Guardar el Id para ver el detalle al doble clic (en todas las filas de la venta)
                dgvVentas.Rows[filaIndex].Tag = ventaId;

                // Colorear según estado
                if (estado == "REEMBOLSADA")
                {
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.BackColor = Color.FromArgb(80, 80, 80);
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.ForeColor = Color.FromArgb(150, 150, 150);
                }
                else if (estado == "REEMB. PARCIAL" || estado == "PENDIENTE")
                {
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.BackColor = Color.FromArgb(100, 80, 30);
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.ForeColor = Color.FromArgb(255, 200, 100);
                }
                else if (estado == "PAGADO")
                {
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.BackColor = Color.FromArgb(50, 100, 50);
                    dgvVentas.Rows[filaIndex].DefaultCellStyle.ForeColor = Color.FromArgb(100, 255, 100);
                }

                // Botón TICKET (verde) solo en la fila principal de cada venta
                if (primeraFila)
                {
                    var celdaTicket = dgvVentas.Rows[filaIndex].Cells["Ticket"];
                    celdaTicket.Style.BackColor = Color.FromArgb(60, 180, 90);
                    celdaTicket.Style.ForeColor = Color.White;
                    celdaTicket.Style.SelectionBackColor = Color.FromArgb(60, 180, 90);
                    celdaTicket.Style.Font = new Font("Arial", 9, FontStyle.Bold);
                    celdaTicket.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Botón REEMBOLSO (rojo) solo si la venta es en efectivo y no está reembolsada.
                    if (!string.IsNullOrEmpty(textoReembolso))
                    {
                        var celdaReemb = dgvVentas.Rows[filaIndex].Cells["Reembolso"];
                        celdaReemb.Style.BackColor = Color.FromArgb(255, 100, 100);
                        celdaReemb.Style.ForeColor = Color.White;
                        celdaReemb.Style.SelectionBackColor = Color.FromArgb(255, 100, 100);
                        celdaReemb.Style.Font = new Font("Arial", 9, FontStyle.Bold);
                        celdaReemb.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                }
            }

            // Total al final: lo vendido en pantalla y, si hubo, lo reembolsado.
            if (lblTotalMostrado != null)
            {
                lblTotalMostrado.Text = sumaReembolsado > 0
                    ? $"TOTAL MOSTRADO: ${sumaTotal:F2}    (− Reembolsado: ${sumaReembolsado:F2}    = Neto: ${(sumaTotal - sumaReembolsado):F2})"
                    : $"TOTAL MOSTRADO: ${sumaTotal:F2}";
            }
        }

        private void DgvVentas_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var dgv = sender as DataGridView;
            if (dgv.Rows[e.RowIndex].Tag == null) return;
            VerDetalleVenta(Convert.ToInt64(dgv.Rows[e.RowIndex].Tag));
        }

        // Clic en la columna Ticket o Reembolso de una venta.
        private void DgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var dgv = sender as DataGridView;
            string columna = dgv.Columns[e.ColumnIndex].Name;
            if (columna != "Ticket" && columna != "Reembolso") return;

            // Solo la fila principal de la venta tiene el botón (las de continuación van vacías)
            string celda = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(celda)) return;
            if (dgv.Rows[e.RowIndex].Tag == null) return;

            long ventaId = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);

            if (columna == "Ticket") TicketOriginal.Reimprimir(ventaId);
            else if (columna == "Reembolso") AbrirReembolsoEfectivo(ventaId);
        }

        // Abre el reembolso de una venta EN EFECTIVO, validando forma de pago y saldo ya reembolsado.
        private void AbrirReembolsoEfectivo(long ventaId)
        {
            var info = BaseDatos.Consultar(
                @"SELECT v.Total, v.FormaPago,
                         COALESCE((SELECT SUM(r.MontoReembolsado) FROM Reembolsos r WHERE r.VentaId = v.Id), 0) AS Reembolsado
                  FROM Ventas v WHERE v.Id = @id;",
                new Dictionary<string, object> { { "@id", ventaId } });
            if (info.Rows.Count == 0) return;

            string forma = info.Rows[0]["FormaPago"].ToString();
            if (!forma.Trim().Equals("Efectivo", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Solo se pueden reembolsar ventas en EFECTIVO.\n\nPara crédito o abono usa el botón ABONOS/CRÉDITO.",
                    "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal total = BaseDatos.ADecimal(info.Rows[0]["Total"].ToString());
            decimal reembolsado = BaseDatos.ADecimal(info.Rows[0]["Reembolsado"].ToString());
            if (total > 0 && reembolsado >= total)
            {
                MessageBox.Show("Esta venta ya fue reembolsada por completo.",
                    "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Shell.Instancia.Navegar(new Form_ReembolsoVentas(ventaId, false));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo abrir el reembolso: {ex.Message}", "Reembolso", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Muestra en una ventana los productos de la venta seleccionada.
        private void VerDetalleVenta(long ventaId)
        {
            try
            {
                var cab = BaseDatos.Consultar(
                    "SELECT Folio, Cliente, Total FROM Ventas WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });
                if (cab.Rows.Count == 0) return;

                string folio = cab.Rows[0]["Folio"].ToString();
                string cliente = cab.Rows[0]["Cliente"].ToString();
                decimal total = BaseDatos.ADecimal(cab.Rows[0]["Total"].ToString());

                var detalle = BaseDatos.Consultar(
                    "SELECT Descripcion, PesoNeto, PrecioxKg, Subtotal FROM VentaDetalle WHERE VentaId = @id;",
                    new Dictionary<string, object> { { "@id", ventaId } });

                Form f = new Form();
                f.Text = $"Detalle de venta {folio}";
                f.Size = new Size(640, 460);
                f.StartPosition = FormStartPosition.CenterParent;
                f.FormBorderStyle = FormBorderStyle.FixedDialog;
                f.MaximizeBox = false;
                f.MinimizeBox = false;
                f.BackColor = Color.FromArgb(30, 100, 200);
                f.ForeColor = Color.White;

                Label lbl = new Label();
                lbl.Text = $"Folio {folio}   |   Cliente: {cliente}";
                lbl.Font = new Font("Arial", 13, FontStyle.Bold);
                lbl.ForeColor = Color.White;
                lbl.AutoSize = true;
                lbl.Location = new Point(20, 15);
                f.Controls.Add(lbl);

                DataGridView dgv = new DataGridView();
                dgv.Size = new Size(590, 300);
                dgv.Location = new Point(20, 55);
                dgv.BackColor = Color.FromArgb(70, 130, 220);
                dgv.Font = new Font("Arial", 10);
                dgv.AllowUserToAddRows = false;
                dgv.ReadOnly = true;
                dgv.RowHeadersVisible = false;
                dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
                dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 10, FontStyle.Bold);
                dgv.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
                dgv.DefaultCellStyle.ForeColor = Color.White;
                dgv.GridColor = Color.FromArgb(50, 110, 190);
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgv.Columns.Add("Producto", "Producto");
                dgv.Columns.Add("Neto", "Peso Neto (kg)");
                dgv.Columns.Add("Precio", "Precio x Kg");
                dgv.Columns.Add("Subtotal", "Subtotal");

                foreach (DataRow d in detalle.Rows)
                {
                    decimal neto = BaseDatos.ADecimal(d["PesoNeto"].ToString());
                    decimal precio = BaseDatos.ADecimal(d["PrecioxKg"].ToString());
                    decimal subtotal = BaseDatos.ADecimal(d["Subtotal"].ToString());
                    dgv.Rows.Add(d["Descripcion"].ToString(), $"{neto:F2}", $"${precio:F2}", $"${subtotal:F2}");
                }
                f.Controls.Add(dgv);

                Label lblTotal = new Label();
                lblTotal.Text = $"TOTAL: ${total:F2}";
                lblTotal.Font = new Font("Arial", 14, FontStyle.Bold);
                lblTotal.ForeColor = Color.FromArgb(255, 200, 100);
                lblTotal.AutoSize = true;
                lblTotal.Location = new Point(20, 375);
                f.Controls.Add(lblTotal);

                Button btnCerrar = new Button();
                btnCerrar.Text = "CERRAR";
                btnCerrar.Size = new Size(140, 40);
                btnCerrar.Location = new Point(450, 370);
                btnCerrar.BackColor = Color.FromArgb(255, 100, 100);
                btnCerrar.ForeColor = Color.White;
                btnCerrar.FlatStyle = FlatStyle.Flat;
                btnCerrar.FlatAppearance.BorderSize = 0;
                btnCerrar.Font = new Font("Arial", 11, FontStyle.Bold);
                btnCerrar.Cursor = Cursors.Hand;
                btnCerrar.Click += (s, ev) => f.Close();
                f.Controls.Add(btnCerrar);

                f.KeyPreview = true;
                f.KeyDown += (s, ev) => { if (ev.KeyCode == Keys.Escape) f.Close(); };
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al ver detalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BuscarVentas(TextBox txtBuscar, DateTimePicker dtpDesde, DateTimePicker dtpHasta)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            string desde = dtpDesde.Value.Date.ToString("yyyy-MM-dd");
            string hasta = dtpHasta.Value.Date.ToString("yyyy-MM-dd");

            try
            {
                var tabla = BaseDatos.Consultar(
                    SqlVentas +
                    @" AND (LOWER(v.Cliente) LIKE @b OR LOWER(v.Folio) LIKE @b)
                         AND date(v.Fecha) BETWEEN @desde AND @hasta
                       ORDER BY v.Id DESC, d.Id ASC;",
                    new Dictionary<string, object>
                    {
                        { "@b", "%" + busqueda + "%" },
                        { "@desde", desde },
                        { "@hasta", hasta }
                    });
                RenderVentas(tabla);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en búsqueda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}