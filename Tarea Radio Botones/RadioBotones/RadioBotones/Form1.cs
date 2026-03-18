namespace RadioBotones
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {
            if (txtNaombre.Text == "" || txtMonto.Text == "")
            {
                MessageBox.Show("Por favpr complete todos los campos");
                return;
            }

            string nombre = txtNaombre.Text;
            double monto = Convert.ToDouble(txtMonto.Text);
            double descuento = 0;
            string Tipocliente = "";

            if (rbtSin.Checked)
            {
                descuento = 0;
                Tipocliente = "Sin descuento";
            }
            else if (rbt10.Checked)
            {
                descuento = monto * 0.10;
                Tipocliente = "10% descuento";
            }
            else if (rbt20.Checked)
            {
                descuento = monto * 0.20;
                Tipocliente = "20% descuento";
            }

            double total = monto - descuento;

            MessageBox.Show("Nombre: " + nombre + "\nTipocliente: " + Tipocliente
               + "\nMonto original: " + monto + "\ndescuento: " + descuento
               + "\ntotal a pagar: " + total);
        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
                "Esta seguro que desea cerrar", "Confirmacion",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (Salir == DialogResult.Yes)

                this.Close();
        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            txtNaombre.Text = "";
            txtMonto.Text = "";
            rbtSin.Checked = false;
            rbt10.Checked = false;
            rbt20.Checked = false;
            txtNaombre.Focus();
        }
    }
}
