using System;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Atajos de teclado uniformes: F1..F8 enfocan los campos en orden (si es
    /// ComboBox, abre sus opciones), y F9 SIEMPRE ejecuta el botón principal
    /// de la operación (Guardar / Pagar / Procesar / Iniciar, etc.).
    /// </summary>
    public static class Atajos
    {
        public static void Configurar(Form form, Control[] campos, Button accion)
        {
            form.KeyPreview = true;
            form.KeyDown += (s, e) =>
            {
                // F9 = validar/ejecutar la operación
                if (e.KeyCode == Keys.F9)
                {
                    if (accion != null && accion.Enabled)
                    {
                        accion.PerformClick();
                        e.Handled = true;
                        e.SuppressKeyPress = true;
                    }
                    return;
                }

                // F1..F8 = enfocar el campo correspondiente (hasta donde lleguen)
                int idx = -1;
                switch (e.KeyCode)
                {
                    case Keys.F1: idx = 0; break;
                    case Keys.F2: idx = 1; break;
                    case Keys.F3: idx = 2; break;
                    case Keys.F4: idx = 3; break;
                    case Keys.F5: idx = 4; break;
                    case Keys.F6: idx = 5; break;
                    case Keys.F7: idx = 6; break;
                    case Keys.F8: idx = 7; break;
                }

                if (idx >= 0 && campos != null && idx < campos.Length && campos[idx] != null)
                {
                    Control destino = campos[idx];
                    destino.Focus();
                    if (destino is ComboBox combo)
                        combo.BeginInvoke((Action)(() => combo.DroppedDown = true));

                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            };
        }
    }
}
