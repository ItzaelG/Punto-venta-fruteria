using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Fija todas las ventanas en un tamaño único de 1280x720 que NO se puede
    /// cambiar (ni agrandar ni achicar ni maximizar). Si algún contenido no cabe,
    /// el panel principal muestra barras de desplazamiento.
    /// </summary>
    public static class Pantalla
    {
        public static readonly Size Tamano = new Size(1280, 720);

        public static void Ajustar(Form form)
        {
            form.WindowState = FormWindowState.Normal;
            form.FormBorderStyle = FormBorderStyle.FixedSingle; // no se redimensiona arrastrando
            form.MaximizeBox = false;                           // no se puede maximizar
            form.MinimizeBox = true;
            form.StartPosition = FormStartPosition.CenterScreen;

            // Bloquear el tamaño exacto (mínimo = máximo = fijo)
            form.MinimumSize = Tamano;
            form.MaximumSize = Tamano;
            form.Size = Tamano;

            // Ajustes del panel principal: scroll si no cabe y logo del negocio de fondo
            foreach (Control c in form.Controls)
            {
                if (c is Panel p)
                {
                    if (p.Dock == DockStyle.Fill)
                        p.AutoScroll = true;

                    // Logo del negocio como marca de agua centrada (si se pudo cargar)
                    if (Recursos.Logo != null)
                    {
                        p.BackgroundImage = Recursos.Logo;
                        p.BackgroundImageLayout = ImageLayout.Center;
                    }
                }
            }
        }
    }
}
