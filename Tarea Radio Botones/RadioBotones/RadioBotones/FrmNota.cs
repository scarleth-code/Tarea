using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RadioBotones
{
    public partial class FrmNota : Form
    {
        public FrmNota()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtNA.Text == "" || txtExamen.Text == ""
                )
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }
            string nombre = txtNombre.Text;
            double acumulativo = Convert.ToDouble(txtNA.Text);
            double examen = Convert.ToDouble(txtExamen.Text);

            double notafinal = acumulativo + examen;

            string jornada = "";
            if (rbtM.Checked)
            {
                jornada = "Matutina";
            }
            else if (rbtV.Checked)
            {
                jornada = "Vespertina";
            }
            string resultado = "";
            if (notafinal >= 60)
                resultado = "Aprobado";
            else
                resultado = "Reprobado";

            MessageBox.Show("Nombre: " + nombre + "\nJornada: " + jornada
                + "\nNota Final: " + notafinal + "\nResultado: " + resultado);


        }

        private void btLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Text = "";
            txtNA.Text = "";
            txtExamen.Text = "";
            rbtV.Checked = false;
            rbtM.Checked = false;
            txtNombre.Focus();

        }

        private void btSalir_Click(object sender, EventArgs e)
        {
            DialogResult Salir = MessageBox.Show(
               "Esta seguro que desea cerrar", "Confirmacion",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (Salir == DialogResult.Yes)

                this.Close();
        }
    }
}
