using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    public class Form_VerClientes : Form
    {
        public Form_VerClientes()
        {
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarClientes();
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Ver Clientes";

            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            Label titulo = new Label
            {
                Text = "VER CLIENTES",
                ForeColor = Color.White,
                Font = new Font("Arial", 28, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(500, 20)
            };
            panelPrincipal.Controls.Add(titulo);

            Label linea = new Label { BackColor = Color.White, Size = new Size(300, 4), Location = new Point(500, 70) };
            panelPrincipal.Controls.Add(linea);

            Label lblBuscar = new Label
            {
                Text = "Buscar cliente:",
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
            txtBuscar.TextChanged += (s, e) => CargarClientes(txtBuscar.Text.Trim());
            panelPrincipal.Controls.Add(txtBuscar);

            DataGridView dgv = new DataGridView();
            dgv.Name = "dgvClientes";
            dgv.BackColor = Color.FromArgb(70, 130, 220);
            dgv.ForeColor = Color.White;
            dgv.Size = new Size(1220, 400);
            dgv.Location = new Point(30, 175);
            dgv.Font = new Font("Arial", 11);
            dgv.AllowUserToAddRows = false;
            dgv.ReadOnly = true;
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

            dgv.Columns.Add("Nombre", "Nombre");
            dgv.Columns.Add("Cajas", "Cajas prestadas");
            dgv.Columns.Add("Estado", "Estado");
            dgv.Columns.Add("Registrado", "Registrado");
            dgv.Columns.Add("CobrarCajas", "");     // cobrar cajas prestadas que no devolvió
            dgv.Columns.Add("TicketCajas", "");     // reimprimir el ticket del último cobro de cajas
            dgv.Columns.Add("Editar", "");
            dgv.Columns.Add("Eliminar", "");
            foreach (DataGridViewColumn c in dgv.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            dgv.Columns["CobrarCajas"].FillWeight = 90;
            dgv.Columns["TicketCajas"].FillWeight = 90;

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

            // Botón de ayuda "?"
            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Ver Clientes",
                "VER CLIENTES - ¿Cómo funciona?\r\n\r\n" +
                "Lista los clientes registrados.\r\n\r\n" +
                "CAJAS PRESTADAS: cuántas cajas se le prestaron al cliente.\r\n" +
                "ESTADO: 'Préstamo' si debe cajas, 'Libre' si no debe ninguna (0).\r\n\r\n" +
                "BUSCAR: filtra por nombre.\r\n" +
                "CAJAS (devolver/cobrar): elige una opción.\r\n" +
                "   • DEVOLVIÓ: el cliente trae de vuelta las cajas. Solo baja el conteo. " +
                "NO se cobra y NO cuenta en el corte de caja.\r\n" +
                "   • PAGA (cobro): el cliente paga las cajas que ya no devolverá. Registra " +
                "el dinero (SÍ cuenta en el corte) e imprime ticket.\r\n" +
                "TICKET CAJAS: reimprime el ticket del último cobro de cajas de ese cliente.\r\n" +
                "EDITAR: cambia el nombre y suma/resta las cajas prestadas " +
                "(con los botones + y -). El estado cambia solo según las cajas.\r\n" +
                "ELIMINAR: quita el cliente de la lista.\r\n\r\n" +
                "Nota: al eliminar un cliente, las ventas que ya tenía NO se borran " +
                "(conservan su nombre como registro).");

            // Atajo: F1 = campo Buscar
            Atajos.Configurar(this, new Control[] { txtBuscar }, null);
        }

        private void CargarClientes(string filtro = "")
        {
            try
            {
                Panel panel = this.Controls[0] as Panel;
                DataGridView dgv = panel.Controls.Find("dgvClientes", true)[0] as DataGridView;
                dgv.Rows.Clear();

                var tabla = BaseDatos.Consultar(
                    "SELECT Id, Nombre, FechaRegistro, Cajas, Estado FROM Clientes WHERE Activo = 1 AND LOWER(Nombre) LIKE @b ORDER BY Nombre;",
                    new Dictionary<string, object> { { "@b", "%" + filtro.ToLower() + "%" } });

                foreach (DataRow fila in tabla.Rows)
                {
                    int cajas = Convert.ToInt32(fila["Cajas"]);
                    string estado = cajas > 0 ? "Préstamo" : "Libre";
                    long clienteId = Convert.ToInt64(fila["Id"]);

                    // ¿Tiene algún cobro de cajas registrado? (para mostrar el botón de ticket)
                    long cobros = 0;
                    try
                    {
                        cobros = Convert.ToInt64(BaseDatos.EjecutarEscalar(
                            "SELECT COUNT(*) FROM CobrosCaja WHERE ClienteId = @id;",
                            new Dictionary<string, object> { { "@id", clienteId } }));
                    }
                    catch { }

                    int i = dgv.Rows.Add(
                        fila["Nombre"].ToString(),
                        cajas.ToString(),
                        estado,
                        fila["FechaRegistro"].ToString(),
                        cajas > 0 ? "Cajas (devolver/cobrar)" : "",
                        cobros > 0 ? "Ticket cajas" : "",
                        "Editar",
                        "Eliminar");

                    dgv.Rows[i].Tag = clienteId;

                    // Color del estado: Préstamo = naranja, Libre = verde
                    dgv.Rows[i].Cells["Estado"].Style.ForeColor = cajas > 0 ? Color.FromArgb(255, 200, 100) : Color.FromArgb(120, 255, 120);
                    dgv.Rows[i].Cells["Estado"].Style.Font = new Font("Arial", 11, FontStyle.Bold);

                    if (cajas > 0)
                    {
                        dgv.Rows[i].Cells["CobrarCajas"].Style.BackColor = Color.FromArgb(230, 170, 60);
                        dgv.Rows[i].Cells["CobrarCajas"].Style.ForeColor = Color.White;
                        dgv.Rows[i].Cells["CobrarCajas"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                        dgv.Rows[i].Cells["CobrarCajas"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }
                    if (cobros > 0)
                    {
                        dgv.Rows[i].Cells["TicketCajas"].Style.BackColor = Color.FromArgb(60, 180, 90);
                        dgv.Rows[i].Cells["TicketCajas"].Style.ForeColor = Color.White;
                        dgv.Rows[i].Cells["TicketCajas"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                        dgv.Rows[i].Cells["TicketCajas"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    }

                    dgv.Rows[i].Cells["Editar"].Style.BackColor = Color.FromArgb(50, 150, 255);
                    dgv.Rows[i].Cells["Editar"].Style.ForeColor = Color.White;
                    dgv.Rows[i].Cells["Editar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgv.Rows[i].Cells["Editar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgv.Rows[i].Cells["Eliminar"].Style.BackColor = Color.FromArgb(255, 100, 100);
                    dgv.Rows[i].Cells["Eliminar"].Style.ForeColor = Color.White;
                    dgv.Rows[i].Cells["Eliminar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgv.Rows[i].Cells["Eliminar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                dgv.CellClick -= DgvClientes_CellClick;
                dgv.CellClick += DgvClientes_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar clientes: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0 || dgv.Rows[e.RowIndex].Tag == null) return;

            long id = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);
            string nombre = dgv.Rows[e.RowIndex].Cells["Nombre"].Value?.ToString() ?? "";
            string col = dgv.Columns[e.ColumnIndex].Name;
            string valorCelda = dgv.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString() ?? "";

            if (col == "Editar") EditarCliente(id, nombre);
            else if (col == "Eliminar") EliminarCliente(id, nombre);
            else if (col == "CobrarCajas" && !string.IsNullOrEmpty(valorCelda)) CobrarCajasDialog(id, nombre);
            else if (col == "TicketCajas" && !string.IsNullOrEmpty(valorCelda)) TicketCajas.ReimprimirUltimo(id, nombre);
        }

        // Diálogo de CAJAS PRESTADAS. Permite dos cosas con un solo botón, según se elija arriba:
        //  - DEVOLVER: el cliente trae de vuelta las cajas. Solo baja el conteo. NO se cobra
        //    y NO se registra dinero, por lo que NO cuenta en el corte de caja.
        //  - COBRAR: el cliente paga las cajas que ya no devolverá. Registra el dinero en
        //    CobrosCaja (eso sí cuenta en el corte) e imprime ticket.
        private void CobrarCajasDialog(long id, string nombre)
        {
            int debe = 0;
            try
            {
                debe = Convert.ToInt32(BaseDatos.EjecutarEscalar(
                    "SELECT Cajas FROM Clientes WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } }));
            }
            catch { }

            if (debe <= 0)
            {
                MessageBox.Show($"El cliente \"{nombre}\" no debe cajas.", "Cajas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Form f = new Form
            {
                Text = "Cajas prestadas",
                Size = new Size(480, 400),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White
            };

            f.Controls.Add(new Label { Text = $"Cliente: {nombre}", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 18) });
            f.Controls.Add(new Label { Text = $"Debe {debe} caja(s).", ForeColor = Color.FromArgb(255, 220, 120), Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(25, 46) });

            // ----- ¿Devolución o Cobro? -----
            RadioButton rbDevolver = new RadioButton { Text = "DEVOLVIÓ las cajas (no se cobra)", ForeColor = Color.FromArgb(150, 255, 170), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(25, 78), Checked = true };
            RadioButton rbCobrar = new RadioButton { Text = "PAGA las cajas (cobro)", ForeColor = Color.FromArgb(255, 210, 120), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(25, 104) };
            f.Controls.Add(rbDevolver);
            f.Controls.Add(rbCobrar);

            // ----- Cuántas -----
            f.Controls.Add(new Label { Text = "Cuántas:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(25, 148) });
            TextBox txtCuantas = new TextBox { Text = debe.ToString(), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(70, 30), Location = new Point(105, 145), TextAlign = HorizontalAlignment.Center };
            txtCuantas.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            f.Controls.Add(txtCuantas);

            // ----- Caja + precio (solo para COBRO) -----
            Label lblCaja = new Label { Text = "Caja:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(25, 192) };
            f.Controls.Add(lblCaja);
            ComboBox cmbTara = new ComboBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Font = new Font("Arial", 10), Size = new Size(340, 30), Location = new Point(80, 189), DropDownStyle = ComboBoxStyle.DropDownList };
            var preciosTara = new List<decimal>();
            try
            {
                var tt = BaseDatos.Consultar("SELECT Caja, IFNULL(Precio,0) AS Precio FROM Taras ORDER BY (CASE WHEN LOWER(Caja) LIKE '%plastico%' OR LOWER(Caja) LIKE '%plástico%' THEN 0 ELSE 1 END), Caja;");
                foreach (DataRow r in tt.Rows)
                {
                    decimal pr = BaseDatos.ADecimal(r["Precio"].ToString());
                    cmbTara.Items.Add($"{r["Caja"]} — ${pr:F2}");
                    preciosTara.Add(pr);
                }
            }
            catch { }
            if (cmbTara.Items.Count > 0) cmbTara.SelectedIndex = 0;
            f.Controls.Add(cmbTara);

            Label lblTotal = new Label { ForeColor = Color.FromArgb(120, 255, 120), Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(25, 234) };
            f.Controls.Add(lblTotal);

            decimal PrecioSel() => (cmbTara.SelectedIndex >= 0 && cmbTara.SelectedIndex < preciosTara.Count) ? preciosTara[cmbTara.SelectedIndex] : 0;

            Button ok = new Button { BackColor = Color.FromArgb(60, 180, 90), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(260, 45), Location = new Point(25, 290), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            ok.FlatAppearance.BorderSize = 0;
            Button cancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(150, 45), Location = new Point(300, 290), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(ok);
            f.Controls.Add(cancelar);
            f.CancelButton = cancelar;

            // Ajusta la interfaz según el modo elegido (devolución vs cobro)
            void Refrescar()
            {
                bool cobro = rbCobrar.Checked;
                lblCaja.Visible = cobro;
                cmbTara.Visible = cobro;
                lblTotal.Visible = cobro;
                int.TryParse(txtCuantas.Text, out int nq);
                if (cobro)
                {
                    ok.Text = "COBRAR E IMPRIMIR";
                    ok.BackColor = Color.FromArgb(230, 170, 60);
                    lblTotal.Text = $"Total a cobrar: ${nq * PrecioSel():F2}";
                }
                else
                {
                    ok.Text = "REGISTRAR DEVOLUCIÓN";
                    ok.BackColor = Color.FromArgb(60, 180, 90);
                }
            }
            rbDevolver.CheckedChanged += (s, e) => Refrescar();
            rbCobrar.CheckedChanged += (s, e) => Refrescar();
            cmbTara.SelectedIndexChanged += (s, e) => Refrescar();
            txtCuantas.TextChanged += (s, e) => Refrescar();
            Refrescar();

            // Datos del movimiento (se usan tras cerrar el diálogo).
            int movNq = 0, movRestante = 0;
            decimal movPrecio = 0, movTotal = 0;
            bool cobroHecho = false, devolucionHecha = false;

            ok.Click += (s, e) =>
            {
                int.TryParse(txtCuantas.Text, out int nq);
                if (nq <= 0) { MessageBox.Show("Indica cuántas cajas.", "Cajas", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (nq > debe) { MessageBox.Show($"El cliente solo debe {debe} cajas.", "Cajas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                int restante = debe - nq;

                if (rbCobrar.Checked)
                {
                    // COBRO: registra dinero (cuenta en el corte) e imprime ticket.
                    decimal precio = PrecioSel();
                    decimal total = nq * precio;
                    if (MessageBox.Show($"¿Cobrar ${total:F2} en efectivo por {nq} caja(s)?\nEl cliente ya no las deberá.",
                            "Cobrar cajas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    try
                    {
                        BaseDatos.EjecutarComando(
                            "UPDATE Clientes SET Cajas = @c, Estado = @e WHERE Id = @id;",
                            new Dictionary<string, object> { { "@c", restante }, { "@e", restante > 0 ? "Préstamo" : "Libre" }, { "@id", id } });

                        BaseDatos.EjecutarComando(
                            @"INSERT INTO CobrosCaja (ClienteId, Cliente, Cajas, PrecioUnit, Total, Restante, Fecha)
                              VALUES (@cid, @cli, @caj, @pu, @tot, @rest, datetime('now','localtime'));",
                            new Dictionary<string, object>
                            {
                                { "@cid", id }, { "@cli", nombre }, { "@caj", nq },
                                { "@pu", precio }, { "@tot", total }, { "@rest", restante }
                            });

                        movNq = nq; movRestante = restante; movPrecio = precio; movTotal = total; cobroHecho = true;
                        f.DialogResult = DialogResult.OK;
                        f.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al cobrar cajas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // DEVOLUCIÓN: solo baja el conteo. NO se cobra, NO cuenta en el corte.
                    if (MessageBox.Show($"¿Registrar DEVOLUCIÓN de {nq} caja(s)?\nNo se cobra nada (no cuenta en el corte de caja).",
                            "Devolver cajas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
                    try
                    {
                        BaseDatos.EjecutarComando(
                            "UPDATE Clientes SET Cajas = @c, Estado = @e WHERE Id = @id;",
                            new Dictionary<string, object> { { "@c", restante }, { "@e", restante > 0 ? "Préstamo" : "Libre" }, { "@id", id } });
                        movNq = nq; movRestante = restante; devolucionHecha = true;
                        f.DialogResult = DialogResult.OK;
                        f.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al registrar devolución: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            };

            f.ShowDialog();

            // Ya cerrado el diálogo: refrescar la tabla e informar.
            if (cobroHecho)
            {
                CargarClientes();
                MessageBox.Show($"Cobrado ${movTotal:F2} por {movNq} caja(s).\nQuedan {movRestante} cajas prestadas.",
                    "Cobro registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                TicketCajas.Emitir(nombre, movNq, movPrecio, movTotal, movRestante, DateTime.Now);
            }
            else if (devolucionHecha)
            {
                CargarClientes();
                MessageBox.Show($"Devolución registrada: {movNq} caja(s).\nQuedan {movRestante} cajas prestadas.\n(No se cobró, no cuenta en el corte.)",
                    "Devolución registrada", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void EditarCliente(long id, string nombreActual)
        {
            // Cajas actuales del cliente
            int cajasActual = 0;
            try
            {
                cajasActual = Convert.ToInt32(BaseDatos.EjecutarEscalar(
                    "SELECT Cajas FROM Clientes WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } }));
            }
            catch { }

            Form f = new Form();
            f.Text = "Editar cliente";
            f.Size = new Size(480, 500);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.BackColor = Color.FromArgb(30, 100, 200);
            f.ForeColor = Color.White;

            f.Controls.Add(new Label { Text = "Nombre:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 20) });
            TextBox txtN = new TextBox { Text = nombreActual, BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 13), Size = new Size(410, 35), Location = new Point(25, 50) };
            f.Controls.Add(txtN);

            f.Controls.Add(new Label { Text = "Cajas prestadas:", ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 105) });

            Button btnMenos = new Button { Text = "-", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Size = new Size(48, 42), Location = new Point(25, 135), FlatStyle = FlatStyle.Flat };
            btnMenos.FlatAppearance.BorderSize = 0;
            TextBox txtCajas = new TextBox { Text = cajasActual.ToString(), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 15, FontStyle.Bold), Size = new Size(90, 42), Location = new Point(80, 135), TextAlign = HorizontalAlignment.Center };
            Button btnMas = new Button { Text = "+", BackColor = Color.FromArgb(100, 200, 100), ForeColor = Color.White, Font = new Font("Arial", 16, FontStyle.Bold), Size = new Size(48, 42), Location = new Point(180, 135), FlatStyle = FlatStyle.Flat };
            btnMas.FlatAppearance.BorderSize = 0;
            Label lblEstado = new Label { ForeColor = Color.White, Font = new Font("Arial", 13, FontStyle.Bold), AutoSize = true, Location = new Point(255, 145) };
            f.Controls.Add(btnMenos);
            f.Controls.Add(txtCajas);
            f.Controls.Add(btnMas);
            f.Controls.Add(lblEstado);

            void RefrescarEstado()
            {
                int.TryParse(txtCajas.Text, out int c);
                if (c < 0) { c = 0; txtCajas.Text = "0"; }
                bool prestamo = c > 0;
                lblEstado.Text = "Estado: " + (prestamo ? "Préstamo" : "Libre");
                lblEstado.ForeColor = prestamo ? Color.FromArgb(255, 200, 100) : Color.FromArgb(120, 255, 120);
            }
            txtCajas.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            txtCajas.TextChanged += (s, e) => RefrescarEstado();
            btnMenos.Click += (s, e) => { int.TryParse(txtCajas.Text, out int c); if (c > 0) c--; txtCajas.Text = c.ToString(); };
            btnMas.Click += (s, e) => { int.TryParse(txtCajas.Text, out int c); c++; txtCajas.Text = c.ToString(); };

            // ===== COBRAR CAJAS PRESTADAS (al precio de la caja) =====
            f.Controls.Add(new Label { Text = "Cobrar cajas prestadas:", ForeColor = Color.FromArgb(255, 220, 120), Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(25, 200) });

            f.Controls.Add(new Label { Text = "Caja:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(25, 230) });
            ComboBox cmbTara = new ComboBox { BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Font = new Font("Arial", 10), Size = new Size(200, 30), Location = new Point(75, 227), DropDownStyle = ComboBoxStyle.DropDownList };
            var preciosTara = new List<decimal>();
            try
            {
                var tt = BaseDatos.Consultar("SELECT Caja, IFNULL(Precio,0) AS Precio FROM Taras ORDER BY (CASE WHEN LOWER(Caja) LIKE '%plastico%' OR LOWER(Caja) LIKE '%plástico%' THEN 0 ELSE 1 END), Caja;");
                foreach (DataRow r in tt.Rows)
                {
                    decimal pr = BaseDatos.ADecimal(r["Precio"].ToString());
                    cmbTara.Items.Add($"{r["Caja"]} — ${pr:F2}");
                    preciosTara.Add(pr);
                }
            }
            catch { }
            if (cmbTara.Items.Count > 0) cmbTara.SelectedIndex = 0;
            f.Controls.Add(cmbTara);

            f.Controls.Add(new Label { Text = "Cuántas:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(290, 230) });
            TextBox txtCuantas = new TextBox { Text = cajasActual.ToString(), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(60, 30), Location = new Point(360, 227), TextAlign = HorizontalAlignment.Center };
            txtCuantas.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true; };
            f.Controls.Add(txtCuantas);

            Label lblTotalCobrar = new Label { ForeColor = Color.FromArgb(120, 255, 120), Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(25, 268) };
            f.Controls.Add(lblTotalCobrar);

            void RefrescarCobro()
            {
                int.TryParse(txtCuantas.Text, out int nq);
                decimal pr = (cmbTara.SelectedIndex >= 0 && cmbTara.SelectedIndex < preciosTara.Count) ? preciosTara[cmbTara.SelectedIndex] : 0;
                lblTotalCobrar.Text = $"Total a cobrar: ${nq * pr:F2}";
            }
            cmbTara.SelectedIndexChanged += (s, e) => RefrescarCobro();
            txtCuantas.TextChanged += (s, e) => RefrescarCobro();
            RefrescarCobro();

            Button btnCobrar = new Button { Text = "COBRAR CAJAS", BackColor = Color.FromArgb(230, 170, 60), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(410, 40), Location = new Point(25, 300), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.Click += (s, e) =>
            {
                int.TryParse(txtCajas.Text, out int debe);
                int.TryParse(txtCuantas.Text, out int nq);
                if (nq <= 0) { MessageBox.Show("Indica cuántas cajas cobrar.", "Cobrar cajas", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (nq > debe) { MessageBox.Show($"El cliente solo debe {debe} cajas.", "Cobrar cajas", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                decimal pr = (cmbTara.SelectedIndex >= 0 && cmbTara.SelectedIndex < preciosTara.Count) ? preciosTara[cmbTara.SelectedIndex] : 0;
                decimal total = nq * pr;
                if (MessageBox.Show($"¿Cobrar ${total:F2} en efectivo por {nq} caja(s)?\nEl cliente ya no las deberá.", "Cobrar cajas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

                int restante = debe - nq;
                try
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Clientes SET Cajas = @c, Estado = @e WHERE Id = @id;",
                        new Dictionary<string, object> { { "@c", restante }, { "@e", restante > 0 ? "Préstamo" : "Libre" }, { "@id", id } });

                    BaseDatos.EjecutarComando(
                        @"INSERT INTO CobrosCaja (ClienteId, Cliente, Cajas, PrecioUnit, Total, Restante, Fecha)
                          VALUES (@cid, @cli, @caj, @pu, @tot, @rest, datetime('now','localtime'));",
                        new Dictionary<string, object>
                        {
                            { "@cid", id }, { "@cli", nombreActual }, { "@caj", nq },
                            { "@pu", pr }, { "@tot", total }, { "@rest", restante }
                        });

                    txtCajas.Text = restante.ToString();
                    txtCuantas.Text = restante.ToString();
                    RefrescarEstado();
                    RefrescarCobro();
                    CargarClientes();
                    TicketCajas.Emitir(nombreActual, nq, pr, total, restante, DateTime.Now);
                    MessageBox.Show($"Cobrado ${total:F2} por {nq} caja(s).\nQuedan {restante} cajas prestadas.", "Cobro registrado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al cobrar cajas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            f.Controls.Add(btnCobrar);

            Button ok = new Button { Text = "GUARDAR", BackColor = Color.FromArgb(50, 150, 255), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 45), Location = new Point(50, 400), FlatStyle = FlatStyle.Flat };
            ok.FlatAppearance.BorderSize = 0;
            ok.Click += (s, e) => { f.DialogResult = DialogResult.OK; f.Close(); };
            Button cancelar = new Button { Text = "CANCELAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(160, 45), Location = new Point(260, 400), FlatStyle = FlatStyle.Flat };
            cancelar.FlatAppearance.BorderSize = 0;
            cancelar.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(ok);
            f.Controls.Add(cancelar);
            f.AcceptButton = ok;
            f.CancelButton = cancelar;

            // Atajos: F1 Nombre, F2 Cajas, F9 = GUARDAR
            Atajos.Configurar(f, new Control[] { txtN, txtCajas }, ok);

            RefrescarEstado();
            if (f.ShowDialog() != DialogResult.OK) return;

            string nuevo = txtN.Text.Trim();
            if (string.IsNullOrEmpty(nuevo))
            {
                MessageBox.Show("El nombre no puede quedar vacío.", "Editar cliente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int.TryParse(txtCajas.Text, out int cajasNuevo);
            if (cajasNuevo < 0) cajasNuevo = 0;
            string estado = cajasNuevo > 0 ? "Préstamo" : "Libre";

            try
            {
                BaseDatos.EjecutarComando(
                    "UPDATE Clientes SET Nombre = @n, Cajas = @c, Estado = @e WHERE Id = @id;",
                    new Dictionary<string, object> { { "@n", nuevo }, { "@c", cajasNuevo }, { "@e", estado }, { "@id", id } });
                CargarClientes();
            }
            catch (Exception)
            {
                MessageBox.Show($"Ya existe un cliente con el nombre \"{nuevo}\".", "Nombre repetido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void EliminarCliente(long id, string nombre)
        {
            DialogResult r = MessageBox.Show(
                $"¿Eliminar al cliente \"{nombre}\"?\n\nSus ventas anteriores NO se borran.",
                "Eliminar cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                // Baja lógica: se conserva el registro (y se puede reactivar al re-registrarlo en una venta)
                BaseDatos.EjecutarComando(
                    "UPDATE Clientes SET Activo = 0 WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });
                CargarClientes();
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

            btn.MouseEnter += (sender, e) => { btn.BackColor = colorClaro; btn.Location = new Point(btn.Location.X - 3, btn.Location.Y - 3); btn.Size = new Size(btn.Width + 6, btn.Height + 6); };
            btn.MouseLeave += (sender, e) => { btn.BackColor = colorOriginal; btn.Location = new Point(btn.Location.X + 3, btn.Location.Y + 3); btn.Size = new Size(btn.Width - 6, btn.Height - 6); };
            btn.MouseDown += (sender, e) => { btn.BackColor = colorOscuro; };
            btn.MouseUp += (sender, e) => { btn.BackColor = colorClaro; };
        }
    }
}
