using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public partial class Form_VerUsuarios : Form
    {
        public Form_VerUsuarios()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            CargarUsuarios();
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Gestionar Usuarios";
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
            labelTitulo.Text = "GESTIONAR USUARIOS";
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

            // DataGridView Usuarios
            DataGridView dgvUsuarios = new DataGridView();
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.BackColor = Color.FromArgb(70, 130, 220);
            dgvUsuarios.ForeColor = Color.White;
            dgvUsuarios.Size = new Size(1220, 430);
            dgvUsuarios.Location = new Point(30, 120);
            dgvUsuarios.Font = new Font("Arial", 11);
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvUsuarios.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 12, FontStyle.Bold);
            dgvUsuarios.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvUsuarios.DefaultCellStyle.ForeColor = Color.White;
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 140, 220);
            dgvUsuarios.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvUsuarios.GridColor = Color.FromArgb(50, 110, 190);
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.RowTemplate.Height = 35;
            dgvUsuarios.RowHeadersVisible = false;   // quita la columnita en blanco de la izquierda

            dgvUsuarios.Columns.Add("Usuario", "Usuario");
            dgvUsuarios.Columns.Add("Nombre", "Nombre");
            dgvUsuarios.Columns.Add("Tipo", "Tipo");
            dgvUsuarios.Columns.Add("Editar", "");
            dgvUsuarios.Columns.Add("Eliminar", "");

            panelPrincipal.Controls.Add(dgvUsuarios);

            // Botón Volver (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVolver.Size = new Size(250, 50);
            btnVolver.Location = new Point(475, 580);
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

        private void CargarUsuarios()
        {
            try
            {
                Panel panelPrincipal = this.Controls[0] as Panel;
                DataGridView dgvUsuarios = panelPrincipal.Controls.Find("dgvUsuarios", true)[0] as DataGridView;

                dgvUsuarios.Rows.Clear();

                var tabla = BaseDatos.Consultar(
                    "SELECT Id, Usuario, Nombre, Tipo FROM Usuarios WHERE Activo = 1 ORDER BY Usuario;");

                foreach (DataRow fila in tabla.Rows)
                {
                    long id = Convert.ToInt64(fila["Id"]);
                    string usuarioNombre = fila["Usuario"].ToString();
                    string nombre = fila["Nombre"].ToString();
                    string tipo = fila["Tipo"].ToString();

                    int rowIndex = dgvUsuarios.Rows.Add(
                        usuarioNombre,
                        nombre,
                        tipo,
                        "Editar",
                        "Eliminar"
                    );

                    // Guardar el Id real de la fila para editar/eliminar
                    dgvUsuarios.Rows[rowIndex].Tag = id;

                    // Colorear botón Editar de azul
                    dgvUsuarios.Rows[rowIndex].Cells[3].Style.BackColor = Color.FromArgb(50, 150, 255);
                    dgvUsuarios.Rows[rowIndex].Cells[3].Style.ForeColor = Color.White;
                    dgvUsuarios.Rows[rowIndex].Cells[3].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgvUsuarios.Rows[rowIndex].Cells[3].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // Colorear botón Eliminar de rojo
                    dgvUsuarios.Rows[rowIndex].Cells[4].Style.BackColor = Color.FromArgb(255, 100, 100);
                    dgvUsuarios.Rows[rowIndex].Cells[4].Style.ForeColor = Color.White;
                    dgvUsuarios.Rows[rowIndex].Cells[4].Style.Font = new Font("Arial", 10, FontStyle.Bold);
                    dgvUsuarios.Rows[rowIndex].Cells[4].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }

                // Eventos para botones (se asigna una sola vez)
                dgvUsuarios.CellClick -= DgvUsuarios_CellClick;
                dgvUsuarios.CellClick += DgvUsuarios_CellClick;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar usuarios: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (e.RowIndex < 0) return;

            long id = Convert.ToInt64(dgv.Rows[e.RowIndex].Tag);

            if (dgv.Columns[e.ColumnIndex].Name == "Editar")
            {
                EditarUsuario(id);
            }
            else if (dgv.Columns[e.ColumnIndex].Name == "Eliminar")
            {
                EliminarUsuario(id);
            }
        }

        private void EditarUsuario(long id)
        {
            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Usuario, Nombre, Tipo FROM Usuarios WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });

                if (tabla.Rows.Count == 0) return;
                DataRow usuario = tabla.Rows[0];

                string usuarioActual = usuario["Usuario"].ToString();

                // Crear formulario de edición
                Form formEditar = new Form();
                formEditar.Text = "Editar Usuario";
                formEditar.Size = new Size(600, 500);
                formEditar.StartPosition = FormStartPosition.CenterScreen;
                formEditar.BackColor = Color.FromArgb(30, 100, 200);
                formEditar.FormBorderStyle = FormBorderStyle.FixedDialog;
                formEditar.MaximizeBox = false;
                // Cierre de emergencia con Esc.
                formEditar.KeyPreview = true;
                formEditar.KeyDown += (sEsc, eEsc) => { if (eEsc.KeyCode == Keys.Escape) Shell.Instancia.Navegar(new Form_VerUsuarios()); };

                Panel panelEditar = new Panel();
                panelEditar.BackColor = Color.FromArgb(30, 100, 200);
                panelEditar.Size = new Size(600, 420);
                panelEditar.Location = new Point(340, 150);   // centrado en la ventana fija 1280x720
                panelEditar.Padding = new Padding(20);
                formEditar.Controls.Add(panelEditar);

                // Título
                Label labelTitulo = new Label();
                labelTitulo.Text = $"Editando: {usuarioActual}";
                labelTitulo.ForeColor = Color.White;
                labelTitulo.Font = new Font("Arial", 16, FontStyle.Bold);
                labelTitulo.AutoSize = true;
                labelTitulo.Location = new Point(20, 20);
                panelEditar.Controls.Add(labelTitulo);

                // Label Nombre
                Label labelNombre = new Label();
                labelNombre.Text = "Nombre:";
                labelNombre.ForeColor = Color.White;
                labelNombre.Location = new Point(20, 80);
                labelNombre.Font = new Font("Arial", 12);
                labelNombre.AutoSize = true;
                panelEditar.Controls.Add(labelNombre);

                TextBox txtNombre = new TextBox();
                txtNombre.BackColor = Color.FromArgb(70, 130, 220);
                txtNombre.ForeColor = Color.White;
                txtNombre.BorderStyle = BorderStyle.FixedSingle;
                txtNombre.Size = new Size(350, 40);
                txtNombre.Location = new Point(20, 110);
                txtNombre.Font = new Font("Arial", 12);
                txtNombre.Text = usuario["Nombre"].ToString();
                panelEditar.Controls.Add(txtNombre);

                // Label Tipo
                Label labelTipo = new Label();
                labelTipo.Text = "Tipo de Usuario:";
                labelTipo.ForeColor = Color.White;
                labelTipo.Location = new Point(20, 170);
                labelTipo.Font = new Font("Arial", 12);
                labelTipo.AutoSize = true;
                panelEditar.Controls.Add(labelTipo);

                ComboBox cmbTipo = new ComboBox();
                cmbTipo.BackColor = Color.FromArgb(70, 130, 220);
                cmbTipo.ForeColor = Color.White;
                cmbTipo.Size = new Size(350, 40);
                cmbTipo.Location = new Point(20, 200);
                cmbTipo.Font = new Font("Arial", 12);
                cmbTipo.Items.Add("admin");
                cmbTipo.Items.Add("user");
                cmbTipo.SelectedItem = usuario["Tipo"].ToString();
                cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
                panelEditar.Controls.Add(cmbTipo);

                // Botón Guardar (azul)
                Button btnGuardar = new Button();
                btnGuardar.Text = "GUARDAR";
                btnGuardar.BackColor = Color.FromArgb(50, 150, 255);
                btnGuardar.ForeColor = Color.White;
                btnGuardar.Font = new Font("Arial", 12, FontStyle.Bold);
                btnGuardar.Size = new Size(150, 45);
                btnGuardar.Location = new Point(80, 320);
                btnGuardar.FlatStyle = FlatStyle.Flat;
                btnGuardar.FlatAppearance.BorderSize = 0;
                btnGuardar.Cursor = Cursors.Hand;
                btnGuardar.Click += (sender, e) =>
                {
                    BaseDatos.EjecutarComando(
                        "UPDATE Usuarios SET Nombre = @nombre, Tipo = @tipo WHERE Id = @id;",
                        new Dictionary<string, object>
                        {
                            { "@nombre", txtNombre.Text },
                            { "@tipo", cmbTipo.SelectedItem.ToString() },
                            { "@id", id }
                        });
                    MessageBox.Show("Usuario actualizado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Shell.Instancia.Navegar(new Form_VerUsuarios());
                };
                AgregarEfecto3DPequeño(btnGuardar);
                panelEditar.Controls.Add(btnGuardar);

                // Botón Cancelar (rojo)
                Button btnCancelar = new Button();
                btnCancelar.Text = "CANCELAR";
                btnCancelar.BackColor = Color.FromArgb(255, 100, 100);
                btnCancelar.ForeColor = Color.White;
                btnCancelar.Font = new Font("Arial", 12, FontStyle.Bold);
                btnCancelar.Size = new Size(150, 45);
                btnCancelar.Location = new Point(300, 320);
                btnCancelar.FlatStyle = FlatStyle.Flat;
                btnCancelar.FlatAppearance.BorderSize = 0;
                btnCancelar.Cursor = Cursors.Hand;
                btnCancelar.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerUsuarios());
                AgregarEfecto3DPequeño(btnCancelar);
                panelEditar.Controls.Add(btnCancelar);

                // Atajos: F1 Nombre, F2 Tipo, F9 = GUARDAR
                Atajos.Configurar(formEditar, new Control[] { txtNombre, cmbTipo }, btnGuardar);

                // Se muestra dentro de la misma ventana (sin abrir otra)
                Pantalla.Ajustar(formEditar);
                Shell.Instancia.Navegar(formEditar);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EliminarUsuario(long id)
        {
            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Usuario FROM Usuarios WHERE Id = @id;",
                    new Dictionary<string, object> { { "@id", id } });

                if (tabla.Rows.Count == 0) return;
                string usuarioNombre = tabla.Rows[0]["Usuario"].ToString();

                // No permitir eliminar al admin
                if (usuarioNombre == "admin")
                {
                    MessageBox.Show("No se puede eliminar el usuario 'admin'", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult resultado = MessageBox.Show(
                    $"¿Desea eliminar el usuario '{usuarioNombre}'?\n\nEsta acción no se puede deshacer.",
                    "Confirmar Eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (resultado == DialogResult.Yes)
                {
                    // Si el usuario no tiene ventas, se elimina del todo (su nombre queda libre);
                    // si tiene ventas, se desactiva para no romper el historial.
                    long ventas = Convert.ToInt64(BaseDatos.EjecutarEscalar(
                        "SELECT COUNT(*) FROM Ventas WHERE UsuarioId = @id;",
                        new Dictionary<string, object> { { "@id", id } }));

                    if (ventas > 0)
                    {
                        BaseDatos.EjecutarComando(
                            "UPDATE Usuarios SET Activo = 0 WHERE Id = @id;",
                            new Dictionary<string, object> { { "@id", id } });
                    }
                    else
                    {
                        BaseDatos.EjecutarComando(
                            "DELETE FROM Usuarios WHERE Id = @id;",
                            new Dictionary<string, object> { { "@id", id } });
                    }

                    MessageBox.Show("Usuario eliminado correctamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}