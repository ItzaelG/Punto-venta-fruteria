using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    // Los proveedores viven como texto en los productos (cada lote tiene su proveedor).
    // Aquí se ven, se renombran (en todos sus lotes) o se quitan (los lotes quedan sin proveedor).
    public class Form_VerProveedores : Form
    {
        public Form_VerProveedores()
        {
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarProveedores();
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Ver Proveedores";

            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            Label titulo = new Label
            {
                Text = "GESTIONAR PROVEEDORES",
                ForeColor = Color.White,
                Font = new Font("Arial", 28, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(320, 20)
            };
            panelPrincipal.Controls.Add(titulo);

            Label linea = new Label { BackColor = Color.White, Size = new Size(600, 4), Location = new Point(320, 70) };
            panelPrincipal.Controls.Add(linea);

            Label lblBuscar = new Label
            {
                Text = "Buscar proveedor:",
                ForeColor = Color.White,
                Font = new Font("Arial", 11, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(30, 100)
            };
            panelPrincipal.Controls.Add(lblBuscar);

            TextBox txtBuscar = new TextBox
            {
                Name = "txtBuscar",
                BackColor = Color.FromArgb(70, 130, 220),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(350, 35),
                Location = new Point(30, 128),
                Font = new Font("Arial", 11)
            };
            txtBuscar.TextChanged += (s, e) => CargarProveedores(txtBuscar.Text.Trim());
            panelPrincipal.Controls.Add(txtBuscar);

            DataGridView dgv = new DataGridView();
            dgv.Name = "dgvProveedores";
            dgv.BackColor = Color.FromArgb(70, 130, 220);
            dgv.ForeColor = Color.White;
            dgv.Size = new Size(1220, 400);
            dgv.Location = new Point(30, 175);
            dgv.Font = new Font("Arial", 11);
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = false;            // se edita SOLO la columna Precio (las demás se bloquean)
            dgv.RowHeadersVisible = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 140, 220);
            dgv.DefaultCellStyle.SelectionForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(50, 110, 190);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.RowTemplate.Height = 35;

            // Vista contable por lote. SEG+DESP junta segundas y desperdicio; se restan del
            // PESO para el SUBTOTAL. EFECTIVO = Subtotal × Precio; ABONO = deuda al proveedor;
            // REEMBOLSO = valor del desperdicio devuelto (desperdicio × precio).
            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Fecha", "Fecha");
            dgv.Columns.Add("Lote", "Lote");
            dgv.Columns.Add("Peso", "Peso");
            dgv.Columns.Add("SegDesp", "Seg + Desp");
            dgv.Columns.Add("Subtotal", "Subtotal");
            dgv.Columns.Add("Precio", "Precio");
            dgv.Columns.Add("Efectivo", "Efectivo");
            dgv.Columns.Add("Abono", "Abono");
            dgv.Columns.Add("Reembolso", "Reembolso");
            dgv.Columns.Add("Pagar", "");           // pagar (saldar) la deuda del lote
            dgv.Columns.Add("Ticket", "");          // resumen del lote para el proveedor
            dgv.Columns.Add("LoteId", "");          // oculta: Id del lote (Productos.Id)
            dgv.Columns["LoteId"].Visible = false;
            foreach (DataGridViewColumn c in dgv.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;

            // Todo es de solo lectura MENOS la columna Precio (editable aquí).
            foreach (DataGridViewColumn c in dgv.Columns) c.ReadOnly = true;
            dgv.Columns["Precio"].ReadOnly = false;

            dgv.Columns["Nombre"].FillWeight = 105;
            dgv.Columns["Fecha"].FillWeight = 80;
            dgv.Columns["Lote"].FillWeight = 65;
            dgv.Columns["Peso"].FillWeight = 65;
            dgv.Columns["SegDesp"].FillWeight = 95;
            dgv.Columns["Subtotal"].FillWeight = 75;
            dgv.Columns["Precio"].FillWeight = 70;
            dgv.Columns["Efectivo"].FillWeight = 80;
            dgv.Columns["Abono"].FillWeight = 80;
            dgv.Columns["Reembolso"].FillWeight = 90;
            dgv.Columns["Pagar"].FillWeight = 80;
            dgv.Columns["Ticket"].FillWeight = 75;
            // La columna editable se resalta para que se note.
            dgv.Columns["Precio"].DefaultCellStyle.BackColor = Color.FromArgb(90, 150, 235);

            panelPrincipal.Controls.Add(dgv);

            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVolver.Size = new Size(250, 50);
            btnVolver.Location = new Point(500, 600);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Proveedores",
                "GESTIONAR PROVEEDORES - ¿Cómo funciona?\r\n\r\n" +
                "Un renglón por cada LOTE recibido de cada proveedor:\r\n" +
                "  PESO: kilos originales del lote.\r\n" +
                "  SEG + DESP: segundas y desperdicio juntos (kilos, salen de las ventas).\r\n" +
                "  SUBTOTAL: Peso − (Seg + Desp) = los kilos buenos.\r\n" +
                "  PRECIO: costo por kilo. SE PUEDE EDITAR: haz doble clic en la celda,\r\n" +
                "     escribe el nuevo precio y presiona Enter (se recalcula solo).\r\n" +
                "  EFECTIVO: Subtotal × Precio (lo que se paga).\r\n" +
                "  ABONO: lo que se le debe al proveedor (dice \"Pagado\" si ya se saldó).\r\n" +
                "  REEMBOLSO: valor del desperdicio que se le devuelve.\r\n\r\n" +
                "BUSCAR: filtra por nombre.\r\n" +
                "PAGAR: paga la deuda al proveedor (total o parcial); al saldarla, ABONO dice \"Pagado\". Imprime ticket.\r\n" +
                "TICKET: imprime un RESUMEN del lote (peso, segundas, desperdicio, subtotal, precio, " +
                "efectivo, deuda y reembolso) para mostrárselo al proveedor.\r\n\r\n" +
                "El precio también se edita en VER PRODUCTOS → EDITAR (campo Costo).\r\n\r\n" +
                "Atajo:  F1 = Buscar.");

            // Atajo: F1 = campo Buscar
            Atajos.Configurar(this, new Control[] { txtBuscar }, null);
        }

        private void CargarProveedores(string filtro = "")
        {
            try
            {
                Panel panel = this.Controls[0] as Panel;
                DataGridView dgv = panel.Controls.Find("dgvProveedores", true)[0] as DataGridView;
                dgv.Rows.Clear();

                // Una fila por LOTE recibido: fecha, kilos recibidos (InicialKg),
                // precio por kg (Costo), total de la compra y lo que se le debe al proveedor.
                // Por lote: peso original (InicialKg), y los kg acumulados de Segunda y
                // Desperdicio (de ProductoTipos). El precio es el Costo (editable).
                var tabla = BaseDatos.Consultar(
                    @"SELECT p.Id, p.Proveedor, date(p.Fecha) AS F, IFNULL(p.Camion,'') AS Lote,
                             p.InicialKg AS Peso, p.Costo AS Precio, IFNULL(p.DeudaProveedor,0) AS Abono,
                             IFNULL((SELECT Kg FROM ProductoTipos t WHERE t.ProductoId = p.Id AND LOWER(t.Tipo) = 'segunda'), 0) AS Segundas,
                             IFNULL((SELECT Kg FROM ProductoTipos t WHERE t.ProductoId = p.Id AND LOWER(t.Tipo) = 'desperdicio'), 0) AS Desperdicio
                      FROM Productos p
                      WHERE p.Activo = 1 AND p.Proveedor IS NOT NULL AND TRIM(p.Proveedor) <> ''
                        AND LOWER(p.Proveedor) LIKE @b
                      ORDER BY LOWER(p.Proveedor), p.Fecha DESC, p.Id DESC;",
                    new Dictionary<string, object> { { "@b", "%" + filtro.ToLower() + "%" } });

                dgv.CellEndEdit -= DgvProveedores_PrecioEditado;
                dgv.CellClick -= DgvProveedores_CellClick;

                foreach (DataRow fila in tabla.Rows)
                {
                    long loteId = Convert.ToInt64(fila["Id"]);
                    string proveedor = fila["Proveedor"].ToString();
                    string fecha = fila["F"].ToString();
                    string lote = fila["Lote"].ToString().Trim();

                    decimal peso = fila["Peso"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Peso"]);
                    decimal segundas = fila["Segundas"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Segundas"]);
                    decimal desperdicio = fila["Desperdicio"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Desperdicio"]);
                    decimal precio = fila["Precio"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Precio"]);
                    decimal abono = fila["Abono"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Abono"]);

                    decimal segDesp = segundas + desperdicio;        // segundas + desperdicio juntos
                    decimal subtotal = peso - segDesp;               // lo que queda de bueno
                    decimal efectivo = subtotal * precio;            // lo que se paga
                    decimal reembolso = desperdicio * precio;        // valor del desperdicio devuelto

                    bool hayDeuda = abono > 0;

                    int i = dgv.Rows.Add(
                        proveedor,
                        fecha,
                        lote,
                        $"{peso:0.##}",
                        $"{segDesp:0.##}",
                        $"{subtotal:0.##}",
                        precio.ToString("0.##"),          // editable (número simple)
                        $"${efectivo:F2}",
                        hayDeuda ? $"${abono:F2}" : "Pagado",
                        $"${reembolso:F2}",
                        hayDeuda ? "Pagar" : "",
                        "Ticket",
                        loteId.ToString());

                    // Resaltados: abono en ámbar si debe, verde "Pagado" si no; reembolso en naranja.
                    dgv.Rows[i].Cells["Abono"].Style.ForeColor = hayDeuda ? Color.FromArgb(255, 210, 120) : Color.FromArgb(140, 255, 140);
                    dgv.Rows[i].Cells["Abono"].Style.Font = new Font("Arial", 11, FontStyle.Bold);
                    dgv.Rows[i].Cells["Reembolso"].Style.ForeColor = Color.FromArgb(255, 190, 150);
                    dgv.Rows[i].Cells["Efectivo"].Style.ForeColor = Color.FromArgb(180, 255, 180);
                    dgv.Rows[i].Cells["Efectivo"].Style.Font = new Font("Arial", 11, FontStyle.Bold);

                    // Botón PAGAR (verde) solo si hay deuda.
                    if (hayDeuda)
                    {
                        dgv.Rows[i].Cells["Pagar"].Style.BackColor = Color.FromArgb(60, 180, 90);
                        dgv.Rows[i].Cells["Pagar"].Style.ForeColor = Color.White;
                        dgv.Rows[i].Cells["Pagar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                        dgv.Rows[i].Cells["Pagar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    // Botón TICKET (azul) siempre: resumen del lote para el proveedor.
                    dgv.Rows[i].Cells["Ticket"].Style.BackColor = Color.FromArgb(50, 150, 255);
                    dgv.Rows[i].Cells["Ticket"].Style.ForeColor = Color.White;
                    dgv.Rows[i].Cells["Ticket"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgv.Rows[i].Cells["Ticket"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                dgv.CellEndEdit += DgvProveedores_PrecioEditado;
                dgv.CellClick += DgvProveedores_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar proveedores: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Al terminar de editar la celda Precio: guarda el nuevo Costo del lote y recalcula.
        private void DgvProveedores_PrecioEditado(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "Precio") return;
            if (dgv.Rows[e.RowIndex].Cells["LoteId"].Value == null) return;

            long loteId = Convert.ToInt64(dgv.Rows[e.RowIndex].Cells["LoteId"].Value);
            string txt = (dgv.Rows[e.RowIndex].Cells["Precio"].Value?.ToString() ?? "").Trim().Replace("$", "");

            if (!decimal.TryParse(txt, out decimal nuevoPrecio) || nuevoPrecio < 0)
            {
                MessageBox.Show("Precio inválido. Escribe un número (ej. 8 o 8.50).", "Precio", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.BeginInvoke((Action)(() => CargarProveedores()));   // revertir a lo guardado
                return;
            }

            try
            {
                BaseDatos.EjecutarComando(
                    "UPDATE Productos SET Costo = @c WHERE Id = @id;",
                    new Dictionary<string, object> { { "@c", nuevoPrecio }, { "@id", loteId } });
                // Recalcula Efectivo/Reembolso con el nuevo precio (diferido para no chocar con la edición).
                this.BeginInvoke((Action)(() => CargarProveedores()));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar el precio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clic en los botones Pagar (saldar deuda) o Ticket (resumen del lote para el proveedor).
        private void DgvProveedores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string col = dgv.Columns[e.ColumnIndex].Name;
            if (col != "Pagar" && col != "Ticket") return;
            if (dgv.Rows[e.RowIndex].Cells["LoteId"].Value == null) return;

            string valorCelda = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(valorCelda)) return;

            long loteId = Convert.ToInt64(dgv.Rows[e.RowIndex].Cells["LoteId"].Value);

            if (col == "Pagar") PagarDeudaProveedor(loteId);
            else if (col == "Ticket") TicketResumenLote(loteId);
        }

        // Imprime un RESUMEN del lote (peso, segundas, desperdicio, subtotal, precio,
        // efectivo, deuda y reembolso) para mostrárselo al proveedor.
        private void TicketResumenLote(long loteId)
        {
            var t = BaseDatos.Consultar(
                @"SELECT p.Proveedor, p.Descripcion, IFNULL(p.Camion,'') AS Lote, date(p.Fecha) AS F,
                         p.InicialKg AS Peso, p.Costo AS Precio, IFNULL(p.DeudaProveedor,0) AS Abono,
                         IFNULL((SELECT Kg FROM ProductoTipos t WHERE t.ProductoId = p.Id AND LOWER(t.Tipo) = 'segunda'), 0) AS Segundas,
                         IFNULL((SELECT Kg FROM ProductoTipos t WHERE t.ProductoId = p.Id AND LOWER(t.Tipo) = 'desperdicio'), 0) AS Desperdicio
                  FROM Productos p WHERE p.Id = @id;",
                new Dictionary<string, object> { { "@id", loteId } });
            if (t.Rows.Count == 0) return;

            DataRow r = t.Rows[0];
            string proveedor = r["Proveedor"].ToString();
            string producto = r["Descripcion"].ToString();
            string lote = r["Lote"].ToString();
            string fecha = r["F"].ToString();
            decimal peso = Convert.ToDecimal(r["Peso"]);
            decimal segundas = Convert.ToDecimal(r["Segundas"]);
            decimal desperdicio = Convert.ToDecimal(r["Desperdicio"]);
            decimal precio = Convert.ToDecimal(r["Precio"]);
            decimal abono = Convert.ToDecimal(r["Abono"]);

            TicketProveedor.EmitirResumen(proveedor, producto, lote, fecha,
                peso, segundas, desperdicio, precio, abono);
        }

        // Paga (total o parcial) la deuda que se le debe al proveedor por ese lote,
        // baja la deuda, registra el pago e imprime ticket.
        private void PagarDeudaProveedor(long loteId)
        {
            var t = BaseDatos.Consultar(
                "SELECT Proveedor, Descripcion, IFNULL(Camion,'') AS Lote, IFNULL(DeudaProveedor,0) AS Deuda FROM Productos WHERE Id = @id;",
                new Dictionary<string, object> { { "@id", loteId } });
            if (t.Rows.Count == 0) return;

            string proveedor = t.Rows[0]["Proveedor"].ToString();
            string producto = t.Rows[0]["Descripcion"].ToString();
            string lote = t.Rows[0]["Lote"].ToString().Trim();
            if (!string.IsNullOrEmpty(lote)) producto += $" (Lote {lote})";
            decimal deuda = Convert.ToDecimal(t.Rows[0]["Deuda"]);

            if (deuda <= 0)
            {
                MessageBox.Show("Este lote ya está pagado al proveedor.", "Pagar deuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form f = new Form
            {
                Text = "Pagar deuda al proveedor",
                Size = new Size(460, 300),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White
            };

            f.Controls.Add(new Label { Text = $"Proveedor: {proveedor}", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 20) });
            f.Controls.Add(new Label { Text = $"Producto: {producto}", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(25, 50) });
            f.Controls.Add(new Label { Text = $"Se le debe: ${deuda:F2}", ForeColor = Color.FromArgb(255, 210, 120), Font = new Font("Arial", 13, FontStyle.Bold), AutoSize = true, Location = new Point(25, 80) });

            f.Controls.Add(new Label { Text = "Monto a pagar ($):", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(25, 120) });
            TextBox txtMonto = new TextBox { Text = deuda.ToString("F2"), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 13, FontStyle.Bold), Size = new Size(180, 32), Location = new Point(200, 116), TextAlign = HorizontalAlignment.Center };
            txtMonto.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
            f.Controls.Add(txtMonto);

            Label lblRestante = new Label { ForeColor = Color.FromArgb(170, 255, 170), Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(25, 160) };
            f.Controls.Add(lblRestante);
            void Refrescar()
            {
                decimal.TryParse(txtMonto.Text, out decimal m);
                lblRestante.Text = $"Quedaría debiendo: ${Math.Max(0, deuda - m):F2}";
            }
            txtMonto.TextChanged += (s, e) => Refrescar();
            Refrescar();

            Button ok = new Button { Text = "PAGAR E IMPRIMIR", BackColor = Color.FromArgb(60, 180, 90), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(240, 45), Location = new Point(25, 200), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            ok.FlatAppearance.BorderSize = 0;
            Button cancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(150, 45), Location = new Point(280, 200), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(ok);
            f.Controls.Add(cancelar);
            f.CancelButton = cancelar;

            ok.Click += (s, e) =>
            {
                if (!decimal.TryParse(txtMonto.Text, out decimal monto) || monto <= 0)
                {
                    MessageBox.Show("Escribe un monto válido a pagar.", "Pagar deuda", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (monto > deuda)
                {
                    MessageBox.Show($"El monto (${monto:F2}) no puede ser mayor que la deuda (${deuda:F2}).", "Pagar deuda", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                decimal deudaDespues = deuda - monto;
                if (MessageBox.Show($"¿Pagar ${monto:F2} a {proveedor}?\nQuedaría debiendo ${deudaDespues:F2}.",
                        "Pagar deuda", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                try
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Productos SET DeudaProveedor = MAX(0, DeudaProveedor - @m) WHERE Id = @id;",
                        new Dictionary<string, object> { { "@m", monto }, { "@id", loteId } });

                    BaseDatos.EjecutarComando(
                        @"INSERT INTO PagosProveedor (ProductoId, Proveedor, Descripcion, Monto, DeudaAntes, DeudaDespues, Fecha)
                          VALUES (@pid, @prov, @desc, @m, @da, @dd, datetime('now','localtime'));",
                        new Dictionary<string, object>
                        {
                            { "@pid", loteId }, { "@prov", proveedor }, { "@desc", producto },
                            { "@m", monto }, { "@da", deuda }, { "@dd", deudaDespues }
                        });

                    f.DialogResult = DialogResult.OK;
                    f.Close();

                    CargarProveedores();
                    TicketProveedor.Emitir(proveedor, producto, monto, deuda, deudaDespues, DateTime.Now);
                    MessageBox.Show($"Pagado ${monto:F2} a {proveedor}.\nDeuda restante: ${deudaDespues:F2}.",
                        "Pago registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al pagar la deuda: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            f.ShowDialog();
        }

        private void EditarProveedor(string nombreActual)
        {
            Form f = new Form();
            f.Text = "Editar proveedor";
            f.Size = new Size(460, 220);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.BackColor = Color.FromArgb(30, 100, 200);
            f.ForeColor = Color.White;

            f.Controls.Add(new Label { Text = "Nuevo nombre del proveedor:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 20) });
            TextBox txt = new TextBox { Text = nombreActual, BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 13), Size = new Size(400, 35), Location = new Point(25, 55) };
            f.Controls.Add(txt);

            Button ok = new Button { Text = "GUARDAR", BackColor = Color.FromArgb(50, 150, 255), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 45), Location = new Point(40, 120), FlatStyle = FlatStyle.Flat };
            ok.FlatAppearance.BorderSize = 0;
            ok.Click += (s, e) => { f.DialogResult = DialogResult.OK; f.Close(); };
            Button cancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 45), Location = new Point(250, 120), FlatStyle = FlatStyle.Flat };
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(ok);
            f.Controls.Add(cancelar);
            f.AcceptButton = ok;
            f.CancelButton = cancelar;

            // Atajos: F1 Nombre, F9 = GUARDAR
            Atajos.Configurar(f, new Control[] { txt }, ok);

            if (f.ShowDialog() != DialogResult.OK) return;

            string nuevo = txt.Text.Trim();
            if (string.IsNullOrEmpty(nuevo))
            {
                MessageBox.Show("El nombre no puede quedar vacío.", "Editar proveedor", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (nuevo.Equals(nombreActual, StringComparison.Ordinal)) return;

            try
            {
                BaseDatos.EjecutarComando(
                    "UPDATE Productos SET Proveedor = @nuevo WHERE Proveedor = @viejo;",
                    new Dictionary<string, object> { { "@nuevo", nuevo }, { "@viejo", nombreActual } });
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al renombrar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarProveedor(string nombre)
        {
            long enUso = Convert.ToInt64(BaseDatos.EjecutarEscalar(
                "SELECT COUNT(*) FROM Productos WHERE Proveedor = @n;",
                new Dictionary<string, object> { { "@n", nombre } }));

            DialogResult r = MessageBox.Show(
                $"¿Eliminar el proveedor \"{nombre}\"?\n\n" +
                $"Está en {enUso} lote(s); esos lotes quedarán SIN proveedor.\n" +
                "Los productos NO se borran.",
                "Eliminar proveedor", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (r != DialogResult.Yes) return;

            try
            {
                BaseDatos.EjecutarComando(
                    "UPDATE Productos SET Proveedor = '' WHERE Proveedor = @n;",
                    new Dictionary<string, object> { { "@n", nombre } });
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
    }
}
