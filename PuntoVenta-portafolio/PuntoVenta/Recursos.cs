using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;

namespace PuntoVenta
{
    /// <summary>
    /// Carga el logo incrustado en el .exe y lo entrega escalado como marca de agua.
    /// </summary>
    public static class Recursos
    {
        // Lado máximo (px) del logo por defecto como marca de agua centrada.
        private const int LadoMaxLogo = 950;

        private static Image _original;
        private static Image _logo;
        private static bool _intentado;

        /// <summary>
        /// Imagen original del logo (o null), cargada una sola vez.
        /// PRIORIDAD: si existe un archivo "logo.png" junto al .exe, se usa ESE (logo del
        /// cliente); si no, se usa el logo embebido por defecto. Así cada cliente puede
        /// tener su propio logo sin recompilar.
        /// </summary>
        private static Image Original()
        {
            if (!_intentado)
            {
                _intentado = true;
                // 1) Archivo externo junto al exe (logo personalizado del cliente)
                try
                {
                    string ruta = System.IO.Path.Combine(AppContext.BaseDirectory, "logo.png");
                    if (System.IO.File.Exists(ruta))
                    {
                        using var tmp = Image.FromFile(ruta);
                        _original = new Bitmap(tmp);
                    }
                }
                catch { _original = null; }

                // 2) Si no hay archivo externo, usar el logo embebido por defecto
                if (_original == null)
                {
                    try
                    {
                        var asm = Assembly.GetExecutingAssembly();
                        string nombre = asm.GetManifestResourceNames()
                                           .FirstOrDefault(n => n.EndsWith("logo.png", StringComparison.OrdinalIgnoreCase));
                        if (nombre != null)
                        {
                            using var stream = asm.GetManifestResourceStream(nombre);
                            if (stream != null)
                            {
                                using var tmp = Image.FromStream(stream);
                                _original = new Bitmap(tmp); // copia independiente del stream
                            }
                        }
                    }
                    catch { _original = null; }
                }
            }
            return _original;
        }

        /// <summary>Marca de agua por defecto (tamaño LadoMaxLogo), cacheada.</summary>
        public static Image Logo
        {
            get
            {
                if (_logo == null) _logo = Obtener(LadoMaxLogo);
                return _logo;
            }
        }

        /// <summary>Logo escalado para que su lado mayor no pase de <paramref name="ladoMax"/> (o null).</summary>
        public static Image Obtener(int ladoMax)
        {
            var orig = Original();
            return orig == null ? null : Escalar(orig, ladoMax);
        }

        private static Image _logoTicket;
        private static bool _intentadoTicket;

        /// <summary>Logo del negocio para el encabezado de los tickets (recreado en código).</summary>
        public static Image LogoTicket
        {
            get
            {
                if (!_intentadoTicket)
                {
                    _intentadoTicket = true;
                    _logoTicket = GenerarLogo();   // logo "RCUENCA'S" dibujado con fuentes del sistema
                }
                return _logoTicket;
            }
        }

        private static Image _papaya;
        private static bool _intentadoPapaya;

        private static Image _logoExterno;
        private static bool _intentadoLogoExterno;

        /// <summary>
        /// Logo PERSONALIZADO por cliente: si existe un archivo "logo.png" junto al .exe,
        /// se usa ESE como encabezado del ticket (imagen completa, sin texto encima).
        /// Si no existe, se usa el logo por defecto (papaya + "RCUENCA'S / PAPAYA MARADOL").
        /// </summary>
        public static Image LogoExterno
        {
            get
            {
                if (!_intentadoLogoExterno)
                {
                    _intentadoLogoExterno = true;
                    try
                    {
                        string ruta = System.IO.Path.Combine(AppContext.BaseDirectory, "logo.png");
                        if (System.IO.File.Exists(ruta))
                        {
                            using var tmp = Image.FromFile(ruta);
                            _logoExterno = new Bitmap(tmp);
                        }
                    }
                    catch { _logoExterno = null; }
                }
                return _logoExterno;
            }
        }

