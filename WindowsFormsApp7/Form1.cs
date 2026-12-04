using System;
using System.Windows.Forms;

namespace WindowsFormsApp7
{
    public partial class Form1 : Form
    {
        // Precios y reglas del enunciado
        private const decimal PRECIO_PERSONAL = 250m;
        private const decimal PRECIO_MEDIANA = 450m;
        private const decimal PRECIO_FAMILIAR = 700m;

        private const decimal PRECIO_QUESO = 80m;
        private const decimal PRECIO_PEPPERONI = 100m;
        private const decimal PRECIO_VEGETALES = 60m;

        private const decimal DESCUENTO_LLEVAR = 0.05m;   // 5 %
        private const decimal RECARGO_DOMICILIO = 150m;   // RD$ 150

        public Form1()
        {
            InitializeComponent();

            // Eventos de los botones
            btnCalcular.Click += btnCalcular_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnSalir.Click += btnSalir_Click;

            // Al elegir un tamaño se habilitan los extras
            rbPersonal.CheckedChanged += rbTamano_CheckedChanged;
            rbMediana.CheckedChanged += rbTamano_CheckedChanged;
            rbFamiliar.CheckedChanged += rbTamano_CheckedChanged;

            // Configuración de la cantidad
            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = 20;

            EstadoInicial();
        }

        // ---------- Estado inicial ----------
        private void EstadoInicial()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            nudCantidad.Value = 1;

            rbPersonal.Checked = false;
            rbMediana.Checked = false;
            rbFamiliar.Checked = false;

            chkQueso.Checked = false;
            chkPepperoni.Checked = false;
            chkVegetales.Checked = false;

            rbLlevar.Checked = false;
            rbDomicilio.Checked = false;
            rbLocal.Checked = false;

            lblSubtotal.Text = "RD$ 0.00";
            lblDescuento.Text = "RD$ 0.00";
            lblRecargo.Text = "RD$ 0.00";
            lblTotal.Text = "TOTAL A PAGAR: RD$ 0.00";

            grpExtras.Enabled = false;
            pnlResumen.Visible = false;

            txtNombre.Focus();
        }

        // ---------- Habilitar extras al elegir tamaño ----------
        private void rbTamano_CheckedChanged(object sender, EventArgs e)
        {
            if (rbPersonal.Checked || rbMediana.Checked || rbFamiliar.Checked)
            {
                grpExtras.Enabled = true;
            }
        }

        // ---------- Calcular ----------
        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validaciones
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe escribir el nombre del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Debe escribir el teléfono del cliente.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return;
            }

            if (!rbPersonal.Checked && !rbMediana.Checked && !rbFamiliar.Checked)
            {
                MessageBox.Show("Debe seleccionar el tamaño de la pizza.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbLlevar.Checked && !rbDomicilio.Checked && !rbLocal.Checked)
            {
                MessageBox.Show("Debe seleccionar el tipo de entrega.",
                    "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Precio del tamaño
            decimal precioTamano = 0m;
            if (rbPersonal.Checked) precioTamano = PRECIO_PERSONAL;
            else if (rbMediana.Checked) precioTamano = PRECIO_MEDIANA;
            else if (rbFamiliar.Checked) precioTamano = PRECIO_FAMILIAR;

            // Extras por pizza
            decimal extras = 0m;
            if (chkQueso.Checked) extras += PRECIO_QUESO;
            if (chkPepperoni.Checked) extras += PRECIO_PEPPERONI;
            if (chkVegetales.Checked) extras += PRECIO_VEGETALES;

            int cantidad = (int)nudCantidad.Value;

            // Subtotal = (tamaño + extras) x cantidad
            decimal subtotal = (precioTamano + extras) * cantidad;

            // Descuento y recargo según la entrega
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbLlevar.Checked)
            {
                descuento = subtotal * DESCUENTO_LLEVAR;
            }
            else if (rbDomicilio.Checked)
            {
                recargo = RECARGO_DOMICILIO;
            }

            // Total = subtotal - descuento + recargo
            decimal total = subtotal - descuento + recargo;

            // Mostrar resultados con dos decimales
            lblSubtotal.Text = $"RD$ {subtotal:N2}";
            lblDescuento.Text = $"RD$ {descuento:N2}";
            lblRecargo.Text = $"RD$ {recargo:N2}";
            lblTotal.Text = $"TOTAL A PAGAR: RD$ {total:N2}";

            pnlResumen.Visible = true;
        }

        // ---------- Limpiar ----------
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            EstadoInicial();
        }

        // ---------- Salir ----------
        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que desea salir?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}