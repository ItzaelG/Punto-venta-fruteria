using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Corte de caja COMPLETO: contabiliza TODOS los movimientos de dinero del periodo
    /// y explica de dónde sale cada cifra. Se divide en dos bloques:
    ///
    ///   A) VENTAS DEL PERIODO (lo que se vendió, por fecha de la venta)
    ///      Total vendido − Reembolsos = Neto vendido.  Desglose por forma de pago.
    ///
    ///   B) DINERO EN CAJA (lo que realmente entró, por fecha del movimiento)
    ///      Ventas en efectivo + Pagos de crédito recibidos + Cobro de cajas
    ///      − Reembolsos pagados = TOTAL EN CAJA.   Aparte: pagos a proveedores.
    ///
    /// La diferencia entre A y B es normal: el crédito no cobrado se vende pero no entra
    /// a la caja, y los pagos de créditos viejos entran a caja pero no son venta de hoy.
    /// </summary>
    public class Form_CorteCaja : Form
    {
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private DataGridView dgvProductos;

        // ---- Bloque A: ventas ----
        private Label lblTotalVendido, lblReembolsos, lblNeto, lblDesglose, lblPendiente;
        // ---- Bloque B: caja ----
        private Label lblCajaTitulo, lblCajaVentas, lblCajaPagos, lblCajaCajas, lblCajaReemb, lblCajaTotal, lblCajaAcum, lblProveedores;
        // ---- Extras ----
        private Label lblTickets;   // muestra tickets + cajas prestadas + desperdicio

        // Datos del corte actual (para imprimir).
        private DateTime pDesde, pHasta;
        private decimal pTotVendido, pPendiente, pEfectivo, pAbono, pCredito;
        private decimal pReembolsos;        // todo lo reembolsado (efectivo + crédito)
        private decimal pReembEfectivo;     // solo lo que salió en EFECTIVO de la caja
        private decimal pPagosRecibidos;    // abonos/créditos cobrados en el periodo
        private decimal pPagosAcum;         // abonos/créditos cobrados de TODOS los días (histórico)
        private decimal pCobroCajas;        // cobro de cajas prestadas (periodo)
        private decimal pCobroCajasAcum;    // cobro de cajas de todos los días (histórico)
        private decimal pPagosProveedor;    // dinero pagado a proveedores
        private decimal pDesperdicioKg;
        private int pTickets, pCajas;

        private readonly List<(string prod, decimal cant, decimal imp)> pProductos = new List<(string, decimal, decimal)>();
        private readonly List<(string prod, decimal kg)> pDesperdicios = new List<(string, decimal)>();
        // Lo devuelto POR PRODUCTO (de ReembolsoDetalle), para restarlo de lo vendido.
        private readonly List<(string prod, decimal kg, decimal imp)> pDevoluciones = new List<(string, decimal, decimal)>();
        private readonly List<(string folio, string fecha, decimal monto, bool efectivo)> pReembolsosLista =
            new List<(string, string, decimal, bool)>();
        private readonly PrintDocument printDocument = new PrintDocument();

        private decimal NetoVendido => pTotVendido - pReembolsos;
        private decimal TotalEnCaja => pEfectivo + pPagosRecibidos + pCobroCajas - pReembEfectivo;
        // Efectivo del período + TODO lo cobrado de créditos/abonos y cajas de todos los días
        // (como maneja el cliente el cajón: saca el efectivo a diario pero los créditos se acumulan).
        private decimal CajaAcumulada => pEfectivo + pPagosAcum + pCobroCajasAcum - pReembEfectivo;

        public Form_CorteCaja()
        {
            ConfigurarEstilos();
            Pantalla.Ajustar(this);
            printDocument.PrintPage += PrintDocument_PrintPage;
            dtpDesde.Value = DateTime.Today;
            dtpHasta.Value = DateTime.Today;
            ActualizarCorte();
        }

        private void ConfigurarEstilos()
        {
            this.BackColor = Color.FromArgb(30, 100, 200);
            this.ForeColor = Color.White;
            this.Text = "MyBusiness POS - Corte de Caja";
            this.Size = new Size(1300, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.Sizable;
            this.MaximizeBox = true;
            this.MinimizeBox = true;
            try { this.Icon = new Icon("papaya.ico"); } catch { }

            Panel panelPrincipal = new Panel();
            panelPrincipal.BackColor = Color.FromArgb(30, 100, 200);
            panelPrincipal.Dock = DockStyle.Fill;
            panelPrincipal.Padding = new Padding(30);
            this.Controls.Add(panelPrincipal);

            Label labelTitulo = new Label { Text = "CORTE DE CAJA", ForeColor = Color.White, Font = new Font("Arial", 26, FontStyle.Bold), AutoSize = true, Location = new Point(450, 12) };
            panelPrincipal.Controls.Add(labelTitulo);
            panelPrincipal.Controls.Add(new Label { BackColor = Color.White, Size = new Size(520, 4), Location = new Point(420, 54) });

            // ===== Filtros =====
            panelPrincipal.Controls.Add(new Label { Text = "Desde:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(30, 68) });
            dtpDesde = new DateTimePicker { Size = new Size(150, 28), Location = new Point(30, 90), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpDesde.ValueChanged += (s, e) => ActualizarCorte();
            panelPrincipal.Controls.Add(dtpDesde);

            panelPrincipal.Controls.Add(new Label { Text = "Hasta:", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(195, 68) });
            dtpHasta = new DateTimePicker { Size = new Size(150, 28), Location = new Point(195, 90), Font = new Font("Arial", 10), Format = DateTimePickerFormat.Short };
            dtpHasta.ValueChanged += (s, e) => ActualizarCorte();
            panelPrincipal.Controls.Add(dtpHasta);

            panelPrincipal.Controls.Add(CrearBotonPreset("SEMANA", 6, new Point(360, 88)));
            panelPrincipal.Controls.Add(CrearBotonPreset("QUINCENA", 14, new Point(470, 88)));
            panelPrincipal.Controls.Add(CrearBotonPreset("MES", 29, new Point(600, 88)));

            Button btnImprimir = new Button { Text = "IMPRIMIR CORTE", BackColor = Color.FromArgb(80, 200, 120), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(180, 38), Location = new Point(1055, 88), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnImprimir.FlatAppearance.BorderSize = 0;
            btnImprimir.Click += (s, e) => ImprimirCorte();
            AgregarEfecto3D(btnImprimir);
            panelPrincipal.Controls.Add(btnImprimir);

            // ===== Panel resumen (dos bloques) =====
            Panel panelResumen = new Panel { BackColor = Color.FromArgb(40, 115, 210), Size = new Size(1210, 200), Location = new Point(30, 132), BorderStyle = BorderStyle.FixedSingle };
            panelPrincipal.Controls.Add(panelResumen);

            // Separador vertical entre los dos bloques
            panelResumen.Controls.Add(new Label { BackColor = Color.FromArgb(90, 160, 240), Size = new Size(2, 160), Location = new Point(620, 9) });

            // ---------- BLOQUE A: VENTAS ----------
            panelResumen.Controls.Add(new Label { Text = "VENTAS DEL PERIODO", ForeColor = Color.FromArgb(190, 220, 255), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(16, 8) });

            lblTotalVendido = new Label { Text = "TOTAL VENDIDO: $0.00", ForeColor = Color.FromArgb(255, 210, 110), Font = new Font("Arial", 18, FontStyle.Bold), AutoSize = true, Location = new Point(16, 28) };
            panelResumen.Controls.Add(lblTotalVendido);

            lblReembolsos = new Label { Text = "− Reembolsos: $0.00", ForeColor = Color.FromArgb(255, 170, 170), Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(16, 62) };
            panelResumen.Controls.Add(lblReembolsos);

            lblNeto = new Label { Text = "= NETO VENDIDO: $0.00", ForeColor = Color.FromArgb(150, 255, 170), Font = new Font("Arial", 14, FontStyle.Bold), AutoSize = true, Location = new Point(16, 86) };
            panelResumen.Controls.Add(lblNeto);

            lblDesglose = new Label { Text = "Efectivo: $0.00    Crédito: $0.00    Abono: $0.00", ForeColor = Color.White, Font = new Font("Arial", 10), AutoSize = true, Location = new Point(16, 118) };
            panelResumen.Controls.Add(lblDesglose);

            lblPendiente = new Label { Text = "Por cobrar (crédito no pagado): $0.00", ForeColor = Color.FromArgb(255, 200, 150), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(16, 140) };
            panelResumen.Controls.Add(lblPendiente);

            lblTickets = new Label { Text = "Tickets: 0    Cajas prestadas: 0    Desperdicio: 0 kg", ForeColor = Color.FromArgb(180, 215, 255), Font = new Font("Arial", 9), AutoSize = true, Location = new Point(16, 160) };
            panelResumen.Controls.Add(lblTickets);

            // ---------- BLOQUE B: CAJA ----------
            lblCajaTitulo = new Label { Text = "DINERO QUE ENTRÓ A LA CAJA", ForeColor = Color.FromArgb(190, 220, 255), Font = new Font("Arial", 10, FontStyle.Bold), AutoSize = true, Location = new Point(640, 8) };
            panelResumen.Controls.Add(lblCajaTitulo);

            lblCajaVentas = new Label { Text = "Ventas en efectivo: $0.00", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(640, 28) };
            panelResumen.Controls.Add(lblCajaVentas);

            lblCajaPagos = new Label { Text = "+ Cobrado de créditos/abonos: $0.00", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(640, 50) };
            panelResumen.Controls.Add(lblCajaPagos);

            lblCajaCajas = new Label { Text = "+ Cobro de cajas prestadas: $0.00", ForeColor = Color.White, Font = new Font("Arial", 11), AutoSize = true, Location = new Point(640, 72) };
            panelResumen.Controls.Add(lblCajaCajas);

            lblCajaReemb = new Label { Text = "− Reembolsos pagados: $0.00", ForeColor = Color.FromArgb(255, 170, 170), Font = new Font("Arial", 11), AutoSize = true, Location = new Point(640, 94) };
            panelResumen.Controls.Add(lblCajaReemb);

            lblCajaTotal = new Label { Text = "= TOTAL EN CAJA (del período): $0.00", ForeColor = Color.FromArgb(150, 255, 170), Font = new Font("Arial", 13, FontStyle.Bold), AutoSize = true, Location = new Point(640, 116) };
            panelResumen.Controls.Add(lblCajaTotal);

            // Caja acumulada: efectivo del período + TODO lo cobrado de créditos/abonos de todos los días.
            lblCajaAcum = new Label { Text = "= CAJA ACUMULADA (con créditos de todos los días): $0.00", ForeColor = Color.FromArgb(255, 235, 130), Font = new Font("Arial", 13, FontStyle.Bold), AutoSize = true, Location = new Point(640, 144) };
            panelResumen.Controls.Add(lblCajaAcum);

            lblProveedores = new Label { Text = "Pagado a proveedores: $0.00 (sale de caja aparte)", ForeColor = Color.FromArgb(255, 200, 150), Font = new Font("Arial", 9), AutoSize = true, Location = new Point(640, 172) };
            panelResumen.Controls.Add(lblProveedores);

            // ===== Tabla de detalle =====
            panelPrincipal.Controls.Add(new Label { Text = "Detalle del periodo (productos vendidos, reembolsos y desperdicio):", ForeColor = Color.White, Font = new Font("Arial", 11, FontStyle.Bold), AutoSize = true, Location = new Point(30, 320) });

            dgvProductos = new DataGridView
            {
                Name = "dgvProductos",
                BackColor = Color.FromArgb(70, 130, 220),
                ForeColor = Color.White,
                Size = new Size(1210, 258),
                Location = new Point(30, 346),
                Font = new Font("Arial", 11),
                AllowUserToAddRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgvProductos.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 150, 255);
            dgvProductos.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProductos.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
            dgvProductos.DefaultCellStyle.BackColor = Color.FromArgb(60, 120, 200);
            dgvProductos.DefaultCellStyle.ForeColor = Color.White;
            dgvProductos.GridColor = Color.FromArgb(50, 110, 190);
            dgvProductos.RowTemplate.Height = 28;
            dgvProductos.Columns.Add("Concepto", "Concepto");
            dgvProductos.Columns.Add("Cantidad", "Cantidad (kg / pzs)");
            dgvProductos.Columns.Add("Importe", "Importe");
            dgvProductos.Columns.Add("Ventas", "N.º de movimientos");
            panelPrincipal.Controls.Add(dgvProductos);

            Button btnVolver = new Button { Text = "VOLVER AL MENÚ", BackColor = Color.FromArgb(255, 100, 100), ForeColor = Color.White, Font = new Font("Arial", 12, FontStyle.Bold), Size = new Size(230, 44), Location = new Point(520, 616), FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            btnVolver.FlatAppearance.BorderSize = 0;
            btnVolver.Click += (s, e) => Shell.Instancia.VolverAlMenu();
            AgregarEfecto3D(btnVolver);
            panelPrincipal.Controls.Add(btnVolver);

            Ayuda.AgregarBoton(panelPrincipal, "Ayuda - Corte de Caja",
                "CORTE DE CAJA - ¿De dónde sale cada número?\r\n\r\n" +
                "Se divide en DOS bloques porque son cosas distintas:\r\n\r\n" +
                "=== VENTAS DEL PERIODO (por fecha de la venta) ===\r\n" +
                "TOTAL VENDIDO: suma de todas las ventas del rango (efectivo + crédito + abono).\r\n" +
                "− REEMBOLSOS: mercancía devuelta en el rango.\r\n" +
                "= NETO VENDIDO: lo que realmente quedó vendido.\r\n" +
                "POR COBRAR: el crédito de esas ventas que aún no te pagan.\r\n\r\n" +
                "=== DINERO QUE ENTRÓ A LA CAJA (por fecha del movimiento) ===\r\n" +
                "Ventas en efectivo: las ventas cobradas de contado.\r\n" +
                "+ Pagos de crédito recibidos: abonos/créditos que te pagaron ESE día,\r\n" +
                "   aunque la venta sea de otro día.\r\n" +
                "+ Cobro de cajas prestadas: lo cobrado por cajas no devueltas.\r\n" +
                "− Reembolsos pagados: dinero devuelto al cliente en efectivo.\r\n" +
                "= TOTAL EN CAJA: esto es lo que debe haber físicamente.\r\n\r\n" +
                "PAGADO A PROVEEDORES: sale de la caja, pero no es una venta;\r\n" +
                "por eso se muestra aparte.\r\n\r\n" +
                "IMPORTANTE: el TOTAL VENDIDO casi nunca es igual al TOTAL EN CAJA.\r\n" +
                "El crédito se vende pero no entra a la caja hasta que lo pagan.\r\n" +
                "Para cuadrar el dinero físico, compara contra TOTAL EN CAJA.");
        }

        // Botón de preajuste: el periodo INICIA hoy (Desde = hoy, Hasta = hoy + días).
        private Button CrearBotonPreset(string texto, int dias, Point loc)
        {
            Button b = new Button { Text = texto, BackColor = Color.FromArgb(50, 150, 255), ForeColor = Color.White, Font = new Font("Arial", 10, FontStyle.Bold), Size = new Size(105, 32), Location = loc, FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) =>
            {
                dtpDesde.Value = DateTime.Today;
                dtpHasta.Value = DateTime.Today.AddDays(dias);
                ActualizarCorte();
            };
            return b;
        }

        private void ActualizarCorte()
        {
            if (dtpDesde == null || dtpHasta == null || dgvProductos == null) return;
            try
            {
                pDesde = dtpDesde.Value.Date;
                pHasta = dtpHasta.Value.Date;
                var pars = new Dictionary<string, object>
                {
                    { "@d1", pDesde.ToString("yyyy-MM-dd") },
                    { "@d2", pHasta.ToString("yyyy-MM-dd") }
                };

                // ===== A) VENTAS del periodo (por fecha de la venta) =====
                var res = BaseDatos.Consultar(
                    @"SELECT COUNT(*) AS N, IFNULL(SUM(Total),0) AS TV,
                             IFNULL(SUM(Pendiente),0) AS TPen, IFNULL(SUM(CajasPrestadas),0) AS CJ
                      FROM Ventas WHERE date(Fecha) BETWEEN @d1 AND @d2;", pars);

                pTickets = 0; pTotVendido = pPendiente = 0; pCajas = 0;
                if (res.Rows.Count > 0)
                {
                    DataRow r = res.Rows[0];
                    pTickets = Convert.ToInt32(r["N"]);
                    pTotVendido = Convert.ToDecimal(r["TV"]);
                    pPendiente = Convert.ToDecimal(r["TPen"]);
                    pCajas = Convert.ToInt32(r["CJ"]);
                }

                // Desglose por forma de pago.
                pEfectivo = pAbono = pCredito = 0;
                var formas = BaseDatos.Consultar(
                    @"SELECT FormaPago, IFNULL(SUM(Total),0) AS T FROM Ventas
                      WHERE date(Fecha) BETWEEN @d1 AND @d2 GROUP BY FormaPago;", pars);
                foreach (DataRow r in formas.Rows)
                {
                    string forma = (r["FormaPago"].ToString() ?? "").Trim().ToLowerInvariant();
                    decimal t = Convert.ToDecimal(r["T"]);
                    if (forma == "efectivo") pEfectivo = t;
                    else if (forma == "abono") pAbono = t;
                    else if (forma == "crédito" || forma == "credito") pCredito = t;
                }

                // ===== Reembolsos (por fecha del reembolso; separando los de efectivo) =====
                pReembolsos = 0; pReembEfectivo = 0;
                pReembolsosLista.Clear();
                var reem = BaseDatos.Consultar(
                    @"SELECT IFNULL(v.Folio,'(?)') AS Folio, date(r.Fecha) AS F, r.MontoReembolsado AS M,
                             IFNULL(v.FormaPago,'') AS FP
                      FROM Reembolsos r LEFT JOIN Ventas v ON v.Id = r.VentaId
                      WHERE date(r.Fecha) BETWEEN @d1 AND @d2
                      ORDER BY r.Id ASC;", pars);
                foreach (DataRow r in reem.Rows)
                {
                    decimal m = Convert.ToDecimal(r["M"]);
                    bool esEfectivo = (r["FP"].ToString() ?? "").Trim().Equals("Efectivo", StringComparison.OrdinalIgnoreCase);
                    pReembolsos += m;
                    if (esEfectivo) pReembEfectivo += m;   // solo esos salen en billetes
                    pReembolsosLista.Add((r["Folio"].ToString(), r["F"].ToString(), m, esEfectivo));
                }

                // ===== B) DINERO que entró a la caja (por fecha del movimiento) =====
                // Pagos de crédito/abono cobrados en el periodo (incluye el abono inicial).
                pPagosRecibidos = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Monto),0) FROM Pagos WHERE date(Fecha) BETWEEN @d1 AND @d2;", pars));

                // Lo cobrado de créditos/abonos de TODOS los días (histórico, hasta la fecha "Hasta").
                pPagosAcum = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                    "SELECT IFNULL(SUM(Monto),0) FROM Pagos WHERE date(Fecha) <= @d2;", pars));

                // Cobro de cajas prestadas que el cliente no devolvió.
                pCobroCajas = 0; pCobroCajasAcum = 0;
                try
                {
                    pCobroCajas = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                        "SELECT IFNULL(SUM(Total),0) FROM CobrosCaja WHERE date(Fecha) BETWEEN @d1 AND @d2;", pars));
                    pCobroCajasAcum = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                        "SELECT IFNULL(SUM(Total),0) FROM CobrosCaja WHERE date(Fecha) <= @d2;", pars));
                }
                catch { }

                // Dinero pagado a proveedores (sale de caja, no es venta).
                pPagosProveedor = 0;
                try
                {
                    pPagosProveedor = Convert.ToDecimal(BaseDatos.EjecutarEscalar(
                        "SELECT IFNULL(SUM(Monto),0) FROM PagosProveedor WHERE date(Fecha) BETWEEN @d1 AND @d2;", pars));
                }
                catch { }

                // ===== Etiquetas =====
                lblTotalVendido.Text = $"TOTAL VENDIDO: ${pTotVendido:F2}";
                lblReembolsos.Text = $"− Reembolsos: ${pReembolsos:F2}";
                lblNeto.Text = $"= NETO VENDIDO: ${NetoVendido:F2}";
                lblDesglose.Text = $"Efectivo: ${pEfectivo:F2}    Crédito: ${pCredito:F2}    Abono: ${pAbono:F2}";
                lblPendiente.Text = $"Por cobrar (crédito no pagado): ${pPendiente:F2}";

                lblCajaVentas.Text = $"Ventas en efectivo: ${pEfectivo:F2}";
                lblCajaPagos.Text = $"+ Cobrado de créditos/abonos (período): ${pPagosRecibidos:F2}";
                lblCajaCajas.Text = $"+ Cobro de cajas prestadas: ${pCobroCajas:F2}";
                lblCajaReemb.Text = $"− Reembolsos pagados: ${pReembEfectivo:F2}";
                lblCajaTotal.Text = $"= TOTAL EN CAJA (del período): ${TotalEnCaja:F2}";
                lblCajaAcum.Text = $"= CAJA ACUMULADA (con créditos de todos los días): ${CajaAcumulada:F2}";
                lblProveedores.Text = $"Pagado a proveedores: ${pPagosProveedor:F2} (sale de caja aparte)";

                // ===== Detalle: productos, reembolsos y desperdicio =====
                pProductos.Clear();
                dgvProductos.Rows.Clear();
                var prods = BaseDatos.Consultar(
                    @"SELECT d.Descripcion AS P, IFNULL(SUM(d.PesoNeto),0) AS KG,
                             IFNULL(SUM(d.Subtotal),0) AS IMP, COUNT(*) AS V
                      FROM VentaDetalle d
                      JOIN Ventas v ON v.Id = d.VentaId
                      WHERE date(v.Fecha) BETWEEN @d1 AND @d2
                      GROUP BY d.Descripcion
                      ORDER BY IMP DESC;", pars);

                decimal sumaVendido = 0;
                foreach (DataRow r in prods.Rows)
                {
                    string prod = r["P"].ToString();
                    decimal kg = Convert.ToDecimal(r["KG"]);
                    decimal imp = Convert.ToDecimal(r["IMP"]);
                    int veces = Convert.ToInt32(r["V"]);
                    sumaVendido += imp;
                    dgvProductos.Rows.Add(prod, $"{kg:0.##}", $"${imp:F2}", veces);
                    pProductos.Add((prod, kg, imp));
                }

                // ===== Devoluciones POR PRODUCTO (de ReembolsoDetalle) =====
                // Se restan de lo vendido para que la lista cuadre con el NETO VENDIDO.
                pDevoluciones.Clear();
                var devs = BaseDatos.Consultar(
                    @"SELECT rd.Descripcion AS P, IFNULL(SUM(rd.CantidadDevuelta),0) AS KG,
                             IFNULL(SUM(rd.Monto),0) AS IMP, COUNT(*) AS V
                      FROM ReembolsoDetalle rd
                      JOIN Reembolsos r ON r.Id = rd.ReembolsoId
                      WHERE date(r.Fecha) BETWEEN @d1 AND @d2
                      GROUP BY rd.Descripcion
                      ORDER BY IMP DESC;", pars);

                decimal sumaDevuelto = 0;
                foreach (DataRow r in devs.Rows)
                {
                    string prod = r["P"].ToString();
                    decimal kg = Convert.ToDecimal(r["KG"]);
                    decimal imp = Convert.ToDecimal(r["IMP"]);
                    int veces = Convert.ToInt32(r["V"]);
                    if (imp <= 0 && kg <= 0) continue;
                    sumaDevuelto += imp;
                    pDevoluciones.Add((prod, kg, imp));

                    int idx = dgvProductos.Rows.Add($"DEVUELTO · {prod}", $"-{kg:0.##}", $"-${imp:F2}", veces);
                    dgvProductos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(150, 60, 60);
                    dgvProductos.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(255, 200, 200);
                }

                // Renglón de cierre: vendido − devuelto = neto (debe coincidir con NETO VENDIDO).
                if (sumaDevuelto > 0)
                {
                    int idx = dgvProductos.Rows.Add("= NETO VENDIDO (productos − devoluciones)", "",
                        $"${(sumaVendido - sumaDevuelto):F2}", "");
                    dgvProductos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(40, 110, 70);
                    dgvProductos.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(180, 255, 190);
                    dgvProductos.Rows[idx].DefaultCellStyle.Font = new Font("Arial", 11, FontStyle.Bold);
                }

                // Desperdicio del periodo (bitácora con fecha).
                pDesperdicios.Clear();
                pDesperdicioKg = 0;
                var desp = BaseDatos.Consultar(
                    @"SELECT IFNULL(Descripcion,'(sin nombre)') AS P, IFNULL(SUM(Kg),0) AS KG, COUNT(*) AS V
                      FROM Desperdicios
                      WHERE date(Fecha) BETWEEN @d1 AND @d2
                      GROUP BY Descripcion ORDER BY KG DESC;", pars);
                foreach (DataRow r in desp.Rows)
                {
                    decimal kg = Convert.ToDecimal(r["KG"]);
                    if (kg <= 0) continue;
                    string prod = r["P"].ToString();
                    int veces = Convert.ToInt32(r["V"]);
                    pDesperdicioKg += kg;
                    pDesperdicios.Add((prod, kg));
                    int idx = dgvProductos.Rows.Add($"DESPERDICIO · {prod}", $"{kg:0.##}", "—", veces);
                    dgvProductos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(150, 90, 40);
                    dgvProductos.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(255, 210, 170);
                }

                // Cobro de cajas y pagos a proveedor, como renglones informativos.
                if (pCobroCajas > 0)
                {
                    int idx = dgvProductos.Rows.Add("COBRO DE CAJAS PRESTADAS", "", $"${pCobroCajas:F2}", 1);
                    dgvProductos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(50, 120, 80);
                    dgvProductos.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(200, 255, 200);
                }
                if (pPagosProveedor > 0)
                {
                    int idx = dgvProductos.Rows.Add("PAGO A PROVEEDORES", "", $"-${pPagosProveedor:F2}", 1);
                    dgvProductos.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(120, 90, 40);
                    dgvProductos.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(255, 220, 180);
                }

                lblTickets.Text = $"Tickets: {pTickets}    Cajas prestadas: {pCajas}    Desperdicio: {pDesperdicioKg:0.##} kg";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar el corte: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ImprimirCorte()
        {
            if (pTickets == 0 && pPagosRecibidos == 0 && pCobroCajas == 0)
            {
                MessageBox.Show("No hay movimientos en el periodo seleccionado.", "Corte de caja", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            DialogResult r = MessageBox.Show("¿Desea imprimir el corte?\n\nSí = imprimir   •   No = guardar como PDF",
                "Imprimir corte", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            try
            {
                string avisoTk = Impresion.EmitirTicket(printDocument, r == DialogResult.Yes, Impresion.CarpetaTickets(), "corteCaja");
                if (avisoTk != null)
                    MessageBox.Show(avisoTk, "Corte", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al imprimir: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fTitulo = new Font("Courier New", 13, FontStyle.Bold);
            Font fNormal = new Font("Courier New", 10, FontStyle.Bold);
            Font fChica = new Font("Courier New", 8, FontStyle.Bold);
            Brush negro = Brushes.Black;
            float x = 10, y = 12;

            e.Graphics.ScaleTransform(0.85f, 0.85f);
            string sep = new string('=', 34);
            string sepFino = new string('-', 34);

            void Linea(string t, Font f) { e.Graphics.DrawString(t, f, negro, x, y); y += f.Height + 4; }

            Linea("CORTE DE CAJA", fTitulo);
            Linea(sep, fChica);
            Linea($"Del: {pDesde:dd/MM/yyyy}", fNormal);
            Linea($"Al : {pHasta:dd/MM/yyyy}", fNormal);
            Linea($"Impreso: {DateTime.Now:dd/MM/yyyy HH:mm}", fChica);

            // ===== BLOQUE A: VENTAS =====
            Linea(sep, fChica);
            Linea("VENTAS DEL PERIODO", fNormal);
            Linea(sepFino, fChica);
            Linea($"TOTAL VENDIDO: ${pTotVendido:F2}", fTitulo);
            Linea($"- Reembolsos:  ${pReembolsos:F2}", fNormal);
            Linea($"= NETO VENDIDO:${NetoVendido:F2}", fTitulo);
            Linea(sepFino, fChica);
            Linea($"Efectivo: ${pEfectivo:F2}", fNormal);
            Linea($"Credito:  ${pCredito:F2}", fNormal);
            Linea($"Abono:    ${pAbono:F2}", fNormal);
            Linea($"Por cobrar:${pPendiente:F2}", fNormal);

            // ===== BLOQUE B: CAJA =====
            Linea(sep, fChica);
            Linea("DINERO EN CAJA", fNormal);
            Linea(sepFino, fChica);
            Linea($"Ventas efectivo:  ${pEfectivo:F2}", fNormal);
            Linea($"+ Cobrado cred/ab:${pPagosRecibidos:F2}", fNormal);
            Linea($"+ Cobro de cajas: ${pCobroCajas:F2}", fNormal);
            Linea($"- Reembolsos:     ${pReembEfectivo:F2}", fNormal);
            Linea(sep, fChica);
            Linea($"TOTAL EN CAJA (periodo): ${TotalEnCaja:F2}", fNormal);
            Linea($"CAJA ACUMULADA: ${CajaAcumulada:F2}", fTitulo);
            Linea("(efectivo del periodo + creditos", fChica);
            Linea(" cobrados de todos los dias)", fChica);
            Linea(sep, fChica);
            if (pPagosProveedor > 0)
            {
                Linea($"Pagado a proveedor: ${pPagosProveedor:F2}", fNormal);
                Linea("(sale de caja, no es venta)", fChica);
                Linea(sepFino, fChica);
            }

            Linea($"Tickets: {pTickets}", fNormal);
            Linea($"Cajas prestadas: {pCajas}", fNormal);
            Linea($"Desperdicio: {pDesperdicioKg:0.##} kg", fNormal);

            // ===== DETALLE =====
            Linea(sep, fChica);
            Linea("PRODUCTOS VENDIDOS", fNormal);
            Linea(sepFino, fChica);
            decimal impVendido = 0;
            foreach (var p in pProductos)
            {
                impVendido += p.imp;
                Linea(p.prod, fChica);
                Linea($"  {p.cant:0.##}  =  ${p.imp:F2}", fChica);
            }

            if (pDevoluciones.Count > 0)
            {
                decimal impDevuelto = 0;
                Linea(sepFino, fChica);
                Linea("DEVUELTO (se resta)", fNormal);
                foreach (var d in pDevoluciones)
                {
                    impDevuelto += d.imp;
                    Linea($"{d.prod}", fChica);
                    Linea($"  -{d.kg:0.##}  =  -${d.imp:F2}", fChica);
                }
                Linea(sepFino, fChica);
                Linea($"NETO PRODUCTOS: ${(impVendido - impDevuelto):F2}", fNormal);
            }

            if (pReembolsosLista.Count > 0)
            {
                Linea(sep, fChica);
                Linea("REEMBOLSOS DEL PERIODO", fNormal);
                Linea(sepFino, fChica);
                foreach (var rb in pReembolsosLista)
                    Linea($"{rb.folio} {rb.fecha} -${rb.monto:F2}", fChica);
                Linea($"TOTAL: -${pReembolsos:F2}", fNormal);
            }

            if (pDesperdicios.Count > 0)
            {
                Linea(sep, fChica);
                Linea("DESPERDICIO (MERMA)", fNormal);
                Linea(sepFino, fChica);
                foreach (var d in pDesperdicios)
                    Linea($"{d.prod}: {d.kg:0.##} kg", fChica);
                Linea($"TOTAL MERMA: {pDesperdicioKg:0.##} kg", fNormal);
            }

            Linea(sep, fChica);
            Linea("El TOTAL VENDIDO incluye el credito", fChica);
            Linea("que aun no te pagan. Para cuadrar el", fChica);
            Linea("dinero fisico usa TOTAL EN CAJA.", fChica);

            e.HasMorePages = false;
        }

        private void AgregarEfecto3D(Button btn)
        {
            Color colorOriginal = btn.BackColor;
            Color colorClaro = ControlPaint.Light(colorOriginal, 0.3f);
            Color colorOscuro = ControlPaint.Dark(colorOriginal, 0.3f);
            btn.MouseEnter += (s, e) => { btn.BackColor = colorClaro; btn.Location = new Point(btn.Location.X - 3, btn.Location.Y - 3); btn.Size = new Size(btn.Width + 6, btn.Height + 6); };
            btn.MouseLeave += (s, e) => { btn.BackColor = colorOriginal; btn.Location = new Point(btn.Location.X + 3, btn.Location.Y + 3); btn.Size = new Size(btn.Width - 6, btn.Height - 6); };
            btn.MouseDown += (s, e) => { btn.BackColor = colorOscuro; };
            btn.MouseUp += (s, e) => { btn.BackColor = colorClaro; };
        }
    }
}
