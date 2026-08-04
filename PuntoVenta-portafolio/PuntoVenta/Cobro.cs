using System;
using System.Drawing;
using System.Windows.Forms;

namespace PuntoVenta
{
    /// <summary>
    /// Diálogo reutilizable de COBRO EN EFECTIVO: pregunta con cuánto paga el cliente,
    /// calcula el cambio en vivo y lo devuelve. Se usa en Ventas, Abonos/Créditos, etc.
    /// </summary>
    public static class Cobro
    {
        /// <summary>
        /// Muestra el diálogo de cobro. Devuelve true si el usuario aceptó.
        /// <paramref name="total"/> = monto que el cliente debe pagar ahora.
        /// <paramref name="recibido"/> = efectivo entregado; <paramref name="cambio"/> = recibido - total.
        /// </summary>
        public static bool PedirEfectivo(IWin32Window owner, decimal total, string tituloVentana,
                                         out decimal recibido, out decimal cambio)
        {
            recibido = total;
            cambio = 0;

            Form f = new Form();
            f.Text = string.IsNullOrWhiteSpace(tituloVentana) ? "Cobro en efectivo" : tituloVentana;
            f.Size = new Size(460, 320);
            f.StartPosition = FormStartPosition.CenterParent;
            f.FormBorderStyle = FormBorderStyle.FixedDialog;
            f.MaximizeBox = false;
            f.MinimizeBox = false;
            f.BackColor = Color.FromArgb(30, 100, 200);
            f.ForeColor = Color.White;

            Label lblTotal = new Label();
            lblTotal.Text = $"TOTAL A PAGAR: ${total:F2}";
            lblTotal.Font = new Font("Arial", 14, FontStyle.Bold);
            lblTotal.Location = new Point(25, 22);
            lblTotal.AutoSize = true;
            f.Controls.Add(lblTotal);

            Label lblPide = new Label();
            lblPide.Text = "¿Con cuánto paga el cliente?";
            lblPide.Font = new Font("Arial", 11);
            lblPide.Location = new Point(25, 72);
            lblPide.AutoSize = true;
            f.Controls.Add(lblPide);

            TextBox txt = new TextBox();
            txt.BackColor = Color.FromArgb(70, 130, 220);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.Size = new Size(200, 40);
            txt.Location = new Point(25, 102);
            txt.Font = new Font("Arial", 16, FontStyle.Bold);
            txt.Text = total.ToString("0.##");

            Label lblCambio = new Label();
            lblCambio.Text = "CAMBIO: $0.00";
            lblCambio.Font = new Font("Arial", 16, FontStyle.Bold);
            lblCambio.ForeColor = Color.FromArgb(180, 255, 180);
            lblCambio.Location = new Point(25, 158);
            lblCambio.AutoSize = true;
            f.Controls.Add(lblCambio);

            Action recalc = () =>
            {
                if (decimal.TryParse(txt.Text, out decimal rec))
                {
                    decimal c = rec - total;
                    if (c < 0)
                    {
                        lblCambio.Text = $"FALTAN: ${(-c):F2}";
                        lblCambio.ForeColor = Color.FromArgb(255, 180, 180);
                    }
                    else
                    {
                        lblCambio.Text = $"CAMBIO: ${c:F2}";
                        lblCambio.ForeColor = Color.FromArgb(180, 255, 180);
                    }
                }
                else
                {
                    lblCambio.Text = "CAMBIO: $0.00";
                    lblCambio.ForeColor = Color.FromArgb(180, 255, 180);
                }
            };
            txt.KeyPress += (s, e) =>
            {
                if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            };
            txt.TextChanged += (s, e) => recalc();
            f.Controls.Add(txt);
            recalc();

            decimal recibidoLocal = total;
            bool aceptado = false;

            Button btnOK = new Button();
            btnOK.Text = "ACEPTAR";
            btnOK.BackColor = Color.FromArgb(80, 200, 120);
            btnOK.ForeColor = Color.White;
            btnOK.Size = new Size(160, 50);
            btnOK.Location = new Point(25, 215);
            btnOK.FlatStyle = FlatStyle.Flat;
            btnOK.FlatAppearance.BorderSize = 0;
            btnOK.Font = new Font("Arial", 12, FontStyle.Bold);
            btnOK.Click += (s, e) =>
            {
                if (decimal.TryParse(txt.Text, out decimal rec) && rec >= total)
                {
                    recibidoLocal = rec;
                    aceptado = true;
                    f.DialogResult = DialogResult.OK;
                    f.Close();
                }
                else
                {
                    MessageBox.Show($"El efectivo recibido debe ser al menos ${total:F2}.",
                        "Monto insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            f.Controls.Add(btnOK);

            Button btnCancel = new Button();
            btnCancel.Text = "CANCELAR";
            btnCancel.BackColor = Color.FromArgb(255, 100, 100);
            btnCancel.ForeColor = Color.White;
            btnCancel.Size = new Size(160, 50);
            btnCancel.Location = new Point(255, 215);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Font = new Font("Arial", 12, FontStyle.Bold);
            btnCancel.Click += (s, e) => { f.DialogResult = DialogResult.Cancel; f.Close(); };
            f.Controls.Add(btnCancel);

            f.AcceptButton = btnOK;
            f.CancelButton = btnCancel;
            txt.SelectAll();
            txt.Focus();

            DialogResult dr = (owner != null) ? f.ShowDialog(owner) : f.ShowDialog();
            recibido = recibidoLocal;
            cambio = recibidoLocal - total;
            if (cambio < 0) cambio = 0;
            return dr == DialogResult.OK && aceptado;
        }
    }
}
