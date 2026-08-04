using System;
using System.Windows.Forms;
using System.Drawing;

namespace PuntoVenta
{
    public class FormBase : Form
    {
        public FormBase()
        {
            // Estilos comunes a todos los formularios
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.ForeColor = Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            try
            {
                this.Icon = new Icon("icono.ico");
            }
            catch { }
        }

        // Método helper para crear paneles estándares
        protected Panel CrearPanelPrincipal()
        {
            Panel panel = new Panel();
            panel.BackColor = Color.FromArgb(30, 30, 30);
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(30);
            return panel;
        }

        // Método helper para crear títulos
        protected Label CrearTitulo(string texto, int tamaño = 28)
        {
            Label label = new Label();
            label.Text = texto;
            label.ForeColor = Color.FromArgb(220, 20, 60);
            label.Font = new Font("Arial", tamaño, FontStyle.Bold);
            label.AutoSize = true;
            return label;
        }

        // Método helper para crear líneas decorativas
        protected Label CrearLineaDecoración(int ancho = 300)
        {
            Label label = new Label();
            label.BackColor = Color.FromArgb(220, 20, 60);
            label.Size = new Size(ancho, 3);
            return label;
        }

        // Método helper para crear botones azules (aceptar/continuar)
        protected Button CrearBotoAzul(string texto, int ancho = 150, int alto = 45)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.BackColor = Color.FromArgb(30, 144, 255);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Arial", 11, FontStyle.Bold);
            btn.Size = new Size(ancho, alto);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // Método helper para crear botones rojos (cancelar/eliminar)
        protected Button CrearBotoRojo(string texto, int ancho = 150, int alto = 45)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.BackColor = Color.FromArgb(220, 20, 60);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Arial", 11, FontStyle.Bold);
            btn.Size = new Size(ancho, alto);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // Método helper para crear botones grises (neutros)
        protected Button CrearBotoGris(string texto, int ancho = 150, int alto = 45)
        {
            Button btn = new Button();
            btn.Text = texto;
            btn.BackColor = Color.FromArgb(100, 100, 100);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Arial", 11, FontStyle.Bold);
            btn.Size = new Size(ancho, alto);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            return btn;
        }

        // Método helper para crear TextBox estándar
        protected TextBox CrearTextBox(int ancho = 350, int alto = 35)
        {
            TextBox txt = new TextBox();
            txt.BackColor = Color.FromArgb(50, 50, 50);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Size = new Size(ancho, alto);
            txt.Font = new Font("Arial", 11);
            txt.Padding = new Padding(5);
            return txt;
        }

        // Método helper para crear Labels estándar
        protected Label CrearLabel(string texto, int tamaño = 11)
        {
            Label label = new Label();
            label.Text = texto;
            label.ForeColor = Color.White;
            label.Font = new Font("Arial", tamaño);
            label.AutoSize = true;
            return label;
        }
    }
}