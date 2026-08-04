using System;
using System.IO;
using System.Windows.Forms;
using System.Drawing;
using System.Collections.Generic;

namespace PuntoVenta
{
    public partial class Form_MenuAdmin : Form
    {
        private string nombreUsuario = "";

        public Form_MenuAdmin(string nombre = "")
        {
            InitializeComponent();
            nombreUsuario = nombre;
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
        }

        private void ConfigurarEstilos()
        {
            // Ventana principal
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = $"MyBusiness POS - Menú Admin ({nombreUsuario})";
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
            labelTitulo.Text = $"MENÚ ADMINISTRADOR - Bienvenido {nombreUsuario}";
            labelTitulo.ForeColor = Color.White;
            labelTitulo.Font = new Font("Arial", 22, FontStyle.Bold);
            labelTitulo.AutoSize = true;
            labelTitulo.Location = new Point(40, 25);
            panelPrincipal.Controls.Add(labelTitulo);

            // Línea decorativa (blanca)
            Label lineaDecoración = new Label();
            lineaDecoración.BackColor = Color.White;
            lineaDecoración.Size = new Size(1200, 4);
            lineaDecoración.Location = new Point(40, 80);
            panelPrincipal.Controls.Add(lineaDecoración);

            // Botón 1: Registrar Usuario
            Button btn1 = new Button();
            btn1.Text = "REGISTRAR\nUSUARIO";
            btn1.BackColor = Color.FromArgb(50, 150, 255);
            btn1.ForeColor = Color.White;
            btn1.Font = new Font("Arial", 12, FontStyle.Bold);
            btn1.Size = new Size(300, 100);
            btn1.Location = new Point(20, 120);
            btn1.FlatStyle = FlatStyle.Flat;
            btn1.FlatAppearance.BorderSize = 0;
            btn1.Cursor = Cursors.Hand;
            btn1.Click += (sender, e) => Shell.Instancia.Navegar(new Form_RegistrarUsuario());
            AgregarEfecto3D(btn1);
            panelPrincipal.Controls.Add(btn1);

            // Botón 2: Ver Usuarios
            Button btn2 = new Button();
            btn2.Text = "VER\nUSUARIOS";
            btn2.BackColor = Color.FromArgb(50, 150, 255);
            btn2.ForeColor = Color.White;
            btn2.Font = new Font("Arial", 12, FontStyle.Bold);
            btn2.Size = new Size(300, 100);
            btn2.Location = new Point(335, 120);
            btn2.FlatStyle = FlatStyle.Flat;
            btn2.FlatAppearance.BorderSize = 0;
            btn2.Cursor = Cursors.Hand;
            btn2.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerUsuarios());
            AgregarEfecto3D(btn2);
            panelPrincipal.Controls.Add(btn2);

            // Botón 3: Registrar Productos
            Button btn3 = new Button();
            btn3.Text = "REGISTRAR\nPRODUCTOS";
            btn3.BackColor = Color.FromArgb(50, 150, 255);
            btn3.ForeColor = Color.White;
            btn3.Font = new Font("Arial", 12, FontStyle.Bold);
            btn3.Size = new Size(300, 100);
            btn3.Location = new Point(650, 120);
            btn3.FlatStyle = FlatStyle.Flat;
            btn3.FlatAppearance.BorderSize = 0;
            btn3.Cursor = Cursors.Hand;
            btn3.Click += (sender, e) => Shell.Instancia.Navegar(new Form_RegistrarProductos());
            AgregarEfecto3D(btn3);
            panelPrincipal.Controls.Add(btn3);

            // Botón 4: Agregar Tara (NUEVO - Azul)
            Button btn4 = new Button();
            btn4.Text = "AGREGAR\nTARA";
            btn4.BackColor = Color.FromArgb(50, 150, 255);
            btn4.ForeColor = Color.White;
            btn4.Font = new Font("Arial", 12, FontStyle.Bold);
            btn4.Size = new Size(300, 100);
            btn4.Location = new Point(965, 120);
            btn4.FlatStyle = FlatStyle.Flat;
            btn4.FlatAppearance.BorderSize = 0;
            btn4.Cursor = Cursors.Hand;
            btn4.Click += (sender, e) => Shell.Instancia.Navegar(new Form_AgregarTara());
            AgregarEfecto3D(btn4);
            panelPrincipal.Controls.Add(btn4);

            // Botón 5: Ver Productos
            Button btn5 = new Button();
            btn5.Text = "VER\nPRODUCTOS";
            btn5.BackColor = Color.FromArgb(50, 150, 255);
            btn5.ForeColor = Color.White;
            btn5.Font = new Font("Arial", 12, FontStyle.Bold);
            btn5.Size = new Size(300, 100);
            btn5.Location = new Point(20, 280);
            btn5.FlatStyle = FlatStyle.Flat;
            btn5.FlatAppearance.BorderSize = 0;
            btn5.Cursor = Cursors.Hand;
            btn5.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerProductos());
            AgregarEfecto3D(btn5);
            panelPrincipal.Controls.Add(btn5);

