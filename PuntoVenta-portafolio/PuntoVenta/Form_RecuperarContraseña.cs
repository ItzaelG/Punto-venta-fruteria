using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PuntoVenta
{
    public partial class Form_RecuperarContraseña : Form
    {
        private string[] preguntas = new string[]
        {
            "¿Cuál es el nombre de tu primera mascota?",
            "¿Cuál es tu comida favorita?",
            "¿Cuál es tu color favorito?"
        };

        public Form_RecuperarContraseña()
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
            this.Text = "MyBusiness POS - Recuperar Contraseña";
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
            labelTitulo.Text = "RECUPERAR CONTRASEÑA";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 28, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(400, 30);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(700, 4);
            lineaDecoración.Location = new Point(400, 80);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Label Usuario
            Label labelUsuario = new Label();
            labelUsuario.Text = "Usuario:";
            labelUsuario.ForeColor = Color.White;
            labelUsuario.Location = new Point(400, 130);
            labelUsuario.Font = new Font("Arial", 16, FontStyle.Bold);
            labelUsuario.AutoSize = true;
            panelPrincipal.Controls.Add(labelUsuario);

            // TextBox Usuario
            TextBox txtUsuario = new TextBox();
            txtUsuario.Name = "txtUsuario";
            txtUsuario.BackColor = Color.FromArgb(70, 130, 220);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Size = new Size(600, 50);
            txtUsuario.Location = new Point(400, 165);
            txtUsuario.Font = new Font("Arial", 14);
            txtUsuario.Padding = new Padding(5);
            panelPrincipal.Controls.Add(txtUsuario);

            // Botón Buscar Usuario
            Button btnBuscar = new Button();
            btnBuscar.Text = "BUSCAR";
            btnBuscar.BackColor = Color.FromArgb(50, 150, 255);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Font = new Font("Arial", 14, FontStyle.Bold);
            btnBuscar.Size = new Size(200, 50);
            btnBuscar.Location = new Point(1010, 165);
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.FlatAppearance.BorderSize = 0;
            btnBuscar.Cursor = Cursors.Hand;
            btnBuscar.Click += (sender, e) => BuscarUsuario(txtUsuario, panelPrincipal);
            AgregarEfecto3D(btnBuscar);
            panelPrincipal.Controls.Add(btnBuscar);

            // Panel Pregunta (inicialmente oculto)
            Panel panelPregunta = new Panel();
            panelPregunta.Name = "panelPregunta";
            panelPregunta.BackColor = Color.FromArgb(30, 100, 200);
            panelPregunta.Size = new Size(900, 300);
            panelPregunta.Location = new Point(350, 240);
            panelPregunta.Visible = false;
            panelPrincipal.Controls.Add(panelPregunta);

            // Label Instrucción
            Label labelInstruccion = new Label();
            labelInstruccion.Text = "Selecciona tu pregunta de seguridad:";
            labelInstruccion.ForeColor = Color.White;
            labelInstruccion.Font = new Font("Arial", 14, FontStyle.Bold);
            labelInstruccion.AutoSize = true;
            labelInstruccion.Location = new Point(10, 10);
            panelPregunta.Controls.Add(labelInstruccion);

            // ComboBox Preguntas
            ComboBox cmbPreguntas = new ComboBox();
            cmbPreguntas.Name = "cmbPreguntas";
            cmbPreguntas.BackColor = Color.FromArgb(70, 130, 220);
            cmbPreguntas.ForeColor = Color.White;
            cmbPreguntas.Size = new Size(880, 50);
            cmbPreguntas.Location = new Point(10, 50);
            cmbPreguntas.Font = new Font("Arial", 13);
            cmbPreguntas.DropDownStyle = ComboBoxStyle.DropDownList;
            foreach (string pregunta in preguntas)
            {
                cmbPreguntas.Items.Add(pregunta);
            }
            cmbPreguntas.SelectedIndex = 0;
            panelPregunta.Controls.Add(cmbPreguntas);

            // Label Respuesta
            Label labelRespuesta = new Label();
            labelRespuesta.Text = "Tu respuesta:";
            labelRespuesta.ForeColor = Color.White;
            labelRespuesta.Font = new Font("Arial", 14, FontStyle.Bold);
            labelRespuesta.AutoSize = true;
            labelRespuesta.Location = new Point(10, 120);
            panelPregunta.Controls.Add(labelRespuesta);

            // TextBox Respuesta
            TextBox txtRespuesta = new TextBox();
            txtRespuesta.Name = "txtRespuesta";
            txtRespuesta.BackColor = Color.FromArgb(70, 130, 220);
            txtRespuesta.ForeColor = Color.White;
            txtRespuesta.BorderStyle = BorderStyle.FixedSingle;
            txtRespuesta.Size = new Size(880, 50);
            txtRespuesta.Location = new Point(10, 160);
            txtRespuesta.Font = new Font("Arial", 13);
            txtRespuesta.Padding = new Padding(5);
            panelPregunta.Controls.Add(txtRespuesta);

            // Botón Verificar
            Button btnVerificar = new Button();
            btnVerificar.Text = "VERIFICAR";
            btnVerificar.BackColor = Color.FromArgb(50, 150, 255);
            btnVerificar.ForeColor = Color.White;
            btnVerificar.Font = new Font("Arial", 13, FontStyle.Bold);
            btnVerificar.Size = new Size(200, 50);
            btnVerificar.Location = new Point(350, 225);
            btnVerificar.FlatStyle = FlatStyle.Flat;
            btnVerificar.FlatAppearance.BorderSize = 0;
            btnVerificar.Cursor = Cursors.Hand;
            btnVerificar.Click += (sender, e) => VerificarRespuesta(txtUsuario, cmbPreguntas, txtRespuesta, panelPrincipal);
            AgregarEfecto3D(btnVerificar);
            panelPregunta.Controls.Add(btnVerificar);

            // Botón Volver
            Button btnVolver = new Button();
            btnVolver.Text = "VOLVER AL LOGIN";
            btnVolver.BackColor = Color.FromArgb(255, 100, 100);
            btnVolver.ForeColor = Color.White;
            btnVolver.Font = new Font("Arial", 14, FontStyle.Bold);
            btnVolver.Size = new Size(250, 60);
            btnVolver.Location = new Point(515, 560);
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Cursor = Cursors.Hand;
            btnVolver.Click += (sender, e) => this.Close();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            // Atajos: F1 Usuario, F2 Pregunta, F3 Respuesta, F9 Verificar
            Atajos.Configurar(this, new Control[] { txtUsuario, cmbPreguntas, txtRespuesta }, btnVerificar);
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

        private void BuscarUsuario(TextBox txtUsuario, Panel panelPrincipal)
        {
            string usuario = txtUsuario.Text.Trim();

            if (string.IsNullOrEmpty(usuario))
            {
                MessageBox.Show("Ingrese un usuario", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var existe = BaseDatos.EjecutarEscalar(
                    "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @usuario;",
                    new Dictionary<string, object> { { "@usuario", usuario } });

                if (Convert.ToInt64(existe) > 0)
                {
                    Panel panelPregunta = panelPrincipal.Controls.Find("panelPregunta", true)[0] as Panel;
                    panelPregunta.Visible = true;

                    ComboBox cmbPreguntas = panelPregunta.Controls.Find("cmbPreguntas", true)[0] as ComboBox;
                    TextBox txtRespuesta = panelPregunta.Controls.Find("txtRespuesta", true)[0] as TextBox;

                    txtRespuesta.Clear();
                    txtRespuesta.Focus();

                    return;
                }

                MessageBox.Show("Usuario no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void VerificarRespuesta(TextBox txtUsuario, ComboBox cmbPreguntas, TextBox txtRespuesta, Panel panelPrincipal)
        {
            string usuario = txtUsuario.Text.Trim();
            string respuesta = txtRespuesta.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(respuesta))
            {
                MessageBox.Show("Ingrese la respuesta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT RespuestaSeguridad FROM Usuarios WHERE Usuario = @usuario;",
                    new Dictionary<string, object> { { "@usuario", usuario } });

                if (tabla.Rows.Count == 0)
                {
                    MessageBox.Show("Usuario no encontrado", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string respuestaCorrecta = (tabla.Rows[0]["RespuestaSeguridad"]?.ToString() ?? "").ToLower();

                if (respuesta == respuestaCorrecta)
                {
                    // Las contraseñas están cifradas y no se pueden mostrar.
                    // Tras validar la identidad, se establece una nueva contraseña.
                    MessageBox.Show(
                        "Identidad validada correctamente.\n\nA continuación podrá establecer una nueva contraseña.",
                        "Validado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CambiarContraseña(usuario);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Respuesta incorrecta", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtRespuesta.Clear();
                    txtRespuesta.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CambiarContraseña(string usuario)
        {
            // Crear formulario para cambiar contraseña
            Form formCambio = new Form();
            formCambio.Text = "Cambiar Contraseña";
            formCambio.Size = new Size(600, 400);
            formCambio.StartPosition = FormStartPosition.CenterScreen;
            formCambio.BackColor = Color.FromArgb(30, 100, 200);
            formCambio.FormBorderStyle = FormBorderStyle.FixedDialog;
            formCambio.MaximizeBox = false;

            Panel panelCambio = new Panel();
            panelCambio.BackColor = Color.FromArgb(30, 100, 200);
            panelCambio.Dock = DockStyle.Fill;
            panelCambio.Padding = new Padding(30);
            formCambio.Controls.Add(panelCambio);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "NUEVA CONTRASEÑA";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 18, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(130, 20);
            panelCambio.Controls.Add(labelTitulo);

            // Label Nueva Contraseña
            Label labelNueva = new Label();
            labelNueva.Text = "Nueva contraseña:";
            labelNueva.ForeColor = Color.White;
            labelNueva.Location = new Point(30, 80);
            labelNueva.Font = new Font("Arial", 13, FontStyle.Bold);
            labelNueva.AutoSize = true;
            panelCambio.Controls.Add(labelNueva);

            // TextBox Nueva Contraseña
            TextBox txtNueva = new TextBox();
            txtNueva.BackColor = Color.FromArgb(70, 130, 220);
            txtNueva.ForeColor = Color.White;
            txtNueva.BorderStyle = BorderStyle.FixedSingle;
            txtNueva.Size = new Size(480, 40);
            txtNueva.Location = new Point(30, 110);
            txtNueva.Font = new Font("Arial", 12);
            txtNueva.UseSystemPasswordChar = true;
            panelCambio.Controls.Add(txtNueva);

            // Label Confirmar
            Label labelConfirmar = new Label();
            labelConfirmar.Text = "Confirmar contraseña:";
            labelConfirmar.ForeColor = Color.White;
            labelConfirmar.Location = new Point(30, 170);
            labelConfirmar.Font = new Font("Arial", 13, FontStyle.Bold);
            labelConfirmar.AutoSize = true;
            panelCambio.Controls.Add(labelConfirmar);

            // TextBox Confirmar
            TextBox txtConfirmar = new TextBox();
            txtConfirmar.BackColor = Color.FromArgb(70, 130, 220);
            txtConfirmar.ForeColor = Color.White;
            txtConfirmar.BorderStyle = BorderStyle.FixedSingle;
            txtConfirmar.Size = new Size(480, 40);
            txtConfirmar.Location = new Point(30, 200);
            txtConfirmar.Font = new Font("Arial", 12);
            txtConfirmar.UseSystemPasswordChar = true;
            panelCambio.Controls.Add(txtConfirmar);

            // Botón Cambiar
            Button btnCambiar = new Button();
            btnCambiar.Text = "CAMBIAR";
            btnCambiar.BackColor = Color.FromArgb(50, 150, 255);
            btnCambiar.ForeColor = Color.White;
            btnCambiar.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCambiar.Size = new Size(150, 45);
            btnCambiar.Location = new Point(100, 290);
            btnCambiar.FlatStyle = FlatStyle.Flat;
            btnCambiar.FlatAppearance.BorderSize = 0;
            btnCambiar.Cursor = Cursors.Hand;
            btnCambiar.Click += (sender, e) => ActualizarContraseña(usuario, txtNueva, txtConfirmar, formCambio);
            AgregarEfecto3DPequeño(btnCambiar);
            panelCambio.Controls.Add(btnCambiar);

            // Botón Cancelar
            Button btnCancelarCambio = new Button();
            btnCancelarCambio.Text = "CANCELAR";
            btnCancelarCambio.BackColor = Color.FromArgb(255, 100, 100);
            btnCancelarCambio.ForeColor = Color.White;
            btnCancelarCambio.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCancelarCambio.Size = new Size(150, 45);
            btnCancelarCambio.Location = new Point(350, 290);
            btnCancelarCambio.FlatStyle = FlatStyle.Flat;
            btnCancelarCambio.FlatAppearance.BorderSize = 0;
            btnCancelarCambio.Cursor = Cursors.Hand;
            btnCancelarCambio.Click += (sender, e) => formCambio.Close();
            AgregarEfecto3DPequeño(btnCancelarCambio);
            panelCambio.Controls.Add(btnCancelarCambio);

            formCambio.KeyPreview = true;
            formCambio.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) formCambio.Close(); };
            formCambio.ShowDialog();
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

        private void ActualizarContraseña(string usuario, TextBox txtNueva, TextBox txtConfirmar, Form formCambio)
        {
            string nueva = txtNueva.Text.Trim();
            string confirmar = txtConfirmar.Text.Trim();

            if (string.IsNullOrEmpty(nueva) || string.IsNullOrEmpty(confirmar))
            {
                MessageBox.Show("Ingrese y confirme la nueva contraseña", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (nueva.Length < 4)
            {
                MessageBox.Show("La contraseña debe tener al menos 4 caracteres", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (nueva != confirmar)
            {
                MessageBox.Show("Las contraseñas no coinciden", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                int filas = BaseDatos.EjecutarComando(
                    "UPDATE Usuarios SET ClaveHash = @hash WHERE Usuario = @usuario;",
                    new Dictionary<string, object>
                    {
                        { "@hash", Seguridad.GenerarHash(nueva) },
                        { "@usuario", usuario }
                    });

                if (filas > 0)
                {
                    MessageBox.Show("¡Contraseña actualizada correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    formCambio.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}