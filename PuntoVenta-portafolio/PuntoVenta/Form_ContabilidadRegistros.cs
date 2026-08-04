using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Lista los registros contables guardados (diarios / semanales / mensuales) para
    /// consultarlos. Se puede ver el detalle de cada uno o eliminarlo.
    /// </summary>
    public class Form_ContabilidadRegistros : Form
    {
        private DataGridView dgv;

        public Form_ContabilidadRegistros()
        {
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            Cargar();
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Registros de Contabilidad";

            Panel p = new Panel { BackColor = Color.FromArgb(30, 100, 200), Dock = DockStyle.Fill, Padding = new Padding(25) };
            this.Controls.Add(p);

            p.Controls.Add(new Label { Text = "REGISTROS DE CONTABILIDAD", ForeColor = Color.White, Font = new Font("Arial", 24, FontStyle.Bold), AutoSize = true, Location = new Point(330, 15) });
            p.Controls.Add(new Label { BackColor = Color.White, Size = new Size(560, 4), Location = new Point(330, 58) });

            dgv = new DataGridView
            {
                Size = new Size(1150, 440),
                Location = new Point(25, 90),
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
            dgv.RowTemplate.Height = 32;
            dgv.Columns.Add("Tipo", "Período");
            dgv.Columns.Add("Rango", "Del / Al");
            dgv.Columns.Add("Activo", "Activo");
            dgv.Columns.Add("Pasivo", "Pasivo");
            dgv.Columns.Add("Capital", "Capital");
            dgv.Columns.Add("Guardado", "Guardado");
            dgv.Columns.Add("Ver", "");
            dgv.Columns.Add("Eliminar", "");
            dgv.Columns["Tipo"].FillWeight = 80;
            dgv.Columns["Rango"].FillWeight = 150;
            dgv.Columns["Activo"].FillWeight = 100;
            dgv.Columns["Pasivo"].FillWeight = 100;
            dgv.Columns["Capital"].FillWeight = 100;
            dgv.Columns["Guardado"].FillWeight = 130;
            dgv.Columns["Ver"].FillWeight = 70;
            dgv.Columns["Eliminar"].FillWeight = 80;
            foreach (DataGridViewColumn c in dgv.Columns) c.SortMode = DataGridViewColumnSortMode.NotSortable;
            dgv.CellClick += Dgv_CellClick;
            p.Controls.Add(dgv);

            Button btnVolver = new Button { Text = "VOLVER A CONTABILIDAD", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(280, 46), Location = new Point(460, 545), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => Shell.Instancia.Navegar(new Form_Contabilidad());
            p.Controls.Add(btnVolver);
        }

        private void Cargar()
        {
            try
            {
                dgv.Rows.Clear();
                var t = BaseDatos.Consultar(
                    @"SELECT Id, TipoPeriodo, Desde, Hasta, TotalActivo, TotalPasivo, Capital, FechaGuardado
                      FROM ContabilidadRegistros ORDER BY Id DESC;");
                foreach (DataRow r in t.Rows)
                {
                    decimal a = BaseDatos.ADecimal(r["TotalActivo"]);
                    decimal pa = BaseDatos.ADecimal(r["TotalPasivo"]);
                    decimal cap = BaseDatos.ADecimal(r["Capital"]);
                    int i = dgv.Rows.Add(
                        r["TipoPeriodo"].ToString(),
                        $"{r["Desde"]}  →  {r["Hasta"]}",
                        $"${a:F2}", $"${pa:F2}", $"${cap:F2}",
                        r["FechaGuardado"].ToString(),
                        "Ver", "Eliminar");
                    dgv.Rows[i].Tag = Convert.ToInt64(r["Id"]);
                    dgv.Rows[i].Cells["Capital"].Style.ForeColor = cap >= 0 ? Color.FromArgb(160, 255, 170) : Color.FromArgb(255, 160, 160);
                    dgv.Rows[i].Cells["Capital"].Style.Font = new Font("Arial", 11, FontStyle.Bold);
                    dgv.Rows[i].Cells["Ver"].Style.BackColor = Color.FromArgb(50, 150, 255);
                    dgv.Rows[i].Cells["Ver"].Style.ForeColor = Color.White;
                    dgv.Rows[i].Cells["Ver"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgv.Rows[i].Cells["Ver"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgv.Rows[i].Cells["Eliminar"].Style.BackColor = Color.FromArgb(255, 100, 100);
                    dgv.Rows[i].Cells["Eliminar"].Style.ForeColor = Color.White;
                    dgv.Rows[i].Cells["Eliminar"].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgv.Rows[i].Cells["Eliminar"].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                if (t.Rows.Count == 0)
                    dgv.Rows.Add("(sin registros)", "", "", "", "", "", "", "");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar registros: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgv.Rows[e.RowIndex].Tag == null) return;
            string col = dgv.Columns[e.ColumnIndex].Name;
            long id = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);
            if (col == "Ver") VerDetalle(id);
            else if (col == "Eliminar") Eliminar(id);
        }

        private void VerDetalle(long id)
        {
            var cab = BaseDatos.Consultar("SELECT * FROM ContabilidadRegistros WHERE Id = @id;",
                new Dictionary<string, object> { { "@id", id } });
            if (cab.Rows.Count == 0) return;
            var mov = BaseDatos.Consultar(
                "SELECT Tipo, Concepto, Monto, Origen FROM ContabilidadMovimientos WHERE RegistroId = @id ORDER BY Id ASC;",
                new Dictionary<string, object> { { "@id", id } });

            Form f = new Form
            {
                Text = "Detalle del registro",
                Size = new Size(680, 520),
                StartPosition = FormStartPosition.CenterScreen,
                FormBorderStyle = FormBorderStyle.Sizable,
                BackColor = Color.FromArgb(30, 100, 200),
                ForeColor = Color.White
            };

            DataRow c = cab.Rows[0];
            f.Controls.Add(new Label
            {
                Text = $"{c["TipoPeriodo"]}   |   {c["Desde"]} → {c["Hasta"]}",
                ForeColor = Color.White, Font = new Font("Arial", 13, FontStyle.Bold), AutoSize = true, Location = new Point(20, 15)
            });

            DataGridView d = new DataGridView
            {
                Size = new Size(620, 340), Location = new Point(20, 55),
                BackColor = Color.FromArgb(70, 130, 220), ForeColor = Color.White, Font = new Font("Arial", 10),
                AllowUserToAddRows = false, ReadOnly = true, RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            d.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            d.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            d.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            d.DefaultCellStyle.ForeColor = Color.White;
            d.Columns.Add("Tipo", "Tipo");
            d.Columns.Add("Concepto", "Concepto");
            d.Columns.Add("Monto", "Monto");
            d.Columns.Add("Origen", "Origen");
            foreach (DataRow m in mov.Rows)
            {
                decimal monto = BaseDatos.ADecimal(m["Monto"]);
                int idx = d.Rows.Add(m["Tipo"].ToString(), m["Concepto"].ToString(), $"${monto:F2}", m["Origen"].ToString());
                d.Rows[idx].Cells["Tipo"].Style.ForeColor = m["Tipo"].ToString() == "Activo" ? Color.FromArgb(160, 255, 170) : Color.FromArgb(255, 180, 180);
            }
            f.Controls.Add(d);

            decimal a = BaseDatos.ADecimal(c["TotalActivo"]);
            decimal pa = BaseDatos.ADecimal(c["TotalPasivo"]);
            decimal cap = BaseDatos.ADecimal(c["Capital"]);
            f.Controls.Add(new Label
            {
                Text = $"ACTIVO: ${a:F2}     PASIVO: ${pa:F2}     CAPITAL: ${cap:F2}",
                ForeColor = Color.FromArgb(255, 235, 130), Font = new Font("Arial", 12, FontStyle.Bold), AutoSize = true, Location = new Point(20, 410)
            });

            Button cerrar = new Button { Text = "CERRAR", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), Size = new Size(150, 40), Location = new Point(250, 445), FlatStyle = FlatStyle.Flat };
            cerrar.FlatAppearance.BorderSize = 0;
            cerrar.Click += (s, e) => f.Close();
            f.Controls.Add(cerrar);
            f.CancelButton = cerrar;
            f.ShowDialog();
        }

        private void Eliminar(long id)
        {
            if (MessageBox.Show("¿Eliminar este registro contable?\nNo afecta las ventas ni el inventario.",
                    "Eliminar registro", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                BaseDatos.EjecutarComando("DELETE FROM ContabilidadMovimientos WHERE RegistroId = @id;",
                    new Dictionary<string, object> { { "@id", id } });
                BaseDatos.EjecutarComando("DELETE FROM ContabilidadRegistros WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
