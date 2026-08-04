using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_BitacoraAcceso : Form
    {
        public Form_BitacoraAcceso()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarBitacora();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Bitácora de Acceso";
            this.Size = new Size(1600, 900);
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
            labelTitulo.Text = "BITÁCORA DE ACCESO";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 32, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(450, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(700, 4);
            lineaDecoración.Location = new Point(450, 70);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Filtro
            Label labelFiltro = new Label();
            labelFiltro.Text = "Filtrar por Usuario:";
            labelFiltro.ForeColor = Color.White;
            labelFiltro.Location = new Point(30, 120);
            labelFiltro.Font = new Font("Arial", 12, FontStyle.Bold);
            labelFiltro.AutoSize = true;
            panelPrincipal.Controls.Add(labelFiltro);

            // TextBox Filtro
            TextBox txtFiltro = new TextBox();
            txtFiltro.Name = "txtFiltro";
            txtFiltro.BackColor = Color.FromArgb(70, 130, 220);
            txtFiltro.ForeColor = Color.White;
            txtFiltro.BorderStyle = BorderStyle.FixedSingle;
            txtFiltro.Size = new Size(300, 40);
            txtFiltro.Location = new Point(30, 155);
            txtFiltro.Font = new Font("Arial", 12);
            txtFiltro.Padding = new Padding(5);
            txtFiltro.TextChanged += (sender, e) => CargarBitacora();
            panelPrincipal.Controls.Add(txtFiltro);

            // Botón Recargar
            Button btnRecargar = new Button();
            btnRecargar.Text = "RECARGAR";
            btnRecargar.BackColor = Color.FromArgb(100, 100, 100);
            btnRecargar.ForeColor = Color.White;
            btnRecargar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnRecargar.Size = new Size(150, 40);
            btnRecargar.Location = new Point(360, 155);
            btnRecargar.FlatStyle = FlatStyle.Flat;
            btnRecargar.FlatAppearance.BorderSize = 0;
            btnRecargar.Cursor = Cursors.Hand;
            btnRecargar.Click += (sender, e) => CargarBitacora();
            AgregarEfecto3D(btnRecargar);
            panelPrincipal.Controls.Add(btnRecargar);

            // ===== Rango de fechas (Desde / Hasta) =====
            Label labelDesde = new Label { Text = "Desde:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(540, 120) };
            panelPrincipal.Controls.Add(labelDesde);

            DateTimePicker dtpDesde = new DateTimePicker { Name = "dtpDesde", Size = new Size(150, 40), Location = new Point(540, 155), Font = new Font("Arial", 11), Format = DateTimePickerFormat.Short };
            panelPrincipal.Controls.Add(dtpDesde);

            Label labelHasta = new Label { Text = "Hasta:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(710, 120) };
            panelPrincipal.Controls.Add(labelHasta);

            DateTimePicker dtpHasta = new DateTimePicker { Name = "dtpHasta", Size = new Size(150, 40), Location = new Point(710, 155), Font = new Font("Arial", 11), Format = DateTimePickerFormat.Short };
            panelPrincipal.Controls.Add(dtpHasta);

            // Por defecto: desde el registro más antiguo (para no ocultar nada al abrir) hasta hoy.
            DateTime desdeDefault = DateTime.Today.AddMonths(-1);
            try
            {
                object minObj = BaseDatos.EjecutarEscalar("SELECT MIN(date(FechaHora)) FROM Bitacora;", new Dictionary<string, object>());
                if (minObj != null && minObj != DBNull.Value && DateTime.TryParse(minObj.ToString(), out DateTime minFecha))
                    desdeDefault = minFecha;
            }
            catch { }
            dtpDesde.Value = desdeDefault;
            dtpHasta.Value = DateTime.Today;

            // Al cambiar cualquiera de las fechas, se vuelve a filtrar.
            dtpDesde.ValueChanged += (sender, e) => CargarBitacora();
            dtpHasta.ValueChanged += (sender, e) => CargarBitacora();

            // Label Total Sesiones
            Label labelTotal = new Label();
            labelTotal.Name = "labelTotal";
            labelTotal.Text = "Total de Registros: 0";
            labelTotal.ForeColor = Color.White;
            labelTotal.Location = new Point(1000, 120);
            labelTotal.Font = new Font("Arial", 12, FontStyle.Bold);
            labelTotal.AutoSize = true;
            panelPrincipal.Controls.Add(labelTotal);

            // DataGridView Bitácora
            DataGridView dgvBitacora = new DataGridView();
            dgvBitacora.Name = "dgvBitacora";
            dgvBitacora.BackColor = Color.FromArgb(70, 130, 220);
            dgvBitacora.ForeColor = Color.White;
            dgvBitacora.Size = new Size(1220, 440);
            dgvBitacora.Location = new Point(30, 220);
            dgvBitacora.Font = new Font("Arial", 11);
            dgvBitacora.AllowUserToAddRows = false;
            dgvBitacora.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvBitacora.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBitacora.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvBitacora.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvBitacora.DefaultCellStyle.ForeColor = Color.White;
            dgvBitacora.GridColor = Color.FromArgb(50, 110, 190);
            dgvBitacora.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBitacora.RowTemplate.Height = 30;
            dgvBitacora.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvBitacora.Columns.Add("Usuario", "Usuario");
            dgvBitacora.Columns.Add("Tipo", "Tipo de Acción");
            dgvBitacora.Columns.Add("Fecha", "Fecha");
            dgvBitacora.Columns.Add("Hora", "Hora");
            dgvBitacora.Columns.Add("TipoUsuario", "Tipo Usuario");

            panelPrincipal.Controls.Add(dgvBitacora);

            // Botón Volver
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVolver.Size = new Size(250, 50);
            btnVolver.Location = new Point(515, 675);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);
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

        // Carga la bitácora aplicando el filtro por usuario y el rango de fechas (Desde/Hasta).
        private void CargarBitacora()
        {
            try
            {
                Panel panelPrincipal = this.Controls[0] as Panel;
                var ctrlGrid = panelPrincipal.Controls.Find("dgvBitacora", true);
                if (ctrlGrid.Length == 0) return; // aún no se ha creado la tabla
                DataGridView dgvBitacora = ctrlGrid[0] as DataGridView;
                Label labelTotal = panelPrincipal.Controls.Find("labelTotal", true)[0] as Label;

                string filtro = "";
                var ctrlFiltro = panelPrincipal.Controls.Find("txtFiltro", true);
                if (ctrlFiltro.Length > 0) filtro = ctrlFiltro[0].Text.Trim().ToLower();

                string desde = null, hasta = null;
                var ctrlDesde = panelPrincipal.Controls.Find("dtpDesde", true);
                var ctrlHasta = panelPrincipal.Controls.Find("dtpHasta", true);
                if (ctrlDesde.Length > 0 && ctrlDesde[0] is DateTimePicker dd) desde = dd.Value.ToString("yyyy-MM-dd");
                if (ctrlHasta.Length > 0 && ctrlHasta[0] is DateTimePicker dh) hasta = dh.Value.ToString("yyyy-MM-dd");

                dgvBitacora.Rows.Clear();

                string sql = @"SELECT Usuario, Tipo, date(FechaHora) AS Fecha, time(FechaHora) AS Hora, TipoUsuario
                               FROM Bitacora WHERE LOWER(Usuario) LIKE @filtro";
                var pars = new Dictionary<string, object> { { "@filtro", "%" + filtro + "%" } };
                if (desde != null && hasta != null)
                {
                    sql += " AND date(FechaHora) BETWEEN @d1 AND @d2";
                    pars["@d1"] = desde;
                    pars["@d2"] = hasta;
                }
                sql += " ORDER BY Id DESC;";

                var tabla = BaseDatos.Consultar(sql, pars);

                int totalRegistros = 0;
                foreach (DataRow registro in tabla.Rows)
                {
                    string tipo = registro["Tipo"].ToString();

                    int rowIndex = dgvBitacora.Rows.Add(
                        registro["Usuario"].ToString(),
                        tipo,
                        registro["Fecha"].ToString(),
                        registro["Hora"].ToString(),
                        registro["TipoUsuario"].ToString()
                    );

                    // Colorear diferente si es inicio o cierre
                    if (tipo == "Inicio de Sesión")
                    {
                        dgvBitacora.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(50, 150, 100);
                        dgvBitacora.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(200, 255, 200);
                    }
                    else if (tipo == "Cierre de Sesión")
                    {
                        dgvBitacora.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(200, 100, 80);
                        dgvBitacora.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.FromArgb(255, 200, 180);
                    }

                    totalRegistros++;
                }

                labelTotal.Text = $"Total de Registros: {totalRegistros}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar bitácora: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}