            // Botón 6: Realizar Ventas
            Button btn6 = new Button();
            btn6.Text = "REALIZAR\nVENTAS";
            btn6.BackColor = Color.FromArgb(50, 150, 255);
            btn6.ForeColor = Color.White;
            btn6.Font = new Font("Arial", 12, FontStyle.Bold);
            btn6.Size = new Size(300, 100);
            btn6.Location = new Point(335, 280);
            btn6.FlatStyle = FlatStyle.Flat;
            btn6.FlatAppearance.BorderSize = 0;
            btn6.Cursor = Cursors.Hand;
            btn6.Click += (sender, e) => Shell.Instancia.Navegar(new Form_RealizarVentas(nombreUsuario));
            AgregarEfecto3D(btn6);
            panelPrincipal.Controls.Add(btn6);

            // Botón 7: Ver Ventas
            Button btn7 = new Button();
            btn7.Text = "VER\nVENTAS";
            btn7.BackColor = Color.FromArgb(50, 150, 255);
            btn7.ForeColor = Color.White;
            btn7.Font = new Font("Arial", 12, FontStyle.Bold);
            btn7.Size = new Size(300, 100);
            btn7.Location = new Point(650, 280);
            btn7.FlatStyle = FlatStyle.Flat;
            btn7.FlatAppearance.BorderSize = 0;
            btn7.Cursor = Cursors.Hand;
            btn7.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerVentas());
            AgregarEfecto3D(btn7);
            panelPrincipal.Controls.Add(btn7);

            // Botón 8: Ver Bitácora
            Button btn8 = new Button();
            btn8.Text = "VER\nBITÁCORA";
            btn8.BackColor = Color.FromArgb(50, 150, 255);
            btn8.ForeColor = Color.White;
            btn8.Font = new Font("Arial", 12, FontStyle.Bold);
            btn8.Size = new Size(300, 100);
            btn8.Location = new Point(965, 280);
            btn8.FlatStyle = FlatStyle.Flat;
            btn8.FlatAppearance.BorderSize = 0;
            btn8.Cursor = Cursors.Hand;
            btn8.Click += (sender, e) => Shell.Instancia.Navegar(new Form_BitacoraAcceso());
            AgregarEfecto3D(btn8);
            panelPrincipal.Controls.Add(btn8);

            // Botón 9: Ver Clientes (fila central)
            Button btn9 = new Button();
            btn9.Text = "VER\nCLIENTES";
            btn9.BackColor = Color.FromArgb(50, 150, 255);
            btn9.ForeColor = Color.White;
            btn9.Font = new Font("Arial", 12, FontStyle.Bold);
            btn9.Size = new Size(300, 100);
            btn9.Location = new Point(335, 390);
            btn9.FlatStyle = FlatStyle.Flat;
            btn9.FlatAppearance.BorderSize = 0;
            btn9.Cursor = Cursors.Hand;
            btn9.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerClientes());
            AgregarEfecto3D(btn9);
            panelPrincipal.Controls.Add(btn9);

            // ----- Botón VER PROVEEDORES -----
            Button btn10 = new Button();
            btn10.Text = "VER\nPROVEEDORES";
            btn10.BackColor = Color.FromArgb(50, 150, 255);
            btn10.ForeColor = Color.White;
            btn10.Font = new Font("Arial", 12, FontStyle.Bold);
            btn10.Size = new Size(300, 100);
            btn10.Location = new Point(650, 390);
            btn10.FlatStyle = FlatStyle.Flat;
            btn10.FlatAppearance.BorderSize = 0;
            btn10.Cursor = Cursors.Hand;
            btn10.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerProveedores());
            AgregarEfecto3D(btn10);
            panelPrincipal.Controls.Add(btn10);

            // ----- Botón CORTE DE CAJA (espacio libre a la izquierda de la fila) -----
            Button btn11 = new Button();
            btn11.Text = "CORTE\nDE CAJA";
            btn11.BackColor = Color.FromArgb(50, 150, 255);
            btn11.ForeColor = Color.White;
            btn11.Font = new Font("Arial", 12, FontStyle.Bold);
            btn11.Size = new Size(300, 100);
            btn11.Location = new Point(20, 390);
            btn11.FlatStyle = FlatStyle.Flat;
            btn11.FlatAppearance.BorderSize = 0;
            btn11.Cursor = Cursors.Hand;
            btn11.Click += (sender, e) => Shell.Instancia.Navegar(new Form_CorteCaja());
            AgregarEfecto3D(btn11);
            panelPrincipal.Controls.Add(btn11);

            // ----- Botón REEMBOLSO (ventas en efectivo) -----
            Button btnReembolso = new Button();
            btnReembolso.Text = "REEMBOLSO";
            btnReembolso.BackColor = Color.FromArgb(255, 100, 100);
            btnReembolso.ForeColor = Color.White;
            btnReembolso.Font = new Font("Arial", 12, FontStyle.Bold);
            btnReembolso.Size = new Size(300, 100);
            btnReembolso.Location = new Point(965, 390);
            btnReembolso.FlatStyle = FlatStyle.Flat;
            btnReembolso.FlatAppearance.BorderSize = 0;
            btnReembolso.Cursor = Cursors.Hand;
            btnReembolso.Click += (sender, e) => Shell.Instancia.Navegar(new Form_VerVentas());
            AgregarEfecto3D(btnReembolso);
            panelPrincipal.Controls.Add(btnReembolso);

            // ----- Botón CONTABILIDAD (fila nueva) -----
            Button btnContabilidad = new Button();
            btnContabilidad.Text = "CONTABILIDAD";
            btnContabilidad.BackColor = Color.FromArgb(230, 170, 60);
            btnContabilidad.ForeColor = Color.White;
            btnContabilidad.Font = new Font("Arial", 12, FontStyle.Bold);
            btnContabilidad.Size = new Size(300, 90);
            btnContabilidad.Location = new Point(20, 500);
            btnContabilidad.FlatStyle = FlatStyle.Flat;
            btnContabilidad.FlatAppearance.BorderSize = 0;
            btnContabilidad.Cursor = Cursors.Hand;
            btnContabilidad.Click += (sender, e) => Shell.Instancia.Navegar(new Form_Contabilidad());
            AgregarEfecto3D(btnContabilidad);
            panelPrincipal.Controls.Add(btnContabilidad);

            // Botón Secundario 1: Hacer Respaldo
            Button btnRespaldo = new Button();
            btnRespaldo.Text = "HACER RESPALDO";
            btnRespaldo.BackColor = Color.FromArgb(100, 200, 100);
            btnRespaldo.ForeColor = Color.White;
            btnRespaldo.Font = new Font("Arial", 13, FontStyle.Bold);
            btnRespaldo.Size = new Size(350, 65);
            btnRespaldo.Location = new Point(350, 615);
            btnRespaldo.FlatStyle = FlatStyle.Flat;
            btnRespaldo.FlatAppearance.BorderSize = 0;
            btnRespaldo.Cursor = Cursors.Hand;
            btnRespaldo.Click += (sender, e) => HacerRespaldo();
            AgregarEfecto3D(btnRespaldo);
            panelPrincipal.Controls.Add(btnRespaldo);

            // Botón Secundario 2: Cerrar Sesión
            Button btnCerrarSesion = new Button();
            btnCerrarSesion.Text = "CERRAR SESIÓN";
            btnCerrarSesion.BackColor = Color.FromArgb(255, 100, 100);
            btnCerrarSesion.ForeColor = Color.White;
            btnCerrarSesion.Font = new Font("Arial", 13, FontStyle.Bold);
            btnCerrarSesion.Size = new Size(350, 65);
            btnCerrarSesion.Location = new Point(720, 615);
            btnCerrarSesion.FlatStyle = FlatStyle.Flat;
            btnCerrarSesion.FlatAppearance.BorderSize = 0;
            btnCerrarSesion.Cursor = Cursors.Hand;
            btnCerrarSesion.Click += (sender, e) => CerrarSesion();
            AgregarEfecto3D(btnCerrarSesion);
            panelPrincipal.Controls.Add(btnCerrarSesion);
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

        private void HacerRespaldo()
        {
            try
            {
                string origen = BaseDatos.RutaArchivo;

                if (!File.Exists(origen))
                {
                    MessageBox.Show("Aún no existe la base de datos para respaldar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Carpeta "Respaldos" junto a la base de datos
                string carpetaRespaldo = Path.Combine(Path.GetDirectoryName(origen), "Respaldos");
                if (!Directory.Exists(carpetaRespaldo))
                {
                    Directory.CreateDirectory(carpetaRespaldo);
                }

                string fechaHora = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
                string destino = Path.Combine(carpetaRespaldo, $"puntoventa_backup_{fechaHora}.db");

                File.Copy(origen, destino, true);

                MessageBox.Show($"Respaldo realizado exitosamente en:\n{destino}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al hacer respaldo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CerrarSesion()
        {
            try
            {
                BaseDatos.EjecutarComando(
                    "INSERT INTO Bitacora (Usuario, Tipo, TipoUsuario) VALUES (@usuario, @tipo, @tipoUsuario);",
                    new Dictionary<string, object>
                    {
                        { "@usuario", nombreUsuario },
                        { "@tipo", "Cierre de Sesión" },
                        { "@tipoUsuario", "admin" }
                    });

                Shell.Instancia.Navegar(new Form_Login());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}