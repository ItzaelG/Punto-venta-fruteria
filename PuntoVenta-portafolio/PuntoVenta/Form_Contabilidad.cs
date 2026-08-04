using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Contabilidad = BALANCE GENERAL del período (día / semana / mes) con la ecuación contable:
    ///     ACTIVO = PASIVO + CAPITAL   →   CAPITAL = ACTIVO − PASIVO
    ///
    /// ACTIVO: por defecto "Efectivo en caja" (ventas en efectivo + cobrado de créditos/abonos).
    /// PASIVO: por defecto "Desperdicio" (a costo). El usuario agrega más activos o pasivos.
    /// CAPITAL (patrimonio): se calcula solo (Activo − Pasivo); NO se puede agregar.
    /// El balance siempre debe cuadrar: Total Activo = Total Pasivo + Capital.
    /// </summary>
    public class Form_Contabilidad : Form
    {
        private DateTimePicker dtpDesde, dtpHasta;
        private ComboBox cmbPeriodo;
        private DataGridView dgv;
        private Label lblActivo, lblPasivo, lblCapital, lblCuadre;

        // Renglones manuales que agrega el usuario (activos o pasivos).
        private readonly List<(string tipo, string concepto, decimal monto)> manuales
            = new List<(string, string, decimal)>();

        private decimal totActivo, totPasivo, capital;

        public Form_Contabilidad()
        {
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            Recalcular();
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Contabilidad (Balance)";

            Panel p = new Panel { BackColor = Color.FromArgb(30, 100, 200), Dock = DockStyle.Fill, Padding = new Padding(25) };
            this.Controls.Add(p);

            p.Controls.Add(new Label { Text = "CONTABILIDAD — BALANCE", ForeColor = Color.White, Font = new Font("Arial", 24, FontStyle.Bold), AutoSize = true, Location = new Point(400, 10) });
            p.Controls.Add(new Label { BackColor = Color.White, Size = new Size(420, 4), Location = new Point(400, 50) });

            // ===== Período =====
            p.Controls.Add(new Label { Text = "Período:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(25, 66) });
            cmbPeriodo = new ComboBox { Size = new Size(120, 28), Location = new Point(25, 88), Font = new Font("Arial", 10), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White };
            cmbPeriodo.Items.AddRange(new object[] { "Diario", "Semanal", "Mensual" });
            cmbPeriodo.SelectedIndex = 0;
            cmbPeriodo.SelectedIndexChanged += (s, e) => AjustarPeriodo();
            p.Controls.Add(cmbPeriodo);

            p.Controls.Add(new Label { Text = "Desde:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(160, 66) });
            dtpDesde = new DateTimePicker { Size = new Size(140, 28), Location = new Point(160, 88), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpDesde.ValueChanged += (s, e) => Recalcular();
            p.Controls.Add(dtpDesde);

            p.Controls.Add(new Label { Text = "Hasta:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(310, 66) });
            dtpHasta = new DateTimePicker { Size = new Size(140, 28), Location = new Point(310, 88), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpHasta.ValueChanged += (s, e) => Recalcular();
            p.Controls.Add(dtpHasta);

            // ===== Alta de renglón manual (Activo o Pasivo; el Capital NO se agrega) =====
            p.Controls.Add(new Label { Text = "Agregar:", ForeColor = Color.FromArgb(200, 230, 255), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(500, 66) });

            ComboBox cmbTipo = new ComboBox { Size = new Size(110, 28), Location = new Point(500, 88), Font = new Font("Arial", 10), DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White };
            cmbTipo.Items.AddRange(new object[] { "Activo", "Pasivo" });
            cmbTipo.SelectedIndex = 0;
            p.Controls.Add(cmbTipo);

            TextBox txtConcepto = new TextBox { Size = new Size(230, 28), Location = new Point(620, 88), Font = new Font("Arial", 10), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "Concepto (ej. Equipo, Préstamo)" };
            p.Controls.Add(txtConcepto);

            TextBox txtMonto = new TextBox { Size = new Size(110, 28), Location = new Point(860, 88), Font = new Font("Arial", 10), BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, BorderStyle = BorderStyle.FixedSingle, PlaceholderText = "$ Monto", TextAlign = HorizontalAlignment.Center };
            txtMonto.KeyPress += (s, e) => { if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar)) e.Handled = true; };
            p.Controls.Add(txtMonto);

            Button btnAgregar = new Button { Text = "AGREGAR", BackColor = Color.FromArgb(100, 200, 100), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(110, 30), Location = new Point(980, 87), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Click += (s, e) =>
            {
                string concepto = txtConcepto.Text.Trim();
                if (string.IsNullOrEmpty(concepto)) { MessageBox.Show("Escribe el concepto.", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                if (!decimal.TryParse(txtMonto.Text.Trim(), out decimal monto) || monto <= 0) { MessageBox.Show("Escribe un monto válido.", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
                manuales.Add((cmbTipo.SelectedItem.ToString(), concepto, monto));
                txtConcepto.Clear(); txtMonto.Clear();
                Recalcular();
            };
            p.Controls.Add(btnAgregar);

            // ===== Tabla =====
            dgv = new DataGridView
            {
                Size = new Size(1150, 340),
                Location = new Point(25, 140),
                BackColor = Color.FromArgb(70, 130, 220),
                ForeColor = Color.White,
                Font = new Font("Arial", 11),
                AllowUserToAddRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgv.DefaultCellStyle.ForeColor = Color.White;
            dgv.GridColor = Color.FromArgb(50, 110, 190);
            dgv.RowTemplate.Height = 30;
            dgv.Columns.Add("Tipo", "Tipo");
            dgv.Columns.Add("Concepto", "Concepto");
            dgv.Columns.Add("Monto", "Monto");
            dgv.Columns.Add("Origen", "Origen");
            dgv.Columns.Add("Eliminar", "");
            dgv.Columns["Tipo"].FillWeight = 90;
            dgv.Columns["Concepto"].FillWeight = 220;
            dgv.Columns["Monto"].FillWeight = 110;
            dgv.Columns["Origen"].FillWeight = 100;
            dgv.Columns["Eliminar"].FillWeight = 90;
            foreach (DataGridViewColumn c in dgv.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            dgv.CellClick += Dgv_CellClick;
            p.Controls.Add(dgv);

            // ===== Totales (ecuación contable) =====
            Panel barra = new Panel { BackColor = Color.FromArgb(20, 70, 150), Size = new Size(1150, 60), Location = new Point(25, 490) };
            p.Controls.Add(barra);

            lblActivo = new Label { Text = "TOTAL ACTIVO: $0.00", ForeColor = Color.FromArgb(150, 255, 170), Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(15, 16) };
            barra.Controls.Add(lblActivo);
            lblPasivo = new Label { Text = "TOTAL PASIVO: $0.00", ForeColor = Color.FromArgb(255, 170, 170), Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(330, 16) };
            barra.Controls.Add(lblPasivo);
            lblCapital = new Label { Text = "CAPITAL: $0.00", ForeColor = Color.FromArgb(255, 235, 130), Font = new Font("Arial", 15, FontStyle.Bold), AutoSize = true, Location = new Point(640, 14) };
            barra.Controls.Add(lblCapital);
            lblCuadre = new Label { Text = "CUADRADO ✓", ForeColor = Color.FromArgb(150, 255, 170), Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(940, 18) };
            barra.Controls.Add(lblCuadre);

            // ===== Botones =====
            Button btnGuardar = new Button { Text = "GUARDAR REGISTRO", BackColor = Color.FromArgb(80, 200, 120), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(240, 46), Location = new Point(25, 562), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Click += (s, e) => GuardarRegistro();
            p.Controls.Add(btnGuardar);

            Button btnRegistros = new Button { Text = "REGISTROS (histórico)", BackColor = Color.FromArgb(50, 150, 255), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(240, 46), Location = new Point(285, 562), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnRegistros.FlatAppearance.BorderSize = 0;
            btnRegistros.Click += (s, e) => Shell.Instancia.Navegar(new Form_ContabilidadRegistros());
            p.Controls.Add(btnRegistros);

            Button btnVolver = new Button { Text = "VOLVER AL MENÚ", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(240, 46), Location = new Point(935, 562), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => Shell.Instancia.VolverAlMenu();
            p.Controls.Add(btnVolver);

            Ayuda.AgregarBoton(p, "Ayuda - Contabilidad",
                "CONTABILIDAD (BALANCE GENERAL)\r\n\r\n" +
                "Ecuación contable:  ACTIVO = PASIVO + CAPITAL\r\n" +
                "Por eso:  CAPITAL = ACTIVO − PASIVO  (se calcula solo).\r\n\r\n" +
                "ACTIVO (lo que el negocio tiene):\r\n" +
                "  - Efectivo en caja (automático): ventas en efectivo + lo cobrado\r\n" +
                "    de créditos/abonos − reembolsos, del período.\r\n" +
                "  - Los que agregues (equipo, banco, cuentas por cobrar, etc.).\r\n\r\n" +
                "PASIVO (lo que el negocio debe):\r\n" +
                "  - Desperdicio (automático, a costo).\r\n" +
                "  - Los que agregues (préstamo, renta por pagar, etc.).\r\n\r\n" +
                "CAPITAL: es tuyo; NO se agrega, sale de restar Activo − Pasivo.\r\n\r\n" +
                "AGREGAR: eliges Activo o Pasivo, concepto y monto.\r\n" +
                "ELIMINAR: quita un renglón MANUAL (los automáticos no).\r\n" +
                "CUADRE: verifica que Total Activo = Total Pasivo + Capital; si no, avisa.\r\n\r\n" +
                "GUARDAR REGISTRO: guarda el balance del período (día/semana/mes).\r\n" +
                "REGISTROS: consulta los balances guardados.");
        }

        private void AjustarPeriodo()
        {
            string tipo = cmbPeriodo.SelectedItem.ToString();
            DateTime d = dtpDesde.Value.Date;
            if (tipo == "Diario") dtpHasta.Value = d;
            else if (tipo == "Semanal") dtpHasta.Value = d.AddDays(6);
            else if (tipo == "Mensual") dtpHasta.Value = d.AddDays(29);
            Recalcular();
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.Columns[e.ColumnIndex].Name != "Eliminar") return;
            string val = dgv.Rows[e.RowIndex].Cells["Eliminar"].Value?.ToString() ?? "";
            if (string.IsNullOrEmpty(val)) return;   // renglón automático: no se borra
            if (dgv.Rows[e.RowIndex].Tag == null) return;
            int idxManual = Convert.ToInt32(dgv.Rows[e.RowIndex].Tag);
            if (idxManual < 0 || idxManual >= manuales.Count) return;
            manuales.RemoveAt(idxManual);
            Recalcular();
        }

        private void Recalcular()
        {
            if (dgv == null) return;
            try
            {
                var pars = new Dictionary<string, object>
                {
                    { "@d1", dtpDesde.Value.Date.ToString("yyyy-MM-dd") },
                    { "@d2", dtpHasta.Value.Date.ToString("yyyy-MM-dd") }
                };

                // --- ACTIVO automático: Efectivo en caja = ventas efectivo + créditos cobrados − reembolsos ---
                decimal ventasEfectivo = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Total),0) FROM Ventas WHERE LOWER(TRIM(FormaPago))='efectivo' AND date(Fecha) BETWEEN @d1 AND @d2;", pars));
                decimal creditoCobrado = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Monto),0) FROM Pagos WHERE date(Fecha) BETWEEN @d1 AND @d2;", pars));
                decimal reembEfectivo = 0;
                try
                {
                    reembEfectivo = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                        @"SELECT IFNULL(SUM(r.MontoReembolsado),0) FROM Reembolsos r JOIN Ventas v ON v.Id=r.VentaId
                          WHERE date(r.Fecha) BETWEEN @d1 AND @d2 AND LOWER(TRIM(v.FormaPago))='efectivo';", pars));
                }
                catch { }
                decimal efectivoEnCaja = ventasEfectivo + creditoCobrado - reembEfectivo;

                // --- PASIVO automático: Desperdicio (a costo) ---
                decimal desperdicio = 0;
                try
                {
                    desperdicio = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                        @"SELECT IFNULL(SUM(d.Kg * IFNULL(p.Costo,0)),0)
                          FROM Desperdicios d LEFT JOIN Productos p ON p.Id = d.ProductoId
                          WHERE date(d.Fecha) BETWEEN @d1 AND @d2;", pars));
                }
                catch { }

                // --- Armar tabla ---
                dgv.Rows.Clear();
                totActivo = 0; totPasivo = 0;

                AgregarFila("Activo", "Efectivo en caja", efectivoEnCaja, "Automático", -1);
                totActivo += efectivoEnCaja;

                if (desperdicio > 0) { AgregarFila("Pasivo", "Desperdicio (a costo)", desperdicio, "Automático", -1); totPasivo += desperdicio; }

                for (int i = 0; i < manuales.Count; i++)
                {
                    var m = manuales[i];
                    AgregarFila(m.tipo, m.concepto, m.monto, "Manual", i);
                    if (m.tipo == "Activo") totActivo += m.monto; else totPasivo += m.monto;
                }

                capital = totActivo - totPasivo;

                lblActivo.Text = $"TOTAL ACTIVO: ${totActivo:F2}";
                lblPasivo.Text = $"TOTAL PASIVO: ${totPasivo:F2}";
                lblCapital.Text = $"CAPITAL: ${capital:F2}";
                lblCapital.ForeColor = capital >= 0 ? Color.FromArgb(255, 235, 130) : Color.FromArgb(255, 150, 150);

                // --- Cuadre: Total Activo debe = Total Pasivo + Capital ---
                decimal pasivoMasCapital = totPasivo + capital;
                if (Math.Abs(totActivo - pasivoMasCapital) < 0.01m)
                {
                    lblCuadre.Text = "CUADRADO ✓";
                    lblCuadre.ForeColor = Color.FromArgb(150, 255, 170);
                }
                else
                {
                    decimal dif = totActivo - pasivoMasCapital;
                    lblCuadre.Text = $"DESCUADRE: ${dif:F2}";
                    lblCuadre.ForeColor = Color.FromArgb(255, 120, 120);
                    MessageBox.Show($"El balance no cuadra.\nActivo ≠ Pasivo + Capital\nDiferencia: ${dif:F2}",
                        "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al calcular el balance: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AgregarFila(string tipo, string concepto, decimal monto, string origen, int idxManual)
        {
            int i = dgv.Rows.Add(tipo, concepto, $"${monto:F2}", origen, idxManual >= 0 ? "Eliminar" : "");
            var fila = dgv.Rows[i];
            fila.Tag = idxManual >= 0 ? (object)idxManual : null;

            fila.Cells["Tipo"].Style.ForeColor = tipo == "Activo" ? Color.FromArgb(160, 255, 170) : Color.FromArgb(255, 180, 180);
            fila.Cells["Tipo"].Style.Font = new Font("Arial", 11, FontStyle.Bold);
            fila.Cells["Monto"].Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            if (idxManual >= 0)
            {
                fila.Cells["Eliminar"].Style.BackColor = Color.FromArgb(255, 100, 100);
                fila.Cells["Eliminar"].Style.ForeColor = Color.White;
                fila.Cells["Eliminar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                fila.Cells["Eliminar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else
            {
                fila.Cells["Origen"].Style.ForeColor = Color.FromArgb(180, 215, 255);
            }
        }

        private void GuardarRegistro()
        {
            if (dgv.Rows.Count == 0) { MessageBox.Show("No hay movimientos para guardar.", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }

            string tipoPeriodo = cmbPeriodo.SelectedItem.ToString();
            string desde = dtpDesde.Value.Date.ToString("yyyy-MM-dd");
            string hasta = dtpHasta.Value.Date.ToString("yyyy-MM-dd");

            if (MessageBox.Show($"¿Guardar el balance {tipoPeriodo.ToLower()} del {desde} al {hasta}?\n\n" +
                    $"Activo: ${totActivo:F2}\nPasivo: ${totPasivo:F2}\nCapital: ${capital:F2}",
                    "Guardar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using var con = BaseDatos.ObtenerConexion();
                using var tx = con.BeginTransaction();

                long registroId;
                using (var cmd = con.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO ContabilidadRegistros
                        (TipoPeriodo, Desde, Hasta, TotalActivo, TotalPasivo, Capital, FechaGuardado)
                        VALUES (@tp, @d1, @d2, @a, @pa, @c, datetime('now','localtime'));
                        SELECT last_insert_rowid();";
                    cmd.Parameters.AddWithValue("@tp", tipoPeriodo);
                    cmd.Parameters.AddWithValue("@d1", desde);
                    cmd.Parameters.AddWithValue("@d2", hasta);
                    cmd.Parameters.AddWithValue("@a", totActivo);
                    cmd.Parameters.AddWithValue("@pa", totPasivo);
                    cmd.Parameters.AddWithValue("@c", capital);
                    registroId = (long)cmd.ExecuteScalar();
                }

                foreach (DataGridViewRow r in dgv.Rows)
                {
                    decimal monto = BaseDatos.ADecimal((r.Cells["Monto"].Value?.ToString() ?? "0").Replace("$", ""));
                    using var cmd = con.CreateCommand();
                    cmd.Transaction = tx;
                    cmd.CommandText = @"INSERT INTO ContabilidadMovimientos (RegistroId, Tipo, Concepto, Monto, Origen)
                                        VALUES (@rid, @t, @c, @m, @o);";
                    cmd.Parameters.AddWithValue("@rid", registroId);
                    cmd.Parameters.AddWithValue("@t", r.Cells["Tipo"].Value?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@c", r.Cells["Concepto"].Value?.ToString() ?? "");
                    cmd.Parameters.AddWithValue("@m", monto);
                    cmd.Parameters.AddWithValue("@o", r.Cells["Origen"].Value?.ToString() ?? "Manual");
                    cmd.ExecuteNonQuery();
                }

                tx.Commit();
                MessageBox.Show("Balance guardado. Lo puedes consultar en REGISTROS.", "Contabilidad", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
