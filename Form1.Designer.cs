namespace ZonaFitOrianna
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlEncabezado;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private GroupBox grpCliente;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblTelefono;
        private TextBox txtTelefono;
        private Label lblEdad;
        private NumericUpDown nudEdad;
        private GroupBox grpPlan;
        private RadioButton rbBasico;
        private RadioButton rbEstandar;
        private RadioButton rbPremium;
        private GroupBox grpServicios;
        private CheckBox chkEntrenador;
        private CheckBox chkCasillero;
        private CheckBox chkSpinning;
        private GroupBox grpPago;
        private RadioButton rbEfectivo;
        private RadioButton rbTarjeta;
        private RadioButton rbTransferencia;
        private Panel pnlResumen;
        private Label lblSubtotal;
        private Label lblDescuento;
        private Label lblRecargo;
        private Label lblTotal;
        private Panel pnlBotones;
        private Button btnCalcular;
        private Button btnLimpiar;
        private Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlEncabezado = new Panel();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            grpCliente = new GroupBox();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblTelefono = new Label();
            txtTelefono = new TextBox();
            lblEdad = new Label();
            nudEdad = new NumericUpDown();
            grpPlan = new GroupBox();
            rbBasico = new RadioButton();
            rbEstandar = new RadioButton();
            rbPremium = new RadioButton();
            grpServicios = new GroupBox();
            chkEntrenador = new CheckBox();
            chkCasillero = new CheckBox();
            chkSpinning = new CheckBox();
            grpPago = new GroupBox();
            rbEfectivo = new RadioButton();
            rbTarjeta = new RadioButton();
            rbTransferencia = new RadioButton();
            pnlResumen = new Panel();
            lblSubtotal = new Label();
            lblDescuento = new Label();
            lblRecargo = new Label();
            lblTotal = new Label();
            pnlBotones = new Panel();
            btnCalcular = new Button();
            btnLimpiar = new Button();
            btnSalir = new Button();
            pnlEncabezado.SuspendLayout();
            grpCliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).BeginInit();
            grpPlan.SuspendLayout();
            grpServicios.SuspendLayout();
            grpPago.SuspendLayout();
            pnlResumen.SuspendLayout();
            pnlBotones.SuspendLayout();
            SuspendLayout();

            pnlEncabezado.BackColor = Color.FromArgb(24, 72, 111);
            pnlEncabezado.Controls.Add(lblTitulo);
            pnlEncabezado.Controls.Add(lblSubtitulo);
            pnlEncabezado.Location = new Point(20, 18);
            pnlEncabezado.Name = "pnlEncabezado";
            pnlEncabezado.Size = new Size(840, 94);

            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(252, 10);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Text = "GIMNASIO ZONAFITORIANNA";

            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 11F);
            lblSubtitulo.ForeColor = Color.FromArgb(225, 235, 242);
            lblSubtitulo.Location = new Point(267, 51);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Text = "Formulario de inscripción mensual";

            grpCliente.Controls.Add(lblNombre);
            grpCliente.Controls.Add(txtNombre);
            grpCliente.Controls.Add(lblTelefono);
            grpCliente.Controls.Add(txtTelefono);
            grpCliente.Controls.Add(lblEdad);
            grpCliente.Controls.Add(nudEdad);
            grpCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpCliente.Location = new Point(20, 126);
            grpCliente.Name = "grpCliente";
            grpCliente.Size = new Size(840, 116);
            grpCliente.Text = "Datos del cliente";

            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI", 10F);
            lblNombre.Location = new Point(18, 30);
            lblNombre.Text = "Nombre completo:";
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.Location = new Point(176, 27);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(635, 25);

            lblTelefono.AutoSize = true;
            lblTelefono.Font = new Font("Segoe UI", 10F);
            lblTelefono.Location = new Point(18, 72);
            lblTelefono.Text = "Teléfono:";
            txtTelefono.Font = new Font("Segoe UI", 10F);
            txtTelefono.Location = new Point(176, 69);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(250, 25);

            lblEdad.AutoSize = true;
            lblEdad.Font = new Font("Segoe UI", 10F);
            lblEdad.Location = new Point(475, 72);
            lblEdad.Text = "Edad:";
            nudEdad.Font = new Font("Segoe UI", 10F);
            nudEdad.Location = new Point(530, 69);
            nudEdad.Name = "nudEdad";
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Size = new Size(110, 25);
            nudEdad.Value = 14;

            grpPlan.Controls.Add(rbBasico);
            grpPlan.Controls.Add(rbEstandar);
            grpPlan.Controls.Add(rbPremium);
            grpPlan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPlan.Location = new Point(20, 258);
            grpPlan.Name = "grpPlan";
            grpPlan.Size = new Size(270, 160);
            grpPlan.Text = "Plan";

            ConfigureRadio(rbBasico, "Básico", new Point(20, 39));
            ConfigureRadio(rbEstandar, "Estándar", new Point(20, 76));
            ConfigureRadio(rbPremium, "Premium", new Point(20, 113));
            rbBasico.CheckedChanged += PlanSeleccionado;
            rbEstandar.CheckedChanged += PlanSeleccionado;
            rbPremium.CheckedChanged += PlanSeleccionado;

            grpServicios.Controls.Add(chkEntrenador);
            grpServicios.Controls.Add(chkCasillero);
            grpServicios.Controls.Add(chkSpinning);
            grpServicios.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpServicios.Location = new Point(305, 258);
            grpServicios.Name = "grpServicios";
            grpServicios.Size = new Size(270, 160);
            grpServicios.Text = "Servicios";
            ConfigureCheck(chkEntrenador, "Entrenador personal", new Point(20, 39));
            ConfigureCheck(chkCasillero, "Casillero", new Point(20, 76));
            ConfigureCheck(chkSpinning, "Clases de spinning", new Point(20, 113));

            grpPago.Controls.Add(rbEfectivo);
            grpPago.Controls.Add(rbTarjeta);
            grpPago.Controls.Add(rbTransferencia);
            grpPago.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            grpPago.Location = new Point(590, 258);
            grpPago.Name = "grpPago";
            grpPago.Size = new Size(270, 160);
            grpPago.Text = "Forma de pago";
            ConfigureRadio(rbEfectivo, "Efectivo", new Point(20, 39));
            ConfigureRadio(rbTarjeta, "Tarjeta", new Point(20, 76));
            ConfigureRadio(rbTransferencia, "Transferencia", new Point(20, 113));

            pnlResumen.BackColor = Color.FromArgb(222, 239, 245);
            pnlResumen.BorderStyle = BorderStyle.FixedSingle;
            pnlResumen.Controls.Add(lblSubtotal);
            pnlResumen.Controls.Add(lblDescuento);
            pnlResumen.Controls.Add(lblRecargo);
            pnlResumen.Controls.Add(lblTotal);
            pnlResumen.Location = new Point(20, 438);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Size = new Size(840, 145);
            ConfigureResultLabel(lblSubtotal, "Subtotal:", new Point(26, 17), false);
            ConfigureResultLabel(lblDescuento, "Descuento:", new Point(26, 47), false);
            ConfigureResultLabel(lblRecargo, "Recargo:", new Point(26, 77), false);
            ConfigureResultLabel(lblTotal, "TOTAL A PAGAR:", new Point(26, 105), true);

            pnlBotones.BackColor = Color.FromArgb(231, 236, 241);
            pnlBotones.Controls.Add(btnCalcular);
            pnlBotones.Controls.Add(btnLimpiar);
            pnlBotones.Controls.Add(btnSalir);
            pnlBotones.Location = new Point(20, 603);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(840, 80);
            ConfigureButton(btnCalcular, "Calcular", new Point(76, 17));
            ConfigureButton(btnLimpiar, "Limpiar", new Point(310, 17));
            ConfigureButton(btnSalir, "Salir", new Point(544, 17));
            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 245, 245);
            ClientSize = new Size(880, 710);
            Controls.Add(pnlEncabezado);
            Controls.Add(grpCliente);
            Controls.Add(grpPlan);
            Controls.Add(grpServicios);
            Controls.Add(grpPago);
            Controls.Add(pnlResumen);
            Controls.Add(pnlBotones);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ZonaFitOrianna - Inscripción";
            pnlEncabezado.ResumeLayout(false);
            pnlEncabezado.PerformLayout();
            grpCliente.ResumeLayout(false);
            grpCliente.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudEdad).EndInit();
            grpPlan.ResumeLayout(false);
            grpServicios.ResumeLayout(false);
            grpPago.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void ConfigureRadio(RadioButton radio, string text, Point location)
        {
            radio.AutoSize = true;
            radio.Font = new Font("Segoe UI", 10F);
            radio.Location = location;
            radio.Text = text;
            radio.UseVisualStyleBackColor = true;
        }

        private static void ConfigureCheck(CheckBox check, string text, Point location)
        {
            check.AutoSize = true;
            check.Font = new Font("Segoe UI", 10F);
            check.Location = location;
            check.Text = text;
            check.UseVisualStyleBackColor = true;
        }

        private static void ConfigureResultLabel(Label label, string text, Point location, bool emphasize)
        {
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", emphasize ? 14F : 10.5F, emphasize ? FontStyle.Bold : FontStyle.Regular);
            label.ForeColor = Color.FromArgb(25, 61, 93);
            label.Location = location;
            label.Text = text;
        }

        private static void ConfigureButton(Button button, string text, Point location)
        {
            button.Font = new Font("Segoe UI", 10F);
            button.Location = location;
            button.Size = new Size(164, 46);
            button.Text = text;
            button.UseVisualStyleBackColor = true;
        }

        #endregion
    }
}