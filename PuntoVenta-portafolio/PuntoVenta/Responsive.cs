using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Hace RESPONSIVA una vista: reacomoda y redimensiona TODOS sus controles de
    /// forma proporcional cuando la ventana cambia de tamaño (o se maximiza), tomando
    /// como base el diseño de 1280x720. Así ninguna pantalla queda "apretada" arriba a
    /// la izquierda al agrandar la app; todo se distribuye para llenar el espacio.
    ///
    /// Se aplica en un solo lugar (Shell.CambiarVista) para cubrir todas las interfaces.
    /// </summary>
    public static class Responsive
    {
        // Tamaño de diseño con el que se posicionaron los controles en cada formulario.
        private static readonly SizeF Base = new SizeF(1280f, 720f);

        private struct Original
        {
            public Rectangle Bounds;
            public float FontSize;
            public bool Escalable; // false si el control está "docked" (lo maneja el layout)
        }

        public static void Hacer(Form vista)
        {
            if (vista == null) return;

            var mapa = new Dictionary<Control, Original>();
            Capturar(vista, mapa);

            // Reaplica cada vez que la vista cambia de tamaño (la vista tiene Dock=Fill
            // dentro del Shell, así que crece/encoge junto con la ventana).
            vista.SizeChanged += (s, e) => Aplicar(vista, mapa);
            Aplicar(vista, mapa);
        }

        private static void Capturar(Control padre, Dictionary<Control, Original> mapa)
        {
            foreach (Control c in padre.Controls)
            {
                mapa[c] = new Original
                {
                    Bounds = c.Bounds,
                    FontSize = c.Font != null ? c.Font.Size : 9f,
                    Escalable = c.Dock == DockStyle.None
                };
                Capturar(c, mapa);
            }
        }

        private static void Aplicar(Form vista, Dictionary<Control, Original> mapa)
        {
            float sx = vista.ClientSize.Width / Base.Width;
            float sy = vista.ClientSize.Height / Base.Height;
            if (sx <= 0 || sy <= 0) return;
            float sFuente = Math.Min(sx, sy); // la fuente sigue el factor menor (evita textos cortados)

            vista.SuspendLayout();
            foreach (var kv in mapa)
            {
                Control c = kv.Key;
                Original o = kv.Value;

                // Fuente proporcional (algunas familias no aceptan cualquier tamaño: se protege)
                if (c.Font != null)
                {
                    float nuevo = Math.Max(1f, o.FontSize * sFuente);
                    if (Math.Abs(nuevo - c.Font.Size) > 0.1f)
                    {
                        try { c.Font = new Font(c.Font.FontFamily, nuevo, c.Font.Style); } catch { }
                    }
                }

                // Posición y tamaño proporcionales (los controles "docked" los maneja el layout)
                if (o.Escalable)
                {
                    int x = (int)Math.Round(o.Bounds.X * sx);
                    int y = (int)Math.Round(o.Bounds.Y * sy);
                    int w = (int)Math.Round(o.Bounds.Width * sx);
                    int h = (int)Math.Round(o.Bounds.Height * sy);
                    c.Bounds = new Rectangle(x, y, w, h); // en AutoSize, W/H se ignoran (correcto)
                }
            }
            vista.ResumeLayout();
        }
    }
}
