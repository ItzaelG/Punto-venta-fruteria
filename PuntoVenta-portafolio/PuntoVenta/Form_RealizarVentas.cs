using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.Data.Sqlite;

namespace PuntoVenta
{
    public partial class Form_RealizarVentas : Form
    {
        private string usuarioActual;
        private DataTable listaProductos = new DataTable();
        private List<dynamic> carrito = new List<dynamic>();
        private decimal totalVenta = 0;
        private string ultimoFolio = "";
        private string ultimoCliente = "";
        private string ultimaFecha = "";
        private string ultimaFormaPago = "";
        private decimal montoPagadoInicial = 0;
        // Efectivo recibido y cambio para el ticket que se está imprimiendo (solo ventas en Efectivo)
        private decimal efectivoRecibidoTicket = 0;
        private decimal cambioTicket = 0;
        private PrintDocument printDocument = new PrintDocument();
        private Dictionary<string, decimal> diccionarioTaras = new Dictionary<string, decimal>();

        // Cliente fijo del carrito (no se pueden mezclar clientes en una misma venta)
        private string clienteCarrito = "";
        // Contenido y total del ticket que se está imprimiendo (una venta = una forma de pago)
        private List<dynamic> itemsTicket = new List<dynamic>();
        private decimal totalTicket = 0;

        // Item del combo de lotes en ventas (Id = -1 significa FIFO / más antiguo)
        private class ItemLote
        {
            public long Id;
            public string Texto = "";
            public override string ToString() => Texto;
        }

        // ===== Asistente rápido de venta (botón INICIAL) =====
        // Mientras está activo, este handler recibe TODAS las teclas (F9/Enter/Esc/1-9).
        private Action<KeyEventArgs> asistenteKeyHandler = null;

        // Referencia al botón AGREGAR para poder enfocarlo (al terminar el asistente) y
        // dispararlo con Enter (cualquiera de los dos Enter del teclado).
        private Button _btnAgregar = null;

        // Un paso del asistente: o muestra opciones (botones 1-9) o pide escribir un dato.
        private class PasoAsistente
        {
            public string Titulo;
            public bool EsOpciones;
            public Func<List<string>> Opciones;   // opciones a mostrar (EsOpciones)
            public Action<int> AlElegir;           // qué hacer con la opción elegida
            public Func<string> TextoInicial;      // valor previo del campo (entrada)
            public Action<string> AlConfirmar;     // guardar lo escrito (entrada)
            public bool Obligatorio;               // entrada no puede quedar vacía
        }

        public Form_RealizarVentas(string usuario = "")
        {
            InitializeComponent();
            usuarioActual = usuario;
            AsegurarTablaPrecios();
            VerificarReinicioPrecios();
            CargarTaras();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            printDocument.PrintPage += PrintDocument_PrintPage;
        }

        // Cuando el asistente (INICIAR) está activo, capturamos Enter/Esc/números aquí.
        // ProcessCmdKey recibe las "teclas de diálogo" (Enter, incluido el del teclado numérico)
        // SIEMPRE, aunque el foco esté en un botón o en una caja de texto — así el Enter nunca falla.
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (asistenteKeyHandler != null)
            {
                var e = new KeyEventArgs(keyData);
                asistenteKeyHandler(e);
                if (e.Handled) return true;
            }

            // Con el foco en AGREGAR (p. ej. al terminar el asistente), Enter/Return —de
            // cualquiera de los dos teclados, ambos llegan como Keys.Return— lo dispara.
            if (keyData == Keys.Return && _btnAgregar != null && _btnAgregar.Focused)
            {
                _btnAgregar.PerformClick();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal - MÁS PEQUEÑA
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Realizar Ventas";
            this.Size = new Size(1400, 750);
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
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(20);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "PUNTO DE VENTA";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(430, 5);
            panelPrincipal.Controls.Add(labelTitulo);

            // Leyenda del modelo: todo sale de PRIMERA.
            Label lblModelo = new Label();
            lblModelo.Text = "Líneas independientes · cada tipo conserva lo que se eligió; todo sale del general (precios del día)";
            lblModelo.ForeColor = Color.FromArgb(200, 225, 255);
            lblModelo.Font = new Font("Arial", 9, FontStyle.Italic);
            lblModelo.AutoSize = true;
            lblModelo.Location = new Point(20, 12);
            panelPrincipal.Controls.Add(lblModelo);

            // ===== FILA 1: captura de la venta =====
            // ---- Cliente (combo con búsqueda + botón "+" a la izquierda para registrar) ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Cliente", 56));

            ComboBox cmbCliente = new ComboBox();
            cmbCliente.Name = "cmbCliente";
            cmbCliente.BackColor = Color.FromArgb(70, 130, 220);
            cmbCliente.ForeColor = Color.White;
            cmbCliente.Size = new Size(150, 36);
            cmbCliente.Location = new Point(56, 64);   // corrido a la derecha; el "+" va a su izquierda
            cmbCliente.Font = new Font("Arial", 11);
            cmbCliente.DropDownStyle = ComboBoxStyle.DropDown;          // editable = escribir/buscar
            cmbCliente.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbCliente.AutoCompleteSource = AutoCompleteSource.ListItems;
            CargarClientes(cmbCliente);
            cmbCliente.Text = "Venta General";
            panelPrincipal.Controls.Add(cmbCliente);

            Button btnNuevoCliente = new Button();
            btnNuevoCliente.Name = "btnNuevoCliente";
            btnNuevoCliente.Text = "+";
            btnNuevoCliente.BackColor = Color.FromArgb(100, 200, 100);
            btnNuevoCliente.ForeColor = Color.White;
            btnNuevoCliente.Font = new Font("Arial", 12, FontStyle.Bold);
            btnNuevoCliente.Size = new Size(32, 36);
            btnNuevoCliente.Location = new Point(20, 64);   // a la IZQUIERDA del campo de cliente
            btnNuevoCliente.FlatStyle = FlatStyle.Flat;
            btnNuevoCliente.FlatAppearance.BorderSize = 0;
            btnNuevoCliente.Cursor = Cursors.Hand;
            btnNuevoCliente.Click += (sender, e) => RegistrarClienteDesdeCombo(cmbCliente);
            panelPrincipal.Controls.Add(btnNuevoCliente);

            // ---- Producto ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Producto", 212));

            ComboBox cmbProductos = new ComboBox();
            cmbProductos.Name = "cmbProductos";
            cmbProductos.BackColor = Color.FromArgb(70, 130, 220);
            cmbProductos.ForeColor = Color.White;
            cmbProductos.Size = new Size(180, 36);
            cmbProductos.Location = new Point(212, 64);
            cmbProductos.Font = new Font("Arial", 11);
            cmbProductos.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductos.DropDownHeight = 80;
            CargarProductos(cmbProductos);
            panelPrincipal.Controls.Add(cmbProductos);

            // ---- Peso Bruto ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Peso (kg)", 400));

            TextBox txtPesoBruto = new TextBox();
            txtPesoBruto.Name = "txtPesoBruto";
            txtPesoBruto.BackColor = Color.FromArgb(70, 130, 220);
            txtPesoBruto.ForeColor = Color.White;
            txtPesoBruto.BorderStyle = BorderStyle.FixedSingle;
            txtPesoBruto.Size = new Size(100, 36);
            txtPesoBruto.Location = new Point(400, 64);
            txtPesoBruto.Font = new Font("Arial", 11);
            txtPesoBruto.PlaceholderText = "1.5=1k500g";
            txtPesoBruto.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            panelPrincipal.Controls.Add(txtPesoBruto);

            // ---- Precio $/kg (base) — junto a Peso; es el precio de la venta por defecto ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Precio $", 505));

            TextBox txtPrecio = new TextBox();
            txtPrecio.Name = "txtPrecio";
            txtPrecio.BackColor = Color.FromArgb(70, 130, 220);
            txtPrecio.ForeColor = Color.White;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Size = new Size(85, 36);
            txtPrecio.Location = new Point(505, 64);
            txtPrecio.Font = new Font("Arial", 11);
            txtPrecio.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            panelPrincipal.Controls.Add(txtPrecio);

            // ---- Tara (caja predefinida) ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Tara", 600));

            ComboBox cmbTaras = new ComboBox();
            cmbTaras.Name = "cmbTaras";
            cmbTaras.BackColor = Color.FromArgb(70, 130, 220);
            cmbTaras.ForeColor = Color.White;
            cmbTaras.Size = new Size(120, 36);
            cmbTaras.Location = new Point(600, 64);
            cmbTaras.Font = new Font("Arial", 10);
            cmbTaras.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTaras.Items.Add("Sin tara");
            // "plastico" va justo debajo de "Sin tara" (es la caja más usada); el resto alfabético.
            var tarasOrdenadas = diccionarioTaras.Keys
                .Where(t => t != "Sin tara")
                .OrderBy(t => (t.ToLower().Contains("plastico") || t.ToLower().Contains("plástico")) ? 0 : 1)
                .ThenBy(t => t);
            foreach (var tara in tarasOrdenadas) cmbTaras.Items.Add(tara);
            cmbTaras.SelectedIndex = -1;   // vacío por default = sin tara
            panelPrincipal.Controls.Add(cmbTaras);

            // ---- # Cajas ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Cajas", 730));

            TextBox txtCajas = new TextBox();
            txtCajas.Name = "txtCajas";
            txtCajas.BackColor = Color.FromArgb(70, 130, 220);
            txtCajas.ForeColor = Color.White;
            txtCajas.BorderStyle = BorderStyle.FixedSingle;
            txtCajas.Size = new Size(55, 36);
            txtCajas.Location = new Point(730, 64);
            txtCajas.Font = new Font("Arial", 11);
            txtCajas.Text = "";
            txtCajas.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
            };
            panelPrincipal.Controls.Add(txtCajas);

            // ---- Forma de pago ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Forma", 795));

            ComboBox cmbFormaPago = new ComboBox();
            cmbFormaPago.Name = "cmbFormaPago";
            cmbFormaPago.BackColor = Color.FromArgb(70, 130, 220);
            cmbFormaPago.ForeColor = Color.White;
            cmbFormaPago.Size = new Size(130, 36);
            cmbFormaPago.Location = new Point(795, 64);
            cmbFormaPago.Font = new Font("Arial", 11);
            cmbFormaPago.Items.Add("Efectivo");
            cmbFormaPago.Items.Add("Crédito");
            cmbFormaPago.Items.Add("Abono");
            cmbFormaPago.SelectedIndex = 0;
            cmbFormaPago.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPrincipal.Controls.Add(cmbFormaPago);

            // ---- Cajas prestadas al cliente (subido a la fila 1) ----
            panelPrincipal.Controls.Add(CrearEtiqueta("Cajas prest.", 935));

