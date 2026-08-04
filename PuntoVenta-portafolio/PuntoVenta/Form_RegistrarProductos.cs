using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_RegistrarProductos : Form
    {
        private DataTable productosExistentes = new DataTable();
        private bool esProductoNuevo = false;
        private Button btnNuevo;
        private Button btnCancelar;
        private ComboBox cmbProductos;
        private TextBox txtNuevoProducto;

        // Proveedor: mismo patrón que el producto (combo de existentes + botón NUEVO)
        private bool esProveedorNuevo = false;
        private ComboBox cmbProveedor;
        private TextBox txtNuevoProveedor;
        private Button btnNuevoProveedor;
        private Button btnCancelarProveedor;

        // Pago al proveedor: ¿se le pagó todo? y, si no, cuánto se le debe.
        private CheckBox chkPagadoProv;
        private TextBox txtDeudaProv;

        public Form_RegistrarProductos()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarProductosExistentes();
            CargarProveedores();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Registrar Productos";
            this.Size = new Size(700, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            try
            {
                this.Icon = new Icon("icono.ico");
            }
            catch { }

            // Panel principal
            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Size = new Size(700, 620);
            panelPrincipal.Location = new Point(290, 50);
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "REGISTRAR PRODUCTO";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(120, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(400, 4);
            lineaDecoración.Location = new Point(120, 55);
            panelPrincipal.Controls.Add(lineaDecoración);

            // ===== DESCRIPCIÓN =====
            Label labelDescripcion = new Label();
            labelDescripcion.Text = "Descripción del Producto:";
            labelDescripcion.ForeColor = Color.White;
            labelDescripcion.Location = new Point(30, 90);
            labelDescripcion.Font = new Font("Arial", 11);
            labelDescripcion.AutoSize = true;
            panelPrincipal.Controls.Add(labelDescripcion);

            // ComboBox Productos
            this.cmbProductos = new ComboBox();
            this.cmbProductos.Name = "cmbProductos";
            this.cmbProductos.BackColor = Color.FromArgb(70, 130, 220);
            this.cmbProductos.ForeColor = Color.White;
            this.cmbProductos.Size = new Size(480, 35);
            this.cmbProductos.Location = new Point(30, 120);
            this.cmbProductos.Font = new Font("Arial", 11);
            this.cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cmbProductos.SelectedIndexChanged += (sender, e) => CargarDatosProductoSeleccionado();
            panelPrincipal.Controls.Add(this.cmbProductos);

            // Botón Nuevo (verde)
            this.btnNuevo = new Button();
            this.btnNuevo.Text = "+ NUEVO";
            this.btnNuevo.BackColor = Color.FromArgb(100, 200, 100);
            this.btnNuevo.ForeColor = Color.White;
            this.btnNuevo.Font = new Font("Arial", 10, FontStyle.Bold);
            this.btnNuevo.Size = new Size(120, 35);
            this.btnNuevo.Location = new Point(520, 120);
            this.btnNuevo.FlatStyle = FlatStyle.Flat;
            this.btnNuevo.FlatAppearance.BorderSize = 0;
            this.btnNuevo.Cursor = Cursors.Hand;
            this.btnNuevo.Click += (sender, e) => ActivarNuevoProducto();
            AgregarEfecto3D(this.btnNuevo);
            panelPrincipal.Controls.Add(this.btnNuevo);

            // TextBox Nuevo Producto (inicialmente oculto)
            this.txtNuevoProducto = new TextBox();
            this.txtNuevoProducto.Name = "txtNuevoProducto";
            this.txtNuevoProducto.BackColor = Color.FromArgb(70, 130, 220);
            this.txtNuevoProducto.ForeColor = Color.White;
            this.txtNuevoProducto.BorderStyle = BorderStyle.FixedSingle;
            this.txtNuevoProducto.Size = new Size(480, 35);
            this.txtNuevoProducto.Location = new Point(30, 120);
            this.txtNuevoProducto.Font = new Font("Arial", 11);
            this.txtNuevoProducto.Visible = false;
            this.txtNuevoProducto.KeyPress += (sender, e) =>
            {
                // Permite letras, números, espacios y caracteres especiales
                if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar) && !char.IsControl(e.KeyChar) && e.KeyChar != '-' && e.KeyChar != '(' && e.KeyChar != ')')
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(this.txtNuevoProducto);

            // Botón Cancelar Nuevo (inicialmente oculto, rojo)
            this.btnCancelar = new Button();
            this.btnCancelar.Text = "X";
            this.btnCancelar.BackColor = Color.FromArgb(255, 100, 100);
            this.btnCancelar.ForeColor = Color.White;
            this.btnCancelar.Font = new Font("Arial", 10, FontStyle.Bold);
            this.btnCancelar.Size = new Size(120, 35);
            this.btnCancelar.Location = new Point(520, 120);
            this.btnCancelar.FlatStyle = FlatStyle.Flat;
            this.btnCancelar.FlatAppearance.BorderSize = 0;
            this.btnCancelar.Cursor = Cursors.Hand;
            this.btnCancelar.Visible = false;
            this.btnCancelar.Click += (sender, e) => CancelarNuevoProducto();
            AgregarEfecto3D(this.btnCancelar);
            panelPrincipal.Controls.Add(this.btnCancelar);

            // ===== CANTIDAD Y UNIDAD =====
            Label labelCantidad = new Label();
            labelCantidad.Text = "Cantidad:";
            labelCantidad.ForeColor = Color.White;
            labelCantidad.Location = new Point(30, 175);
            labelCantidad.Font = new Font("Arial", 11);
            labelCantidad.AutoSize = true;
            panelPrincipal.Controls.Add(labelCantidad);

            // Aclaración sobre decimales
            Label labelAclaracion = new Label();
            labelAclaracion.Text = "(usa decimales: 1.5, 2.25, 0.5, etc.)";
            labelAclaracion.ForeColor = Color.FromArgb(200, 200, 100);
            labelAclaracion.Location = new Point(150, 175);
            labelAclaracion.Font = new Font("Arial", 9, FontStyle.Italic);
            labelAclaracion.AutoSize = true;
            panelPrincipal.Controls.Add(labelAclaracion);

            TextBox txtCantidad = new TextBox();
            txtCantidad.Name = "txtCantidad";
            txtCantidad.BackColor = Color.FromArgb(70, 130, 220);
            txtCantidad.ForeColor = Color.White;
            txtCantidad.BorderStyle = BorderStyle.FixedSingle;
            txtCantidad.Size = new Size(150, 35);
            txtCantidad.Location = new Point(30, 205);
            txtCantidad.Font = new Font("Arial", 11);
            txtCantidad.Text = "";
            panelPrincipal.Controls.Add(txtCantidad);

            Label labelUnidad = new Label();
            labelUnidad.Text = "Unidad:";
            labelUnidad.ForeColor = Color.White;
            labelUnidad.Location = new Point(200, 175);
            labelUnidad.Font = new Font("Arial", 11);
            labelUnidad.AutoSize = true;
            panelPrincipal.Controls.Add(labelUnidad);

            ComboBox cmbUnidad = new ComboBox();
            cmbUnidad.Name = "cmbUnidad";
            cmbUnidad.BackColor = Color.FromArgb(70, 130, 220);
            cmbUnidad.ForeColor = Color.White;
            cmbUnidad.Size = new Size(200, 35);
            cmbUnidad.Location = new Point(200, 205);
            cmbUnidad.Font = new Font("Arial", 11);
            cmbUnidad.Items.Add("Gramos");
            cmbUnidad.Items.Add("Kilos");
            cmbUnidad.Items.Add("Toneladas");
            cmbUnidad.Items.Add("Piezas");
            cmbUnidad.SelectedIndex = 1; // Kilos por defecto
            cmbUnidad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnidad.SelectedIndexChanged += (sender, e) => ValidarDecimalesUnidad(txtCantidad, cmbUnidad);
            panelPrincipal.Controls.Add(cmbUnidad);

            // ===== COSTO POR UNIDAD =====
            Label labelCosto = new Label();
            labelCosto.Text = "Costo por Unidad:";
            labelCosto.ForeColor = Color.White;
            labelCosto.Location = new Point(30, 260);
            labelCosto.Font = new Font("Arial", 11);
            labelCosto.AutoSize = true;
            panelPrincipal.Controls.Add(labelCosto);

            TextBox txtCosto = new TextBox();
            txtCosto.Name = "txtCosto";
            txtCosto.BackColor = Color.FromArgb(70, 130, 220);
            txtCosto.ForeColor = Color.White;
            txtCosto.BorderStyle = BorderStyle.FixedSingle;
            txtCosto.Size = new Size(300, 35);
            txtCosto.Location = new Point(30, 290);
            txtCosto.Font = new Font("Arial", 11);
            txtCosto.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(txtCosto);

            // ===== PRECIO POR UNIDAD (VENTA) =====
            Label labelPrecio = new Label();
            labelPrecio.Text = "Precio por Unidad (Venta):";
            labelPrecio.ForeColor = Color.White;
            labelPrecio.Location = new Point(30, 345);
            labelPrecio.Font = new Font("Arial", 11);
            labelPrecio.AutoSize = true;
            panelPrincipal.Controls.Add(labelPrecio);

            TextBox txtPrecio = new TextBox();
            txtPrecio.Name = "txtPrecio";
            txtPrecio.BackColor = Color.FromArgb(70, 130, 220);
            txtPrecio.ForeColor = Color.White;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Size = new Size(300, 35);
            txtPrecio.Location = new Point(30, 375);
            txtPrecio.Font = new Font("Arial", 11);
            txtPrecio.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(txtPrecio);

            // ===== PAGO AL PROVEEDOR (columna derecha) =====
            Label labelPagoProv = new Label();
            labelPagoProv.Text = "Pago al proveedor:";
            labelPagoProv.ForeColor = Color.White;
            labelPagoProv.Location = new Point(360, 260);
            labelPagoProv.Font = new Font("Arial", 11, FontStyle.Bold);
            labelPagoProv.AutoSize = true;
            panelPrincipal.Controls.Add(labelPagoProv);

            this.chkPagadoProv = new CheckBox();
            this.chkPagadoProv.Text = "Se le pagó todo";
            this.chkPagadoProv.ForeColor = Color.White;
            this.chkPagadoProv.Font = new Font("Arial", 11);
            this.chkPagadoProv.AutoSize = true;
            this.chkPagadoProv.Checked = true;
            this.chkPagadoProv.Location = new Point(360, 290);
            panelPrincipal.Controls.Add(this.chkPagadoProv);

            Label labelDeudaProv = new Label();
            labelDeudaProv.Text = "Si NO, se le debe ($):";
            labelDeudaProv.ForeColor = Color.White;
            labelDeudaProv.Location = new Point(360, 320);
            labelDeudaProv.Font = new Font("Arial", 11);
            labelDeudaProv.AutoSize = true;
            panelPrincipal.Controls.Add(labelDeudaProv);

            this.txtDeudaProv = new TextBox();
            this.txtDeudaProv.Name = "txtDeudaProv";
            this.txtDeudaProv.BackColor = Color.FromArgb(70, 130, 220);
            this.txtDeudaProv.ForeColor = Color.White;
            this.txtDeudaProv.BorderStyle = BorderStyle.FixedSingle;
            this.txtDeudaProv.Size = new Size(200, 35);
            this.txtDeudaProv.Location = new Point(360, 350);
            this.txtDeudaProv.Font = new Font("Arial", 11);
            this.txtDeudaProv.Enabled = false;                 // deshabilitado mientras "se pagó todo"
            this.txtDeudaProv.PlaceholderText = "vacío = debe todo";
            this.txtDeudaProv.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            panelPrincipal.Controls.Add(this.txtDeudaProv);

            // Al marcar/desmarcar "Se le pagó todo" se habilita/limpia el campo de deuda.
            this.chkPagadoProv.CheckedChanged += (s, e) =>
            {
                this.txtDeudaProv.Enabled = !this.chkPagadoProv.Checked;
                if (this.chkPagadoProv.Checked) this.txtDeudaProv.Text = "";
                else this.txtDeudaProv.Focus();
            };

            // ===== PROVEEDOR (combo de existentes + botón NUEVO, igual que el producto) =====
            Label labelProveedor = new Label();
            labelProveedor.Text = "Proveedor:";
            labelProveedor.ForeColor = Color.White;
            labelProveedor.Location = new Point(30, 415);
            labelProveedor.Font = new Font("Arial", 11);
            labelProveedor.AutoSize = true;
            panelPrincipal.Controls.Add(labelProveedor);

            this.cmbProveedor = new ComboBox();
            this.cmbProveedor.Name = "cmbProveedor";
            this.cmbProveedor.BackColor = Color.FromArgb(70, 130, 220);
            this.cmbProveedor.ForeColor = Color.White;
            this.cmbProveedor.Size = new Size(230, 35);
            this.cmbProveedor.Location = new Point(30, 443);
            this.cmbProveedor.Font = new Font("Arial", 11);
            this.cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPrincipal.Controls.Add(this.cmbProveedor);

            this.btnNuevoProveedor = new Button();
            this.btnNuevoProveedor.Text = "+ NUEVO";
            this.btnNuevoProveedor.BackColor = Color.FromArgb(100, 200, 100);
            this.btnNuevoProveedor.ForeColor = Color.White;
            this.btnNuevoProveedor.Font = new Font("Arial", 10, FontStyle.Bold);
            this.btnNuevoProveedor.Size = new Size(120, 35);
            this.btnNuevoProveedor.Location = new Point(270, 443);
            this.btnNuevoProveedor.FlatStyle = FlatStyle.Flat;
            this.btnNuevoProveedor.FlatAppearance.BorderSize = 0;
            this.btnNuevoProveedor.Cursor = Cursors.Hand;
            this.btnNuevoProveedor.Click += (sender, e) => ActivarNuevoProveedor();
            AgregarEfecto3D(this.btnNuevoProveedor);
            panelPrincipal.Controls.Add(this.btnNuevoProveedor);

            this.txtNuevoProveedor = new TextBox();
            this.txtNuevoProveedor.Name = "txtNuevoProveedor";
            this.txtNuevoProveedor.BackColor = Color.FromArgb(70, 130, 220);
            this.txtNuevoProveedor.ForeColor = Color.White;
            this.txtNuevoProveedor.BorderStyle = BorderStyle.FixedSingle;
            this.txtNuevoProveedor.Size = new Size(230, 35);
            this.txtNuevoProveedor.Location = new Point(30, 443);
            this.txtNuevoProveedor.Font = new Font("Arial", 11);
            this.txtNuevoProveedor.Visible = false;
            panelPrincipal.Controls.Add(this.txtNuevoProveedor);

            this.btnCancelarProveedor = new Button();
            this.btnCancelarProveedor.Text = "X";
            this.btnCancelarProveedor.BackColor = Color.FromArgb(255, 100, 100);
            this.btnCancelarProveedor.ForeColor = Color.White;
            this.btnCancelarProveedor.Font = new Font("Arial", 10, FontStyle.Bold);
            this.btnCancelarProveedor.Size = new Size(120, 35);
            this.btnCancelarProveedor.Location = new Point(270, 443);
            this.btnCancelarProveedor.FlatStyle = FlatStyle.Flat;
            this.btnCancelarProveedor.FlatAppearance.BorderSize = 0;
            this.btnCancelarProveedor.Cursor = Cursors.Hand;
            this.btnCancelarProveedor.Visible = false;
            this.btnCancelarProveedor.Click += (sender, e) => CancelarNuevoProveedor();
            AgregarEfecto3D(this.btnCancelarProveedor);
            panelPrincipal.Controls.Add(this.btnCancelarProveedor);

            // ===== LOTE (antes "Camión") =====
            Label labelCamion = new Label();
            labelCamion.Text = "Lote:";
            labelCamion.ForeColor = Color.White;
            labelCamion.Location = new Point(30, 485);
            labelCamion.Font = new Font("Arial", 11);
            labelCamion.AutoSize = true;
            panelPrincipal.Controls.Add(labelCamion);

            TextBox txtCamion = new TextBox();
            txtCamion.Name = "txtCamion";
            txtCamion.BackColor = Color.FromArgb(70, 130, 220);
            txtCamion.ForeColor = Color.White;
            txtCamion.BorderStyle = BorderStyle.FixedSingle;
            txtCamion.Size = new Size(300, 35);
            txtCamion.Location = new Point(30, 513);
            txtCamion.Font = new Font("Arial", 11);
            panelPrincipal.Controls.Add(txtCamion);

            // ===== AGREGAR NUEVO TIPO DE CALIDAD (al catálogo, ilimitados) =====
            Label labelNuevoTipo = new Label();
            labelNuevoTipo.Text = "Nuevo tipo de calidad:";
            labelNuevoTipo.ForeColor = Color.White;
            labelNuevoTipo.Location = new Point(360, 485);
            labelNuevoTipo.Font = new Font("Arial", 11);
            labelNuevoTipo.AutoSize = true;
            panelPrincipal.Controls.Add(labelNuevoTipo);

            TextBox txtNuevoTipo = new TextBox();
            txtNuevoTipo.Name = "txtNuevoTipo";
            txtNuevoTipo.BackColor = Color.FromArgb(70, 130, 220);
            txtNuevoTipo.ForeColor = Color.White;
            txtNuevoTipo.BorderStyle = BorderStyle.FixedSingle;
            txtNuevoTipo.Size = new Size(190, 35);
            txtNuevoTipo.Location = new Point(360, 513);
            txtNuevoTipo.Font = new Font("Arial", 11);
            txtNuevoTipo.PlaceholderText = "ej. Tercera";
            panelPrincipal.Controls.Add(txtNuevoTipo);

            Button btnAgregarTipo = new Button();
            btnAgregarTipo.Text = "+ TIPO";
            btnAgregarTipo.BackColor = Color.FromArgb(100, 200, 100);
            btnAgregarTipo.ForeColor = Color.White;
            btnAgregarTipo.Font = new Font("Arial", 10, FontStyle.Bold);
            btnAgregarTipo.Size = new Size(90, 35);
            btnAgregarTipo.Location = new Point(560, 513);
            btnAgregarTipo.FlatStyle = FlatStyle.Flat;
            btnAgregarTipo.FlatAppearance.BorderSize = 0;
            btnAgregarTipo.Cursor = Cursors.Hand;
            btnAgregarTipo.Click += (sender, e) => AgregarTipoCatalogo(txtNuevoTipo);
            AgregarEfecto3D(btnAgregarTipo);
            panelPrincipal.Controls.Add(btnAgregarTipo);

            // ===== BOTONES =====
            // Botón Guardar (azul)
            Button btnGuardar = new Button();
            btnGuardar.Text = "GUARDAR";
            btnGuardar.BackColor = Color.FromArgb(50, 150, 255);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnGuardar.Size = new Size(160, 45);
            btnGuardar.Location = new Point(30, 560);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += (sender, e) => GuardarProducto(this.cmbProductos, this.txtNuevoProducto, txtCantidad, cmbUnidad, txtCosto, txtPrecio, txtCamion, panelPrincipal);
            AgregarEfecto3D(btnGuardar);
            panelPrincipal.Controls.Add(btnGuardar);

            // Botón Limpiar (gris)
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(150, 150, 150);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnLimpiar.Size = new Size(160, 45);
            btnLimpiar.Location = new Point(220, 560);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) =>
            {
                this.cmbProductos.SelectedIndex = -1;
                txtCantidad.Text = "";
                txtCosto.Text = "";
                txtPrecio.Text = "";
                CancelarNuevoProveedor();
                this.cmbProveedor.SelectedIndex = -1;
                txtCamion.Text = "";
                cmbUnidad.SelectedIndex = 1;
                this.chkPagadoProv.Checked = true;
                this.txtDeudaProv.Text = "";
                esProductoNuevo = false;
            };
            AgregarEfecto3D(btnLimpiar);
            panelPrincipal.Controls.Add(btnLimpiar);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVolver.Size = new Size(160, 45);
            btnVolver.Location = new Point(410, 560);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Atajos: F1 Producto, F2 Cantidad, F3 Unidad, F4 Costo, F5 Precio, F6 Proveedor, F7 Camión, F9 Guardar
            Atajos.Configurar(this, new Control[] { this.cmbProductos, txtCantidad, cmbUnidad, txtCosto, txtPrecio, this.cmbProveedor, txtCamion }, btnGuardar);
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

        private void CargarProductosExistentes()
        {
            try
            {
                this.cmbProductos.Items.Clear();

                productosExistentes = BaseDatos.Consultar(
                    @"SELECT Id, Descripcion, Costo, Precio, Unidad, Cantidad, Proveedor, Camion FROM Productos WHERE Activo = 1
                      ORDER BY LOWER(IFNULL(Proveedor,'')), LOWER(Descripcion), Camion;");

                foreach (DataRow producto in productosExistentes.Rows)
                {
                    // Como hay un renglón por lote, se muestra el proveedor (y lote) en paréntesis
                    // para diferenciar productos con el mismo nombre.
                    string desc = producto["Descripcion"].ToString();
                    string prov = producto["Proveedor"] == DBNull.Value ? "" : producto["Proveedor"].ToString().Trim();
                    string lote = producto["Camion"] == DBNull.Value ? "" : producto["Camion"].ToString().Trim();
                    string extra = prov;
                    if (!string.IsNullOrEmpty(lote)) extra += (extra.Length > 0 ? " · " : "") + "Lote " + lote;
                    this.cmbProductos.Items.Add(extra.Length > 0 ? $"{desc} ({extra})" : desc);
                }
            }
            catch { }
        }

        // Carga los proveedores ya registrados (valores distintos usados en Productos)
        private void CargarProveedores()
        {
            try
            {
                this.cmbProveedor.Items.Clear();
                var tabla = BaseDatos.Consultar(
                    "SELECT DISTINCT Proveedor FROM Productos WHERE Proveedor IS NOT NULL AND TRIM(Proveedor) <> '' ORDER BY Proveedor;");
                foreach (DataRow fila in tabla.Rows)
                    this.cmbProveedor.Items.Add(fila["Proveedor"].ToString());
            }
            catch { }
        }

        // Activa el modo "nuevo proveedor" (escribir uno que no existe)
        private void ActivarNuevoProveedor()
        {
            this.cmbProveedor.Visible = false;
            this.txtNuevoProveedor.Visible = true;
            this.txtNuevoProveedor.Text = "";
            this.txtNuevoProveedor.Focus();
            this.btnNuevoProveedor.Visible = false;
            this.btnCancelarProveedor.Visible = true;
            esProveedorNuevo = true;
        }

        // Vuelve al combo de proveedores existentes
        private void CancelarNuevoProveedor()
        {
            this.cmbProveedor.Visible = true;
            this.txtNuevoProveedor.Visible = false;
            this.btnNuevoProveedor.Visible = true;
            this.btnCancelarProveedor.Visible = false;
            esProveedorNuevo = false;
        }

        // Devuelve el proveedor elegido (del combo o el escrito como nuevo)
        private string ObtenerProveedor()
        {
            if (esProveedorNuevo) return this.txtNuevoProveedor.Text.Trim();
            return this.cmbProveedor.SelectedItem?.ToString()?.Trim() ?? "";
        }

        // Normaliza un NOMBRE de producto para detectar casi-duplicados:
        // minúsculas, sin acentos, solo letras/números, y sin la "s" final (plural).
        private static string NormalizarNombre(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            s = s.Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD);
            var sb = new System.Text.StringBuilder();
            foreach (char c in s)
            {
                var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat == System.Globalization.UnicodeCategory.NonSpacingMark) continue; // quita acentos
                if (char.IsLetterOrDigit(c)) sb.Append(c);                                // solo letras/números
            }
            string r = sb.ToString();
            if (r.Length > 3 && r.EndsWith("s")) r = r.Substring(0, r.Length - 1);         // plural simple
            return r;
        }

        // ¿Existe ya un producto con nombre casi igual (mayúsculas/acentos/plural)?
        private bool ProductoSimilarExistente(string nuevo, out string similar)
        {
            similar = null;
            string norm = NormalizarNombre(nuevo);
            if (norm.Length == 0) return false;
            try
            {
                var t = BaseDatos.Consultar("SELECT DISTINCT Descripcion FROM Productos WHERE Activo = 1;");
                foreach (System.Data.DataRow r in t.Rows)
                {
                    string ex = r["Descripcion"].ToString();
                    if (string.Equals(ex, nuevo, StringComparison.Ordinal)) continue;   // idéntico exacto
                    if (NormalizarNombre(ex) == norm) { similar = ex; return true; }
                }
            }
            catch { }
            return false;
        }

        // Normaliza un proveedor para comparar variaciones menores:
        // minúsculas, sin espacios, y sin números/espacios al inicio o al final.
        private string NormalizarProveedor(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            s = s.Trim().ToLowerInvariant();
            int inicio = 0, fin = s.Length - 1;
            while (inicio <= fin && (char.IsDigit(s[inicio]) || char.IsWhiteSpace(s[inicio]))) inicio++;
            while (fin >= inicio && (char.IsDigit(s[fin]) || char.IsWhiteSpace(s[fin]))) fin--;
            return inicio <= fin ? s.Substring(inicio, fin - inicio + 1) : "";
        }

        // ¿Hay un proveedor ya registrado que sea casi el mismo (variación menor) pero
        // escrito distinto? Devuelve true y el existente en 'similar'.
        private bool ProveedorSimilarExistente(string nuevo, out string similar)
        {
            similar = null;
            string norm = NormalizarProveedor(nuevo);
            if (norm.Length == 0) return false;

            foreach (var item in this.cmbProveedor.Items)
            {
                string existente = item?.ToString() ?? "";
                if (string.Equals(existente, nuevo, StringComparison.Ordinal)) continue; // idéntico: no es variación
                if (NormalizarProveedor(existente) == norm)
                {
                    similar = existente;
                    return true;
                }
            }
            return false;
        }

        // Selecciona un proveedor en el combo (lo agrega si no estaba)
        private void SeleccionarProveedor(string proveedor)
        {
            if (string.IsNullOrWhiteSpace(proveedor)) { this.cmbProveedor.SelectedIndex = -1; return; }
            if (!this.cmbProveedor.Items.Contains(proveedor)) this.cmbProveedor.Items.Add(proveedor);
            this.cmbProveedor.SelectedItem = proveedor;
        }

        private void ActivarNuevoProducto()
        {
            this.cmbProductos.Visible = false;
            this.txtNuevoProducto.Visible = true;
            this.txtNuevoProducto.Text = "";
            this.txtNuevoProducto.Focus();
            this.btnNuevo.Visible = false;
            this.btnCancelar.Visible = true;
            esProductoNuevo = true;

            // ✅ Habilitar COSTO y PRECIO para producto nuevo
            Panel panelPrincipal = this.Controls[0] as Panel;
            foreach (Control ctrl in panelPrincipal.Controls)
            {
                if (ctrl is TextBox tb)
                {
                    if (tb.Name == "txtCosto" || tb.Name == "txtPrecio")
                    {
                        tb.ReadOnly = false;
                        tb.ForeColor = Color.White;
                        tb.Text = "";
                    }
                }
                if (ctrl is Label lbl)
                {
                    if (lbl.Text == "Costo por Unidad:" || lbl.Text == "Precio por Unidad (Venta):")
                    {
                        lbl.ForeColor = Color.White;  // Blanco = obligatorio ingresar
                    }
                }
            }
        }

        private void CancelarNuevoProducto()
        {
            this.cmbProductos.Visible = true;
            this.txtNuevoProducto.Visible = false;
            this.btnNuevo.Visible = true;
            this.btnCancelar.Visible = false;
            this.cmbProductos.SelectedIndex = -1;
            esProductoNuevo = false;
        }

        // ✅ NUEVA FUNCIÓN: Cargar datos del producto seleccionado
        private void CargarDatosProductoSeleccionado()
        {
            try
            {
                if (this.cmbProductos.SelectedIndex >= 0 && productosExistentes.Rows.Count > this.cmbProductos.SelectedIndex)
                {
                    DataRow producto = productosExistentes.Rows[this.cmbProductos.SelectedIndex];
                    Panel panelPrincipal = this.Controls[0] as Panel;

                    // Buscar los campos de texto
                    TextBox txtCosto = null;
                    TextBox txtPrecio = null;
                    Label labelCosto = null;
                    Label labelPrecio = null;

                    foreach (Control ctrl in panelPrincipal.Controls)
                    {
                        if (ctrl is TextBox tb)
                        {
                            if (tb.Name == "txtCosto")
                                txtCosto = tb;
                            if (tb.Name == "txtPrecio")
                                txtPrecio = tb;
                        }
                        if (ctrl is Label lbl)
                        {
                            if (lbl.Text == "Costo por Unidad:")
                                labelCosto = lbl;
                            if (lbl.Text == "Precio por Unidad (Venta):")
                                labelPrecio = lbl;
                        }
                    }

                    if (txtCosto != null && txtPrecio != null)
                    {
                        // ✅ Cargar COSTO del producto existente
                        decimal costo = BaseDatos.ADecimal(producto["Costo"].ToString());
                        txtCosto.Text = costo.ToString("F2");
                        txtCosto.ReadOnly = false;  // ✅ EDITABLE
                        txtCosto.ForeColor = Color.White;

                        // ✅ Cargar PRECIO del producto existente
                        decimal precio = BaseDatos.ADecimal(producto["Precio"].ToString());
                        txtPrecio.Text = precio.ToString("F2");
                        txtPrecio.ReadOnly = false;  // ✅ EDITABLE
                        txtPrecio.ForeColor = Color.White;

                        // Cambiar color de etiquetas para indicar que vienen del producto
                        if (labelCosto != null)
                            labelCosto.ForeColor = Color.FromArgb(200, 200, 100);  // Amarillo
                        if (labelPrecio != null)
                            labelPrecio.ForeColor = Color.FromArgb(200, 200, 100);  // Amarillo
                    }

                    // Cargar Proveedor (en el combo) y Camión del producto existente
                    CancelarNuevoProveedor(); // asegurar modo combo
                    string provProd = producto["Proveedor"] == DBNull.Value ? "" : producto["Proveedor"].ToString();
                    SeleccionarProveedor(provProd);
                    var cm = panelPrincipal.Controls.Find("txtCamion", true);
                    if (cm.Length > 0)
                        cm[0].Text = producto["Camion"] == DBNull.Value ? "" : producto["Camion"].ToString();
                }
            }
            catch { }
        }

        // Agrega un tipo de calidad al catálogo (o lo reactiva si existía).
        private void AgregarTipoCatalogo(TextBox txtNuevoTipo)
        {
            string nombre = txtNuevoTipo.Text.Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escriba el nombre del tipo.", "Nuevo tipo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                var existe = BaseDatos.Consultar(
                    "SELECT Id FROM Tipos WHERE LOWER(Nombre) = LOWER(@n) LIMIT 1;",
                    new Dictionary<string, object> { { "@n", nombre } });
                if (existe.Rows.Count > 0)
                {
                    long id = Convert.ToInt64(existe.Rows[0]["Id"]);
                    BaseDatos.EjecutarComando("UPDATE Tipos SET Activo = 1 WHERE Id = @id;",
                        new Dictionary<string, object> { { "@id", id } });
                    MessageBox.Show($"El tipo \"{nombre}\" ya existe (no se duplica).", "Tipos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Límite de tipos: los 4 base + los que agregue el usuario, hasta MaxTipos.
                    int activos = BaseDatos.TiposActivos().Count;
                    if (activos >= BaseDatos.MaxTipos)
                    {
                        MessageBox.Show(
                            $"Ya hay {activos} tipos y el máximo es {BaseDatos.MaxTipos}.\n\n" +
                            "Para agregar uno nuevo, primero elimina alguno de los tipos adicionales " +
                            "en VER PRODUCTOS (los 4 base no se pueden quitar).\n\n" +
                            "Se limita a " + BaseDatos.MaxTipos + " para que la tabla siga viéndose bien.",
                            "Límite de tipos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    long orden = Convert.ToInt64(BaseDatos.EjecutarEscalar("SELECT COALESCE(MAX(Orden),0)+1 FROM Tipos;"));
                    BaseDatos.EjecutarComando("INSERT INTO Tipos (Nombre, Activo, Orden) VALUES (@n, 1, @o);",
                        new Dictionary<string, object> { { "@n", nombre }, { "@o", orden } });
                    MessageBox.Show($"Tipo \"{nombre}\" agregado ({activos + 1} de {BaseDatos.MaxTipos}).\n\n" +
                        "Ya aparece al vender y como columna en VER PRODUCTOS (vuelve a abrir esa pantalla).",
                        "Tipos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                txtNuevoTipo.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar el tipo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ValidarDecimalesUnidad(TextBox txtCantidad, ComboBox cmbUnidad)
        {
            string unidad = cmbUnidad.SelectedItem.ToString();

            // Solo Piezas no permite decimales
            if (unidad == "Piezas")
            {
                if (decimal.TryParse(txtCantidad.Text, out decimal valor))
                {
                    txtCantidad.Text = ((int)valor).ToString();
                }
            }
        }

        private void GuardarProducto(ComboBox cmbProductos, TextBox txtNuevoProducto, TextBox txtCantidad, ComboBox cmbUnidad, TextBox txtCosto, TextBox txtPrecio, TextBox txtCamion, Panel panelPrincipal)
        {
            // El texto del combo trae "(proveedor · lote)"; la descripción real viene del renglón.
            string descripcion;
            if (esProductoNuevo)
                descripcion = txtNuevoProducto.Text.Trim();
            else if (cmbProductos.SelectedIndex >= 0 && cmbProductos.SelectedIndex < productosExistentes.Rows.Count)
                descripcion = productosExistentes.Rows[cmbProductos.SelectedIndex]["Descripcion"].ToString();
            else
                descripcion = cmbProductos.SelectedItem?.ToString() ?? "";

            if (string.IsNullOrEmpty(descripcion))
            {
                MessageBox.Show("Seleccione o ingrese una descripción", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Si es un producto NUEVO escrito a mano, avisar si se parece a uno ya registrado
            // (evita tener "Papaya" y "Papayas" como productos distintos que se ven repetidos).
            if (esProductoNuevo && ProductoSimilarExistente(descripcion, out string prodParecido))
            {
                DialogResult rp = MessageBox.Show(
                    $"Ya existe un producto parecido: \"{prodParecido}\".\n\n" +
                    $"SÍ  = usar el existente \"{prodParecido}\" (recomendado, evita duplicados).\n" +
                    $"NO  = registrar \"{descripcion}\" como uno NUEVO.\n" +
                    "CANCELAR = volver sin guardar.",
                    "Producto parecido", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);
                if (rp == DialogResult.Cancel) return;
                if (rp == DialogResult.Yes) descripcion = prodParecido;
            }

            if (!decimal.TryParse(txtCantidad.Text, out decimal cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // El costo es OPCIONAL: si se deja en blanco se guarda como 0
            decimal costo = 0;
            if (!string.IsNullOrWhiteSpace(txtCosto.Text) &&
                (!decimal.TryParse(txtCosto.Text, out costo) || costo < 0))
            {
                MessageBox.Show("Ingrese un costo válido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // El precio ahora es OPCIONAL: si se deja en blanco se guarda como 0
            decimal precio = 0;
            if (!string.IsNullOrWhiteSpace(txtPrecio.Text) &&
                (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0))
            {
                MessageBox.Show("Ingrese un precio válido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string proveedor = ObtenerProveedor();
            string camion = txtCamion.Text.Trim();

            // Si es un proveedor NUEVO (escrito a mano), avisar si se parece a uno ya existente
            // (misma palabra pero con mayúsculas/minúsculas distintas o con números/espacios al inicio/fin)
            if (esProveedorNuevo && !string.IsNullOrWhiteSpace(proveedor)
                && ProveedorSimilarExistente(proveedor, out string parecido))
            {
                DialogResult rp = MessageBox.Show(
                    $"Ya existe un proveedor parecido: \"{parecido}\".\n\n" +
                    $"SÍ  = registrar \"{proveedor}\" como uno NUEVO.\n" +
                    $"NO  = usar el existente \"{parecido}\" (evita información repetida).\n" +
                    "CANCELAR = volver sin guardar.",
                    "Proveedor parecido", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (rp == DialogResult.Cancel) return;
                if (rp == DialogResult.No)
                {
                    // Usar el proveedor que ya existe en lugar de crear la variación
                    proveedor = parecido;
                    CancelarNuevoProveedor();
                    SeleccionarProveedor(parecido);
                }
                // Sí: continúa con el proveedor nuevo tal cual
            }

            try
            {
                // El número se convierte a kilos y la unidad guardada se normaliza:
                // Toneladas/Gramos/Kilos -> "Kilos"; solo Piezas se conserva.
                string unidadCaptura = cmbUnidad.SelectedItem.ToString();
                decimal cantidadBase = Unidades.AKilos(cantidad, unidadCaptura);
                string unidadSeleccionada = Unidades.Normalizar(unidadCaptura);

                // ===== Deuda con el proveedor por esta compra =====
                // "Se le pagó todo" marcado => deuda 0. Si no, se toma lo escrito;
                // si se deja en blanco, se asume que se le debe TODO (no se pagó nada).
                decimal totalCompra = cantidadBase * costo;
                decimal deudaProveedor = 0;
                if (!this.chkPagadoProv.Checked)
                {
                    string td = (this.txtDeudaProv.Text ?? "").Trim();
                    if (string.IsNullOrEmpty(td)) deudaProveedor = totalCompra;
                    else if (!decimal.TryParse(td, out deudaProveedor) || deudaProveedor < 0)
                    {
                        MessageBox.Show("Ingrese cuánto se le debe al proveedor (o marque \"Se le pagó todo\").",
                            "Deuda proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (totalCompra > 0 && deudaProveedor > totalCompra)
                    {
                        MessageBox.Show($"La deuda (${deudaProveedor:F2}) no puede ser mayor que el total de la compra (${totalCompra:F2}).",
                            "Deuda proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // ===== UN RENGLÓN POR LOTE =====
                // Se busca un renglón EXACTO: mismo nombre + proveedor + lote + unidad.
                // Solo en ese caso se suma la cantidad; si el proveedor o el lote cambian,
                // es un RENGLÓN NUEVO (un lote nuevo) y el peso NO se junta con otros lotes.
                var exacto = BaseDatos.Consultar(
                    @"SELECT Id FROM Productos WHERE Activo = 1
                        AND LOWER(Descripcion) = LOWER(@desc)
                        AND IFNULL(Proveedor,'') = @prov
                        AND IFNULL(Camion,'') = @cam
                        AND Unidad = @unidad LIMIT 1;",
                    new Dictionary<string, object>
                    {
                        { "@desc", descripcion }, { "@prov", proveedor ?? "" },
                        { "@cam", camion ?? "" }, { "@unidad", unidadSeleccionada }
                    });

                if (exacto.Rows.Count > 0 && esProductoNuevo == false)
                {
                    // Mismo producto + proveedor + lote: se suma la cantidad a ese renglón.
                    DialogResult r = MessageBox.Show(
                        $"Ya existe '{descripcion}' con ese proveedor y ese lote.\n¿Desea SUMAR la cantidad a ese lote?",
                        "Lote existente", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes) return;

                    long id = Convert.ToInt64(exacto.Rows[0]["Id"]);
                    BaseDatos.EjecutarComando(
                        "UPDATE Productos SET Cantidad = Cantidad + @cant, InicialKg = InicialKg + @cant, DeudaProveedor = DeudaProveedor + @deuda, Fecha = datetime('now','localtime') WHERE Id = @id;",
                        new Dictionary<string, object> { { "@cant", cantidadBase }, { "@deuda", deudaProveedor }, { "@id", id } });
                }
                else
                {
                    // Proveedor y/o lote distinto (o producto nuevo) = renglón nuevo (lote nuevo).
                    InsertarProducto(descripcion, precio, costo, cantidadBase, unidadSeleccionada, proveedor, camion, deudaProveedor);
                }

                MessageBox.Show("Producto registrado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Limpiar formulario
                CargarProductosExistentes();
                CargarProveedores();          // refrescar por si se agregó un proveedor nuevo
                CancelarNuevoProveedor();
                cmbProductos.SelectedIndex = -1;
                cmbProveedor.SelectedIndex = -1;
                txtCantidad.Text = "";
                txtCosto.Text = "";
                txtPrecio.Text = "";
                cmbUnidad.SelectedIndex = 1;
                this.chkPagadoProv.Checked = true;
                this.txtDeudaProv.Text = "";
                esProductoNuevo = false;

                // Si estaba en modo nuevo, volver al combo
                if (txtNuevoProducto.Visible)
                {
                    CancelarNuevoProducto();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Inserta el producto y devuelve su Id (para poder crearle el lote).
        private long InsertarProducto(string descripcion, decimal precio, decimal costo, decimal cantidad, string unidad, string proveedor, string camion, decimal deudaProveedor = 0)
        {
            BaseDatos.EjecutarComando(
                @"INSERT INTO Productos (Descripcion, Precio, Costo, Cantidad, InicialKg, Unidad, Proveedor, Camion, DeudaProveedor)
                  VALUES (@desc, @precio, @costo, @cant, @cant, @unidad, @prov, @cam, @deuda);",
                new Dictionary<string, object>
                {
                    { "@desc", descripcion },
                    { "@precio", precio },
                    { "@costo", costo },
                    { "@cant", cantidad },
                    { "@unidad", unidad },
                    { "@prov", proveedor },
                    { "@cam", camion },
                    { "@deuda", deudaProveedor }
                });

            object idObj = BaseDatos.EjecutarEscalar(
                "SELECT Id FROM Productos WHERE Descripcion = @desc AND Unidad = @unidad ORDER BY Id DESC LIMIT 1;",
                new Dictionary<string, object> { { "@desc", descripcion }, { "@unidad", unidad } });
            return (idObj == null || idObj == DBNull.Value) ? -1 : Convert.ToInt64(idObj);
        }

        // Crea el lote (proveedor + nombre de lote) para un producto, o le suma cantidad si ya existe ese mismo lote.
        private void AgregarOActualizarLote(long productoId, string proveedor, string lote, decimal cantidad)
        {
            if (productoId <= 0 || cantidad <= 0) return;
            string prov = proveedor ?? "";
            string lot = string.IsNullOrWhiteSpace(lote) ? "Lote inicial" : lote.Trim();

            var existe = BaseDatos.Consultar(
                "SELECT Id FROM Lotes WHERE ProductoId = @p AND IFNULL(Proveedor,'') = @prov AND IFNULL(Lote,'') = @lote AND Activo = 1 LIMIT 1;",
                new Dictionary<string, object> { { "@p", productoId }, { "@prov", prov }, { "@lote", lot } });

            if (existe.Rows.Count > 0)
            {
                long loteId = Convert.ToInt64(existe.Rows[0]["Id"]);
                BaseDatos.EjecutarComando(
                    "UPDATE Lotes SET Cantidad = Cantidad + @c WHERE Id = @id;",
                    new Dictionary<string, object> { { "@c", cantidad }, { "@id", loteId } });
            }
            else
            {
                BaseDatos.EjecutarComando(
                    @"INSERT INTO Lotes (ProductoId, Proveedor, Lote, Cantidad, Fecha)
                      VALUES (@p, @prov, @lote, @c, datetime('now','localtime'));",
                    new Dictionary<string, object> { { "@p", productoId }, { "@prov", prov }, { "@lote", lot }, { "@c", cantidad } });
            }
        }

        // Función para mostrar el formato correcto (Kg o Gramos)
        private string MostrarCantidadFormato(decimal cantidadEnKilos, string unidad)
        {
            // Si es Piezas, mostrar sin decimales
            if (unidad == "Piezas")
            {
                return $"{(int)cantidadEnKilos} piezas";
            }

            // Si es menos de 1 kilo, mostrar en gramos
            if (cantidadEnKilos < 1)
            {
                int gramos = (int)(cantidadEnKilos * 1000);
                return $"{gramos} g";
            }

            // Si es 1 kilo o más, mostrar en kilos
            return $"{cantidadEnKilos:F2} kg";
        }
    }
}