        /// <summary>Imagen de papaya (embebida) para el encabezado de los tickets.</summary>
        public static Image LogoPapaya
        {
            get
            {
                if (!_intentadoPapaya)
                {
                    _intentadoPapaya = true;
                    try
                    {
                        var asm = Assembly.GetExecutingAssembly();
                        string nombre = asm.GetManifestResourceNames()
                                           .FirstOrDefault(n => n.EndsWith("papaya.png", StringComparison.OrdinalIgnoreCase));
                        if (nombre != null)
                        {
                            using var stream = asm.GetManifestResourceStream(nombre);
                            if (stream != null) { using var tmp = Image.FromStream(stream); _papaya = new Bitmap(tmp); }
                        }
                    }
                    catch { _papaya = null; }
                }
                return _papaya;
            }
        }

        /// <summary>
        /// Dibuja el ENCABEZADO del ticket: la papaya centrada respecto a la línea de 32
        /// caracteres (dejando 4 libres a cada lado, y corrida 4 más a la izquierda) con el
        /// texto "RCUENCA'S / PAPAYA MARADOL" encimado sobre su parte superior.
        /// Devuelve la coordenada Y justo debajo del encabezado.
        /// </summary>
        public static float DibujarEncabezadoTicket(Graphics g, float x, float y, float anchoLinea)
        {
            // Si hay un logo personalizado (logo.png junto al exe), se dibuja ESE completo,
            // centrado y ocupando casi todo el ancho, sin texto encima.
            var ext = LogoExterno;
            if (ext != null)
            {
                float logoW = anchoLinea * 0.90f;                 // deja un pequeño margen
                float logoH = logoW * ext.Height / ext.Width;
                float logoX = x + (anchoLinea - logoW) / 2f;      // centrado
                float logoY = y + 4;
                g.DrawImage(ext, logoX, logoY, logoW, logoH);
                return logoY + logoH + 6;
            }

            var pap = LogoPapaya;
            var ff = FamiliaSerif();
            var negro = Brushes.Black;

            float charW = anchoLinea / 32f;
            float centro = x + anchoLinea / 2f;
            float papW = charW * 24f;                 // 24 de 32 caracteres
            float papH = (pap != null) ? papW * pap.Height / pap.Width : papW;
            float corr = charW * 4f;                  // corrida 4 a la izquierda
            float papX = centro - papW / 2f - corr;
            float papY = y + 6;

            if (pap != null) g.DrawImage(pap, papX, papY, papW, papH);

            // Texto autoajustado: "RCUENCA'S" ~ ancho de la línea; "PAPAYA MARADOL" un poco menos.
            using var fBig = FuenteParaAncho(g, ff, "RCUENCA'S", anchoLinea * 1.00f);
            using var fSub = FuenteParaAncho(g, ff, "PAPAYA MARADOL", anchoLinea * 0.92f);
            var fmt = new System.Drawing.StringFormat { Alignment = System.Drawing.StringAlignment.Center };

            g.DrawString("RCUENCA'S", fBig, negro, centro, papY + papH * 0.30f, fmt);
            g.DrawString("PAPAYA MARADOL", fSub, negro, centro, papY + papH * 0.58f, fmt);

            return papY + papH + 6;
        }

        // Devuelve una fuente (en píxeles) cuyo texto mide aproximadamente 'anchoObjetivo'.
        private static Font FuenteParaAncho(Graphics g, FontFamily ff, string texto, float anchoObjetivo)
        {
            using var probe = new Font(ff, 100f, FontStyle.Bold, GraphicsUnit.Pixel);
            float w = g.MeasureString(texto, probe).Width;
            if (w <= 0) w = 1;
            float size = 100f * anchoObjetivo / w;
            if (size < 6) size = 6;
            return new Font(ff, size, FontStyle.Bold, GraphicsUnit.Pixel);
        }