            TextBox txtCajasPrestadas = new TextBox();
            txtCajasPrestadas.Name = "txtCajasPrestadas";
            txtCajasPrestadas.BackColor = Color.FromArgb(70, 130, 220);
            txtCajasPrestadas.ForeColor = Color.White;
            txtCajasPrestadas.BorderStyle = BorderStyle.FixedSingle;
            txtCajasPrestadas.Size = new Size(90, 36);
            txtCajasPrestadas.Location = new Point(935, 64);
            txtCajasPrestadas.Font = new Font("Arial", 11);
            txtCajasPrestadas.PlaceholderText = "0";
            txtCajasPrestadas.KeyPress += (sender, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            panelPrincipal.Controls.Add(txtCajasPrestadas);

            // ===== SEGUNDA FILA DE CAPTURA (y ~120): solo Proveedor, Lote y Agregar =====
            // ---- Proveedor del lote a descontar ----
            panelPrincipal.Controls.Add(new Label { Text = "Proveedor", ForeColor = Color.White, Font = new Font("Arial", 8), AutoSize = true, Location = new Point(20, 101) });

            ComboBox cmbProveedorVenta = new ComboBox();
            cmbProveedorVenta.Name = "cmbProveedorVenta";
            cmbProveedorVenta.BackColor = Color.FromArgb(70, 130, 220);
            cmbProveedorVenta.ForeColor = Color.White;
            cmbProveedorVenta.Size = new Size(200, 34);
            cmbProveedorVenta.Location = new Point(20, 120);
            cmbProveedorVenta.Font = new Font("Arial", 10);
            cmbProveedorVenta.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPrincipal.Controls.Add(cmbProveedorVenta);

            // ---- Lote a descontar (vacío/(más antiguo) = FIFO por fecha) ----
            panelPrincipal.Controls.Add(new Label { Text = "Lote", ForeColor = Color.White, Font = new Font("Arial", 8), AutoSize = true, Location = new Point(235, 101) });

            ComboBox cmbLoteVenta = new ComboBox();
            cmbLoteVenta.Name = "cmbLoteVenta";
            cmbLoteVenta.BackColor = Color.FromArgb(70, 130, 220);
            cmbLoteVenta.ForeColor = Color.White;
            cmbLoteVenta.Size = new Size(230, 34);
            cmbLoteVenta.Location = new Point(235, 120);
            cmbLoteVenta.Font = new Font("Arial", 10);
            cmbLoteVenta.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPrincipal.Controls.Add(cmbLoteVenta);

            // ---- Botón Agregar ----
            Button btnAgregar = new Button();
            btnAgregar.Text = "AGREGAR";
            btnAgregar.BackColor = Color.FromArgb(50, 150, 255);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnAgregar.Size = new Size(150, 38);
            btnAgregar.Location = new Point(490, 119);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Click += (sender, e) => AgregarAlCarrito(cmbProductos, txtPrecio, txtPesoBruto, cmbTaras, txtCajas, cmbCliente, cmbFormaPago, panelPrincipal);
            AgregarEfecto3D(btnAgregar);
            panelPrincipal.Controls.Add(btnAgregar);
            _btnAgregar = btnAgregar;   // para enfocarlo/dispararlo con Enter tras el asistente

            // Indicador en vivo: cuánto hay disponible (general) del producto elegido.
            Label lblDisponible = new Label();
            lblDisponible.Name = "lblDisponible";
            lblDisponible.ForeColor = Color.FromArgb(255, 220, 120);
            lblDisponible.Font = new Font("Arial", 10, FontStyle.Bold);
            lblDisponible.AutoSize = true;
            lblDisponible.Location = new Point(655, 128);
            panelPrincipal.Controls.Add(lblDisponible);

            // Botón PRECIOS DEL DÍA (pizarrón): fija el precio por tipo; al vender se autollena.
            Button btnPizarron = new Button();
            btnPizarron.Text = "PRECIOS DEL DÍA";
            btnPizarron.BackColor = Color.FromArgb(230, 170, 60);
            btnPizarron.ForeColor = Color.White;
            btnPizarron.Font = new Font("Arial", 10, FontStyle.Bold);
            btnPizarron.Size = new Size(170, 38);
            btnPizarron.Location = new Point(850, 116);
            btnPizarron.FlatStyle = FlatStyle.Flat;
            btnPizarron.FlatAppearance.BorderSize = 0;
            btnPizarron.Cursor = Cursors.Hand;
            btnPizarron.Click += (sender, e) => AbrirPizarron(panelPrincipal);
            AgregarEfecto3D(btnPizarron);
            panelPrincipal.Controls.Add(btnPizarron);

            // ===== Recarga de proveedores/lotes según el producto elegido =====
            void RefrescarLotesVenta()
            {
                cmbLoteVenta.Items.Clear();
                cmbLoteVenta.Items.Add(new ItemLote { Id = -1, Texto = "(más antiguo)" });
                cmbLoteVenta.SelectedIndex = 0;
                if (cmbProductos.SelectedIndex < 0 || cmbProductos.SelectedIndex >= listaProductos.Rows.Count) return;
                string nombre = listaProductos.Rows[cmbProductos.SelectedIndex]["Descripcion"].ToString();
                // Cada renglón de Productos con ese nombre es un lote.
                string sql = @"SELECT Id, IFNULL(Camion,'') AS L, Cantidad, date(Fecha) AS F FROM Productos
                               WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Cantidad > 0";
                var pars = new Dictionary<string, object> { { "@n", nombre } };
                if (cmbProveedorVenta.SelectedIndex > 0)
                {
                    sql += " AND IFNULL(Proveedor,'') = @prov";
                    pars["@prov"] = cmbProveedorVenta.SelectedItem.ToString();
                }
                sql += " ORDER BY Fecha ASC, Id ASC;";
                var lotes = BaseDatos.Consultar(sql, pars);
                foreach (DataRow r in lotes.Rows)
                {
                    cmbLoteVenta.Items.Add(new ItemLote
                    {
                        Id = Convert.ToInt64(r["Id"]),
                        Texto = $"{r["L"]} · {BaseDatos.ADecimal(r["Cantidad"].ToString()):0.##}kg · {r["F"]}"
                    });
                }
            }
            void RefrescarProveedoresVenta()
            {
                cmbProveedorVenta.Items.Clear();
                cmbProveedorVenta.Items.Add("(cualquiera)");
                cmbProveedorVenta.SelectedIndex = 0;
                if (cmbProductos.SelectedIndex >= 0 && cmbProductos.SelectedIndex < listaProductos.Rows.Count)
                {
                    string nombre = listaProductos.Rows[cmbProductos.SelectedIndex]["Descripcion"].ToString();
                    var provs = BaseDatos.Consultar(
                        "SELECT DISTINCT IFNULL(Proveedor,'') AS P FROM Productos WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Cantidad > 0 ORDER BY P;",
                        new Dictionary<string, object> { { "@n", nombre } });
                    foreach (DataRow r in provs.Rows)
                    {
                        string p = r["P"].ToString();
                        if (!string.IsNullOrWhiteSpace(p)) cmbProveedorVenta.Items.Add(p);
                    }
                }
                RefrescarLotesVenta();
            }
            cmbProductos.SelectedIndexChanged += (s, e) => { RefrescarProveedoresVenta(); ActualizarDisponiblePrimera(panelPrincipal); LlenarPrecioDelDia(panelPrincipal); };
            cmbProveedorVenta.SelectedIndexChanged += (s, e) => RefrescarLotesVenta();
            RefrescarProveedoresVenta();   // carga inicial
            ActualizarDisponiblePrimera(panelPrincipal);
            LlenarPrecioDelDia(panelPrincipal);

            // Enter en Cliente salta DIRECTO al producto (tipo de papaya) y abre la lista.
            // Antes el foco se quedaba atorado en el botón "+" de registrar cliente.
            cmbCliente.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    cmbProductos.Focus();
                    cmbProductos.BeginInvoke((Action)(() => cmbProductos.DroppedDown = true));
                }
            };

