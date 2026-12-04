using System.Globalization;

namespace ZonaFitOrianna
{
    public partial class Form1 : Form
    {
        private const decimal PrecioBasico = 1200m;
        private const decimal PrecioEstandar = 1800m;
        private const decimal PrecioPremium = 2500m;
        private const decimal PrecioEntrenador = 1000m;
        private const decimal PrecioCasillero = 300m;
        private const decimal PrecioSpinning = 500m;

        public Form1()
        {
            InitializeComponent();
            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void PlanSeleccionado(object? sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        private void btnCalcular_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MostrarError("Ingrese el nombre completo.", txtNombre);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MostrarError("Ingrese el teléfono.", txtTelefono);
                return;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Seleccione un plan.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Seleccione una forma de pago.", "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subtotal = rbBasico.Checked ? PrecioBasico : rbEstandar.Checked ? PrecioEstandar : PrecioPremium;

            if (chkEntrenador.Checked) subtotal += PrecioEntrenador;
            if (chkCasillero.Checked) subtotal += PrecioCasillero;
            if (chkSpinning.Checked) subtotal += PrecioSpinning;

            decimal descuento = rbEfectivo.Checked ? subtotal * 0.05m : 0m;
            decimal recargo = rbTarjeta.Checked ? subtotal * 0.03m : 0m;
            decimal total = subtotal - descuento + recargo;

            lblSubtotal.Text = $"Subtotal:    {Moneda(subtotal)}";
            lblDescuento.Text = $"Descuento:   {Moneda(descuento)}";
            lblRecargo.Text = $"Recargo:     {Moneda(recargo)}";
            lblTotal.Text = $"TOTAL A PAGAR: {Moneda(total)}";
            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object? sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudEdad.Value = nudEdad.Minimum;
            rbBasico.Checked = false;
            rbEstandar.Checked = false;
            rbPremium.Checked = false;
            rbEfectivo.Checked = false;
            rbTarjeta.Checked = false;
            rbTransferencia.Checked = false;
            chkEntrenador.Checked = false;
            chkCasillero.Checked = false;
            chkSpinning.Checked = false;
            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
            txtNombre.Focus();
        }

        private void btnSalir_Click(object? sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea salir?",
                "Salir",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }

        private static string Moneda(decimal importe)
        {
            return $"RD$ {importe.ToString("#,##0.00", CultureInfo.InvariantCulture)}";
        }

        private static void MostrarError(string mensaje, Control control)
        {
            MessageBox.Show(mensaje, "Datos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }
    }
}
