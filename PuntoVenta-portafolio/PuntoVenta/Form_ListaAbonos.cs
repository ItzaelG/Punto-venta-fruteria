using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_ListaAbonos : Form
    {
        // Totales de lo mostrado (se recalcula al cargar/buscar).
        private Label lblTotalAbonos;

        public Form_ListaAbonos()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarAbonos();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Gestionar Abonos/Crédito";
            this.Size = new Size(1200, 700);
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

            // Título - ACTUALIZADO
            Label labelTitulo = new Label();
            labelTitulo.Text = "ABONOS / CRÉDITO";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(200, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(800, 4);
            lineaDecoración.Location = new Point(200, 70);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Buscar
            Label labelBuscar = new Label();
            labelBuscar.Text = "Cliente o Folio:";
            labelBuscar.ForeColor = Color.White;
            labelBuscar.Location = new Point(30, 105);
            labelBuscar.Font = new Font("Arial", 11, FontStyle.Bold);
            labelBuscar.AutoSize = true;
            panelPrincipal.Controls.Add(labelBuscar);

            // TextBox Buscar
            TextBox txtBuscar = new TextBox();
            txtBuscar.Name = "txtBuscar";
            txtBuscar.BackColor = Color.FromArgb(70, 130, 220);
            txtBuscar.ForeColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Size = new Size(300, 35);
            txtBuscar.Location = new Point(30, 130);
            txtBuscar.Font = new Font("Arial", 11);
            panelPrincipal.Controls.Add(txtBuscar);

            // ===== Filtro por rango de fechas =====
            panelPrincipal.Controls.Add(new Label { Text = "Desde:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(345, 108) });
            DateTimePicker dtpDesde = new DateTimePicker { Name = "dtpDesde", Size = new Size(150, 30), Location = new Point(345, 130), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            panelPrincipal.Controls.Add(dtpDesde);

            panelPrincipal.Controls.Add(new Label { Text = "Hasta:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(510, 108) });
            DateTimePicker dtpHasta = new DateTimePicker { Name = "dtpHasta", Size = new Size(150, 30), Location = new Point(510, 130), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpHasta.Value = DateTime.Now;
            panelPrincipal.Controls.Add(dtpHasta);

            // Casilla: usar o no el filtro de fechas (por defecto NO, para no ocultar deudas viejas).
            CheckBox chkFecha = new CheckBox { Name = "chkFecha", Text = "Filtrar por fecha", ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(675, 110) };
            panelPrincipal.Controls.Add(chkFecha);

            Button btnBuscar = new Button { Text = "BUSCAR", BackColor = Color.FromArgb(50, 150, 255), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(120, 34), Location = new Point(675, 132), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnBuscar.FlatAppearance.BorderSize = 0;
            panelPrincipal.Controls.Add(btnBuscar);

            // Todos los disparadores usan el mismo filtro combinado (texto + fecha si está activo).
            txtBuscar.TextChanged += (s, e) => BuscarAbonos(panelPrincipal);
            dtpDesde.ValueChanged += (s, e) => { if (chkFecha.Checked) BuscarAbonos(panelPrincipal); };
            dtpHasta.ValueChanged += (s, e) => { if (chkFecha.Checked) BuscarAbonos(panelPrincipal); };
            chkFecha.CheckedChanged += (s, e) => BuscarAbonos(panelPrincipal);
            btnBuscar.Click += (s, e) => BuscarAbonos(panelPrincipal);

            // DataGridView Abonos
            DataGridView dgvAbonos = new DataGridView();
            dgvAbonos.Name = "dgvAbonos";
            dgvAbonos.BackColor = Color.FromArgb(70, 130, 220);
            dgvAbonos.ForeColor = Color.White;
            dgvAbonos.Size = new Size(1220, 400);
            dgvAbonos.Location = new Point(30, 180);
            dgvAbonos.Font = new Font("Arial", 10);
            dgvAbonos.AllowUserToAddRows = false;
            dgvAbonos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvAbonos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvAbonos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvAbonos.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvAbonos.DefaultCellStyle.ForeColor = Color.White;
            dgvAbonos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 150, 255);
            dgvAbonos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvAbonos.GridColor = Color.FromArgb(50, 110, 190);
            dgvAbonos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAbonos.RowTemplate.Height = 30;
            dgvAbonos.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvAbonos.Columns.Add("Tipo", "Tipo");
            dgvAbonos.Columns.Add("Folio", "Folio");
            dgvAbonos.Columns.Add("Cliente", "Cliente");
            dgvAbonos.Columns.Add("Producto", "Producto");
            dgvAbonos.Columns.Add("Fecha", "Fecha");
            dgvAbonos.Columns.Add("Total", "Total");
            dgvAbonos.Columns.Add("Pagado", "Pagado");
            dgvAbonos.Columns.Add("Pendiente", "Pendiente");
            dgvAbonos.Columns.Add("DeudaReducida", "Deuda Reducida");
            dgvAbonos.Columns.Add("Usuario", "Usuario");
            dgvAbonos.Columns.Add("Pagar", "");
            dgvAbonos.Columns.Add("Reembolsar", "");
            dgvAbonos.Columns.Add("Ticket", "");
            // Sin ordenamiento para no romper el agrupado por venta
            foreach (DataGridViewColumn c in dgvAbonos.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;

            panelPrincipal.Controls.Add(dgvAbonos);

            // Total de lo mostrado (debajo de la tabla).
            lblTotalAbonos = new Label
            {
                Text = "TOTAL: $0.00",
                ForeColor = Color.FromArgb(255, 215, 110),
                Font = new Font("Arial", 14, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 596)
            };
            panelPrincipal.Controls.Add(lblTotalAbonos);

            // Botón: Estado de cuenta GENERAL del cliente seleccionado (un solo ticket con todas sus deudas).
            Button btnEstadoCuenta = new Button();
            btnEstadoCuenta.Text = "TICKET DEUDA DEL CLIENTE";
            btnEstadoCuenta.BackColor = Color.FromArgb(230, 170, 60);
            btnEstadoCuenta.ForeColor = Color.White;
            btnEstadoCuenta.Font = new Font("Arial", 11, FontStyle.Bold);
            btnEstadoCuenta.Size = new Size(300, 50);
            btnEstadoCuenta.Location = new Point(620, 590);
            btnEstadoCuenta.FlatStyle = FlatStyle.Flat;
            btnEstadoCuenta.FlatAppearance.BorderSize = 0;
            btnEstadoCuenta.Cursor = Cursors.Hand;
            btnEstadoCuenta.Click += (sender, e) => ImprimirEstadoCuentaSeleccionado();
            AgregarEfecto3D(btnEstadoCuenta);
            panelPrincipal.Controls.Add(btnEstadoCuenta);

            // Botón Volver
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVolver.Size = new Size(190, 50);
            btnVolver.Location = new Point(985, 590);   // a la derecha, para no chocar con el TOTAL
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerVentas());
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Botón de ayuda "?" (arriba a la derecha)
            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Abonos/Crédito",
                "ABONOS / CRÉDITO - ¿Cómo funciona?\r\n\r\n" +
                "Lista las ventas a crédito y abono (deudas).\r\n\r\n" +
                "PAGAR: registra un pago de la deuda (total o parcial).\r\n" +
                "REEMBOLSAR: devuelve mercancía para reducir la deuda.\r\n" +
                "TICKET: imprime el estado de pagos (lo pagado y lo que falta;\r\n" +
                "  si ya se saldó, muestra todos los pagos y el final).\r\n" +
                "BUSCAR: filtra por cliente o folio.\r\n" +
                "VOLVER: regresa a Ver Ventas.\r\n\r\n" +
                "Las ventas ya pagadas quedan en gris (solo como registro).\r\n" +
                "Crédito = no pagó nada al inicio.  Abono = pagó una parte al inicio.");

            // Atajo: F1 = campo Buscar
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

        private void CargarAbonos()
        {
            try
            {
                Panel panelPrincipal = this.Controls[0] as Panel;
                DataGridView dgvAbonos = panelPrincipal.Controls.Find("dgvAbonos", true)[0] as DataGridView;

                dgvAbonos.Rows.Clear();

                var tabla = BaseDatos.Consultar(
                    @"SELECT v.Id, v.Folio, v.Cliente, v.Fecha, v.Total, v.Pagado, v.Pendiente, v.FormaPago,
                             COALESCE(u.Nombre, 'No registrado') AS Usuario,
                             COALESCE((SELECT SUM(r.MontoReembolsado) FROM Reembolsos r WHERE r.VentaId = v.Id), 0) AS DeudaReducida,
                             d.Descripcion AS Producto
                      FROM Ventas v
                      LEFT JOIN Usuarios u ON u.Id = v.UsuarioId
                      LEFT JOIN VentaDetalle d ON d.VentaId = v.Id
                      WHERE v.FormaPago IN ('Abono','Crédito')
                      ORDER BY (v.Pendiente = 0), v.Id DESC, d.Id ASC;");

                AgregarFilasAbonos(dgvAbonos, tabla);

                dgvAbonos.CellClick -= DgvAbonos_CellClick;
                dgvAbonos.CellClick += DgvAbonos_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar abonos/crédito: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarFilasAbonos(DataGridView dgvAbonos, DataTable tabla)
        {
            long ventaAnterior = long.MinValue;
            decimal sumaTotal = 0, sumaPagado = 0, sumaPendiente = 0;   // totales de lo mostrado

            foreach (DataRow venta in tabla.Rows)
            {
                long id = Convert.ToInt64(venta["Id"]);
                string formaPago = venta["FormaPago"].ToString();
                string folio = venta["Folio"].ToString();
                string cliente = venta["Cliente"].ToString();
                string fecha = venta["Fecha"].ToString();
                decimal total = BaseDatos.ADecimal(venta["Total"].ToString());
                decimal pagado = BaseDatos.ADecimal(venta["Pagado"].ToString());
                decimal pendiente = BaseDatos.ADecimal(venta["Pendiente"].ToString());
                decimal deudaReducida = BaseDatos.ADecimal(venta["DeudaReducida"].ToString());
                string usuario = venta["Usuario"].ToString();
                string producto = venta["Producto"] == DBNull.Value ? "" : venta["Producto"].ToString();

                bool pagada = pendiente <= 0;
                bool primeraFila = id != ventaAnterior;   // primer producto de esta venta
                ventaAnterior = id;

                // Solo una vez por venta (las filas de continuación repiten los datos).
                if (primeraFila) { sumaTotal += total; sumaPagado += pagado; sumaPendiente += pendiente; }

                int filaIndex;
                if (primeraFila)
                {
                    // Fila principal de la venta: todos los datos + botones
                    filaIndex = dgvAbonos.Rows.Add(
                        formaPago, folio, cliente, producto, fecha,
                        $"${total:F2}", $"${pagado:F2}", $"${pendiente:F2}",
                        deudaReducida > 0 ? $"${deudaReducida:F2}" : "",
                        usuario,
                        pagada ? "PAGADO" : "PAGAR",
                        pagada ? "" : "REEMBOLSAR",
                        "TICKET");
                }
                else
                {
                    // Fila de continuación (mismo folio): solo el producto, lo demás vacío
                    filaIndex = dgvAbonos.Rows.Add(
                        "", "", "", producto, "", "", "", "", "", "", "", "", "");
                }

                var fila = dgvAbonos.Rows[filaIndex];
                fila.Tag = id;

                if (pagada)
                {
                    // Deuda saldada: se conserva como registro pero bloqueada (en gris), igual que en reembolsos.
                    fila.DefaultCellStyle.BackColor = Color.FromArgb(80, 80, 80);
                    fila.DefaultCellStyle.ForeColor = Color.FromArgb(180, 180, 180);
                }
                else if (primeraFila)
                {
                    // Colorear por tipo (solo en la fila principal)
                    if (formaPago == "Crédito")
                    {
                        fila.Cells["Tipo"].Style.BackColor = Color.FromArgb(100, 150, 200);
                        fila.Cells["Tipo"].Style.ForeColor = Color.White;
                    }
                    else if (formaPago == "Abono")
                    {
                        fila.Cells["Tipo"].Style.BackColor = Color.FromArgb(200, 150, 100);
                        fila.Cells["Tipo"].Style.ForeColor = Color.White;
                    }

                    // Botón PAGAR (azul)
                    fila.Cells["Pagar"].Style.BackColor = Color.FromArgb(50, 150, 255);
                    fila.Cells["Pagar"].Style.ForeColor = Color.White;
                    fila.Cells["Pagar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    fila.Cells["Pagar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Botón REEMBOLSAR (rojo) — solo en las pendientes
                    fila.Cells["Reembolsar"].Style.BackColor = Color.FromArgb(220, 80, 80);
                    fila.Cells["Reembolsar"].Style.ForeColor = Color.White;
                    fila.Cells["Reembolsar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    fila.Cells["Reembolsar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Botón TICKET (verde): disponible siempre en la fila principal (aun si ya está pagada)
                if (primeraFila)
                {
                    fila.Cells["Ticket"].Style.BackColor = Color.FromArgb(60, 180, 90);
                    fila.Cells["Ticket"].Style.ForeColor = Color.White;
                    fila.Cells["Ticket"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    fila.Cells["Ticket"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }

            // Total al final de la tabla.
            if (lblTotalAbonos != null)
                lblTotalAbonos.Text = $"TOTAL: ${sumaTotal:F2}     Pagado: ${sumaPagado:F2}     Por cobrar: ${sumaPendiente:F2}";
        }

        // Imprime el estado de cuenta general del cliente de la fila seleccionada.
        private void ImprimirEstadoCuentaSeleccionado()
        {
            Panel panel = this.Controls[0] as Panel;
            DataGridView dgvAbonos = panel.Controls.Find("dgvAbonos", true)[0] as DataGridView;
            var fila = dgvAbonos.CurrentRow;
            if (fila == null || fila.Tag == null)
            {
                MessageBox.Show("Selecciona en la tabla una venta del cliente al que quieres sacarle el estado de cuenta.",
                    "Estado de cuenta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // El nombre del cliente se obtiene de la venta (por si la fila es de continuación).
            long ventaId = Convert.ToInt64(fila.Tag);
            object cli = BaseDatos.EjecutarEscalar("SELECT Cliente FROM Ventas WHERE Id = @id;",
                new Dictionary<string, object> { { "@id", ventaId } });
            string cliente = cli?.ToString() ?? "";
            TicketDeudaCliente.Imprimir(cliente);
        }

        private void DgvAbonos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0) return;

            string columna = dgv.Columns[e.ColumnIndex].Name;
            if (columna != "Pagar" && columna != "Reembolsar" && columna != "Ticket") return;

            // Ignorar celdas vacías (filas de continuación de productos de la misma venta)
            string valorCelda = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(valorCelda)) return;

            long ventaId = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);

            // TICKET: estado de pagos actual — historial de todos los pagos, total pagado
            // y deuda que falta (o DEUDA SALDADA si ya se pagó todo). Disponible siempre.
            if (columna == "Ticket")
            {
                TicketEstadoPagos.Imprimir(ventaId);
                return;
            }

            // Estado actual de la deuda
            decimal pendiente = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                "SELECT Pendiente FROM Ventas WHERE Id = @id;",
                new Dictionary<string, object> { { "@id", ventaId } }));

            // Las saldadas quedan bloqueadas (solo registro): ni pagar ni reembolsar.
            if (pendiente <= 0)
            {
                MessageBox.Show("Esta venta ya está pagada por completo. Se conserva solo como registro.",
                    "Deuda saldada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (columna == "Pagar")
            {
                // Misma ventana (sin abrir otra): ir a pagar el abono
                Shell.Instancia.Navegar(new Form_PagarAbono(ventaId));
            }
            else // Reembolsar → reduce la deuda devolviendo mercancía (misma ventana)
            {
                Shell.Instancia.Navegar(new Form_ReembolsoVentas(ventaId, true));
            }
        }

        private void BuscarAbonos(Panel panelPrincipal)
        {
            var txtBuscar = panelPrincipal.Controls.Find("txtBuscar", true)[0] as TextBox;
            var dtpDesde = panelPrincipal.Controls.Find("dtpDesde", true)[0] as DateTimePicker;
            var dtpHasta = panelPrincipal.Controls.Find("dtpHasta", true)[0] as DateTimePicker;
            var chkFecha = panelPrincipal.Controls.Find("chkFecha", true)[0] as CheckBox;
            DataGridView dgvAbonos = panelPrincipal.Controls.Find("dgvAbonos", true)[0] as DataGridView;

            string busqueda = txtBuscar.Text.Trim().ToLower();
            bool porFecha = chkFecha != null && chkFecha.Checked;

            dgvAbonos.Rows.Clear();

            try
            {
                // El filtro de fecha solo se aplica si la casilla está marcada (para no ocultar
                // deudas viejas por accidente). El texto (cliente/folio) siempre aplica.
                string sqlFecha = porFecha ? " AND date(v.Fecha) BETWEEN @desde AND @hasta" : "";

                var pars = new Dictionary<string, object> { { "@b", "%" + busqueda + "%" } };
                if (porFecha)
                {
                    pars["@desde"] = dtpDesde.Value.Date.ToString("yyyy-MM-dd");
                    pars["@hasta"] = dtpHasta.Value.Date.ToString("yyyy-MM-dd");
                }

                var tabla = BaseDatos.Consultar(
                    @"SELECT v.Id, v.Folio, v.Cliente, v.Fecha, v.Total, v.Pagado, v.Pendiente, v.FormaPago,
                             COALESCE(u.Nombre, 'No registrado') AS Usuario,
                             COALESCE((SELECT SUM(r.MontoReembolsado) FROM Reembolsos r WHERE r.VentaId = v.Id), 0) AS DeudaReducida,
                             d.Descripcion AS Producto
                      FROM Ventas v
                      LEFT JOIN Usuarios u ON u.Id = v.UsuarioId
                      LEFT JOIN VentaDetalle d ON d.VentaId = v.Id
                      WHERE v.FormaPago IN ('Abono','Crédito')
                        AND (LOWER(v.Cliente) LIKE @b OR LOWER(v.Folio) LIKE @b)" + sqlFecha + @"
                      ORDER BY (v.Pendiente = 0), v.Id DESC, d.Id ASC;",
                    pars);

                AgregarFilasAbonos(dgvAbonos, tabla);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en búsqueda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}