        // Elige la mejor fuente serif gruesa disponible (para imitar el logo).
        private static FontFamily FamiliaSerif()
        {
            string[] pref = { "Rockwell", "Rockwell Extra Bold", "Georgia", "Cambria", "Book Antiqua", "Times New Roman" };
            foreach (var p in pref)
                if (FontFamily.Families.Any(f => string.Equals(f.Name, p, StringComparison.OrdinalIgnoreCase)))
                    return new FontFamily(p);
            return FontFamily.GenericSerif;
        }

        // Dibuja el logo: "RC" + "UENCA'" + "S" (RC y S grandes, UENCA' chico), con
        // "PAPAYA MARADOL" abajo, todo en mayúsculas y negro.
        private static Image GenerarLogo()
        {
            try
            {
                var ff = FamiliaSerif();
                const FontStyle st = FontStyle.Bold;

                Font fBig = new Font(ff, 92f, st, GraphicsUnit.Pixel);      // RC y S
                Font fSmall = new Font(ff, 56f, st, GraphicsUnit.Pixel);   // UENCA'
                Font fSub = new Font(ff, 34f, st, GraphicsUnit.Pixel);     // PAPAYA MARADOL

                var fmt = (StringFormat)StringFormat.GenericTypographic.Clone();
                fmt.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;

                float wRC, wUE, wS, wSub;
                using (var tmp = new Bitmap(1, 1))
                using (var g0 = Graphics.FromImage(tmp))
                {
                    wRC = g0.MeasureString("RC", fBig, PointF.Empty, fmt).Width;
                    wUE = g0.MeasureString("UENCA'", fSmall, PointF.Empty, fmt).Width;
                    wS = g0.MeasureString("S", fBig, PointF.Empty, fmt).Width;
                    wSub = g0.MeasureString("PAPAYA MARADOL", fSub, PointF.Empty, fmt).Width;
                }

                float emB = ff.GetEmHeight(st);
                float ascBig = fBig.Size * ff.GetCellAscent(st) / emB;
                float descBig = fBig.Size * ff.GetCellDescent(st) / emB;
                float ascSmall = fSmall.Size * ff.GetCellAscent(st) / emB;

                int margin = 30;
                float line1W = wRC + wUE + wS;
                int width = (int)Math.Ceiling(Math.Max(line1W, wSub)) + margin * 2;

                float baseline1 = margin + ascBig;
                float bottom1 = baseline1 + descBig;
                float ySub = bottom1 + 12;
                int height = (int)Math.Ceiling(ySub + fSub.GetHeight()) + margin;

                var bmp = new Bitmap(width, height);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.Transparent);

                    // Línea 1 centrada, baselines alineadas.
                    float x = (width - line1W) / 2f;
                    g.DrawString("RC", fBig, Brushes.Black, x, baseline1 - ascBig, fmt);
                    x += wRC;
                    g.DrawString("UENCA'", fSmall, Brushes.Black, x, baseline1 - ascSmall, fmt);
                    x += wUE;
                    g.DrawString("S", fBig, Brushes.Black, x, baseline1 - ascBig, fmt);

                    // Subtítulo centrado.
                    g.DrawString("PAPAYA MARADOL", fSub, Brushes.Black, (width - wSub) / 2f, ySub, fmt);
                }

                fBig.Dispose(); fSmall.Dispose(); fSub.Dispose();
                return bmp;
            }
            catch { return null; }
        }

        /// <summary>Reduce la imagen para que su lado mayor no pase de <paramref name="ladoMax"/>, conservando proporción.</summary>
        private static Image Escalar(Image original, int ladoMax)
        {
            double factor = Math.Min((double)ladoMax / original.Width, (double)ladoMax / original.Height);
            if (factor >= 1)
                return new Bitmap(original); // ya es pequeño: se copia tal cual

            int ancho = Math.Max(1, (int)(original.Width * factor));
            int alto = Math.Max(1, (int)(original.Height * factor));

            var bmp = new Bitmap(ancho, alto);
            using (var g = Graphics.FromImage(bmp))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(original, 0, 0, ancho, alto);
            }
            return bmp;
        }
    }
}
