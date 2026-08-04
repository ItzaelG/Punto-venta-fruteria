using System;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Ventana ÚNICA de la aplicación. El contenido (login, menú, secciones) se
    /// intercambia dentro de un panel, sin abrir ventanas nuevas: así no se ve
    /// el "cambio de ventanas". Cada pantalla sigue siendo un Form, pero se
    /// incrusta como vista (TopLevel = false) en el panel de contenido.
    /// </summary>
    public class Shell : Form
    {
        public static Shell Instancia { get; private set; }

        private readonly Panel panelContenido;

        public Shell()
        {
            Instancia = this;

            this.Text = "MyBusiness POS";
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.StartPosition = FormStartPosition.CenterScreen;
            // Ventana redimensionable y maximizable: el contenido se reacomoda solo.
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            this.ClientSize = new Size(1280, 720);
            this.MinimumSize = new Size(1000, 640); // no más chica que esto (para que se vea bien)

            try { this.Icon = new Icon("papaya.ico"); } catch { }

            panelContenido = new Panel();
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.BackColor = Color.FromArgb(30, 100, 200);
            this.Controls.Add(panelContenido);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Al iniciar (ya con handle creado), mostrar el login
            CambiarVista(new Form_Login());
        }

        /// <summary>Muestra una vista dentro del panel, reemplazando la anterior.</summary>
        public void Navegar(Form vista)
        {
            // Diferir el cambio para no destruir la vista actual mientras corre su evento
            this.BeginInvoke((Action)(() => CambiarVista(vista)));
        }

        private void CambiarVista(Form vista)
        {
            Form anterior = panelContenido.Controls.Count > 0 ? panelContenido.Controls[0] as Form : null;

            vista.TopLevel = false;
            vista.FormBorderStyle = FormBorderStyle.None;
            vista.MinimumSize = new Size(0, 0);
            vista.MaximumSize = new Size(0, 0);
            vista.Dock = DockStyle.Fill;
            panelContenido.Controls.Add(vista);
            vista.Show();
            vista.BringToFront();

            // Hacer la vista RESPONSIVA: reacomoda sus controles al tamaño actual y
            // al redimensionar/maximizar. Se difiere para que el layout ya esté hecho.
            this.BeginInvoke((Action)(() => Responsive.Hacer(vista)));

            if (anterior != null)
            {
                panelContenido.Controls.Remove(anterior);
                anterior.Dispose();
            }
        }

        /// <summary>Vuelve al menú según el tipo de usuario logueado.</summary>
        public void VolverAlMenu()
        {
            if (Sesion.Tipo == "admin")
                Navegar(new Form_MenuAdmin(Sesion.Nombre));
            else
                Navegar(new Form_MenuUser(Sesion.Nombre));
        }
    }
}