            // DataGridView Carrito - AJUSTADO
            DataGridView dgvCarrito = new DataGridView();
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.BackColor = Color.FromArgb(70, 130, 220);
            dgvCarrito.ForeColor = Color.White;
            dgvCarrito.Size = new Size(1240, 360);
            dgvCarrito.Location = new Point(20, 165);
            dgvCarrito.Font = new Font("Arial", 10);
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvCarrito.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvCarrito.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);
            dgvCarrito.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvCarrito.DefaultCellStyle.ForeColor = Color.White;
            dgvCarrito.GridColor = Color.FromArgb(50, 110, 190);
            dgvCarrito.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCarrito.RowTemplate.Height = 22;
            dgvCarrito.RowHeadersVisible = false;   // se quita la columnita vacía del selector

            dgvCarrito.Columns.Add("Cliente", "Cliente");
            dgvCarrito.Columns.Add("Producto", "Producto");
            dgvCarrito.Columns.Add("Bruto", "Peso Bruto");
            dgvCarrito.Columns.Add("Tara", "Tara");
            dgvCarrito.Columns.Add("Neto", "Peso Neto");
            dgvCarrito.Columns.Add("Precio", "Precio x Kg");
            dgvCarrito.Columns.Add("Total", "Total");
            dgvCarrito.Columns.Add("Forma", "Forma de pago");

            panelPrincipal.Controls.Add(dgvCarrito);

            // Panel para Total y botones (debajo de la tabla, con margen inferior)
            Panel panelBotones = new Panel();
            panelBotones.BackColor = Color.FromArgb(30, 100, 200);
            panelBotones.Size = new Size(1240, 160);
            panelBotones.Location = new Point(20, 540);
            panelPrincipal.Controls.Add(panelBotones);

            // Barra del TOTAL (estilo POS: grande y con fondo)
            Panel barraTotal = new Panel();
            barraTotal.BackColor = Color.FromArgb(20, 70, 150);
            barraTotal.Size = new Size(640, 60);
            barraTotal.Location = new Point(10, 5);
            panelBotones.Controls.Add(barraTotal);

            Label labelTotal = new Label();
            labelTotal.Text = "TOTAL: $0.00";
            labelTotal.Name = "labelTotal";
            labelTotal.ForeColor = Color.FromArgb(255, 215, 110);
            labelTotal.Font = new Font("Arial", 26, FontStyle.Bold);
            labelTotal.Location = new Point(14, 8);
            labelTotal.AutoSize = true;
            barraTotal.Controls.Add(labelTotal);

            // Botón COBRAR (grande, verde)
            Button btnCobrar = new Button();
            btnCobrar.Text = "COBRAR (F12)";
            btnCobrar.BackColor = Color.FromArgb(80, 200, 120);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Font = new Font("Arial", 15, FontStyle.Bold);
            btnCobrar.Size = new Size(300, 64);
            btnCobrar.Location = new Point(670, 3);
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.Click += (sender, e) => GuardarVenta(cmbCliente, dgvCarrito, panelPrincipal);
            AgregarEfecto3D(btnCobrar);
            panelBotones.Controls.Add(btnCobrar);

            // Botón Limpiar Carrito
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(100, 100, 100);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnLimpiar.Size = new Size(160, 64);
            btnLimpiar.Location = new Point(990, 3);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) => LimpiarCarrito(dgvCarrito, panelPrincipal, cmbCliente);
            AgregarEfecto3D(btnLimpiar);
            panelBotones.Controls.Add(btnLimpiar);

            // Botón Volver
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 11, FontStyle.Bold);
            btnVolver.Size = new Size(300, 44);
            btnVolver.Location = new Point(670, 72);   // justo debajo de COBRAR
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelBotones.Controls.Add(btnVolver);

            // ===== Sumar a DESPERDICIO rápido (campo kg + botón "+") =====
            // Descuenta esos kilos del general del producto elegido y los acumula en su Desperdicio.
            Label lblDesp = new Label
            {
                Text = "Desperdicio (kg):",
                ForeColor = Color.White,
                Font = new Font("Arial", 9, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(992, 80)
            };
            panelBotones.Controls.Add(lblDesp);

            TextBox txtDesperdicio = new TextBox
            {
                Name = "txtDesperdicio",
                BackColor = Color.FromArgb(70, 130, 220),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(120, 30),
                Location = new Point(992, 102),
                Font = new Font("Arial", 11),
                PlaceholderText = "kg"
            };
            txtDesperdicio.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
            panelBotones.Controls.Add(txtDesperdicio);

            Button btnMasDesp = new Button
            {
                Text = "+",
                BackColor = Color.FromArgb(230, 140, 60),
                ForeColor = Color.White,
                Font = new Font("Arial", 14, FontStyle.Bold),
                Size = new Size(48, 30),
                Location = new Point(1118, 102),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnMasDesp.FlatAppearance.BorderSize = 0;
            btnMasDesp.Click += (s, e) => SumarDesperdicioRapido(cmbProductos, cmbLoteVenta, txtDesperdicio, panelPrincipal);
            panelBotones.Controls.Add(btnMasDesp);

            // Enter dentro del campo también suma
            txtDesperdicio.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { e.Handled = true; e.SuppressKeyPress = true; btnMasDesp.PerformClick(); }
            };

            // Botón de ayuda "?" (arriba a la derecha)
            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Realizar Ventas",
                "REALIZAR VENTAS - ¿Cómo funciona?\r\n\r\n" +
                "CLIENTE: escribe o elige el cliente. El botón + registra uno nuevo.\r\n" +
                "PRODUCTO: elige el producto a vender.\r\n" +
                "PRECIO: precio por kilo (se puede editar).\r\n" +
                "PESO (kg): peso bruto pesado.\r\n" +
                "TARA: peso de la caja/empaque a descontar.\r\n" +
                "CAJAS: número de cajas.\r\n" +
                "FORMA DE PAGO: Efectivo, Crédito (no paga nada) o Abono (paga una parte).\r\n" +
                "CAJAS PRESTADAS: cajas que el cliente queda a deber; se suman a su cuenta " +
                "(requiere un cliente registrado).\r\n" +
                "PROVEEDOR / LOTE: de cuál lote descontar; en blanco = el más antiguo (FIFO).\r\n" +
                "AGREGAR: agrega el producto al carrito.\r\n\r\n" +
                "COBRAR: registra la venta e imprime o guarda el ticket.\r\n" +
                "LIMPIAR: vacía el carrito.\r\n" +
                "VOLVER AL MENÚ: regresa al menú.\r\n\r\n" +
                "ATAJOS:\r\n" +
                "F1 Cliente   F2 Producto   F3 Precio   F4 Peso   F5 Tara   F6 Cajas\r\n" +
                "F7 Forma   F8 Cajas prestadas   F9 Proveedor   F10 Lote   F11 Agregar   F12 Cobrar\r\n\r\n" +
                "Nota: no se pueden mezclar clientes distintos en una misma venta. " +
                "Si mezclas formas de pago, se generan tickets/ventas separados por forma.");

            // ===== Botón INICIAL (asistente guiado, debajo del "?") =====
            Button btnInicial = new Button();
            btnInicial.Text = "INICIAR";
            btnInicial.BackColor = Color.FromArgb(80, 200, 120);
            btnInicial.ForeColor = Color.White;
            btnInicial.Font = new Font("Arial", 10, FontStyle.Bold);
            btnInicial.Size = new Size(100, 34);
            btnInicial.Location = new Point(1155, 58);   // justo debajo del botón "?"
            btnInicial.FlatStyle = FlatStyle.Flat;
            btnInicial.FlatAppearance.BorderSize = 0;
            btnInicial.Cursor = Cursors.Hand;
            btnInicial.Click += (s, e) => IniciarAsistente();
            panelPrincipal.Controls.Add(btnInicial);
            btnInicial.BringToFront();

            // ===== Asistente guiado: pantallas pequeñas centradas, un campo a la vez =====
            void IniciarAsistente()
            {
                if (cmbProductos.Items.Count == 0)
                {
                    MessageBox.Show("No hay productos para vender.", "Asistente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Pasos en orden: Tipo → Peso → Precio → Tara → Cajas → Agregar
                var pasos = new List<PasoAsistente>
                {
                    new PasoAsistente {
                        Titulo = "Tipo de producto",
                        EsOpciones = true,
                        Opciones = () => cmbProductos.Items.Cast<object>().Select(o => o.ToString()).ToList(),
                        AlElegir = i => cmbProductos.SelectedIndex = i
                    },
                    new PasoAsistente {
                        Titulo = "Peso (kg)",
                        EsOpciones = false,
                        TextoInicial = () => txtPesoBruto.Text,
                        AlConfirmar = t => txtPesoBruto.Text = t,
                        Obligatorio = true
                    },
                    new PasoAsistente {
                        Titulo = "Precio por kilo ($)",
                        EsOpciones = false,
                        TextoInicial = () => txtPrecio.Text,
                        AlConfirmar = t => txtPrecio.Text = t,
                        Obligatorio = true
                    },
                    new PasoAsistente {
                        Titulo = "Tara",
                        EsOpciones = true,
                        Opciones = () => cmbTaras.Items.Cast<object>().Select(o => o.ToString()).ToList(),
                        AlElegir = i => cmbTaras.SelectedIndex = i
                    },
                    new PasoAsistente {
                        Titulo = "Número de cajas",
                        EsOpciones = false,
                        TextoInicial = () => txtCajas.Text,
                        AlConfirmar = t => txtCajas.Text = t,
                        Obligatorio = false
                    },
                    new PasoAsistente {
                        Titulo = "Proveedor",
                        EsOpciones = true,
                        // Sin la opción "(cualquiera)".
                        Opciones = () => cmbProveedorVenta.Items.Cast<object>().Select(o => o.ToString())
                                            .Where(s => s != "(cualquiera)").ToList(),
                        AlElegir = i =>
                        {
                            var ops = cmbProveedorVenta.Items.Cast<object>().Select(o => o.ToString())
                                        .Where(s => s != "(cualquiera)").ToList();
                            if (i >= 0 && i < ops.Count) cmbProveedorVenta.SelectedItem = ops[i]; // refresca lotes solo
                        }
                    },
                    new PasoAsistente {
                        Titulo = "Lote (Enter termina y llena los campos)",
                        EsOpciones = true,
                        Opciones = () => cmbLoteVenta.Items.Cast<object>().Select(o => o.ToString()).ToList(),
                        AlElegir = i => cmbLoteVenta.SelectedIndex = i
                    }
                };

                int paso = 0;

                Panel overlay = new Panel
                {
                    Bounds = new Rectangle(0, 0, panelPrincipal.ClientSize.Width, panelPrincipal.ClientSize.Height),
                    BackColor = Color.FromArgb(18, 60, 130)
                };
                panelPrincipal.Controls.Add(overlay);
                overlay.BringToFront();

                Panel card = new Panel
                {
                    Size = new Size(480, 350),
                    BackColor = Color.FromArgb(45, 110, 200),
                    BorderStyle = BorderStyle.FixedSingle
                };
                card.Location = new Point((overlay.Width - card.Width) / 2, (overlay.Height - card.Height) / 2 - 20);
                overlay.Controls.Add(card);

                Label lblPaso = new Label { ForeColor = Color.FromArgb(205, 225, 255), Font = new Font("Arial", 9), AutoSize = true, Location = new Point(18, 12) };
                card.Controls.Add(lblPaso);

                Label lblTitulo = new Label { ForeColor = Color.White, Font = new Font("Arial", 20, FontStyle.Bold), AutoSize = true, Location = new Point(18, 32) };
                card.Controls.Add(lblTitulo);

                Panel contenido = new Panel { Location = new Point(18, 78), Size = new Size(444, 215), BackColor = Color.Transparent };
                card.Controls.Add(contenido);

                Label lblAyudaK = new Label { ForeColor = Color.FromArgb(205, 225, 255), Font = new Font("Arial", 9), AutoSize = true, Location = new Point(18, 300) };
                card.Controls.Add(lblAyudaK);

                Button btnSiguiente = new Button
                {
                    Text = "Siguiente ▶",
                    Size = new Size(150, 38),
                    Location = new Point(312, 300),
                    BackColor = Color.FromArgb(80, 200, 120),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Arial", 11, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnSiguiente.FlatAppearance.BorderSize = 0;
                card.Controls.Add(btnSiguiente);

                TextBox entrada = null;

                void Cerrar()
                {
                    asistenteKeyHandler = null;
                    panelPrincipal.Controls.Remove(overlay);
                    overlay.Dispose();
                }

                void Finalizar()
                {
                    // Solo se llenan los campos de arriba y se cierra el asistente.
                    // NO se agrega al carrito: el usuario puede revisar/editar y dar AGREGAR.
                    Cerrar();
                    // El foco queda en AGREGAR: así Enter (cualquiera de los dos) lo dispara.
                    if (_btnAgregar != null)
                        this.BeginInvoke((Action)(() => _btnAgregar.Focus()));
                }

                void Mostrar()
                {
                    var p = pasos[paso];
                    lblPaso.Text = $"Paso {paso + 1} de {pasos.Count}";
                    lblTitulo.Text = p.Titulo;
                    contenido.Controls.Clear();
                    entrada = null;

                    if (p.EsOpciones)
                    {
                        var ops = p.Opciones();
                        int y = 0;
                        for (int i = 0; i < ops.Count; i++)
                        {
                            int idx = i;
                            var b = new Button
                            {
                                Text = (i < 9 ? $"{i + 1}.  " : "") + ops[i],
                                Size = new Size(428, 34),
                                Location = new Point(0, y),
                                BackColor = Color.FromArgb(60, 140, 230),
                                ForeColor = Color.White,
                                FlatStyle = FlatStyle.Flat,
                                Font = new Font("Arial", 12, FontStyle.Bold),
                                TextAlign = ContentAlignment.MiddleLeft,
                                Padding = new Padding(10, 0, 0, 0),
                                Cursor = Cursors.Hand
                            };
                            b.FlatAppearance.BorderSize = 0;
                            b.Click += (s2, e2) => this.BeginInvoke((Action)(() => Elegir(idx)));
                            contenido.Controls.Add(b);
                            y += 40;
                        }
                        btnSiguiente.Visible = false;
                        lblAyudaK.Text = "Elige con el mouse o teclas 1-9   •   Esc = cancelar";
                    }
                    else
                    {
                        entrada = new TextBox
                        {
                            Size = new Size(428, 44),
                            Location = new Point(0, 14),
                            BackColor = Color.White,
                            ForeColor = Color.Black,
                            Font = new Font("Arial", 22, FontStyle.Bold),
                            Text = p.TextoInicial?.Invoke() ?? ""
                        };
                        entrada.KeyPress += (s3, e3) =>
                        {
                            if (!char.IsDigit(e3.KeyChar) && e3.KeyChar != '.' && !char.IsControl(e3.KeyChar))
                                e3.Handled = true;
                        };
                        contenido.Controls.Add(entrada);
                        entrada.Focus();
                        entrada.SelectAll();
                        btnSiguiente.Visible = true;
                        lblAyudaK.Text = "Escribe y presiona Enter o F9   •   Esc = cancelar";
                    }
                }

                void Avanzar()
                {
                    var p = pasos[paso];
                    if (!p.EsOpciones)
                    {
                        string t = entrada?.Text.Trim() ?? "";
                        if (p.Obligatorio && string.IsNullOrWhiteSpace(t))
                        {
                            if (entrada != null) entrada.BackColor = Color.FromArgb(255, 190, 190);
                            return;
                        }
                        p.AlConfirmar?.Invoke(t);
                    }
                    if (paso >= pasos.Count - 1) { Finalizar(); return; }
                    paso++;
                    Mostrar();
                }

                void Elegir(int idx)
                {
                    var p = pasos[paso];
                    if (!p.EsOpciones) return;
                    var ops = p.Opciones();
                    if (idx < 0 || idx >= ops.Count) return;
                    p.AlElegir?.Invoke(idx);
                    if (paso >= pasos.Count - 1) { Finalizar(); return; }
                    paso++;
                    Mostrar();
                }

                btnSiguiente.Click += (s4, e4) => Avanzar();

                asistenteKeyHandler = (e) =>
                {
                    var p = pasos[paso];
                    if (e.KeyCode == Keys.Escape) { e.Handled = true; e.SuppressKeyPress = true; Cerrar(); return; }

                    if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F9)
                    {
                        e.Handled = true; e.SuppressKeyPress = true;
                        if (p.EsOpciones) Elegir(0);
                        else Avanzar();
                        return;
                    }

                    if (p.EsOpciones)
                    {
                        int n = -1;
                        if (e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D9) n = e.KeyCode - Keys.D1;
                        else if (e.KeyCode >= Keys.NumPad1 && e.KeyCode <= Keys.NumPad9) n = e.KeyCode - Keys.NumPad1;
                        if (n >= 0) { e.Handled = true; e.SuppressKeyPress = true; Elegir(n); }
                    }
                };

                Mostrar();
            }

            // ===== ATAJOS F1–F12: saltar directo a cada campo/acción =====
            this.KeyPreview = true;
            this.KeyDown += (s, e) =>
            {
                // Si el asistente está activo, él maneja todas las teclas.
                if (asistenteKeyHandler != null) { asistenteKeyHandler(e); return; }

                Control destino = null;
                switch (e.KeyCode)
                {
                    case Keys.F1: destino = cmbCliente; break;         // Cliente
                    case Keys.F2: destino = cmbProductos; break;       // Producto
                    case Keys.F3: destino = txtPrecio; break;          // Precio
                    case Keys.F4: destino = txtPesoBruto; break;       // Peso (kg)
                    case Keys.F5: destino = cmbTaras; break;           // Tara
                    case Keys.F6: destino = txtCajas; break;           // # Cajas
                    case Keys.F7: destino = cmbFormaPago; break;       // Forma de pago
                    case Keys.F8: destino = txtCajasPrestadas; break;  // Cajas prestadas
                    case Keys.F9: destino = cmbProveedorVenta; break;  // Proveedor
                    case Keys.F10: destino = cmbLoteVenta; break;      // Lote
                    case Keys.F11: destino = btnAgregar; break;        // Agregar
                    case Keys.F12: destino = btnCobrar; break;         // Cobrar
                }

                if (destino != null)
                {
                    // Si es un botón (F11 Agregar / F12 Cobrar), ejecutar la acción directamente
                    if (destino is Button boton)
                    {
                        boton.PerformClick();
                    }
                    else
                    {
                        destino.Focus();

                        // Si el campo es de opción múltiple, mostrar sus opciones
                        if (destino is ComboBox combo)
                        {
                            combo.BeginInvoke((Action)(() => combo.DroppedDown = true));
                        }
                    }

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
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
                btn.Location = new Point(btn.Location.X + 1, btn.Location.Y + 1);
                btn.Size = new Size(btn.Width - 2, btn.Height - 2);
            };

            btn.MouseUp += (sender, e) =>
            {
                btn.BackColor = colorClaro;
                btn.Location = new Point(btn.Location.X - 1, btn.Location.Y - 1);
                btn.Size = new Size(btn.Width + 2, btn.Height + 2);
            };
        }

        // ===== Helpers de la fila superior (etiquetas, precio, clientes) =====

        private Label CrearEtiqueta(string texto, int x)
        {
            return new Label
            {
                Text = texto,
                ForeColor = Color.White,
                Font = new Font("Arial", 8),
                AutoSize = true,
                Location = new Point(x, 45)
            };
        }

        // Manda kilos a Desperdicio desde la pantalla de ventas: descuenta del general del
        // producto seleccionado (lote elegido, o el más antiguo con existencia) y acumula en Desperdicio.
        private void SumarDesperdicioRapido(ComboBox cmbProductos, ComboBox cmbLoteVenta, TextBox txtDesperdicio, Panel panelPrincipal)
        {
            string txt = (txtDesperdicio.Text ?? "").Trim();
            if (string.IsNullOrEmpty(txt) || !decimal.TryParse(txt, out decimal kg) || kg <= 0)
            {
                MessageBox.Show("Escribe cuántos kilos van a desperdicio.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (cmbProductos.SelectedIndex < 0 || cmbProductos.SelectedIndex >= listaProductos.Rows.Count)
            {
                MessageBox.Show("Elige primero el producto.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string nombre = listaProductos.Rows[cmbProductos.SelectedIndex]["Descripcion"].ToString();

            // Lote destino: el que esté seleccionado, o el más antiguo con existencia (FIFO).
            long loteId = -1;
            if (cmbLoteVenta.SelectedItem is ItemLote il && il.Id > 0) loteId = il.Id;
            if (loteId <= 0)
            {
                object idObj = BaseDatos.EjecutarEscalar(
                    @"SELECT Id FROM Productos WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Cantidad > 0
                      ORDER BY Fecha ASC, Id ASC LIMIT 1;",
                    new Dictionary<string, object> { { "@n", nombre } });
                if (idObj != null && idObj != DBNull.Value) loteId = Convert.ToInt64(idObj);
            }
            if (loteId <= 0)
            {
                MessageBox.Show($"No hay existencia de {nombre} para mandar a desperdicio.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            object gen = BaseDatos.EjecutarEscalar("SELECT Cantidad FROM Productos WHERE Id = @id;",
                new Dictionary<string, object> { { "@id", loteId } });
            decimal general = (gen == null || gen == DBNull.Value) ? 0 : Convert.ToDecimal(gen);
            if (kg > general)
            {
                MessageBox.Show($"Solo hay {general:0.##} kg en el general de ese lote.\nNo se pueden mandar {kg:0.##} kg a desperdicio.",
                    "Sin existencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad - @kg WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.Parameters.AddWithValue("@id", loteId);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO ProductoTipos (ProductoId, Tipo, Kg) VALUES (@id, 'Desperdicio', @kg)
                                        ON CONFLICT(ProductoId, Tipo) DO UPDATE SET Kg = Kg + @kg;";
                    cmd.Parameters.AddWithValue("@id", loteId);
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.ExecuteNonQuery();
                }
                // Bitácora de desperdicio (para el Corte de Caja por periodo).
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO Desperdicios (ProductoId, Descripcion, Kg, Origen, Fecha)
                                        VALUES (@id, @desc, @kg, 'Venta', datetime('now','localtime'));";
                    cmd.Parameters.AddWithValue("@id", loteId);
                    cmd.Parameters.AddWithValue("@desc", nombre);
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();

                txtDesperdicio.Clear();
                ActualizarDisponiblePrimera(panelPrincipal);
                MessageBox.Show($"Se mandaron {kg:0.##} kg de {nombre} a Desperdicio.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar a desperdicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MostrarPrecioProducto(ComboBox cmbProductos, TextBox txtPrecio)
        {
            if (cmbProductos.SelectedIndex >= 0 && cmbProductos.SelectedIndex < listaProductos.Rows.Count)
            {
                decimal precio = BaseDatos.ADecimal(listaProductos.Rows[cmbProductos.SelectedIndex]["Precio"].ToString());
                txtPrecio.Text = precio.ToString("F2");
            }
        }

        private void CargarClientes(ComboBox cmb)
        {
            try
            {
                cmb.Items.Clear();
                var tabla = BaseDatos.Consultar("SELECT Nombre FROM Clientes WHERE Activo = 1 ORDER BY Nombre;");
                foreach (DataRow fila in tabla.Rows)
                {
                    cmb.Items.Add(fila["Nombre"].ToString());
                }
            }
            catch { }
        }

        private bool ClienteExiste(string nombre)
        {
            var c = BaseDatos.EjecutarEscalar(
                "SELECT COUNT(*) FROM Clientes WHERE LOWER(Nombre) = LOWER(@n) AND Activo = 1;",
                new Dictionary<string, object> { { "@n", nombre } });
            return Convert.ToInt64(c) > 0;
        }

        private void RegistrarCliente(string nombre)
        {
            // Si existía desactivado se reactiva; si no, se inserta. UNIQUE evita duplicados.
            BaseDatos.EjecutarComando(
                @"INSERT INTO Clientes (Nombre) VALUES (@n)
                  ON CONFLICT(Nombre) DO UPDATE SET Activo = 1;",
                new Dictionary<string, object> { { "@n", nombre } });
        }

        private void RegistrarClienteDesdeCombo(ComboBox cmbCliente)
        {
            string nombre = cmbCliente.Text.Trim();
            if (string.IsNullOrEmpty(nombre) || nombre.Equals("Venta General", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Escriba el nombre del cliente a registrar.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (ClienteExiste(nombre))
            {
                MessageBox.Show($"El cliente '{nombre}' ya está registrado.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            RegistrarCliente(nombre);
            if (!cmbCliente.Items.Contains(nombre)) cmbCliente.Items.Add(nombre);
            MessageBox.Show($"Cliente '{nombre}' registrado.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CargarProductos(ComboBox cmb)
        {
            try
            {
                // Un renglón por NOMBRE (los lotes se eligen después con proveedor/lote).
                DataTable nombres = BaseDatos.Consultar(
                    @"SELECT Descripcion, Unidad FROM Productos WHERE Activo = 1
                      GROUP BY LOWER(Descripcion)
                      ORDER BY
                        CASE
                          WHEN LOWER(Descripcion) LIKE 'papaya%' THEN 0
                          WHEN LOWER(Descripcion) LIKE '%desperdicio%' OR LOWER(Descripcion) LIKE '%merma%' THEN 2
                          ELSE 1
                        END,
                        Descripcion;");

                // Orden central: Primera, Segunda, [nuevos numéricos], Grandes, [nuevos de texto].
                // "Desperdicio" NO se vende: solo se acumula al hacer devoluciones marcadas como desperdicio.
                var tiposOrdenados = BaseDatos.TiposOrdenados()
                    .Where(t => !t.Trim().Equals("Desperdicio", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                // listaProductos: una fila por (producto × tipo). El combo muestra "Nombre Tipo".
                listaProductos = new DataTable();
                listaProductos.Columns.Add("Descripcion");
                listaProductos.Columns.Add("Unidad");
                listaProductos.Columns.Add("Tipo");

                cmb.Items.Clear();

                // Evita repetir una misma entrada "Producto Tipo" (protección extra por si
                // hubiera tipos o productos casi iguales).
                var yaAgregado = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                foreach (DataRow producto in nombres.Rows)
                {
                    string descripcion = producto["Descripcion"].ToString();
                    string unidad = producto["Unidad"].ToString();

                    foreach (string tipo in tiposOrdenados)
                    {
                        string mostrarEnCombo = $"{descripcion} {tipo}";
                        if (unidad == "Piezas") mostrarEnCombo += " (Piezas)";
                        if (!yaAgregado.Add(mostrarEnCombo.Trim())) continue;   // ya está: no repetir

                        DataRow fila = listaProductos.NewRow();
                        fila["Descripcion"] = descripcion;
                        fila["Unidad"] = unidad;
                        fila["Tipo"] = tipo;
                        listaProductos.Rows.Add(fila);

                        cmb.Items.Add(mostrarEnCombo);
                    }
                }

                if (cmb.Items.Count > 0)
                {
                    cmb.SelectedIndex = 0;
                }
            }
            catch { }
        }

        // Kg APARTADOS (disponibles para vender) de un tipo en un lote específico.
        private decimal ApartadoDe(long productoId, string tipo)
        {
            object v = BaseDatos.EjecutarEscalar(
                "SELECT IFNULL(Kg,0) FROM ProductoTipos WHERE ProductoId = @id AND LOWER(Tipo) = LOWER(@t);",
                new Dictionary<string, object> { { "@id", productoId }, { "@t", tipo } });
            return (v == null || v == DBNull.Value) ? 0 : Convert.ToDecimal(v);
        }

        // Mini-formulario (modal) para APARTAR una variante desde Primera antes de poder venderla.
        private void AbrirApartarVariante(Panel panelPrincipal)
        {
            // Producto tomado de la selección actual.
            var cp = panelPrincipal.Controls.Find("cmbProductos", true);
            if (cp.Length == 0 || !(cp[0] is ComboBox cmbProd) || cmbProd.SelectedIndex < 0 || cmbProd.SelectedIndex >= listaProductos.Rows.Count)
            {
                MessageBox.Show("Primero elija un producto arriba.", "Apartar variante", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string nombre = listaProductos.Rows[cmbProd.SelectedIndex]["Descripcion"].ToString();

            // Variantes = tipos activos sin Primera ni Desperdicio (Desperdicio solo entra por devolución).
            var variantes = BaseDatos.TiposOrdenados()
                .Where(t => !EsTipoPrimera(t) && !t.Trim().Equals("Desperdicio", StringComparison.OrdinalIgnoreCase))
                .ToList();
            if (variantes.Count == 0)
            {
                MessageBox.Show("No hay variantes configuradas.", "Apartar variante", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form dlg = new Form
            {
                Text = "Apartar / Regresar variante",
                Size = new Size(540, 380),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Panel p = new Panel { Size = new Size(540, 300), Location = new Point(370, 210), BackColor = Color.FromArgb(30, 100, 200) };
            dlg.Controls.Add(p);

            p.Controls.Add(new Label { Text = $"Producto: {nombre}", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(20, 12) });

            Label lblDisp = new Label { ForeColor = Color.FromArgb(255, 220, 120), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(20, 42) };
            Label lblApartado = new Label { ForeColor = Color.FromArgb(180, 235, 200), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(20, 64) };
            p.Controls.Add(lblDisp);
            p.Controls.Add(lblApartado);

            p.Controls.Add(new Label { Text = "Tipo:", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(20, 100) });
            ComboBox cmbTipo = new ComboBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Size = new Size(180, 30), Location = new Point(130, 97), Font = new Font("Arial", 11), DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var v in variantes) cmbTipo.Items.Add(v);
            cmbTipo.SelectedIndex = 0;
            p.Controls.Add(cmbTipo);

            p.Controls.Add(new Label { Text = "Kg:", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(20, 142) });
            TextBox txtKg = new TextBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = new Size(180, 30), Location = new Point(130, 139), Font = new Font("Arial", 12, FontStyle.Bold) };
            txtKg.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
            p.Controls.Add(txtKg);

            // Actualiza los dos indicadores (Primera disponible y apartado del tipo elegido).
            void RefrescarInfo()
            {
                object primeraTot = BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Cantidad),0) FROM Productos WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n);",
                    new Dictionary<string, object> { { "@n", nombre } });
                decimal primeraDisp = (primeraTot == null || primeraTot == DBNull.Value) ? 0 : Convert.ToDecimal(primeraTot);
                lblDisp.Text = $"PRIMERA disponible: {primeraDisp:0.##} kg";
                string tSel = cmbTipo.SelectedItem?.ToString() ?? "";
                lblApartado.Text = $"{tSel} apartada: {ApartadoTotalDe(nombre, tSel):0.##} kg";
            }
            cmbTipo.SelectedIndexChanged += (s, e) => RefrescarInfo();
            RefrescarInfo();

            // APARTAR: Primera -> variante.
            Button btnApartar = new Button { Text = "APARTAR  (Primera → tipo)", BackColor = Color.FromArgb(80, 200, 120), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(230, 44), Location = new Point(20, 195), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnApartar.FlatAppearance.BorderSize = 0;
            btnApartar.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtKg.Text.Trim(), out decimal kg) || kg <= 0)
                {
                    MessageBox.Show("Ingrese los kg.", "Apartar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string tipo = cmbTipo.SelectedItem.ToString();
                if (ApartarDesdePrimera(nombre, tipo, kg))
                {
                    MessageBox.Show($"Se apartaron {kg:0.##} kg de {tipo}. Ya se pueden vender.", "Apartado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtKg.Clear();
                    RefrescarInfo();
                    ActualizarDisponiblePrimera(panelPrincipal);
                }
            };
            p.Controls.Add(btnApartar);

            // REGRESAR: variante apartada (sin vender) -> Primera.
            Button btnRegresar = new Button { Text = "REGRESAR A PRIMERA  (tipo → Primera)", BackColor = Color.FromArgb(230, 170, 60), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(270, 44), Location = new Point(260, 195), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnRegresar.FlatAppearance.BorderSize = 0;
            btnRegresar.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtKg.Text.Trim(), out decimal kg) || kg <= 0)
                {
                    MessageBox.Show("Ingrese los kg.", "Regresar", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string tipo = cmbTipo.SelectedItem.ToString();
                if (RegresarAPrimera(nombre, tipo, kg))
                {
                    MessageBox.Show($"Se regresaron {kg:0.##} kg de {tipo} a Primera.", "Regresado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtKg.Clear();
                    RefrescarInfo();
                    ActualizarDisponiblePrimera(panelPrincipal);
                }
            };
            p.Controls.Add(btnRegresar);

            Button btnCerrar = new Button { Text = "CERRAR", BackColor = Color.FromArgb(120, 120, 120), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(120, 36), Location = new Point(210, 250), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.Click += (s, e) => dlg.Close();
            p.Controls.Add(btnCerrar);

            Atajos.Configurar(dlg, new Control[] { cmbTipo, txtKg }, btnApartar);
            dlg.KeyPreview = true;
            dlg.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) dlg.Close(); };
            Pantalla.Ajustar(dlg);
            dlg.ShowDialog();
        }

        // Mueve 'kg' del general (Primera) al APARTADO de 'tipo', abarcando lotes FIFO (más antiguos primero).
        private bool ApartarDesdePrimera(string nombre, string tipo, decimal kg)
        {
            try
            {
                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();

                // Lotes con Primera, del más antiguo al más nuevo.
                var lotes = new List<(long id, decimal cant)>();
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"SELECT Id, Cantidad FROM Productos
                                        WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Cantidad > 0
                                        ORDER BY Fecha ASC, Id ASC;";
                    cmd.Parameters.AddWithValue("@n", nombre);
                    using var r = cmd.ExecuteReader();
                    while (r.Read()) lotes.Add((Convert.ToInt64(r["Id"]), Convert.ToDecimal(r["Cantidad"])));
                }

                decimal total = 0;
                foreach (var l in lotes) total += l.cant;
                if (kg > total)
                {
                    MessageBox.Show($"Solo hay {total:0.##} kg de Primera de '{nombre}'.\nNo se pueden apartar {kg:0.##} kg.",
                        "Sin Primera suficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                decimal restante = kg;
                foreach (var l in lotes)
                {
                    if (restante <= 0) break;
                    decimal quita = Math.Min(l.cant, restante);

                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad - @kg WHERE Id = @id;";
                        cmd.Parameters.AddWithValue("@kg", quita);
                        cmd.Parameters.AddWithValue("@id", l.id);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = @"INSERT INTO ProductoTipos (ProductoId, Tipo, Kg) VALUES (@id, @t, @kg)
                                            ON CONFLICT(ProductoId, Tipo) DO UPDATE SET Kg = Kg + @kg;";
                        cmd.Parameters.AddWithValue("@id", l.id);
                        cmd.Parameters.AddWithValue("@t", tipo);
                        cmd.Parameters.AddWithValue("@kg", quita);
                        cmd.ExecuteNonQuery();
                    }
                    restante -= quita;
                }

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al apartar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Regresa 'kg' de lo APARTADO de 'tipo' de vuelta al general (Primera), abarcando lotes FIFO.
        private bool RegresarAPrimera(string nombre, string tipo, decimal kg)
        {
            try
            {
                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();

                // Lotes que tienen ESA variante apartada, del más antiguo al más nuevo.
                var lotes = new List<(long id, decimal apartado)>();
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"SELECT p.Id, pt.Kg FROM Productos p
                                        JOIN ProductoTipos pt ON pt.ProductoId = p.Id AND LOWER(pt.Tipo) = LOWER(@t) AND pt.Kg > 0
                                        WHERE p.Activo = 1 AND LOWER(p.Descripcion) = LOWER(@n)
                                        ORDER BY p.Fecha ASC, p.Id ASC;";
                    cmd.Parameters.AddWithValue("@n", nombre);
                    cmd.Parameters.AddWithValue("@t", tipo);
                    using var r = cmd.ExecuteReader();
                    while (r.Read()) lotes.Add((Convert.ToInt64(r.GetValue(0)), Convert.ToDecimal(r.GetValue(1))));
                }

                decimal total = 0;
                foreach (var l in lotes) total += l.apartado;
                if (kg > total)
                {
                    MessageBox.Show($"Solo hay {total:0.##} kg de '{tipo}' apartada de '{nombre}'.\nNo se pueden regresar {kg:0.##} kg.",
                        "Apartado insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                decimal restante = kg;
                foreach (var l in lotes)
                {
                    if (restante <= 0) break;
                    decimal quita = Math.Min(l.apartado, restante);

                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE ProductoTipos SET Kg = MAX(0, Kg - @kg) WHERE ProductoId = @id AND LOWER(Tipo) = LOWER(@t);";
                        cmd.Parameters.AddWithValue("@kg", quita);
                        cmd.Parameters.AddWithValue("@id", l.id);
                        cmd.Parameters.AddWithValue("@t", tipo);
                        cmd.ExecuteNonQuery();
                    }
                    using (var cmd = con.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad + @kg WHERE Id = @id;";
                        cmd.Parameters.AddWithValue("@kg", quita);
                        cmd.Parameters.AddWithValue("@id", l.id);
                        cmd.ExecuteNonQuery();
                    }
                    restante -= quita;
                }

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al regresar a Primera: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Total apartado de un tipo sumando todos los lotes de un producto (por nombre).
        private decimal ApartadoTotalDe(string nombre, string tipo)
        {
            object v = BaseDatos.EjecutarEscalar(
                @"SELECT IFNULL(SUM(pt.Kg),0) FROM ProductoTipos pt
                  JOIN Productos p ON p.Id = pt.ProductoId
                  WHERE p.Activo = 1 AND LOWER(p.Descripcion) = LOWER(@n) AND LOWER(pt.Tipo) = LOWER(@t);",
                new Dictionary<string, object> { { "@n", nombre }, { "@t", tipo } });
            return (v == null || v == DBNull.Value) ? 0 : Convert.ToDecimal(v);
        }

        // ===== PIZARRÓN DE PRECIOS DEL DÍA (V5) =====
        // Precio por (producto, tipo). El cajero elige el tipo y el precio se autollena.
        private void AsegurarTablaPrecios()
        {
            try
            {
                BaseDatos.EjecutarComando(
                    @"CREATE TABLE IF NOT EXISTS PrecioTipo (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Producto TEXT NOT NULL,
                        Tipo TEXT NOT NULL,
                        Precio REAL NOT NULL DEFAULT 0,
                        UNIQUE(Producto, Tipo));",
                    new Dictionary<string, object>());
                BaseDatos.EjecutarComando(
                    "CREATE TABLE IF NOT EXISTS Config (Clave TEXT PRIMARY KEY, Valor TEXT);",
                    new Dictionary<string, object>());
            }
            catch { }
        }

        // El "día de negocio" arranca a las 3:00 AM. Al abrir ventas, si ya cambió el día
        // (pasó de las 3 AM), se borran los precios del día para que el dueño ponga los nuevos.
        private void VerificarReinicioPrecios()
        {
            try
            {
                // Antes de las 3 AM todavía cuenta como el día anterior.
                string hoyNegocio = DateTime.Now.AddHours(-3).ToString("yyyy-MM-dd");

                object v = BaseDatos.EjecutarEscalar(
                    "SELECT Valor FROM Config WHERE Clave = 'PreciosDiaFecha';",
                    new Dictionary<string, object>());
                string guardado = (v == null || v == DBNull.Value) ? null : v.ToString();

                if (guardado == null)
                {
                    // Primera vez: solo registrar el día actual (no borra precios existentes).
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Config (Clave, Valor) VALUES ('PreciosDiaFecha', @f) ON CONFLICT(Clave) DO UPDATE SET Valor = @f;",
                        new Dictionary<string, object> { { "@f", hoyNegocio } });
                }
                else if (guardado != hoyNegocio)
                {
                    // Nuevo día de negocio: reiniciar los precios del día.
                    BaseDatos.EjecutarComando("DELETE FROM PrecioTipo;", new Dictionary<string, object>());
                    BaseDatos.EjecutarComando(
                        "INSERT INTO Config (Clave, Valor) VALUES ('PreciosDiaFecha', @f) ON CONFLICT(Clave) DO UPDATE SET Valor = @f;",
                        new Dictionary<string, object> { { "@f", hoyNegocio } });
                }
            }
            catch { }
        }

        private decimal PrecioDelDia(string nombre, string tipo)
        {
            object v = BaseDatos.EjecutarEscalar(
                "SELECT Precio FROM PrecioTipo WHERE LOWER(Producto) = LOWER(@n) AND LOWER(Tipo) = LOWER(@t);",
                new Dictionary<string, object> { { "@n", nombre }, { "@t", tipo } });
            return (v == null || v == DBNull.Value) ? 0 : Convert.ToDecimal(v);
        }

        private void GuardarPrecioDia(string nombre, string tipo, decimal precio)
        {
            BaseDatos.EjecutarComando(
                @"INSERT INTO PrecioTipo (Producto, Tipo, Precio) VALUES (@n, @t, @p)
                  ON CONFLICT(Producto, Tipo) DO UPDATE SET Precio = @p;",
                new Dictionary<string, object> { { "@n", nombre }, { "@t", tipo }, { "@p", precio } });
        }

        // Autollena el campo Precio con el precio del día del producto+tipo elegido.
        private void LlenarPrecioDelDia(Panel panelPrincipal)
        {
            try
            {
                var cp = panelPrincipal.Controls.Find("cmbProductos", true);
                var tp = panelPrincipal.Controls.Find("txtPrecio", true);
                if (cp.Length == 0 || tp.Length == 0) return;
                ComboBox cmb = cp[0] as ComboBox;
                TextBox txt = tp[0] as TextBox;
                if (cmb.SelectedIndex < 0 || cmb.SelectedIndex >= listaProductos.Rows.Count) return;

                string nombre = listaProductos.Rows[cmb.SelectedIndex]["Descripcion"].ToString();
                string tipo = listaProductos.Rows[cmb.SelectedIndex]["Tipo"].ToString();
                decimal p = PrecioDelDia(nombre, tipo);
                if (p > 0) txt.Text = p.ToString("F2");   // si no hay precio del día, se deja para teclear
            }
            catch { }
        }

        // Popup para fijar los precios del día del producto seleccionado (un precio por tipo).
        private void AbrirPizarron(Panel panelPrincipal)
        {
            var cp = panelPrincipal.Controls.Find("cmbProductos", true);
            if (cp.Length == 0 || !(cp[0] is ComboBox cmbProd) || cmbProd.SelectedIndex < 0 || cmbProd.SelectedIndex >= listaProductos.Rows.Count)
            {
                MessageBox.Show("Primero elija un producto arriba.", "Precios del día", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string nombre = listaProductos.Rows[cmbProd.SelectedIndex]["Descripcion"].ToString();

            // Tipos vendibles (sin Desperdicio).
            var tipos = BaseDatos.TiposOrdenados()
                .Where(t => !t.Trim().Equals("Desperdicio", StringComparison.OrdinalIgnoreCase))
                .ToList();

            Form dlg = new Form
            {
                Text = $"Precios del día — {nombre}",
                Size = new Size(420, 160 + tipos.Count * 44),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White,
                MaximizeBox = false,
                MinimizeBox = false
            };
            Panel p = new Panel { Size = new Size(420, 90 + tipos.Count * 44), Location = new Point(430, 280), BackColor = Color.FromArgb(30, 100, 200) };
            dlg.Controls.Add(p);

            p.Controls.Add(new Label { Text = "Fija el precio por kilo de cada tipo:", ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(20, 12) });

            var cajas = new List<(string tipo, TextBox txt)>();
            int y = 48;
            foreach (string t in tipos)
            {
                p.Controls.Add(new Label { Text = t, ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(24, y + 4) });
                TextBox txtP = new TextBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = new Size(120, 30), Location = new Point(200, y), Font = new Font("Arial", 12, FontStyle.Bold) };
                decimal actual = PrecioDelDia(nombre, t);
                if (actual > 0) txtP.Text = actual.ToString("F2");
                txtP.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
                p.Controls.Add(txtP);
                cajas.Add((t, txtP));
                y += 44;
            }

            Button btnGuardar = new Button { Text = "GUARDAR PRECIOS", BackColor = Color.FromArgb(80, 200, 120), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(220, 42), Location = new Point(100, y + 6), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, e) =>
            {
                foreach (var c in cajas)
                {
                    string txtVal = c.txt.Text.Trim();
                    if (string.IsNullOrEmpty(txtVal)) continue; // vacío = no cambia
                    if (decimal.TryParse(txtVal, out decimal precio) && precio >= 0)
                        GuardarPrecioDia(nombre, c.tipo, precio);
                }
                MessageBox.Show("Precios del día guardados.", "Precios", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dlg.Close();
                LlenarPrecioDelDia(panelPrincipal);
            };
            p.Controls.Add(btnGuardar);

            dlg.KeyPreview = true;
            dlg.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) dlg.Close(); };
            Pantalla.Ajustar(dlg);
            dlg.ShowDialog();
        }

        // Muestra cuánto queda en PRIMERA (general) del producto elegido, sumando todos sus lotes.
        private void ActualizarDisponiblePrimera(Panel panelPrincipal)
        {
            try
            {
                var cl = panelPrincipal.Controls.Find("lblDisponible", true);
                var cp = panelPrincipal.Controls.Find("cmbProductos", true);
                if (cl.Length == 0 || cp.Length == 0) return;
                Label lbl = cl[0] as Label;
                ComboBox cmb = cp[0] as ComboBox;

                if (cmb.SelectedIndex < 0 || cmb.SelectedIndex >= listaProductos.Rows.Count)
                {
                    lbl.Text = "";
                    return;
                }
                string nombre = listaProductos.Rows[cmb.SelectedIndex]["Descripcion"].ToString();
                object sum = BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Cantidad),0) FROM Productos WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n);",
                    new Dictionary<string, object> { { "@n", nombre } });
                decimal disp = (sum == null || sum == DBNull.Value) ? 0 : Convert.ToDecimal(sum);
                lbl.Text = $"Disponible: {disp:0.##} kg";
            }
            catch { }
        }

        private void CargarTaras()
        {
            diccionarioTaras["Sin tara"] = 0;

            try
            {
                var tabla = BaseDatos.Consultar("SELECT Caja, PesoKilos FROM Taras ORDER BY Caja;");

                foreach (DataRow tara in tabla.Rows)
                {
                    string caja = tara["Caja"].ToString();
                    decimal peso = BaseDatos.ADecimal(tara["PesoKilos"].ToString());
                    diccionarioTaras[caja] = peso;
                }
            }
            catch { }
        }

        private void AgregarAlCarrito(ComboBox cmbProductos, TextBox txtPrecio, TextBox txtPesoBruto, ComboBox cmbTaras, TextBox txtCajas, ComboBox cmbCliente, ComboBox cmbFormaPago, Panel panelPrincipal)
        {
            if (cmbProductos.SelectedIndex < 0)
            {
                MessageBox.Show("Seleccione un producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== Cliente: se fija con el primer producto y ya no se puede cambiar =====
            string clienteActual = cmbCliente.Text.Trim();
            if (string.IsNullOrEmpty(clienteActual))
            {
                MessageBox.Show("Escriba o seleccione el cliente antes de agregar productos.", "Cliente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (carrito.Count == 0)
            {
                clienteCarrito = clienteActual; // primer producto: se fija el cliente de la venta
            }
            else if (!clienteActual.Equals(clienteCarrito, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(
                    $"Esta venta es del cliente \"{clienteCarrito}\".\n\nNo se pueden mezclar clientes distintos en la misma venta. " +
                    "Cobre o limpie el carrito para vender a otro cliente.",
                    "Cliente distinto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string pesoBrutoStr = txtPesoBruto.Text.Trim();
            if (string.IsNullOrEmpty(pesoBrutoStr) || !decimal.TryParse(pesoBrutoStr, out decimal pesoBruto) || pesoBruto <= 0)
            {
                MessageBox.Show("Ingrese un peso bruto válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string cajasStr = txtCajas.Text.Trim();
            int numCajas = 1; // en blanco = 1 caja
            if (!string.IsNullOrEmpty(cajasStr) && (!int.TryParse(cajasStr, out numCajas) || numCajas <= 0))
            {
                MessageBox.Show("Ingrese un número de cajas válido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (cmbProductos.SelectedIndex < 0 || cmbProductos.SelectedIndex >= listaProductos.Rows.Count)
                {
                    MessageBox.Show("Seleccione un producto", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string nombreSel = listaProductos.Rows[cmbProductos.SelectedIndex]["Descripcion"].ToString();
                string tipoSel = listaProductos.Rows[cmbProductos.SelectedIndex]["Tipo"].ToString();

                // V4: el tipo solo define el PRECIO y etiqueta la venta. El stock es UN SOLO montón (general).

                // ===== Resolver el LOTE (renglón de Productos) del que se descuenta =====
                long loteElegido = -1;
                var ctrlLoteSel = panelPrincipal.Controls.Find("cmbLoteVenta", true);
                if (ctrlLoteSel.Length > 0 && ctrlLoteSel[0] is ComboBox cmbLoteSel && cmbLoteSel.SelectedItem is ItemLote ilSel)
                    loteElegido = ilSel.Id;
                string provFiltro = null;
                var ctrlProvSel = panelPrincipal.Controls.Find("cmbProveedorVenta", true);
                if (ctrlProvSel.Length > 0 && ctrlProvSel[0] is ComboBox cmbProvSel && cmbProvSel.SelectedIndex > 0)
                    provFiltro = cmbProvSel.SelectedItem.ToString();

                long productoId;
                if (loteElegido > 0)
                {
                    productoId = loteElegido; // lote específico elegido
                }
                else
                {
                    // FIFO: lote más antiguo con existencia general (todos los tipos salen del mismo montón).
                    string sqlFifo = "SELECT Id FROM Productos WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Cantidad > 0";
                    var parsF = new Dictionary<string, object> { { "@n", nombreSel } };
                    if (provFiltro != null) { sqlFifo += " AND IFNULL(Proveedor,'') = @prov"; parsF["@prov"] = provFiltro; }
                    sqlFifo += " ORDER BY Fecha ASC, Id ASC LIMIT 1;";
                    object idObj = BaseDatos.EjecutarEscalar(sqlFifo, parsF);
                    if (idObj == null || idObj == DBNull.Value)
                    {
                        MessageBox.Show("No hay existencia disponible para este producto.", "Sin existencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    productoId = Convert.ToInt64(idObj);
                }

                var filaProd = BaseDatos.Consultar(
                    "SELECT Descripcion, Cantidad, Unidad, IFNULL(Proveedor,'') AS Proveedor, IFNULL(Camion,'') AS Camion FROM Productos WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", productoId } });
                if (filaProd.Rows.Count == 0)
                {
                    MessageBox.Show("El lote seleccionado ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                DataRow producto = filaProd.Rows[0];
                decimal cantidadInventario = BaseDatos.ADecimal(producto["Cantidad"].ToString());
                string unidad = producto["Unidad"].ToString();

                // Precio por kilo (el del campo Precio).
                if (!decimal.TryParse(txtPrecio.Text.Trim(), out decimal precio) || precio <= 0)
                {
                    MessageBox.Show("Ingrese un precio válido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string descripcion = producto["Descripcion"].ToString();
                string descripcionMostrar = $"{descripcion} {tipoSel}".Trim();

                // ✅ Si es PIEZAS, no usar tara - tara = 0
                decimal taraTotal = 0;
                string taraSeleccionada = "Sin tara";
                if (unidad != "Piezas")
                {
                    taraSeleccionada = cmbTaras.SelectedItem?.ToString() ?? "Sin tara";
                    decimal taraPorCaja = diccionarioTaras.ContainsKey(taraSeleccionada) ? diccionarioTaras[taraSeleccionada] : 0;
                    taraTotal = taraPorCaja * numCajas;
                }

                decimal pesoNeto = pesoBruto - taraTotal;
                if (pesoNeto <= 0)
                {
                    MessageBox.Show("El peso neto debe ser mayor a 0. Revise el peso bruto y la tara.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===== Validar inventario (UN SOLO montón; suma lo que ya está en el carrito de ese lote) =====
                decimal yaEnCarrito = 0;
                foreach (var it in carrito)
                    if ((long)it.productoId == productoId)
                        yaEnCarrito += (decimal)it.pesoBruto;
                if (pesoBruto + yaEnCarrito > cantidadInventario)
                {
                    decimal libre = cantidadInventario - yaEnCarrito;
                    if (libre < 0) libre = 0;
                    MessageBox.Show($"No hay suficiente inventario.\nDisponible: {ConvertirAKilosGramos(cantidadInventario)}\nSin usar en este carrito: {ConvertirAKilosGramos(libre)}", "Inventario Insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string formaPago = cmbFormaPago.SelectedItem.ToString();

                // El lote (renglón) ya se resolvió arriba; el proveedor/lote vienen de ese renglón.
                string provItem = producto["Proveedor"] == DBNull.Value ? "" : producto["Proveedor"].ToString();
                string camItem = producto["Camion"] == DBNull.Value ? "" : producto["Camion"].ToString();

                carrito.Add(new
                {
                    cliente = clienteCarrito,
                    descripcion = descripcionMostrar,
                    tipoNombre = tipoSel,
                    pesoBruto = pesoBruto,
                    tara = taraTotal,
                    pesoNeto = pesoNeto,
                    precio = precio,
                    total = pesoNeto * precio,
                    productoId = productoId,
                    taraSeleccionada = taraSeleccionada,
                    numCajas = numCajas,
                    formaPago = formaPago,
                    unidad = unidad,
                    proveedor = provItem,
                    camion = camItem,
                    loteId = productoId
                });

                ActualizarCarrito(panelPrincipal);
                txtPesoBruto.Clear();
                txtPrecio.Clear();
                txtCajas.Text = "";
                cmbTaras.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Descuenta 'cantidad' de los lotes del producto: el lote elegido primero (si loteElegido>0),
        // luego el resto por fecha más antigua (FIFO), abarcando varios lotes si hace falta.
        private void ReducirLotes(Microsoft.Data.Sqlite.SqliteConnection con, Microsoft.Data.Sqlite.SqliteTransaction tx, long productoId, long loteElegido, decimal cantidad)
        {
            if (cantidad <= 0) return;

            var lotes = new List<(long id, decimal cant)>();
            using (var cmd = con.CreateCommand())
            {
                cmd.Transaction = tx;
                cmd.CommandText =
                    @"SELECT Id, Cantidad FROM Lotes
                      WHERE ProductoId = @p AND Activo = 1 AND Cantidad > 0
                      ORDER BY (Id = @elegido) DESC, Fecha ASC, Id ASC;";
                cmd.Parameters.AddWithValue("@p", productoId);
                cmd.Parameters.AddWithValue("@elegido", loteElegido);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    lotes.Add((Convert.ToInt64(r["Id"]), Convert.ToDecimal(r["Cantidad"])));
            }

            decimal restante = cantidad;
            foreach (var (id, cant) in lotes)
            {
                if (restante <= 0) break;
                decimal quita = Math.Min(cant, restante);
                using var cmd = con.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "UPDATE Lotes SET Cantidad = Cantidad - @q WHERE Id = @id;";
                cmd.Parameters.AddWithValue("@q", quita);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
                restante -= quita;
            }
        }

        // Valores efectivos de una línea del carrito tras el ajuste de calidades.
        private class ItemEfectivo
        {
            public decimal Bruto, Tara, Neto, Total;
            public decimal InvKg;      // cuánto baja el general (y acumula el tipo si no es Primera)
            public bool EsPrimera;
        }

        private bool EsTipoPrimera(string tipo) =>
            !string.IsNullOrWhiteSpace(tipo) && tipo.Trim().Equals("Primera", StringComparison.OrdinalIgnoreCase);

        // MÉTODO DE VENTA V2: "líneas independientes". Cada línea CONSERVA lo que se eligió
        // (NO se recorta la Primera con los otros tipos). Ej.: 100 Primera + 20 Segunda quedan 100 y 20.
        // Inventario: el general baja por el BRUTO de CADA línea; los tipos ≠ Primera acumulan ese bruto.
        private Dictionary<object, ItemEfectivo> CalcularEfectivos()
        {
            var res = new Dictionary<object, ItemEfectivo>(ReferenceEqualityComparer.Instance);

            foreach (var it in carrito)
            {
                decimal bruto = (decimal)it.pesoBruto;
                decimal tara = (decimal)it.tara;
                decimal neto = (decimal)it.pesoNeto;
                decimal precio = (decimal)it.precio;

                res[(object)it] = new ItemEfectivo
                {
                    Bruto = bruto,
                    Tara = tara,
                    Neto = neto,
                    Total = neto * precio,
                    InvKg = bruto,
                    EsPrimera = EsTipoPrimera((string)it.tipoNombre)
                };
            }

            return res;
        }

        private void ActualizarCarrito(Panel panelPrincipal)
        {
            DataGridView dgvCarrito = panelPrincipal.Controls.Find("dgvCarrito", true)[0] as DataGridView;
            Label labelTotal = panelPrincipal.Controls.Find("labelTotal", true)[0] as Label;

            dgvCarrito.Rows.Clear();
            totalVenta = 0;

            var efe = CalcularEfectivos();
            foreach (var item in carrito)
            {
                var ef = efe[(object)item];
                string brutoDsp = ConvertirAKilosGramos(ef.Bruto);
                string taraDsp = ConvertirAKilosGramos(ef.Tara);
                string netoDsp = ConvertirAKilosGramos(ef.Neto);

                dgvCarrito.Rows.Add(
                    item.cliente,
                    item.descripcion,
                    brutoDsp,
                    taraDsp,
                    netoDsp,
                    $"${item.precio:F2}",
                    $"${ef.Total:F2}",
                    item.formaPago
                );

                totalVenta += ef.Total;
            }

            labelTotal.Text = $"TOTAL: ${totalVenta:F2}";

            // Mientras haya productos, el cliente queda fijo (no se puede cambiar ni registrar otro)
            bool hayItems = carrito.Count > 0;
            var cmbCli = panelPrincipal.Controls.Find("cmbCliente", true);
            if (cmbCli.Length > 0) cmbCli[0].Enabled = !hayItems;
            var btnNC = panelPrincipal.Controls.Find("btnNuevoCliente", true);
            if (btnNC.Length > 0) btnNC[0].Enabled = !hayItems;
        }

        private string ConvertirAKilosGramos(decimal kilos)
        {
            int kilosEnteros = (int)kilos;
            int gramos = (int)((kilos - kilosEnteros) * 1000);

            if (gramos == 0)
                return $"{kilosEnteros} kg";
            else
                return $"{kilosEnteros} kg {gramos} g";
        }

        private void LimpiarCarrito(DataGridView dgvCarrito, Panel panelPrincipal, ComboBox cmbCliente)
        {
            carrito.Clear();
            clienteCarrito = "";
            cmbCliente.Enabled = true;

            // Restablecer "Venta General" de forma confiable. El autocompletar del combo
            // borra el texto asignado por código, así que se apaga un momento para ponerlo.
            var modo = cmbCliente.AutoCompleteMode;
            cmbCliente.AutoCompleteMode = AutoCompleteMode.None;
            cmbCliente.SelectedIndex = -1;
            cmbCliente.Text = "Venta General";
            cmbCliente.AutoCompleteMode = modo;

            montoPagadoInicial = 0;

            // Limpiar los campos de captura (Peso, Precio, Cajas, Cajas prestadas) y la Tara.
            foreach (string n in new[] { "txtPesoBruto", "txtPrecio", "txtCajas", "txtCajasPrestadas" })
            {
                var c = panelPrincipal.Controls.Find(n, true);
                if (c.Length > 0) c[0].Text = "";
            }
            var ct = panelPrincipal.Controls.Find("cmbTaras", true);
            if (ct.Length > 0 && ct[0] is ComboBox cmbT) cmbT.SelectedIndex = -1;

            ActualizarCarrito(panelPrincipal);
        }

        private void GuardarVenta(ComboBox cmbCliente, DataGridView dgvCarrito, Panel panelPrincipal)
        {
            if (carrito.Count == 0)
            {
                MessageBox.Show("El carrito está vacío", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string cliente = string.IsNullOrEmpty(clienteCarrito) ? cmbCliente.Text.Trim() : clienteCarrito;
            if (string.IsNullOrEmpty(cliente))
            {
                MessageBox.Show("Ingrese el nombre del cliente", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Si el cliente no está registrado (y no es el genérico), preguntar si registrarlo
            if (!cliente.Equals("Venta General", StringComparison.OrdinalIgnoreCase) && !ClienteExiste(cliente))
            {
                DialogResult reg = MessageBox.Show(
                    $"¿Desea registrar al cliente '{cliente}' para usarlo después?",
                    "Cliente nuevo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (reg == DialogResult.Yes)
                {
                    RegistrarCliente(cliente);
                    if (!cmbCliente.Items.Contains(cliente)) cmbCliente.Items.Add(cliente);
                }
            }

            // ===== Cajas prestadas al cliente (quedan a deber) =====
            int cajasPrestadas = 0;
            var txtCP = panelPrincipal.Controls.Find("txtCajasPrestadas", true);
            if (txtCP.Length > 0 && !string.IsNullOrWhiteSpace(txtCP[0].Text))
                int.TryParse(txtCP[0].Text.Trim(), out cajasPrestadas);
            if (cajasPrestadas > 0 && cliente.Equals("Venta General", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Las cajas prestadas requieren un cliente registrado (no 'Venta General').\n\n" +
                    "La venta se registrará, pero sin cajas prestadas.",
                    "Cajas prestadas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cajasPrestadas = 0;
            }

            // ===== Separar el carrito en ventas independientes por forma de pago =====
            // Mismo cliente, pero Efectivo / Abono / Crédito se registran como ventas aparte
            // (para que cada una funcione bien en Ver Ventas, Abonos y Reembolsos).

            // Valores efectivos por línea (en V4 cada línea conserva su peso; el tipo solo etiqueta/precio).
            var efectivos = CalcularEfectivos();

            var grupos = new List<(string forma, List<dynamic> items, decimal total)>();
            foreach (string forma in new[] { "Efectivo", "Abono", "Crédito" })
            {
                var items = new List<dynamic>();
                decimal totalG = 0;
                foreach (var item in carrito)
                {
                    if ((string)item.formaPago == forma)
                    {
                        items.Add(item);
                        totalG += efectivos[(object)item].Total;
                    }
                }
                if (items.Count > 0)
                    grupos.Add((forma, items, totalG));
            }

            // Si hay grupo de Abono, pedir el monto inicial una sola vez (sobre el total del abono)
            decimal montoAbono = 0;
            var grupoAbono = grupos.Find(g => g.forma == "Abono");
            if (grupoAbono.items != null && grupoAbono.items.Count > 0)
            {
                Form dialogAbono = PedirMontoInicial(grupoAbono.total);
                if (dialogAbono.ShowDialog() != DialogResult.OK)
                    return; // canceló
                montoAbono = montoPagadoInicial;
            }

            // Si hay grupo de Efectivo, preguntar con cuánto paga el cliente y calcular el cambio.
            decimal efectivoRecibido = 0, cambioEfectivo = 0;
            var grupoEfvo = grupos.Find(g => g.forma == "Efectivo");
            if (grupoEfvo.items != null && grupoEfvo.items.Count > 0)
            {
                if (!Cobro.PedirEfectivo(this, grupoEfvo.total, "Cobro en efectivo", out efectivoRecibido, out cambioEfectivo))
                    return; // canceló
            }

            // Tickets a imprimir/guardar después del commit
            var tickets = new List<(string folio, string forma, List<dynamic> items, decimal total, decimal pagado, decimal recibido, decimal cambio)>();

            try
            {
                using var conexion = BaseDatos.ObtenerConexion();
                using var transaccion = conexion.BeginTransaction();

                long numVentas;
                using (var cmdCount = conexion.CreateCommand())
                {
                    cmdCount.Transaction = transaccion;
                    cmdCount.CommandText = "SELECT COUNT(*) FROM Ventas;";
                    numVentas = (long)cmdCount.ExecuteScalar();
                }

                string fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                int indice = 0;
                long primeraVentaId = -1;

                foreach (var grupo in grupos)
                {
                    indice++;
                    string folio = $"V-{numVentas + indice:D4}";

                    // Pagado y pendiente según la forma de pago del grupo
                    decimal pagado, pendiente;
                    if (grupo.forma == "Efectivo") { pagado = grupo.total; pendiente = 0; }
                    else if (grupo.forma == "Abono") { pagado = montoAbono; pendiente = grupo.total - montoAbono; }
                    else { pagado = 0; pendiente = grupo.total; } // Crédito: no paga nada al inicio

                    long ventaId;
                    using (var cmdVenta = conexion.CreateCommand())
                    {
                        cmdVenta.Transaction = transaccion;
                        cmdVenta.CommandText =
                            @"INSERT INTO Ventas (Folio, Cliente, Fecha, Total, Pagado, Pendiente, FormaPago, UsuarioId)
                              VALUES (@folio, @cliente, @fecha, @total, @pagado, @pendiente, @formaPago, @usuarioId);
                              SELECT last_insert_rowid();";
                        cmdVenta.Parameters.AddWithValue("@folio", folio);
                        cmdVenta.Parameters.AddWithValue("@cliente", cliente);
                        cmdVenta.Parameters.AddWithValue("@fecha", fecha);
                        cmdVenta.Parameters.AddWithValue("@total", grupo.total);
                        cmdVenta.Parameters.AddWithValue("@pagado", pagado);
                        cmdVenta.Parameters.AddWithValue("@pendiente", pendiente);
                        cmdVenta.Parameters.AddWithValue("@formaPago", grupo.forma);
                        cmdVenta.Parameters.AddWithValue("@usuarioId", Sesion.UsuarioId);
                        ventaId = (long)cmdVenta.ExecuteScalar();
                    }
                    if (primeraVentaId < 0) primeraVentaId = ventaId;

                    foreach (var item in grupo.items)
                    {
                        using (var cmdDetalle = conexion.CreateCommand())
                        {
                            cmdDetalle.Transaction = transaccion;
                            cmdDetalle.CommandText =
                                @"INSERT INTO VentaDetalle
                                  (VentaId, ProductoId, Descripcion, PesoBruto, TaraNombre, NumCajas, TaraTotal, PesoNeto, PrecioxKg, Subtotal,
                                   TipoVendido, TipoKg, Proveedor, Camion)
                                  VALUES (@ventaId, @productoId, @desc, @bruto, @taraNombre, @cajas, @taraTotal, @neto, @precio, @subtotal,
                                          @tipo, @tipoKg, @prov, @cam);";
                            var ef = efectivos[(object)item];
                            string tipoVend = (string)item.tipoNombre ?? "";
                            cmdDetalle.Parameters.AddWithValue("@ventaId", ventaId);
                            cmdDetalle.Parameters.AddWithValue("@productoId", (long)item.productoId);
                            cmdDetalle.Parameters.AddWithValue("@desc", (string)item.descripcion);
                            cmdDetalle.Parameters.AddWithValue("@bruto", ef.Bruto);
                            cmdDetalle.Parameters.AddWithValue("@taraNombre", (string)item.taraSeleccionada);
                            cmdDetalle.Parameters.AddWithValue("@cajas", (int)item.numCajas);
                            cmdDetalle.Parameters.AddWithValue("@taraTotal", ef.Tara);
                            cmdDetalle.Parameters.AddWithValue("@neto", ef.Neto);
                            cmdDetalle.Parameters.AddWithValue("@precio", (decimal)item.precio);
                            cmdDetalle.Parameters.AddWithValue("@subtotal", ef.Total);
                            cmdDetalle.Parameters.AddWithValue("@tipo", tipoVend);
                            // V4: todo baja del general por el BRUTO. TipoVendido queda solo como etiqueta/reporte.
                            cmdDetalle.Parameters.AddWithValue("@tipoKg", ef.InvKg);
                            cmdDetalle.Parameters.AddWithValue("@prov", (string)item.proveedor ?? "");
                            cmdDetalle.Parameters.AddWithValue("@cam", (string)item.camion ?? "");
                            cmdDetalle.ExecuteNonQuery();
                        }

                        // Inventario (V2 líneas independientes): el general (Cantidad) baja por el BRUTO de
                        // cada línea; y CADA tipo (incluida Primera) ACUMULA lo vendido en ProductoTipos.
                        {
                            var ef = efectivos[(object)item];
                            string tipoVend = (string)item.tipoNombre ?? "";

                            using (var cmdInv = conexion.CreateCommand())
                            {
                                cmdInv.Transaction = transaccion;
                                cmdInv.CommandText = "UPDATE Productos SET Cantidad = Cantidad - @baja WHERE Id = @id;";
                                cmdInv.Parameters.AddWithValue("@baja", ef.InvKg);
                                cmdInv.Parameters.AddWithValue("@id", (long)item.productoId);
                                cmdInv.ExecuteNonQuery();
                            }

                            if (!string.IsNullOrWhiteSpace(tipoVend) && ef.InvKg > 0)
                            {
                                using (var cmdT = conexion.CreateCommand())
                                {
                                    cmdT.Transaction = transaccion;
                                    cmdT.CommandText =
                                        @"INSERT INTO ProductoTipos (ProductoId, Tipo, Kg) VALUES (@id, @t, @kg)
                                          ON CONFLICT(ProductoId, Tipo) DO UPDATE SET Kg = Kg + @kg;";
                                    cmdT.Parameters.AddWithValue("@id", (long)item.productoId);
                                    cmdT.Parameters.AddWithValue("@t", tipoVend);
                                    cmdT.Parameters.AddWithValue("@kg", ef.InvKg);
                                    cmdT.ExecuteNonQuery();
                                }
                            }
                        }
                    }

                    // Abono con pago inicial: registrar ese pago
                    if (grupo.forma == "Abono" && pagado > 0)
                    {
                        using (var cmdPago = conexion.CreateCommand())
                        {
                            cmdPago.Transaction = transaccion;
                            cmdPago.CommandText =
                                @"INSERT INTO Pagos (VentaId, Monto, Fecha, SaldoPendiente, FormaPago)
                                  VALUES (@ventaId, @monto, @fecha, @saldo, 'Efectivo');";
                            cmdPago.Parameters.AddWithValue("@ventaId", ventaId);
                            cmdPago.Parameters.AddWithValue("@monto", pagado);
                            cmdPago.Parameters.AddWithValue("@fecha", fecha);
                            cmdPago.Parameters.AddWithValue("@saldo", pendiente);
                            cmdPago.ExecuteNonQuery();
                        }
                    }

                    // El ticket usa los valores EFECTIVOS (Primera ya descontada).
                    var itemsTk = new List<dynamic>();
                    foreach (var item in grupo.items)
                    {
                        var ef = efectivos[(object)item];
                        itemsTk.Add(new
                        {
                            descripcion = (string)item.descripcion,
                            pesoBruto = ef.Bruto,
                            tara = ef.Tara,
                            pesoNeto = ef.Neto,
                            precio = (decimal)item.precio,
                            total = ef.Total
                        });
                    }
                    decimal tkRecibido = (grupo.forma == "Efectivo") ? efectivoRecibido : 0;
                    decimal tkCambio = (grupo.forma == "Efectivo") ? cambioEfectivo : 0;
                    tickets.Add((folio, grupo.forma, itemsTk, grupo.total, pagado, tkRecibido, tkCambio));
                }

                // Cajas prestadas: se guardan en la primera venta y se suman a lo que debe el cliente
                if (cajasPrestadas > 0 && primeraVentaId > 0)
                {
                    using (var cmdCajas = conexion.CreateCommand())
                    {
                        cmdCajas.Transaction = transaccion;
                        cmdCajas.CommandText = "UPDATE Ventas SET CajasPrestadas = @c WHERE Id = @id;";
                        cmdCajas.Parameters.AddWithValue("@c", cajasPrestadas);
                        cmdCajas.Parameters.AddWithValue("@id", primeraVentaId);
                        cmdCajas.ExecuteNonQuery();
                    }
                    using (var cmdCli = conexion.CreateCommand())
                    {
                        cmdCli.Transaction = transaccion;
                        cmdCli.CommandText =
                            "UPDATE Clientes SET Cajas = Cajas + @c, Estado = 'Préstamo' WHERE LOWER(Nombre) = LOWER(@n) AND Activo = 1;";
                        cmdCli.Parameters.AddWithValue("@c", cajasPrestadas);
                        cmdCli.Parameters.AddWithValue("@n", cliente);
                        cmdCli.ExecuteNonQuery();
                    }
                }

                transaccion.Commit();

                ultimoCliente = cliente;
                ultimaFecha = fecha;

                // Refrescar el combo de productos con el inventario ya actualizado
                ComboBox cmbProductosActual = panelPrincipal.Controls.Find("cmbProductos", true)[0] as ComboBox;
                CargarProductos(cmbProductosActual);
                ActualizarDisponiblePrimera(panelPrincipal);

                // Preguntar una sola vez: Sí = imprime cada ticket; No = guarda cada ticket como PDF (ventasT#)
                DialogResult resultado = MessageBox.Show(
                    tickets.Count > 1
                        ? $"La venta se separó en {tickets.Count} tickets por forma de pago.\n¿Desea imprimirlos?"
                        : "¿Desea imprimir el ticket?",
                    "Imprimir", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                var avisosTicket = new List<string>();
                foreach (var t in tickets)
                {
                    // Datos que usa PrintDocument_PrintPage para este ticket en particular
                    ultimoFolio = t.folio;
                    ultimaFormaPago = t.forma;
                    itemsTicket = t.items;
                    totalTicket = t.total;
                    montoPagadoInicial = t.pagado;
                    efectivoRecibidoTicket = t.recibido;
                    cambioTicket = t.cambio;

                    // Emisión a prueba de fallos (imprime o guarda; nunca truena).
                    string aviso = Impresion.EmitirTicket(printDocument, resultado == DialogResult.Yes, Impresion.CarpetaTickets(), "ventasT");
                    if (aviso != null) avisosTicket.Add(aviso);
                }
                if (avisosTicket.Count > 0)
                    MessageBox.Show(string.Join("\n\n", avisosTicket), "Ticket", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Aviso grande del cambio a entregar (venta en efectivo)
                if (grupoEfvo.items != null && grupoEfvo.items.Count > 0)
                {
                    MessageBox.Show(
                        $"TOTAL:    ${grupoEfvo.total:F2}\n" +
                        $"RECIBIDO: ${efectivoRecibido:F2}\n\n" +
                        $"CAMBIO A ENTREGAR:  ${cambioEfectivo:F2}",
                        "Cambio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LimpiarCarrito(dgvCarrito, panelPrincipal, cmbCliente);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Form PedirMontoInicial(decimal totalVenta)
        {
            Form formCredito = new Form();
            formCredito.Text = "Abono - Monto Inicial";
            formCredito.Size = new Size(500, 260);
            formCredito.StartPosition = FormStartPosition.CenterParent;
            formCredito.FormBorderStyle = FormBorderStyle.FixedDialog;
            formCredito.MaximizeBox = false;
            formCredito.MinimizeBox = false;
            formCredito.BackColor = Color.FromArgb(30, 100, 200);
            formCredito.ForeColor = Color.White;
            // Cierre de emergencia con Esc (cancela el abono/venta).
            formCredito.KeyPreview = true;
            formCredito.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) { formCredito.DialogResult = DialogResult.Cancel; formCredito.Close(); } };

            Label labelTotal = new Label();
            labelTotal.Text = $"Total de la venta: ${totalVenta:F2}";
            labelTotal.ForeColor = Color.White;
            labelTotal.Font = new Font("Arial", 12, FontStyle.Bold);
            labelTotal.Location = new Point(30, 30);
            labelTotal.AutoSize = true;
            formCredito.Controls.Add(labelTotal);

            Label labelMonto = new Label();
            labelMonto.Text = "Monto inicial a pagar:";
            labelMonto.ForeColor = Color.White;
            labelMonto.Font = new Font("Arial", 11);
            labelMonto.Location = new Point(30, 80);
            labelMonto.AutoSize = true;
            formCredito.Controls.Add(labelMonto);

            TextBox txtMonto = new TextBox();
            txtMonto.BackColor = Color.FromArgb(70, 130, 220);
            txtMonto.ForeColor = Color.White;
            txtMonto.BorderStyle = BorderStyle.FixedSingle;
            txtMonto.Size = new Size(200, 35);
            txtMonto.Location = new Point(30, 110);
            txtMonto.Font = new Font("Arial", 12);
            txtMonto.Text = "0";
            txtMonto.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            formCredito.Controls.Add(txtMonto);

            Button btnOK = new Button();
            btnOK.Text = "ACEPTAR";
            btnOK.BackColor = Color.FromArgb(50, 150, 255);
            btnOK.ForeColor = Color.White;
            btnOK.Size = new Size(140, 45);
            btnOK.Location = new Point(100, 170);
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Font = new Font("Arial", 11, FontStyle.Bold);
            btnOK.Click += (sender, e) =>
            {
                if (decimal.TryParse(txtMonto.Text, out decimal monto) && monto >= 0 && monto <= totalVenta)
                {
                    montoPagadoInicial = monto;
                    formCredito.DialogResult = DialogResult.OK;
                    formCredito.Close();
                }
                else
                {
                    MessageBox.Show("Ingrese un monto válido entre 0 y " + totalVenta.ToString("F2"), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            formCredito.Controls.Add(btnOK);

            Button btnCancel = new Button();
            btnCancel.Text = "CANCELAR";
            btnCancel.BackColor = Color.FromArgb(255, 100, 100);
            btnCancel.ForeColor = Color.White;
            btnCancel.Size = new Size(140, 45);
            btnCancel.Location = new Point(270, 170);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Arial", 11, FontStyle.Bold);
            btnCancel.Click += (sender, e) =>
            {
                formCredito.DialogResult = DialogResult.Cancel;
                formCredito.Close();
            };
            formCredito.Controls.Add(btnCancel);

            return formCredito;
        }

        private void ImprimirTicket()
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
            // Fuentes grandes (números incluidos)
            Font fontTitulo = new Font("Courier New", 16, FontStyle.Bold);
            Font fontNormal = new Font("Courier New", 14, FontStyle.Bold);
            Font fontPequena = new Font("Courier New", 12, FontStyle.Bold);
            Brush brushNegro = Brushes.Black;

            float yPos = 12;
            float margenIzquierdo = 10;

            // Compacta TODO el ticket (fuentes + posiciones) al ~75% para impresora de tickets
            e.Graphics.ScaleTransform(0.75f, 0.75f);

            string separador = new string('=', 32);
            string separadorFino = new string('-', 32);
            float anchoTicket = e.Graphics.MeasureString(separador, fontPequena).Width;

            // Logo del negocio (logo2.png) arriba del ticket
            yPos = Recursos.DibujarEncabezadoTicket(e.Graphics, margenIzquierdo, yPos, anchoTicket);

            // Encabezado
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            string titulo = "PUNTO DE VENTA";
            float anchoTitulo = e.Graphics.MeasureString(titulo, fontTitulo).Width;
            e.Graphics.DrawString(titulo, fontTitulo, brushNegro, margenIzquierdo + (anchoTicket - anchoTitulo) / 2, yPos);
            yPos += 28;

            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // Folio, Cliente, Fecha, Forma
            e.Graphics.DrawString($"Folio: {ultimoFolio}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Cliente: {ultimoCliente}", fontNormal, brushNegro, margenIzquierdo, yPos);
            yPos += 24;
            e.Graphics.DrawString($"Fecha: {ultimaFecha}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 23;
            e.Graphics.DrawString($"Forma: {ultimaFormaPago}", fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            // Productos
            foreach (var item in itemsTicket)
            {
                string bruto = ConvertirAKilosGramosCompacto(item.pesoBruto);
                string tara = ConvertirAKilosGramosCompacto(item.tara);
                string neto = ConvertirAKilosGramosCompacto(item.pesoNeto);

                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"PRODUCTO  {item.descripcion}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"BRUTO     {bruto}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"TARA      {tara}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"NETO      {neto}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"$/KG      ${item.precio:F2}", fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 23;
                e.Graphics.DrawString($"TOTAL     ${item.total:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
                yPos += 28;
            }

            // Suma de subtotales (con 2+ productos)
            if (itemsTicket.Count > 1)
            {
                e.Graphics.DrawString(separadorFino, fontPequena, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                string sumandos = "";
                foreach (var it in itemsTicket)
                    sumandos += (sumandos.Length > 0 ? " + " : "") + string.Format("${0:F2}", (decimal)it.total);
                e.Graphics.DrawString($"SUMA: {sumandos}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
            }

            // Total final
            yPos += 4;
            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;
            string etiquetaTotal = (ultimaFormaPago == "Crédito") ? "DEUDA A PAGAR:" : "TOTAL A PAGAR:";
            e.Graphics.DrawString($"{etiquetaTotal.PadRight(16)}${totalTicket:F2}", fontTitulo, brushNegro, margenIzquierdo, yPos);
            yPos += 28;

            // Si es ABONO, mostrar monto pagado y saldo
            if (ultimaFormaPago == "Abono")
            {
                e.Graphics.DrawString($"{"MONTO PAGADO:".PadRight(16)}${montoPagadoInicial:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                decimal saldoPendiente = totalTicket - montoPagadoInicial;
                e.Graphics.DrawString($"{"SALDO PENDIENTE:".PadRight(16)}${saldoPendiente:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
            }

            // Si es EFECTIVO, mostrar con cuánto pagó el cliente y su cambio
            if (ultimaFormaPago == "Efectivo" && efectivoRecibidoTicket > 0)
            {
                e.Graphics.DrawString($"{"EFECTIVO:".PadRight(16)}${efectivoRecibidoTicket:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 24;
                e.Graphics.DrawString($"{"CAMBIO:".PadRight(16)}${cambioTicket:F2}", fontNormal, brushNegro, margenIzquierdo, yPos);
                yPos += 26;
            }

            e.Graphics.DrawString(separador, fontPequena, brushNegro, margenIzquierdo, yPos);
            yPos += 26;

            string gracias = "GRACIAS POR SU COMPRA";
            float anchoGracias = e.Graphics.MeasureString(gracias, fontNormal).Width;
            e.Graphics.DrawString(gracias, fontNormal, brushNegro, margenIzquierdo + (anchoTicket - anchoGracias) / 2, yPos);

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