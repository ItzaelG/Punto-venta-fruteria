using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PuntoVenta
{
    public partial class Form_Login : Form
    {
        public Form_Login()
        {
            InitializeComponent();
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200); // Azul
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Login";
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
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200); // Azul
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(50);
            this.Controls.Add(panelPrincipal);

            // Título
            Label labelTitulo = new Label();
            labelTitulo.Text = "INICIAR SESIÓN";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 34, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(470, 45);
            panelPrincipal.Controls.Add(labelTitulo);

            

            // Label Usuario
            Label labelUsuario = new Label();
            labelUsuario.Text = "Usuario:";
            labelUsuario.ForeColor = Color.White;
            labelUsuario.Location = new Point(390, 160);
            labelUsuario.Font = new Font("Arial", 16, FontStyle.Bold);
            labelUsuario.AutoSize = true;
            panelPrincipal.Controls.Add(labelUsuario);

            // TextBox Usuario
            TextBox txtUsuario = new TextBox();
            txtUsuario.Name = "txtUsuario";
            txtUsuario.BackColor = Color.FromArgb(70, 130, 220);
            txtUsuario.ForeColor = Color.White;
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Size = new Size(500, 50);
            txtUsuario.Location = new Point(390, 200);
            txtUsuario.Font = new Font("Arial", 14);
            txtUsuario.Padding = new Padding(10);
            panelPrincipal.Controls.Add(txtUsuario);

            // Label Contraseña
            Label labelClave = new Label();
            labelClave.Text = "Contraseña:";
            labelClave.ForeColor = Color.White;
            labelClave.Location = new Point(390, 275);
            labelClave.Font = new Font("Arial", 16, FontStyle.Bold);
            labelClave.AutoSize = true;
            panelPrincipal.Controls.Add(labelClave);

            // TextBox Contraseña
            TextBox txtClave = new TextBox();
            txtClave.Name = "txtClave";
            txtClave.BackColor = Color.FromArgb(70, 130, 220);
            txtClave.ForeColor = Color.White;
            txtClave.BorderStyle = BorderStyle.FixedSingle;
            txtClave.Size = new Size(500, 50);
            txtClave.Location = new Point(390, 315);
            txtClave.PasswordChar = '*';
            txtClave.Font = new Font("Arial", 14);
            txtClave.Padding = new Padding(10);
            panelPrincipal.Controls.Add(txtClave);

            // Link Olvidé Contraseña
            LinkLabel linkOlvide = new LinkLabel();
            linkOlvide.Text = "¿Olvidó su contraseña?";
            linkOlvide.ForeColor = Color.FromArgb(100, 200, 255);
            linkOlvide.Font = new Font("Arial", 12, FontStyle.Underline);
            linkOlvide.AutoSize = true;
            linkOlvide.Click += (sender, e) =>
            {
                Form_RecuperarContraseña recuperar = new Form_RecuperarContraseña();
                recuperar.ShowDialog();
            };
            linkOlvide.Location = new Point(390, 380);
            panelPrincipal.Controls.Add(linkOlvide);

            // Botón Aceptar
            Button btnAceptar = new Button();
            btnAceptar.Text = "ACEPTAR";
            btnAceptar.BackColor = Color.FromArgb(50, 150, 255);
            btnAceptar.ForeColor = Color.White;
            btnAceptar.Font = new Font("Arial", 16, FontStyle.Bold);
            btnAceptar.Size = new Size(240, 70);
            btnAceptar.Location = new Point(390, 440);
            btnAceptar.FlatStyle = FlatStyle.Flat;
            btnAceptar.FlatAppearance.BorderSize = 0;
            btnAceptar.Cursor = Cursors.Hand;
            btnAceptar.Click += (sender, e) => AutenticarUsuario();
            AgregarEfecto3D(btnAceptar);
            panelPrincipal.Controls.Add(btnAceptar);

            // Botón Salir
            Button btnSalir = new Button();
            btnSalir.Text = "SALIR";
            btnSalir.BackColor = Color.FromArgb(255, 100, 100);
            btnSalir.ForeColor = Color.White;
            btnSalir.Font = new Font("Arial", 16, FontStyle.Bold);
            btnSalir.Size = new Size(240, 70);
            btnSalir.Location = new Point(650, 440);
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.Cursor = Cursors.Hand;
            btnSalir.Click += (sender, e) => Application.Exit();
            AgregarEfecto3D(btnSalir);
            panelPrincipal.Controls.Add(btnSalir);

            // Atajos: F1 Usuario, F2 Contraseña, F9 Aceptar
            Atajos.Configurar(this, new Control[] { txtUsuario, txtClave }, btnAceptar);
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

        private void AutenticarUsuario()
        {
            TextBox txtUsuario = this.Controls.Find("txtUsuario", true)[0] as TextBox;
            TextBox txtClave = this.Controls.Find("txtClave", true)[0] as TextBox;

            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text.Trim();

            if (string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(clave))
            {
                MessageBox.Show("Complete todos los campos", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var tabla = BaseDatos.Consultar(
                    "SELECT Id, ClaveHash, Nombre, Tipo FROM Usuarios WHERE Usuario = @usuario AND Activo = 1;",
                    new Dictionary<string, object> { { "@usuario", usuario } });

                if (tabla.Rows.Count == 1)
                {
                    string claveHash = tabla.Rows[0]["ClaveHash"].ToString();

                    if (Seguridad.Verificar(clave, claveHash))
                    {
                        string tipo = tabla.Rows[0]["Tipo"].ToString();
                        string nombre = tabla.Rows[0]["Nombre"].ToString();

                        // Guardar datos de la sesión iniciada
                        Sesion.UsuarioId = Convert.ToInt64(tabla.Rows[0]["Id"]);
                        Sesion.Usuario = usuario;
                        Sesion.Nombre = nombre;
                        Sesion.Tipo = tipo;

                        // Registrar inicio de sesión en bitácora
                        RegistrarInicioDeSesion(usuario, tipo);

                        // Mostrar el menú correspondiente dentro de la ventana única
                        Shell.Instancia.VolverAlMenu();
                        return;
                    }
                }

                MessageBox.Show("Usuario o contraseña incorrectos", "Error de Autenticación", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUsuario.Clear();
                txtClave.Clear();
                txtUsuario.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RegistrarInicioDeSesion(string usuario, string tipoUsuario)
        {
            try
            {
                BaseDatos.EjecutarComando(
                    "INSERT INTO Bitacora (Usuario, Tipo, TipoUsuario) VALUES (@usuario, @tipo, @tipoUsuario);",
                    new Dictionary<string, object>
                    {
                        { "@usuario", usuario },
                        { "@tipo", "Inicio de Sesión" },
                        { "@tipoUsuario", tipoUsuario }
                    });
            }
            catch { }
        }
    }
}