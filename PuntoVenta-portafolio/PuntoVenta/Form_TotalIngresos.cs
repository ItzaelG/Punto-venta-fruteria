using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_TotalIngresos : Form
    {
        public Form_TotalIngresos()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Total de Ingresos";
            this.Size = new Size(1300, 800);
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
            labelTitulo.Text = "TOTAL DE INGRESOS";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(350, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(500, 4);
            lineaDecoración.Location = new Point(320, 65);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Panel Filtros
            Panel panelFiltros = new Panel();
            panelFiltros.BackColor = Color.FromArgb(30, 100, 200);
            panelFiltros.Size = new Size(1200, 100);
            panelFiltros.Location = new Point(30, 90);
            panelPrincipal.Controls.Add(panelFiltros);

            // Label Desde
            Label labelDesde = new Label();
            labelDesde.Text = "Desde:";
            labelDesde.ForeColor = Color.White;
            labelDesde.Location = new Point(30, 15);
            labelDesde.Font = new Font("Arial", 11);
            labelDesde.AutoSize = true;
            panelFiltros.Controls.Add(labelDesde);

            // DateTimePicker Desde
            DateTimePicker dtpDesde = new DateTimePicker();
            dtpDesde.Name = "dtpDesde";
            dtpDesde.BackColor = Color.FromArgb(70, 130, 220);
            dtpDesde.ForeColor = Color.White;
            dtpDesde.Size = new Size(200, 30);
            dtpDesde.Location = new Point(30, 40);
            dtpDesde.Font = new Font("Arial", 10);
            dtpDesde.Value = DateTime.Now.AddMonths(-1);
            dtpDesde.Format = DateTimePickerFormat.Short;
            panelFiltros.Controls.Add(dtpDesde);

            // Label Hasta
            Label labelHasta = new Label();
            labelHasta.Text = "Hasta:";
            labelHasta.ForeColor = Color.White;
            labelHasta.Location = new Point(300, 15);
            labelHasta.Font = new Font("Arial", 11);
            labelHasta.AutoSize = true;
            panelFiltros.Controls.Add(labelHasta);

            // DateTimePicker Hasta
            DateTimePicker dtpHasta = new DateTimePicker();
            dtpHasta.Name = "dtpHasta";
            dtpHasta.BackColor = Color.FromArgb(70, 130, 220);
            dtpHasta.ForeColor = Color.White;
            dtpHasta.Size = new Size(200, 30);
            dtpHasta.Location = new Point(300, 40);
            dtpHasta.Font = new Font("Arial", 10);
            dtpHasta.Value = DateTime.Now;
            dtpHasta.Format = DateTimePickerFormat.Short;
            panelFiltros.Controls.Add(dtpHasta);

            // Botón Filtrar (azul)
            Button btnFiltrar = new Button();
            btnFiltrar.Text = "FILTRAR";
            btnFiltrar.BackColor = Color.FromArgb(50, 150, 255);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnFiltrar.Size = new Size(120, 35);
            btnFiltrar.Location = new Point(570, 40);
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.Cursor = Cursors.Hand;
            btnFiltrar.Click += (sender, e) => CargarVentas(dtpDesde, dtpHasta, panelPrincipal);
            AgregarEfecto3D(btnFiltrar);
            panelFiltros.Controls.Add(btnFiltrar);

            // Botón Limpiar (gris)
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(150, 150, 150);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnLimpiar.Size = new Size(120, 35);
            btnLimpiar.Location = new Point(750, 40);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) => LimpiarResultados(panelPrincipal);
            AgregarEfecto3D(btnLimpiar);
            panelFiltros.Controls.Add(btnLimpiar);

            // DataGridView Ventas
            DataGridView dgvVentas = new DataGridView();
            dgvVentas.Name = "dgvVentas";
            dgvVentas.BackColor = Color.FromArgb(70, 130, 220);
            dgvVentas.ForeColor = Color.White;
            dgvVentas.Size = new Size(1200, 330);
            dgvVentas.Location = new Point(30, 210);
            dgvVentas.Font = new Font("Arial", 10);
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvVentas.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvVentas.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvVentas.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvVentas.DefaultCellStyle.ForeColor = Color.White;
            dgvVentas.GridColor = Color.FromArgb(50, 110, 190);
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.RowTemplate.Height = 30;
            dgvVentas.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvVentas.Columns.Add("Folio", "Folio");
            dgvVentas.Columns.Add("Cliente", "Cliente");
            dgvVentas.Columns.Add("Fecha", "Fecha");
            dgvVentas.Columns.Add("Total", "Total");
            dgvVentas.Columns.Add("FormaPago", "Forma Pago");
            dgvVentas.Columns.Add("Usuario", "Usuario");

            panelPrincipal.Controls.Add(dgvVentas);

            // Panel Totales
            Panel panelTotales = new Panel();
            panelTotales.BackColor = Color.FromArgb(30, 100, 200);
            panelTotales.Size = new Size(1200, 80);
            panelTotales.Location = new Point(30, 555);
            panelPrincipal.Controls.Add(panelTotales);

            // Label Total Ingresos (amarillo/naranja)
            Label labelTotalIngresos = new Label();
            labelTotalIngresos.Name = "labelTotalIngresos";
            labelTotalIngresos.Text = "TOTAL INGRESOS: $0.00";
            labelTotalIngresos.ForeColor = Color.FromArgb(255, 200, 100);
            labelTotalIngresos.Font = new Font("Arial", 18, FontStyle.Bold);
            labelTotalIngresos.AutoSize = true;
            labelTotalIngresos.Location = new Point(30, 25);
            panelTotales.Controls.Add(labelTotalIngresos);

            // Label Cantidad de Ventas
            Label labelCantidadVentas = new Label();
            labelCantidadVentas.Name = "labelCantidadVentas";
            labelCantidadVentas.Text = "Cantidad de ventas: 0";
            labelCantidadVentas.ForeColor = Color.FromArgb(100, 200, 255);
            labelCantidadVentas.Font = new Font("Arial", 12);
            labelCantidadVentas.AutoSize = true;
            labelCantidadVentas.Location = new Point(600, 30);
            panelTotales.Controls.Add(labelCantidadVentas);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVolver.Size = new Size(150, 45);
            btnVolver.Location = new Point(575, 645);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerVentas());
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Cargar ventas al abrir
            CargarVentas(dtpDesde, dtpHasta, panelPrincipal);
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

        private void CargarVentas(DateTimePicker dtpDesde, DateTimePicker dtpHasta, Panel panelPrincipal)
        {
            try
            {
                DataGridView dgvVentas = panelPrincipal.Controls.Find("dgvVentas", true)[0] as DataGridView;
                Label labelTotalIngresos = panelPrincipal.Controls.Find("labelTotalIngresos", true)[0] as Label;
                Label labelCantidadVentas = panelPrincipal.Controls.Find("labelCantidadVentas", true)[0] as Label;

                dgvVentas.Rows.Clear();
                decimal totalIngresos = 0;
                int cantidadVentas = 0;

                string desde = dtpDesde.Value.Date.ToString("yyyy-MM-dd");
                string hasta = dtpHasta.Value.Date.ToString("yyyy-MM-dd");

                var tabla = BaseDatos.Consultar(
                    @"SELECT v.Folio, v.Cliente, v.Fecha, v.Total, v.FormaPago,
                             COALESCE(u.Nombre, 'No registrado') AS Usuario
                      FROM Ventas v
                      LEFT JOIN Usuarios u ON u.Id = v.UsuarioId
                      WHERE date(v.Fecha) BETWEEN @desde AND @hasta
                      ORDER BY v.Id DESC;",
                    new Dictionary<string, object> { { "@desde", desde }, { "@hasta", hasta } });

                foreach (DataRow venta in tabla.Rows)
                {
                    decimal total = BaseDatos.ADecimal(venta["Total"].ToString());

                    dgvVentas.Rows.Add(
                        venta["Folio"].ToString(),
                        venta["Cliente"].ToString(),
                        venta["Fecha"].ToString(),
                        $"${total:F2}",
                        venta["FormaPago"].ToString(),
                        venta["Usuario"].ToString()
                    );

                    totalIngresos += total;
                    cantidadVentas++;
                }

                labelTotalIngresos.Text = $"TOTAL INGRESOS: ${totalIngresos:F2}";
                labelCantidadVentas.Text = $"Cantidad de ventas: {cantidadVentas}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarResultados(Panel panelPrincipal)
        {
            try
            {
                DataGridView dgvVentas = panelPrincipal.Controls.Find("dgvVentas", true)[0] as DataGridView;
                Label labelTotalIngresos = panelPrincipal.Controls.Find("labelTotalIngresos", true)[0] as Label;
                Label labelCantidadVentas = panelPrincipal.Controls.Find("labelCantidadVentas", true)[0] as Label;

                dgvVentas.Rows.Clear();
                labelTotalIngresos.Text = "TOTAL INGRESOS: $0.00";
                labelCantidadVentas.Text = "Cantidad de ventas: 0";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}