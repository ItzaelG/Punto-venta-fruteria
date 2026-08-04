using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PuntoVenta
{
    public partial class Form_RegistrarUsuario : Form
    {
        private string[] preguntas = new string[]
        {
            "¿Cuál es el nombre de tu primera mascota?",
            "¿Cuál es tu comida favorita?",
            "¿Cuál es tu color favorito?"
        };

        public Form_RegistrarUsuario()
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
            this.Text = "MyBusiness POS - Registrar Usuario";
            this.Size = new Size(1600, 900);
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
            panelPrincipal.Padding = new Padding(50);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "REGISTRAR NUEVO USUARIO";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 24, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(60, 25);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(1180, 4);
            lineaDecoración.Location = new Point(40, 75);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Usuario
            Label labelUsuario = new Label();
            labelUsuario.Text = "Usuario:";
            labelUsuario.ForeColor = Color.White;
            labelUsuario.Location = new Point(40, 120);
            labelUsuario.Font = new Font("Arial", 14);
            labelUsuario.AutoSize = true;
            panelPrincipal.Controls.Add(labelUsuario);

            // TextBox Usuario
            TextBox txtUsuario = new TextBox();
            txtUsuario.Name = "txtUsuario";
            txtUsuario.BackColor = Color.FromArgb(70, 130, 220);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Size = new Size(560, 45);
            txtUsuario.Location = new Point(40, 150);
            txtUsuario.Font = new Font("Arial", 12);
            txtUsuario.Padding = new Padding(5);
            panelPrincipal.Controls.Add(txtUsuario);

            // Label Contraseña
            Label labelClave = new Label();
            labelClave.Text = "Contraseña:";
            labelClave.ForeColor = Color.White;
            labelClave.Location = new Point(660, 120);
            labelClave.Font = new Font("Arial", 14);
            labelClave.AutoSize = true;
            panelPrincipal.Controls.Add(labelClave);

            // TextBox Contraseña
            TextBox txtClave = new TextBox();
            txtClave.Name = "txtClave";
            txtClave.BackColor = Color.FromArgb(70, 130, 220);
            txtClave.ForeColor = Color.White;
            txtClave.BorderStyle = BorderStyle.FixedSingle;
            txtClave.Size = new Size(560, 45);
            txtClave.Location = new Point(660, 150);
            txtClave.PasswordChar = '*';
            txtClave.Font = new Font("Arial", 12);
            txtClave.Padding = new Padding(5);
            panelPrincipal.Controls.Add(txtClave);

            // Label Nombre
            Label labelNombre = new Label();
            labelNombre.Text = "Nombre Completo:";
            labelNombre.ForeColor = Color.White;
            labelNombre.Location = new Point(40, 220);
            labelNombre.Font = new Font("Arial", 14);
            labelNombre.AutoSize = true;
            panelPrincipal.Controls.Add(labelNombre);

            // TextBox Nombre (letras, números y espacios)
            TextBox txtNombre = new TextBox();
            txtNombre.Name = "txtNombre";
            txtNombre.BackColor = Color.FromArgb(70, 130, 220);
            txtNombre.ForeColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Size = new Size(560, 45);
            txtNombre.Location = new Point(40, 250);
            txtNombre.Font = new Font("Arial", 12);
            txtNombre.Padding = new Padding(5);
            txtNombre.KeyPress += (sender, e) =>
            {
                if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != ' ' && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(txtNombre);

            // Label Tipo
            Label labelTipo = new Label();
            labelTipo.Text = "Tipo de Usuario:";
            labelTipo.ForeColor = Color.White;
            labelTipo.Location = new Point(660, 220);
            labelTipo.Font = new Font("Arial", 14);
            labelTipo.AutoSize = true;
            panelPrincipal.Controls.Add(labelTipo);

            // ComboBox Tipo
            ComboBox cmbTipo = new ComboBox();
            cmbTipo.Name = "cmbTipo";
            cmbTipo.BackColor = Color.FromArgb(70, 130, 220);
            cmbTipo.ForeColor = Color.White;
            cmbTipo.Size = new Size(560, 45);
            cmbTipo.Location = new Point(660, 250);
            cmbTipo.Font = new Font("Arial", 12);
            cmbTipo.Items.Add("admin");
            cmbTipo.Items.Add("user");
            cmbTipo.SelectedIndex = 0;
            cmbTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            panelPrincipal.Controls.Add(cmbTipo);

            // Label Pregunta Seguridad
            Label labelPregunta = new Label();
            labelPregunta.Text = "Pregunta de Seguridad:";
            labelPregunta.ForeColor = Color.White;
            labelPregunta.Location = new Point(40, 320);
            labelPregunta.Font = new Font("Arial", 14);
            labelPregunta.AutoSize = true;
            panelPrincipal.Controls.Add(labelPregunta);

            // ComboBox Preguntas
            ComboBox cmbPreguntas = new ComboBox();
            cmbPreguntas.Name = "cmbPreguntas";
            cmbPreguntas.BackColor = Color.FromArgb(70, 130, 220);
            cmbPreguntas.ForeColor = Color.White;
            cmbPreguntas.Size = new Size(1180, 45);
            cmbPreguntas.Location = new Point(40, 350);
            cmbPreguntas.Font = new Font("Arial", 12);
            cmbPreguntas.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string pregunta in preguntas)
            {
                cmbPreguntas.Items.Add(pregunta);
            }
            cmbPreguntas.SelectedIndex = 0;
            panelPrincipal.Controls.Add(cmbPreguntas);

            // Label Respuesta Seguridad
            Label labelRespuesta = new Label();
            labelRespuesta.Text = "Tu Respuesta (una sola palabra):";
            labelRespuesta.ForeColor = Color.White;
            labelRespuesta.Location = new Point(40, 420);
            labelRespuesta.Font = new Font("Arial", 14);
            labelRespuesta.AutoSize = true;
            panelPrincipal.Controls.Add(labelRespuesta);

            // TextBox Respuesta (solo letras)
            TextBox txtRespuesta = new TextBox();
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.BackColor = Color.FromArgb(70, 130, 220);
            txtRespuesta.ForeColor = Color.White;
            txtRespuesta.BorderStyle = BorderStyle.FixedSingle;
            txtRespuesta.Size = new Size(1180, 45);
            txtRespuesta.Location = new Point(40, 450);
            txtRespuesta.Font = new Font("Arial", 12);
            txtRespuesta.Padding = new Padding(5);
            txtRespuesta.KeyPress += (sender, e) =>
            {
                if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
                {
                    e.Handled = true;
                }
            };
            panelPrincipal.Controls.Add(txtRespuesta);

            // Botón Guardar (azul)
            Button btnGuardar = new Button();
            btnGuardar.Text = "GUARDAR";
            btnGuardar.BackColor = Color.FromArgb(50, 150, 255);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnGuardar.Size = new Size(220, 55);
            btnGuardar.Location = new Point(40, 545);
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Click += (sender, e) => GuardarUsuario();
            AgregarEfecto3D(btnGuardar);
            panelPrincipal.Controls.Add(btnGuardar);

            // Botón Volver al Menú (rojo)
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL MENÚ";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVolver.Size = new Size(220, 55);
            btnVolver.Location = new Point(300, 545);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Botón Limpiar (gris)
            Button btnLimpiar = new Button();
            btnLimpiar.Text = "LIMPIAR";
            btnLimpiar.BackColor = Color.FromArgb(150, 150, 150);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnLimpiar.Size = new Size(220, 55);
            btnLimpiar.Location = new Point(560, 545);
            btnLimpiar.FlatStyle = FlatStyle.Flat;
            btnLimpiar.FlatAppearance.BorderSize = 0;
            btnLimpiar.Cursor = Cursors.Hand;
            btnLimpiar.Click += (sender, e) => LimpiarFormulario();
            AgregarEfecto3D(btnLimpiar);
            panelPrincipal.Controls.Add(btnLimpiar);

            // Atajos: F1 Usuario, F2 Contraseña, F3 Nombre, F4 Tipo, F5 Pregunta, F6 Respuesta, F9 Guardar
            Atajos.Configurar(this, new Control[] { txtUsuario, txtClave, txtNombre, cmbTipo, cmbPreguntas, txtRespuesta }, btnGuardar);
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

        private void GuardarUsuario()
        {
            TextBox txtUsuario = this.Controls.Find("txtUsuario", true)[0] as TextBox;
            TextBox txtClave = this.Controls.Find("txtClave", true)[0] as TextBox;
            TextBox txtNombre = this.Controls.Find("txtNombre", true)[0] as TextBox;
            ComboBox cmbTipo = this.Controls.Find("cmbTipo", true)[0] as ComboBox;
            ComboBox cmbPreguntas = this.Controls.Find("cmbPreguntas", true)[0] as ComboBox;
            TextBox txtRespuesta = this.Controls.Find("txtRespuesta", true)[0] as TextBox;

            // Trim de espacios
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string tipo = cmbTipo.SelectedItem.ToString();
            string pregunta = cmbPreguntas.SelectedItem.ToString();
            string respuesta = txtRespuesta.Text.Trim().ToLower();

            // Validaciones
            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave) ||
                string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(respuesta))
            {
                MessageBox.Show("Complete todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (usuario.Length < 3)
            {
                MessageBox.Show("El usuario debe tener al menos 3 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (clave.Length < 5)
            {
                MessageBox.Show("La contraseña debe tener más de 4 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (respuesta.Length < 2)
            {
                MessageBox.Show("La respuesta debe tener al menos 2 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // ¿Ya existe un usuario con ese nombre? (activo o desactivado)
                var existente = BaseDatos.Consultar(
                    "SELECT Id, Activo FROM Usuarios WHERE Usuario = @usuario;",
                    new Dictionary<string, object> { { "@usuario", usuario } });

                if (existente.Rows.Count > 0)
                {
                    long idExistente = Convert.ToInt64(existente.Rows[0]["Id"]);
                    int activo = Convert.ToInt32(existente.Rows[0]["Activo"]);

                    if (activo == 1)
                    {
                        MessageBox.Show("El usuario ya existe", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Existía pero estaba desactivado (tenía historial): se reactiva con los datos nuevos.
                    BaseDatos.EjecutarComando(
                        @"UPDATE Usuarios
                          SET ClaveHash = @claveHash, Nombre = @nombre, Tipo = @tipo,
                              PreguntaSeguridad = @pregunta, RespuestaSeguridad = @respuesta, Activo = 1
                          WHERE Id = @id;",
                        new Dictionary<string, object>
                        {
                            { "@claveHash", Seguridad.GenerarHash(clave) },
                            { "@nombre", nombre },
                            { "@tipo", tipo },
                            { "@pregunta", pregunta },
                            { "@respuesta", respuesta },
                            { "@id", idExistente }
                        });

                    MessageBox.Show($"Usuario '{usuario}' registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LimpiarFormulario();
                    return;
                }

                // Agregar nuevo usuario (contraseña cifrada)
                BaseDatos.EjecutarComando(
                    @"INSERT INTO Usuarios (Usuario, ClaveHash, Nombre, Tipo, Activo, PreguntaSeguridad, RespuestaSeguridad)
                      VALUES (@usuario, @claveHash, @nombre, @tipo, 1, @pregunta, @respuesta);",
                    new Dictionary<string, object>
                    {
                        { "@usuario", usuario },
                        { "@claveHash", Seguridad.GenerarHash(clave) },
                        { "@nombre", nombre },
                        { "@tipo", tipo },
                        { "@pregunta", pregunta },
                        { "@respuesta", respuesta }
                    });

                MessageBox.Show($"Usuario '{usuario}' registrado exitosamente", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LimpiarFormulario()
        {
            TextBox txtUsuario = this.Controls.Find("txtUsuario", true)[0] as TextBox;
            TextBox txtClave = this.Controls.Find("txtClave", true)[0] as TextBox;
            TextBox txtNombre = this.Controls.Find("txtNombre", true)[0] as TextBox;
            ComboBox cmbTipo = this.Controls.Find("cmbTipo", true)[0] as ComboBox;
            ComboBox cmbPreguntas = this.Controls.Find("cmbPreguntas", true)[0] as ComboBox;
            TextBox txtRespuesta = this.Controls.Find("txtRespuesta", true)[0] as TextBox;

            txtUsuario.Clear();
            txtClave.Clear();
            txtNombre.Clear();
            txtRespuesta.Clear();
            cmbTipo.SelectedIndex = 0;
            cmbPreguntas.SelectedIndex = 0;
            txtUsuario.Focus();
        }
    }
}