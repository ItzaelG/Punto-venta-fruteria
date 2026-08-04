using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Botón "?" (arriba a la derecha) que muestra una ventana explicando la interfaz.
    /// </summary>
    public static class Ayuda
    {
        public static void AgregarBoton(Control contenedor, string titulo, string texto)
        {
            Button btn = new Button();
            btn.Name = "btnAyuda";
            btn.Text = "?";
            btn.Font = new Font("Arial", 14, FontStyle.Bold);
            btn.Size = new Size(40, 40);
            btn.Location = new Point(1215, 12);   // esquina superior derecha (ventana 1280x720)
            btn.BackColor = Color.FromArgb(255, 200, 100);
            btn.ForeColor = Color.FromArgb(30, 60, 120);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.TabStop = false;
            btn.Click += (s, e) => Mostrar(titulo, texto);
            contenedor.Controls.Add(btn);
            btn.BringToFront();
        }

        // Ventana pequeña con la explicación (desplazable si el texto es largo).
        private static void Mostrar(string titulo, string texto)
        {
            Form f = new Form();
            f.Text = titulo;
            f.Size = new Size(600, 520);
            f.StartPosition = FormStartPosition.CenterScreen;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.BackColor = Color.FromArgb(30, 100, 200);
            f.ForeColor = Color.White;

            Button cerrar = new Button();
            cerrar.Text = "CERRAR";
            cerrar.Dock = DockStyle.Bottom;
            cerrar.Height = 50;
            cerrar.BackColor = Color.FromArgb(50, 150, 255);
            cerrar.ForeColor = Color.White;
            cerrar.Font = new Font("Arial", 11, FontStyle.Bold);
            cerrar.FlatStyle = FlatStyle.Flat;
            cerrar.FlatAppearance.BorderSize = 0;
            cerrar.Cursor = Cursors.Hand;
            cerrar.Click += (s, e) => f.Close();

            TextBox caja = new TextBox();
            caja.Multiline = true;
            caja.ReadOnly = true;
            caja.ScrollBars = ScrollBars.Vertical;
            caja.BorderStyle = BorderStyle.None;
            caja.Dock = DockStyle.Fill;
            caja.BackColor = Color.FromArgb(30, 100, 200);
            caja.ForeColor = Color.White;
            caja.Font = new Font("Arial", 11);
            caja.Text = texto;
            caja.TabStop = false;

            f.Controls.Add(caja);
            f.Controls.Add(cerrar);
            f.ShowDialog();
        }
    }
}
