using System;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Filtro global de teclado: la tecla Intro del TECLADO NUMÉRICO salta al
    /// siguiente campo (como Tab); el Intro principal conserva su función normal
    /// (activar botones, etc.). Si el campo al que salta es de opción múltiple
    /// (ComboBox), abre sus opciones automáticamente.
    /// Se registra una sola vez en Program.cs.
    /// </summary>
    public class NavegadorTeclado : IMessageFilter
    {
        private const int WM_KEYDOWN = 0x0100;
        private const int VK_RETURN = 0x0D;
        private const long FLAG_EXTENDIDA = 0x01000000; // bit 24 del lParam = tecla "extendida"

        public bool PreFilterMessage(ref Message m)
        {
            if (m.Msg != WM_KEYDOWN || (int)m.WParam != VK_RETURN)
                return false;

            // El Intro del teclado numérico es una tecla "extendida"; el principal no.
            bool esNumerico = (m.LParam.ToInt64() & FLAG_EXTENDIDA) != 0;
            if (!esNumerico)
                return false; // Intro principal → que siga con su función normal

            Form f = Form.ActiveForm;
            if (f == null)
                return false;

            // Bajar hasta el control con foco real (puede estar en una vista incrustada en el shell)
            Control actual = f;
            while (actual is ContainerControl cc && cc.ActiveControl != null)
                actual = cc.ActiveControl;

            // Si el control con foco es un BOTÓN, el Intro numérico lo ACTIVA (clic)
            if (actual is Button boton)
            {
                boton.PerformClick();
                return true;
            }

            // Avanzar al siguiente campo dentro del formulario que contiene ese control
            Form contenedor = actual.FindForm() ?? f;
            contenedor.SelectNextControl(actual, true, true, true, true);

            // Si el nuevo campo es de opción múltiple, mostrar sus opciones
            if (contenedor.ActiveControl is ComboBox combo)
            {
                combo.BeginInvoke((Action)(() => combo.DroppedDown = true));
            }

            return true; // consumir: el Intro numérico no hace nada más
        }
    }
}
