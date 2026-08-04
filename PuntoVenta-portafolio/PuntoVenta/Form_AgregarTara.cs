using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_AgregarTara : Form
    {
        public Form_AgregarTara()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarTaras();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Gestionar Taras";
            this.Size = new Size(800, 700);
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
            panelPrincipal.Size = new Size(800, 660);
            panelPrincipal.Location = new Point(240, 30);
            panelPrincipal.Padding = new Padding(20);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "GESTIONAR TARAS";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(220, 15);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(350, 4);
            lineaDecoración.Location = new Point(175, 50);
            panelPrincipal.Controls.Add(lineaDecoración);

            // ===== PANEL FORMULARIO =====
            Panel panelForm = new Panel();
            panelForm.BackColor = Color.FromArgb(30, 100, 200);
            panelForm.Size = new Size(760, 110);
            panelForm.Location = new Point(20, 70);
            panelPrincipal.Controls.Add(panelForm);

            // Label Caja
            Label labelCaja = new Label();
            labelCaja.Text = "Caja:";
            labelCaja.ForeColor = Color.White;
            labelCaja.Location = new Point(10, 10);
            labelCaja.Font = new Font("Arial", 11, FontStyle.Bold);
            labelCaja.AutoSize = true;
            panelForm.Controls.Add(labelCaja);

            // TextBox Caja
            TextBox txtCaja = new TextBox();
            txtCaja.Name = "txtCaja";
            txtCaja.BackColor = Color.FromArgb(70, 130, 220);
            txtCaja.ForeColor = Color.White;
            txtCaja.BorderStyle = BorderStyle.FixedSingle;
            txtCaja.Size = new Size(200, 30);
            txtCaja.Location = new Point(10, 35);
            txtCaja.Font = new Font("Arial", 11);
            panelForm.Controls.Add(txtCaja);

            // Label Peso
            Label labelPeso = new Label();
            labelPeso.Text = "Peso (kg):";
            labelPeso.ForeColor = Color.White;
            labelPeso.Location = new Point(230, 10);
            labelPeso.Font = new Font("Arial", 11, FontStyle.Bold);
            labelPeso.AutoSize = true;
            panelForm.Controls.Add(labelPeso);

            // TextBox Peso
            TextBox txtPeso = new TextBox();
            txtPeso.Name = "txtPeso";
            txtPeso.BackColor = Color.FromArgb(70, 130, 220);
            txtPeso.ForeColor = Color.White;
            txtPeso.BorderStyle = BorderStyle.FixedSingle;
            txtPeso.Size = new Size(90, 30);
            txtPeso.Location = new Point(230, 35);
            txtPeso.Font = new Font("Arial", 11);
            txtPeso.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };
            panelForm.Controls.Add(txtPeso);

            // Label Precio (para cobrar cajas que no se devuelven)
            Label labelPrecio = new Label();
            labelPrecio.Text = "Precio ($):";
            labelPrecio.ForeColor = Color.White;
            labelPrecio.Location = new Point(330, 10);
            labelPrecio.Font = new Font("Arial", 11, FontStyle.Bold);
            labelPrecio.AutoSize = true;
            panelForm.Controls.Add(labelPrecio);

            // TextBox Precio
            TextBox txtPrecio = new TextBox();
            txtPrecio.Name = "txtPrecioTara";
            txtPrecio.BackColor = Color.FromArgb(70, 130, 220);
            txtPrecio.ForeColor = Color.White;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Size = new Size(90, 30);
            txtPrecio.Location = new Point(330, 35);
            txtPrecio.Font = new Font("Arial", 11);
            txtPrecio.PlaceholderText = "0";
            txtPrecio.KeyPress += (sender, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };
            panelForm.Controls.Add(txtPrecio);

            // Botón Agregar (azul)
            Button btnAgregar = new Button();
            btnAgregar.Text = "AGREGAR";
            btnAgregar.BackColor = Color.FromArgb(50, 150, 255);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnAgregar.Size = new Size(115, 35);
            btnAgregar.Location = new Point(445, 35);
            btnAgregar.FlatStyle = FlatStyle.Flat;
            btnAgregar.FlatAppearance.BorderSize = 0;
            btnAgregar.Cursor = Cursors.Hand;
            btnAgregar.Click += (sender, e) => GuardarTara(txtCaja, txtPeso, txtPrecio, panelPrincipal);
            AgregarEfecto3DPequeño(btnAgregar);
            panelForm.Controls.Add(btnAgregar);

            // Botón Limpiar (gris)
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(150, 150, 150);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 11, FontStyle.Bold);
            btnLimpiar.Size = new Size(120, 35);
            btnLimpiar.Location = new Point(605, 35);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) =>
            {
                txtCaja.Clear();
                txtPeso.Clear();
                txtPrecio.Clear();
                txtCaja.Focus();
            };
            AgregarEfecto3DPequeño(btnLimpiar);
            panelForm.Controls.Add(btnLimpiar);

            // ===== DATAGRIDVIEW =====
            DataGridView dgvTaras = new DataGridView();
            dgvTaras.Name = "dgvTaras";
            dgvTaras.BackColor = Color.FromArgb(70, 130, 220);
            dgvTaras.ForeColor = Color.White;
            dgvTaras.Size = new Size(760, 360);
            dgvTaras.Location = new Point(20, 200);
            dgvTaras.Font = new Font("Arial", 10);
            dgvTaras.AllowUserToAddRows = false;
            dgvTaras.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvTaras.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTaras.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvTaras.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvTaras.DefaultCellStyle.ForeColor = Color.White;
            dgvTaras.GridColor = Color.FromArgb(50, 110, 190);
            dgvTaras.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTaras.RowTemplate.Height = 25;
            dgvTaras.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvTaras.Columns.Add("Caja", "Caja");
            dgvTaras.Columns.Add("Peso", "Peso (kg)");
            dgvTaras.Columns.Add("Precio", "Precio ($)");
            dgvTaras.Columns.Add("Editar", "");
            dgvTaras.Columns.Add("Eliminar", "");

            panelPrincipal.Controls.Add(dgvTaras);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 12, FontStyle.Bold);
            btnVolver.Size = new Size(150, 45);
            btnVolver.Location = new Point(325, 610);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Eventos para botones de la tabla
            dgvTaras.CellClick += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                long id = Convert.ToInt64(dgvTaras.Rows[e.RowIndex].Tag);

                if (dgvTaras.Columns[e.ColumnIndex].Name == "Editar")
                {
                    EditarTara(id, panelPrincipal);
                }
                else if (dgvTaras.Columns[e.ColumnIndex].Name == "Eliminar")
                {
                    EliminarTara(id, panelPrincipal);
                }
            };

            // Atajos: F1 Caja, F2 Peso, F3 Precio, F9 Agregar
            Atajos.Configurar(this, new Control[] { txtCaja, txtPeso, txtPrecio }, btnAgregar);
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

        private void AgregarEfecto3DPequeño(Button btn)
        {
            Color colorOriginal = btn.BackColor;
            Color colorClaro = ControlPaint.Light(colorOriginal, 0.3f);
            Color colorOscuro = ControlPaint.Dark(colorOriginal, 0.3f);

            btn.MouseEnter += (sender, e) =>
            {
                btn.BackColor = colorClaro;
                btn.Location = new Point(btn.Location.X - 2, btn.Location.Y - 2);
                btn.Size = new Size(btn.Width + 4, btn.Height + 4);
            };

            btn.MouseLeave += (sender, e) =>
            {
                btn.BackColor = colorOriginal;
                btn.Location = new Point(btn.Location.X + 2, btn.Location.Y + 2);
                btn.Size = new Size(btn.Width - 4, btn.Height - 4);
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

        private void CargarTaras()
        {
            try
            {
                Panel panelPrincipal = this.Controls[0] as Panel;
                DataGridView dgvTaras = panelPrincipal.Controls.Find("dgvTaras", true)[0] as DataGridView;
                dgvTaras.Rows.Clear();

                var tabla = BaseDatos.Consultar(
                    "SELECT Id, Caja, PesoKilos, IFNULL(Precio,0) AS Precio FROM Taras ORDER BY (CASE WHEN LOWER(Caja) LIKE '%plastico%' OR LOWER(Caja) LIKE '%plástico%' THEN 0 ELSE 1 END), Caja;");

                foreach (DataRow tara in tabla.Rows)
                {
                    long id = Convert.ToInt64(tara["Id"]);
                    string caja = tara["Caja"].ToString();
                    decimal peso = BaseDatos.ADecimal(tara["PesoKilos"].ToString());
                    decimal precio = BaseDatos.ADecimal(tara["Precio"].ToString());

                    int rowIndex = dgvTaras.Rows.Add(caja, peso.ToString("F2"), $"${precio:F2}", "Editar", "Eliminar");
                    dgvTaras.Rows[rowIndex].Tag = id;

                    dgvTaras.Rows[rowIndex].Cells[3].Style.BackColor = Color.FromArgb(50, 150, 255);
                    dgvTaras.Rows[rowIndex].Cells[3].Style.ForeColor = Color.White;
                    dgvTaras.Rows[rowIndex].Cells[3].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgvTaras.Rows[rowIndex].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgvTaras.Rows[rowIndex].Cells[4].Style.BackColor = Color.FromArgb(255, 100, 100);
                    dgvTaras.Rows[rowIndex].Cells[4].Style.ForeColor = Color.White;
                    dgvTaras.Rows[rowIndex].Cells[4].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgvTaras.Rows[rowIndex].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar taras: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GuardarTara(TextBox txtCaja, TextBox txtPeso, TextBox txtPrecio, Panel panelPrincipal)
        {
            string caja = txtCaja.Text.Trim();
            string pesoStr = txtPeso.Text.Trim();

            if (string.IsNullOrEmpty(caja) || string.IsNullOrEmpty(pesoStr))
            {
                MessageBox.Show("Complete la caja y el peso.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!decimal.TryParse(pesoStr, out decimal peso) || peso <= 0)
            {
                MessageBox.Show("El peso debe ser un número válido mayor a 0", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Precio OPCIONAL: en blanco = 0
            decimal precio = 0;
            if (!string.IsNullOrWhiteSpace(txtPrecio.Text) &&
                (!decimal.TryParse(txtPrecio.Text.Trim(), out precio) || precio < 0))
            {
                MessageBox.Show("El precio debe ser un número válido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var existe = BaseDatos.EjecutarEscalar(
                    "SELECT COUNT(*) FROM Taras WHERE Caja = @caja;",
                    new Dictionary<string, object> { { "@caja", caja } });

                if (Convert.ToInt64(existe) > 0)
                {
                    MessageBox.Show($"La caja '{caja}' ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                BaseDatos.EjecutarComando(
                    "INSERT INTO Taras (Caja, PesoKilos, Precio) VALUES (@caja, @peso, @precio);",
                    new Dictionary<string, object> { { "@caja", caja }, { "@peso", peso }, { "@precio", precio } });

                MessageBox.Show("Tara agregada correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtCaja.Clear();
                txtPeso.Clear();
                txtPrecio.Clear();
                CargarTaras();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditarTara(long id, Panel panelPrincipal)
        {
            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Caja, PesoKilos, IFNULL(Precio,0) AS Precio FROM Taras WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });

                if (tabla.Rows.Count == 0) return;

                string cajaActual = tabla.Rows[0]["Caja"].ToString();
                decimal pesoActual = BaseDatos.ADecimal(tabla.Rows[0]["PesoKilos"].ToString());
                decimal precioActual = BaseDatos.ADecimal(tabla.Rows[0]["Precio"].ToString());

                // Formulario de edición
                Form formEditar = new Form();
                formEditar.Text = "Editar Tara";
                formEditar.Size = new Size(500, 300);
                formEditar.StartPosition = FormStartPosition.CenterScreen;
                formEditar.BackColor = Color.FromArgb(30, 100, 200);
                formEditar.FormBorderStyle = FormBorderStyle.FixedDialog;
                formEditar.MaximizeBox = false;

                Panel panelEditar = new Panel();
                panelEditar.BackColor = Color.FromArgb(30, 100, 200);
                panelEditar.Dock = DockStyle.Fill;
                panelEditar.Padding = new Padding(20);
                formEditar.Controls.Add(panelEditar);

                Label labelCaja = new Label();
                labelCaja.Text = "Caja:";
                labelCaja.ForeColor = Color.White;
                labelCaja.Location = new Point(20, 20);
                labelCaja.Font = new Font("Arial", 11, FontStyle.Bold);
                labelCaja.AutoSize = true;
                panelEditar.Controls.Add(labelCaja);

                TextBox txtCaja = new TextBox();
                txtCaja.BackColor = Color.FromArgb(70, 130, 220);
                txtCaja.ForeColor = Color.White;
                txtCaja.BorderStyle = BorderStyle.FixedSingle;
                txtCaja.Size = new Size(250, 30);
                txtCaja.Location = new Point(20, 45);
                txtCaja.Font = new Font("Arial", 11);
                txtCaja.Text = cajaActual;
                panelEditar.Controls.Add(txtCaja);

                Label labelPeso = new Label();
                labelPeso.Text = "Peso (kg):";
                labelPeso.ForeColor = Color.White;
                labelPeso.Location = new Point(20, 95);
                labelPeso.Font = new Font("Arial", 11, FontStyle.Bold);
                labelPeso.AutoSize = true;
                panelEditar.Controls.Add(labelPeso);

                TextBox txtPeso = new TextBox();
                txtPeso.BackColor = Color.FromArgb(70, 130, 220);
                txtPeso.ForeColor = Color.White;
                txtPeso.BorderStyle = BorderStyle.FixedSingle;
                txtPeso.Size = new Size(250, 30);
                txtPeso.Location = new Point(20, 120);
                txtPeso.Font = new Font("Arial", 11);
                txtPeso.Text = pesoActual.ToString("F2");
                // Solo números y punto decimal (igual que al agregar).
                txtPeso.KeyPress += (sender, e) =>
                {
                    if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                        e.Handled = true;
                };
                panelEditar.Controls.Add(txtPeso);

                Label labelPrecioE = new Label();
                labelPrecioE.Text = "Precio ($):";
                labelPrecioE.ForeColor = Color.White;
                labelPrecioE.Location = new Point(300, 95);
                labelPrecioE.Font = new Font("Arial", 11, FontStyle.Bold);
                labelPrecioE.AutoSize = true;
                panelEditar.Controls.Add(labelPrecioE);

                TextBox txtPrecioE = new TextBox();
                txtPrecioE.BackColor = Color.FromArgb(70, 130, 220);
                txtPrecioE.ForeColor = Color.White;
                txtPrecioE.BorderStyle = BorderStyle.FixedSingle;
                txtPrecioE.Size = new Size(140, 30);
                txtPrecioE.Location = new Point(300, 120);
                txtPrecioE.Font = new Font("Arial", 11);
                txtPrecioE.Text = precioActual.ToString("F2");
                txtPrecioE.KeyPress += (sender, e) =>
                {
                    if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                        e.Handled = true;
                };
                panelEditar.Controls.Add(txtPrecioE);

                Button btnGuardar = new Button();
                btnGuardar.Text = "GUARDAR";
                btnGuardar.BackColor = Color.FromArgb(50, 150, 255);
                btnGuardar.ForeColor = Color.White;
                btnGuardar.Font = new Font("Arial", 11, FontStyle.Bold);
                btnGuardar.Size = new Size(110, 35);
                btnGuardar.Location = new Point(20, 200);
                btnGuardar.FlatStyle = FlatStyle.Flat;
                btnGuardar.FlatAppearance.BorderSize = 0;
                btnGuardar.Cursor = Cursors.Hand;
                btnGuardar.Click += (sender, e) =>
                {
                    if (decimal.TryParse(txtPeso.Text, out decimal nuevoPeso) && nuevoPeso > 0)
                    {
                        decimal nuevoPrecio = 0;
                        if (!string.IsNullOrWhiteSpace(txtPrecioE.Text) &&
                            (!decimal.TryParse(txtPrecioE.Text.Trim(), out nuevoPrecio) || nuevoPrecio < 0))
                        {
                            MessageBox.Show("Precio inválido (o déjelo en blanco).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        BaseDatos.EjecutarComando(
                            "UPDATE Taras SET Caja = @caja, PesoKilos = @peso, Precio = @precio WHERE Id = @id;",
                            new Dictionary<string, object>
                            {
                                { "@caja", txtCaja.Text },
                                { "@peso", nuevoPeso },
                                { "@precio", nuevoPrecio },
                                { "@id", id }
                            });
                        MessageBox.Show("Tara actualizada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarTaras();
                        formEditar.Close();
                    }
                    else
                        MessageBox.Show("Peso inválido", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                };
                panelEditar.Controls.Add(btnGuardar);

                Button btnCancelar = new Button();
                btnCancelar.Text = "CANCELAR";
                btnCancelar.BackColor = Color.FromArgb(255, 100, 100);
                btnCancelar.ForeColor = Color.White;
                btnCancelar.Font = new Font("Arial", 11, FontStyle.Bold);
                btnCancelar.Size = new Size(110, 35);
                btnCancelar.Location = new Point(160, 200);
                btnCancelar.FlatStyle = FlatStyle.Flat;
                btnCancelar.FlatAppearance.BorderSize = 0;
                btnCancelar.Cursor = Cursors.Hand;
                btnCancelar.Click += (sender, e) => formEditar.Close();
                panelEditar.Controls.Add(btnCancelar);

                formEditar.KeyPreview = true;
                formEditar.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) formEditar.Close(); };
                formEditar.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarTara(long id, Panel panelPrincipal)
        {
            try
            {
                DialogResult resultado = MessageBox.Show("¿Desea eliminar esta tara?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    BaseDatos.EjecutarComando(
                        "DELETE FROM Taras WHERE Id = @id;",
                        new Dictionary<string, object> { { "@id", id } });
                    MessageBox.Show("Tara eliminada", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarTaras();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}