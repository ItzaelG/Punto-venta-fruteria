using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_VerProductos : Form
    {
        // Tipos activos ordenados (Primera primero, Desperdicio al final).
        private List<string> tiposCols = new List<string>();
        // true si NO existe el tipo "Primera": entonces se muestra una columna "General" aparte.
        private bool hayGeneralAparte = false;

        public Form_VerProductos()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarProductos();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Gestionar Productos";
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

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "GESTIONAR PRODUCTOS";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(270, 20);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(600, 4);
            lineaDecoración.Location = new Point(270, 70);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Buscar
            Label labelBuscar = new Label();
            labelBuscar.Text = "Buscar por Nombre o Proveedor:";
            labelBuscar.ForeColor = Color.White;
            labelBuscar.Location = new Point(30, 105);
            labelBuscar.Font = new Font("Arial", 11);
            labelBuscar.AutoSize = true;
            panelPrincipal.Controls.Add(labelBuscar);

            // TextBox Buscar
            TextBox txtBuscar = new TextBox();
            txtBuscar.Name = "txtBuscar";
            txtBuscar.BackColor = Color.FromArgb(70, 130, 220);
            txtBuscar.ForeColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Size = new Size(350, 35);
            txtBuscar.Location = new Point(30, 130);
            txtBuscar.Font = new Font("Arial", 11);
            txtBuscar.TextChanged += (sender, e) => BuscarProductos(txtBuscar, panelPrincipal);
            // Enter también confirma la búsqueda.
            txtBuscar.KeyDown += (sender, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true; e.SuppressKeyPress = true;
                    BuscarProductos(txtBuscar, panelPrincipal);
                }
            };
            panelPrincipal.Controls.Add(txtBuscar);

            // Botón BUSCAR (además del filtrado en vivo mientras se escribe)
            Button btnBuscar = new Button();
            btnBuscar.Text = "BUSCAR";
            btnBuscar.BackColor = Color.FromArgb(50, 150, 255);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Arial", 10, FontStyle.Bold);
            btnBuscar.Size = new Size(110, 35);
            btnBuscar.Location = new Point(390, 130);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.Click += (sender, e) => BuscarProductos(txtBuscar, panelPrincipal);
            panelPrincipal.Controls.Add(btnBuscar);

            // DataGridView Productos
            DataGridView dgvProductos = new DataGridView();
            dgvProductos.Name = "dgvProductos";
            dgvProductos.BackColor = Color.FromArgb(70, 130, 220);
            dgvProductos.ForeColor = Color.White;
            dgvProductos.Size = new Size(1220, 430);
            dgvProductos.Location = new Point(30, 180);
            dgvProductos.Font = new Font("Arial", 10);
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvProductos.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 140, 220);
            dgvProductos.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvProductos.GridColor = Color.FromArgb(50, 110, 190);
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.RowTemplate.Height = 30;
            dgvProductos.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            // Inicial (fijo) · General (se va restando) · y una columna por cada tipo que ACUMULA
            // lo vendido (Primera, Segunda, Grandes…). General y Primera van separados y juntos.
            tiposCols = TiposOrdenados();
            hayGeneralAparte = true;   // el General siempre se muestra aparte

            dgvProductos.Columns.Add("Descripcion", "Descripción");
            dgvProductos.Columns.Add("Inicial", "Inicial");
            dgvProductos.Columns.Add("General", "General");
            for (int i = 0; i < tiposCols.Count; i++)
                dgvProductos.Columns.Add("T_" + i, tiposCols[i]);
            dgvProductos.Columns.Add("Unidad", "Unidad");
            dgvProductos.Columns.Add("Costo", "Costo/Unidad");
            dgvProductos.Columns.Add("Precio", "Precio/Unidad");
            dgvProductos.Columns.Add("Proveedor", "Proveedor");
            dgvProductos.Columns.Add("Lotes", "Lote");
            dgvProductos.Columns.Add("Mover", "");
            dgvProductos.Columns.Add("Editar", "");
            dgvProductos.Columns.Add("Eliminar", "");

            panelPrincipal.Controls.Add(dgvProductos);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVolver.Size = new Size(250, 50);
            btnVolver.Location = new Point(475, 620);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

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

        private void CargarProductos()
        {
            try
            {
                Panel panelPrincipal = this.Controls[0] as Panel;
                DataGridView dgvProductos = panelPrincipal.Controls.Find("dgvProductos", true)[0] as DataGridView;

                LlenarFilas(dgvProductos, null);

                // Eventos para botones (se asigna una sola vez)
                dgvProductos.CellClick -= DgvProductos_CellClick;
                dgvProductos.CellClick += DgvProductos_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar productos: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tipos activos ordenados (Primera, Segunda, [nuevos numéricos], Grandes, [nuevos texto], Desperdicio).
        private List<string> TiposOrdenados() => BaseDatos.TiposOrdenados();

        // Llena el grid. Una columna por tipo: "Primera" = el General (Cantidad); los demás = ProductoTipos.
        private void LlenarFilas(DataGridView dgv, string filtro)
        {
            dgv.Rows.Clear();

            // Mapa ProductoId -> (Tipo -> Kg) para los tipos acumulados.
            var mapaTipos = new Dictionary<long, Dictionary<string, decimal>>();
            var tt = BaseDatos.Consultar("SELECT ProductoId, Tipo, Kg FROM ProductoTipos WHERE Kg > 0;");
            foreach (DataRow r in tt.Rows)
            {
                long pid = Convert.ToInt64(r["ProductoId"]);
                if (!mapaTipos.ContainsKey(pid))
                    mapaTipos[pid] = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);
                mapaTipos[pid][r["Tipo"].ToString()] = BaseDatos.ADecimal(r["Kg"].ToString());
            }

            // Orden: las que tienen Primera (General) en 0 se van al fondo (para dar prioridad
            // a las que aún tienen existencia), y el resto alfabético por proveedor, luego nombre y lote.
            const string orden =
                @" ORDER BY (CASE WHEN IFNULL(Cantidad,0) <= 0 THEN 1 ELSE 0 END),
                            LOWER(IFNULL(Proveedor,'')), LOWER(Descripcion), Camion;";

            string sql = @"SELECT Id, Descripcion, Cantidad, Unidad, Costo, Precio, Proveedor, InicialKg, Camion AS Lotes
                           FROM Productos WHERE Activo = 1";
            DataTable tabla;
            if (!string.IsNullOrEmpty(filtro))
            {
                // La búsqueda funciona por nombre del producto O por nombre del proveedor.
                sql += " AND (LOWER(Descripcion) LIKE @b OR LOWER(IFNULL(Proveedor,'')) LIKE @b)" + orden;
                tabla = BaseDatos.Consultar(sql, new Dictionary<string, object> { { "@b", "%" + filtro + "%" } });
            }
            else
            {
                sql += orden;
                tabla = BaseDatos.Consultar(sql);
            }

            foreach (DataRow producto in tabla.Rows)
            {
                long id = Convert.ToInt64(producto["Id"]);
                decimal cantidad = BaseDatos.ADecimal(producto["Cantidad"].ToString());
                string unidad = producto["Unidad"].ToString();
                decimal costo = BaseDatos.ADecimal(producto["Costo"].ToString());
                decimal precio = BaseDatos.ADecimal(producto["Precio"].ToString());

                var vals = new List<object>();
                vals.Add(producto["Descripcion"].ToString());
                vals.Add(FormatearInicial(producto, unidad));
                vals.Add(FormatearCantidad(cantidad, unidad));   // General (se va restando)

                // Todas las columnas de tipo (incl. Primera) muestran lo ACUMULADO vendido (ProductoTipos).
                mapaTipos.TryGetValue(id, out var tp);
                foreach (string tipo in tiposCols)
                {
                    decimal kg = (tp != null && tp.TryGetValue(tipo, out var v)) ? v : 0;
                    vals.Add(kg > 0 ? FormatearCantidad(kg, unidad) : "-");
                }

                vals.Add(unidad);
                vals.Add($"${costo:F2}");
                vals.Add($"${precio:F2}");
                vals.Add(producto["Proveedor"] == DBNull.Value ? "" : producto["Proveedor"].ToString());
                vals.Add(producto["Lotes"] == DBNull.Value ? "" : producto["Lotes"].ToString());
                vals.Add("Mover");
                vals.Add("Editar");
                vals.Add("Eliminar");

                int rowIndex = dgv.Rows.Add(vals.ToArray());
                dgv.Rows[rowIndex].Tag = id;
                EstilizarBotones(dgv.Rows[rowIndex]);
            }
        }

        // Muestra los kg de una calidad; 0 se muestra como "-"
        private string FormatearCalidad(object valor)
        {
            if (valor == null || valor == DBNull.Value) return "-";
            decimal kg = BaseDatos.ADecimal(valor.ToString());
            return kg > 0 ? $"{kg:0.##} kg" : "-";
        }

        private decimal KgVal(object valor) =>
            (valor == null || valor == DBNull.Value) ? 0 : BaseDatos.ADecimal(valor.ToString());

        // Total del lote = general restante + suma de tipos acumulados (= peso original comprado).
        // Para Piezas no aplica desglose, así que se muestra la cantidad tal cual.
        // Inicial: peso original guardado (fijo, no baja con ventas).
        private string FormatearInicial(DataRow producto, string unidad)
        {
            decimal inicial = producto["InicialKg"] == DBNull.Value ? 0 : BaseDatos.ADecimal(producto["InicialKg"].ToString());
            if (unidad == "Piezas") return $"{(int)inicial} piezas";
            return inicial > 0 ? $"{inicial:0.##} kg" : "-";
        }

        // Da estilo a los botones Editar y Eliminar de una fila (por nombre de columna,
        // porque el número de columnas de tipo es dinámico).
        private void EstilizarBotones(DataGridViewRow fila)
        {
            var dgv = fila.DataGridView;
            int im = dgv.Columns["Mover"].Index;
            int ie = dgv.Columns["Editar"].Index;
            int ix = dgv.Columns["Eliminar"].Index;

            fila.Cells[im].Style.BackColor = Color.FromArgb(230, 170, 60);
            fila.Cells[im].Style.ForeColor = Color.White;
            fila.Cells[im].Style.Font = new Font("Arial", 10, FontStyle.Bold);
            fila.Cells[im].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            fila.Cells[ie].Style.BackColor = Color.FromArgb(50, 150, 255);
            fila.Cells[ie].Style.ForeColor = Color.White;
            fila.Cells[ie].Style.Font = new Font("Arial", 10, FontStyle.Bold);
            fila.Cells[ie].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            fila.Cells[ix].Style.BackColor = Color.FromArgb(255, 100, 100);
            fila.Cells[ix].Style.ForeColor = Color.White;
            fila.Cells[ix].Style.Font = new Font("Arial", 10, FontStyle.Bold);
            fila.Cells[ix].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // Función para formatear cantidad: < 1 kg en gramos, >= 1 kg en kilos
        private string FormatearCantidad(decimal cantidadEnKilos, string unidad)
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

        private void BuscarProductos(TextBox txtBuscar, Panel panelPrincipal)
        {
            string busqueda = txtBuscar.Text.Trim().ToLower();
            DataGridView dgvProductos = panelPrincipal.Controls.Find("dgvProductos", true)[0] as DataGridView;

            try
            {
                LlenarFilas(dgvProductos, busqueda);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error en búsqueda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0) return;

            long id = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);

            if (dgv.Columns[e.ColumnIndex].Name == "Mover")
            {
                MoverSobrante(id);
            }
            else if (dgv.Columns[e.ColumnIndex].Name == "Editar")
            {
                EditarProducto(id);
            }
            else if (dgv.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                EliminarProducto(id);
            }
        }

        // Mueve el sobrante (General) de un lote a OTRO lote del mismo producto (pregunta el destino).
        private void MoverSobrante(long idOrigen)
        {
            try
            {
                var o = BaseDatos.Consultar(
                    "SELECT Descripcion, Cantidad, Unidad, IFNULL(Proveedor,'') AS Proveedor, IFNULL(Camion,'') AS Camion FROM Productos WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", idOrigen } });
                if (o.Rows.Count == 0) return;
                string nombre = o.Rows[0]["Descripcion"].ToString();
                string unidad = o.Rows[0]["Unidad"].ToString();
                decimal disponible = BaseDatos.ADecimal(o.Rows[0]["Cantidad"].ToString());
                string provOrigen = o.Rows[0]["Proveedor"].ToString();
                string loteOrigen = o.Rows[0]["Camion"].ToString();

                if (disponible <= 0)
                {
                    MessageBox.Show("Este lote no tiene existencia para mover.", "Mover", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Destinos: otros lotes ACTIVOS del MISMO producto.
                var dest = BaseDatos.Consultar(
                    @"SELECT Id, IFNULL(Proveedor,'') AS Proveedor, IFNULL(Camion,'') AS Camion, Cantidad
                      FROM Productos
                      WHERE Activo = 1 AND LOWER(Descripcion) = LOWER(@n) AND Id <> @id
                      ORDER BY Fecha ASC, Id ASC;",
                    new Dictionary<string, object> { { "@n", nombre }, { "@id", idOrigen } });
                if (dest.Rows.Count == 0)
                {
                    MessageBox.Show($"No hay otro lote de '{nombre}' al cual mover.\n\nRegistra otro lote de este producto primero.",
                        "Mover", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                Form dlg = new Form
                {
                    Text = "Mover sobrante a otro lote",
                    Size = new Size(520, 320),
                    StartPosition = FormStartPosition.CenterScreen,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    BackColor = Color.FromArgb(30, 100, 200),
                    ForeColor = Color.White,
                    MaximizeBox = false,
                    MinimizeBox = false
                };
                Panel p = new Panel { Size = new Size(520, 250), Location = new Point(380, 230), BackColor = Color.FromArgb(30, 100, 200) };
                dlg.Controls.Add(p);

                p.Controls.Add(new Label { Text = $"Producto: {nombre}", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(20, 12) });
                string extraOrig = provOrigen + (string.IsNullOrEmpty(loteOrigen) ? "" : " · Lote " + loteOrigen);
                p.Controls.Add(new Label { Text = $"Origen: {extraOrig}   ·   Disponible: {disponible:0.##} kg", ForeColor = Color.FromArgb(255, 220, 120), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(20, 42) });

                p.Controls.Add(new Label { Text = "Mover a (lote destino):", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(20, 82) });
                ComboBox cmbDest = new ComboBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Font = new Font("Arial", 10), Size = new Size(300, 30), Location = new Point(20, 108), DropDownStyle = ComboBoxStyle.DropDownList };
                var idsDest = new List<long>();
                foreach (DataRow r in dest.Rows)
                {
                    long did = Convert.ToInt64(r["Id"]);
                    string dprov = r["Proveedor"].ToString();
                    string dlote = r["Camion"].ToString();
                    decimal dcant = BaseDatos.ADecimal(r["Cantidad"].ToString());
                    string txt = (string.IsNullOrEmpty(dprov) ? "(sin proveedor)" : dprov) + (string.IsNullOrEmpty(dlote) ? "" : " · Lote " + dlote) + $" · {dcant:0.##} kg";
                    cmbDest.Items.Add(txt);
                    idsDest.Add(did);
                }
                cmbDest.SelectedIndex = 0;
                p.Controls.Add(cmbDest);

                p.Controls.Add(new Label { Text = "Kg a mover:", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(20, 150) });
                TextBox txtKg = new TextBox { Text = disponible.ToString("0.##"), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(120, 30), Location = new Point(130, 147) };
                txtKg.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
                p.Controls.Add(txtKg);

                Button btnMover = new Button { Text = "MOVER", BackColor = Color.FromArgb(80, 200, 120), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 42), Location = new Point(20, 195), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btnMover.FlatAppearance.BorderSize = 0;
                btnMover.Click += (s, e) =>
                {
                    if (!decimal.TryParse(txtKg.Text.Trim(), out decimal kg) || kg <= 0)
                    {
                        MessageBox.Show("Ingrese los kg a mover.", "Mover", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    if (kg > disponible)
                    {
                        MessageBox.Show($"Solo hay {disponible:0.##} kg disponibles en el origen.", "Mover", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    long idDestino = idsDest[cmbDest.SelectedIndex];
                    if (EjecutarMover(idOrigen, idDestino, kg))
                    {
                        MessageBox.Show($"Se movieron {kg:0.##} kg al lote destino.", "Mover", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        dlg.Close();
                        Shell.Instancia.Navegar(new Form_VerProductos());
                    }
                };
                p.Controls.Add(btnMover);

                Button btnCancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 42), Location = new Point(200, 195), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btnCancelar.FlatAppearance.BorderSize = 0;
                btnCancelar.Click += (s, e) => dlg.Close();
                p.Controls.Add(btnCancelar);

                dlg.KeyPreview = true;
                dlg.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) dlg.Close(); };
                Pantalla.Ajustar(dlg);
                dlg.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Transacción: mueve 'kg' de General e Inicial del origen al destino. Cierra el origen si queda en 0.
        private bool EjecutarMover(long idOrigen, long idDestino, decimal kg)
        {
            try
            {
                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();

                // Solo se mueve el GENERAL (existencia física). Inicial y los tipos vendidos
                // (Primera/Segunda/…) NO se tocan: son historial de cada lote.
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad - @kg WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.Parameters.AddWithValue("@id", idOrigen);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad + @kg WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.Parameters.AddWithValue("@id", idDestino);
                    cmd.ExecuteNonQuery();
                }
                // El lote origen NO se cierra: se queda visible en General 0 con su Inicial e historial.

                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al mover: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void EditarProducto(long id)
        {
            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Descripcion, Cantidad, Unidad, Costo, Precio, Proveedor, Camion, PrimeraKg, SegundaKg, GrandesKg, DesperdicioKg FROM Productos WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });

                if (tabla.Rows.Count == 0) return;
                DataRow producto = tabla.Rows[0];

                string descripcion = producto["Descripcion"].ToString();

                // Cada renglón es un lote: el campo Lote muestra el Camion (número de lote) del renglón.
                string lotesTexto = producto["Camion"] == DBNull.Value ? "" : producto["Camion"].ToString();

                // Crear formulario de edición
                Form formEditar = new Form();
                formEditar.Text = "Editar Producto";
                formEditar.Size = new Size(640, 640);
                formEditar.StartPosition = FormStartPosition.CenterScreen;
                formEditar.BackColor = Color.FromArgb(30, 100, 200);
                formEditar.FormBorderStyle = FormBorderStyle.FixedDialog;
                formEditar.MaximizeBox = false;
                // Cierre de emergencia con Esc: regresa a la lista sin guardar.
                formEditar.KeyPreview = true;
                formEditar.KeyDown += (sEsc, eEsc) => { if (eEsc.KeyCode == Keys.Escape) Shell.Instancia.Navegar(new Form_VerProductos()); };

                Panel panelEditar = new Panel();
                panelEditar.BackColor = Color.FromArgb(30, 100, 200);
                panelEditar.Size = new Size(640, 560);
                panelEditar.Location = new Point(320, 90);   // centrado en la ventana fija 1280x720
                panelEditar.Padding = new Padding(20);
                formEditar.Controls.Add(panelEditar);

                Label labelTitulo = new Label();
                labelTitulo.Text = $"Editar: {descripcion}";
                labelTitulo.ForeColor = Color.White;
                labelTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
                labelTitulo.AutoSize = true;
                labelTitulo.Location = new Point(20, 15);
                panelEditar.Controls.Add(labelTitulo);

                Font fCampo = new Font("Arial", 11);
                Color colFondo = Color.FromArgb(70, 130, 220);
                Color colReadOnly = Color.FromArgb(45, 75, 130);
                Color colHint = Color.FromArgb(200, 210, 235);
                Font fHint = new Font("Arial", 8, FontStyle.Italic);
                int colIzq = 20, colDer = 330;
                Size tam = new Size(270, 32);

                // Filtro: solo números y punto decimal.
                KeyPressEventHandler soloNumeros = (sender, e) =>
                {
                    if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                        e.Handled = true;
                };

                // ---- Columna izquierda ----
                panelEditar.Controls.Add(new Label { Text = "Descripción:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colIzq, 60) });
                TextBox txtDescripcion = new TextBox { BackColor = colFondo, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colIzq, 86), Font = fCampo, Text = producto["Descripcion"].ToString() };
                panelEditar.Controls.Add(txtDescripcion);

                panelEditar.Controls.Add(new Label { Text = "Cantidad (General):", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colIzq, 132) });
                panelEditar.Controls.Add(new Label { Text = "solo lectura", ForeColor = colHint, Font = fHint, AutoSize = true, Location = new Point(colIzq + 165, 136) });
                TextBox txtCantidad = new TextBox { BackColor = colReadOnly, ForeColor = Color.FromArgb(200, 200, 200), BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colIzq, 158), Font = fCampo, Text = producto["Cantidad"].ToString(), ReadOnly = true, TabStop = false };
                panelEditar.Controls.Add(txtCantidad);

                panelEditar.Controls.Add(new Label { Text = "Unidad:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colIzq, 204) });
                ComboBox cmbUnidad = new ComboBox { BackColor = colFondo, ForeColor = Color.White, Size = tam, Location = new Point(colIzq, 230), Font = fCampo, DropDownStyle = ComboBoxStyle.DropDownList };
                cmbUnidad.Items.AddRange(new object[] { "Gramos", "Kilos", "Toneladas", "Piezas" });
                cmbUnidad.SelectedItem = producto["Unidad"].ToString();
                panelEditar.Controls.Add(cmbUnidad);

                panelEditar.Controls.Add(new Label { Text = "Costo por Unidad:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colIzq, 276) });
                TextBox txtCosto = new TextBox { BackColor = colFondo, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colIzq, 302), Font = fCampo, Text = producto["Costo"].ToString() };
                txtCosto.KeyPress += soloNumeros;
                panelEditar.Controls.Add(txtCosto);

                // ---- Columna derecha ----
                panelEditar.Controls.Add(new Label { Text = "Precio por Unidad:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colDer, 60) });
                TextBox txtPrecio = new TextBox { BackColor = colFondo, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colDer, 86), Font = fCampo, Text = producto["Precio"].ToString() };
                txtPrecio.KeyPress += soloNumeros;
                panelEditar.Controls.Add(txtPrecio);

                panelEditar.Controls.Add(new Label { Text = "Proveedor:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colDer, 132) });
                TextBox txtProveedor = new TextBox { BackColor = colFondo, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colDer, 158), Font = fCampo, Text = producto["Proveedor"] == DBNull.Value ? "" : producto["Proveedor"].ToString() };
                panelEditar.Controls.Add(txtProveedor);

                panelEditar.Controls.Add(new Label { Text = "Lote:", ForeColor = Color.White, Font = fCampo, AutoSize = true, Location = new Point(colDer, 204) });
                panelEditar.Controls.Add(new Label { Text = "solo lectura", ForeColor = colHint, Font = fHint, AutoSize = true, Location = new Point(colDer + 55, 208) });
                TextBox txtCamion = new TextBox { BackColor = colReadOnly, ForeColor = Color.FromArgb(200, 200, 200), BorderStyle = BorderStyle.FixedSingle, Size = tam, Location = new Point(colDer, 230), Font = fCampo, Text = lotesTexto, ReadOnly = true, TabStop = false };
                panelEditar.Controls.Add(txtCamion);

                // ---- Tipos de calidad (catálogo). Solo el ADMIN puede eliminar tipos (botón X). ----
                bool esAdmin = Sesion.Tipo == "admin";
                panelEditar.Controls.Add(new Label
                {
                    Text = esAdmin ? "Tipos de calidad — el admin puede eliminar (X):" : "Tipos de calidad:",
                    ForeColor = Color.FromArgb(220, 220, 120),
                    Font = new Font("Arial", 9, FontStyle.Italic),
                    AutoSize = true,
                    Location = new Point(colIzq, 360)
                });

                int tx = colIzq, ty = 388;
                foreach (string tp in BaseDatos.TiposActivos())
                {
                    var lblT = new Label { Text = tp, ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(tx, ty + 4) };
                    panelEditar.Controls.Add(lblT);
                    int wLbl = TextRenderer.MeasureText(tp, lblT.Font).Width;

                    if (esAdmin)
                    {
                        string tipoNom = tp;
                        var btnX = new Button { Text = "X", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 8, FontStyle.Bold), Size = new Size(24, 24), Location = new Point(tx + wLbl + 4, ty), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                        btnX.FlatAppearance.BorderSize = 0;
                        btnX.Click += (s2, e2) => { if (EliminarTipo(tipoNom)) Shell.Instancia.Navegar(new Form_VerProductos()); };
                        panelEditar.Controls.Add(btnX);
                        tx += wLbl + 40;
                    }
                    else
                    {
                        tx += wLbl + 25;
                    }
                    if (tx > 560) { tx = colIzq; ty += 34; }
                }

                // ---- Agregar a DESPERDICIO (suma al tipo y descuenta del general de este lote) ----
                panelEditar.Controls.Add(new Label { Text = "Agregar a Desperdicio (kg):", ForeColor = Color.FromArgb(255, 200, 120), Font = fCampo, AutoSize = true, Location = new Point(colIzq, 434) });
                TextBox txtDesp = new TextBox { BackColor = colFondo, ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Size = new Size(90, 30), Location = new Point(colIzq + 275, 431), Font = fCampo };
                txtDesp.KeyPress += soloNumeros;
                panelEditar.Controls.Add(txtDesp);

                Button btnDesp = new Button { Text = "APLICAR", BackColor = Color.FromArgb(230, 170, 60), ForeColor = Color.White, Font = new Font("Arial", 9, FontStyle.Bold), Size = new Size(95, 30), Location = new Point(colIzq + 375, 431), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
                btnDesp.FlatAppearance.BorderSize = 0;
                btnDesp.Click += (s3, e3) =>
                {
                    if (!decimal.TryParse(txtDesp.Text.Trim(), out decimal kgDesp) || kgDesp <= 0)
                    {
                        MessageBox.Show("Ingrese los kg a marcar como desperdicio.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    if (MessageBox.Show($"¿Marcar {kgDesp:0.##} kg como Desperdicio?\nSe descontarán del general de este lote.",
                        "Desperdicio", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    if (AgregarDesperdicio(id, kgDesp))
                    {
                        MessageBox.Show($"Se agregaron {kgDesp:0.##} kg a Desperdicio y se descontaron del general.", "Desperdicio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Shell.Instancia.Navegar(new Form_VerProductos());
                    }
                };
                panelEditar.Controls.Add(btnDesp);

                // Botón Guardar (azul)
                Button btnGuardar = new Button();
                btnGuardar.Text = "GUARDAR";
                btnGuardar.BackColor = Color.FromArgb(50, 150, 255);
                btnGuardar.ForeColor = Color.White;
                btnGuardar.Font = new Font("Arial", 11, FontStyle.Bold);
                btnGuardar.Size = new Size(130, 42);
                btnGuardar.Location = new Point(150, 485);
                btnGuardar.FlatStyle = FlatStyle.Flat;
                btnGuardar.FlatAppearance.BorderSize = 0;
                btnGuardar.Cursor = Cursors.Hand;
                btnGuardar.Click += (sender, e) =>
                {
                    string nuevaDesc = txtDescripcion.Text.Trim();
                    if (string.IsNullOrEmpty(nuevaDesc))
                    {
                        MessageBox.Show("La descripción no puede quedar vacía.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Cantidad, tipos y lote son SOLO LECTURA: no se modifican aquí.
                    decimal costo = 0;
                    if (!string.IsNullOrWhiteSpace(txtCosto.Text) &&
                        (!decimal.TryParse(txtCosto.Text, out costo) || costo < 0))
                    {
                        MessageBox.Show("Costo inválido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Precio OPCIONAL: en blanco se guarda como 0
                    decimal precio = 0;
                    if (!string.IsNullOrWhiteSpace(txtPrecio.Text) &&
                        (!decimal.TryParse(txtPrecio.Text, out precio) || precio < 0))
                    {
                        MessageBox.Show("Precio inválido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    string uNorm = Unidades.Normalizar(cmbUnidad.SelectedItem.ToString());

                    BaseDatos.EjecutarComando(
                        @"UPDATE Productos
                          SET Descripcion = @desc, Unidad = @unidad, Costo = @costo, Precio = @precio,
                              Proveedor = @prov, Fecha = datetime('now','localtime')
                          WHERE Id = @id;",
                        new Dictionary<string, object>
                        {
                            { "@desc", nuevaDesc },
                            { "@unidad", uNorm },
                            { "@costo", costo },
                            { "@precio", precio },
                            { "@prov", txtProveedor.Text.Trim() },
                            { "@id", id }
                        });
                    MessageBox.Show("Producto actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Shell.Instancia.Navegar(new Form_VerProductos());
                };
                AgregarEfecto3DPequeño(btnGuardar);
                panelEditar.Controls.Add(btnGuardar);

                // Botón Cancelar (rojo)
                Button btnCancelar = new Button();
                btnCancelar.Text = "CANCELAR";
                btnCancelar.BackColor = Color.FromArgb(255, 100, 100);
                btnCancelar.ForeColor = Color.White;
                btnCancelar.Font = new Font("Arial", 11, FontStyle.Bold);
                btnCancelar.Size = new Size(130, 42);
                btnCancelar.Location = new Point(340, 485);
                btnCancelar.FlatStyle = FlatStyle.Flat;
                btnCancelar.FlatAppearance.BorderSize = 0;
                btnCancelar.Cursor = Cursors.Hand;
                btnCancelar.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerProductos());
                AgregarEfecto3DPequeño(btnCancelar);
                panelEditar.Controls.Add(btnCancelar);

                // Atajos: F1 Descripción, F2 Cantidad, F3 Unidad, F4 Costo, F5 Precio, F6 Proveedor, F7 Camión, F9 = GUARDAR
                Atajos.Configurar(formEditar, new Control[] { txtDescripcion, txtCantidad, cmbUnidad, txtCosto, txtPrecio, txtProveedor, txtCamion }, btnGuardar);

                // Se muestra dentro de la misma ventana (sin abrir otra)
                Pantalla.Ajustar(formEditar);
                Shell.Instancia.Navegar(formEditar);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

        // Elimina (desactiva) un tipo del catálogo. Solo admin. Devuelve true si se eliminó.
        private bool EliminarTipo(string nombre)
        {
            if (Sesion.Tipo != "admin")
            {
                MessageBox.Show("Solo el administrador puede eliminar tipos.", "Permiso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // Los 4 tipos base no se pueden eliminar (el programa depende de ellos).
            string n = (nombre ?? "").Trim().ToLowerInvariant();
            if (n == "primera" || n == "segunda" || n == "grandes" || n == "desperdicio")
            {
                MessageBox.Show($"El tipo \"{nombre}\" es uno de los básicos y no se puede eliminar.",
                    "Tipo básico", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            DialogResult r = MessageBox.Show(
                $"¿Eliminar el tipo \"{nombre}\" del catálogo?\n\n" +
                "Ya no aparecerá al vender. Lo que ya se vendió de ese tipo se conserva como registro.",
                "Eliminar tipo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return false;
            try
            {
                BaseDatos.EjecutarComando(
                    "UPDATE Tipos SET Activo = 0 WHERE LOWER(Nombre) = LOWER(@n);",
                    new Dictionary<string, object> { { "@n", nombre } });
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar el tipo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Marca 'kg' del general (Cantidad) de este lote como Desperdicio: general -= kg, Desperdicio += kg.
        private bool AgregarDesperdicio(long id, decimal kg)
        {
            try
            {
                object gen = BaseDatos.EjecutarEscalar(
                    "SELECT Cantidad FROM Productos WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });
                decimal general = (gen == null || gen == DBNull.Value) ? 0 : Convert.ToDecimal(gen);
                if (kg > general)
                {
                    MessageBox.Show($"Solo hay {general:0.##} kg en el general.\nNo se pueden marcar {kg:0.##} kg como desperdicio.",
                        "Sin existencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = "UPDATE Productos SET Cantidad = Cantidad - @kg WHERE Id = @id;";
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO ProductoTipos (ProductoId, Tipo, Kg) VALUES (@id, 'Desperdicio', @kg)
                                        ON CONFLICT(ProductoId, Tipo) DO UPDATE SET Kg = Kg + @kg;";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.ExecuteNonQuery();
                }
                // Bitácora de desperdicio (para el Corte de Caja por periodo).
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO Desperdicios (ProductoId, Descripcion, Kg, Origen, Fecha)
                                        VALUES (@id, (SELECT Descripcion FROM Productos WHERE Id = @id), @kg, 'Editar producto', datetime('now','localtime'));";
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@kg", kg);
                    cmd.ExecuteNonQuery();
                }
                tx.Commit();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al agregar a desperdicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void EliminarProducto(long id)
        {
            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Descripcion FROM Productos WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });

                if (tabla.Rows.Count == 0) return;
                string descripcion = tabla.Rows[0]["Descripcion"].ToString();

                DialogResult resultado = MessageBox.Show(
                    $"¿Desea eliminar el producto '{descripcion}'?\n\nEsta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Borrado lógico: se desactiva para no romper las ventas que lo referencian.
                    BaseDatos.EjecutarComando(
                        "UPDATE Productos SET Activo = 0 WHERE Id = @id;",
                        new Dictionary<string, object> { { "@id", id } });
                    MessageBox.Show("Producto eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarProductos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}