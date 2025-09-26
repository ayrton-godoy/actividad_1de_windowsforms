

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            // Validar entrada
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtDias.Text))
            {
                MessageBox.Show("Complete todos los campos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtDias.Text, out int dias) || dias <= 0)
            {
                MessageBox.Show("Ingrese un número válido de días.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Pago diario según categoría
            decimal pagoDiario = 0;

            if (rbMaestro.Checked) pagoDiario = 15000;
            else if (rbOperario.Checked) pagoDiario = 9500;
            else if (rbPeon.Checked) pagoDiario = 7500;
            else
            {
                MessageBox.Show("Seleccione una categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Calcular ingresos
            decimal ingresos = pagoDiario * dias;

            // Bonificación según condición
            decimal bonificacion = 0;
            if (rbEstable.Checked) bonificacion = ingresos * 0.20m;
            else if (rbContratado.Checked) bonificacion = ingresos * 0.10m;
            else
            {
                MessageBox.Show("Seleccione una condición.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Total
            decimal total = ingresos + bonificacion;

            // Mostrar resultados
            txtIngresos.Text = ingresos.ToString("N2");
            txtBonificacion.Text = bonificacion.ToString("N2");
            txtTotal.Text = total.ToString("N2");
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtDias.Clear();
            txtIngresos.Clear();
            txtBonificacion.Clear();
            txtTotal.Clear();

            rbMaestro.Checked = false;
            rbOperario.Checked = false;
            rbPeon.Checked = false;
            rbEstable.Checked = false;
            rbContratado.Checked = false;

            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
