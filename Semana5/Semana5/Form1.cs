using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Semana5
{
    public partial class Form1 : Form
    {
        private BindingList<Cellphone> phones = new BindingList<Cellphone>();

        public Form1()
        {
            InitializeComponent();
            dgvPhones.DataSource = phones;
            // Ajustar columnas automáticamente
            dgvPhones.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Validaciones mínimas
            if (string.IsNullOrWhiteSpace(txtMarca.Text) || string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                MessageBox.Show("Marca y modelo son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double vel = 0;
            double.TryParse(txtVelProc.Text, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out vel);

            var phone = new Cellphone
            {
                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Color = txtColor.Text.Trim(),
                RamGb = (int)nudRam.Value,
                CamaraPrincipal = txtCamara.Text.Trim(),
                Bateria = txtBateria.Text.Trim(),
                VelocidadProcesadorGhz = vel
            };

            phones.Add(phone);
            ClearInputs();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvPhones.CurrentRow == null) return;
            var item = dgvPhones.CurrentRow.DataBoundItem as Cellphone;
            if (item != null)
            {
                phones.Remove(item);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void ClearInputs()
        {
            txtMarca.Text = "";
            txtModelo.Text = "";
            txtColor.Text = "";
            nudRam.Value = 4;
            txtCamara.Text = "";
            txtBateria.Text = "";
            txtVelProc.Text = "";
            txtMarca.Focus();
        }
    }
}
