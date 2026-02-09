using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Conversor_de_temperaturas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (rbCelsius.Checked)
            {
                txtCelsius.Enabled = true;
                txtFarenheit.Enabled = false;
                txtKelvin.Enabled = false;
                float celsius = float.Parse(txtCelsius.Text);
                float farenheit = (celsius * 9.0f / 5.0f) + 32;
                txtFarenheit.Text = farenheit.ToString();
                float kelvin = celsius + 273;
                txtKelvin.Text = kelvin.ToString();
            }
            else if (rbFarenheit.Checked)
            {
                txtCelsius.Enabled = false;
                txtFarenheit.Enabled = true;
                txtKelvin.Enabled = false;
                float farenheit = float.Parse(txtFarenheit.Text);
                float celsius = (farenheit - 32) * (5.0f / 9.0f);
                txtCelsius.Text = celsius.ToString();
                float kelvin = celsius + 273;
                txtKelvin.Text = kelvin.ToString();
            }
            else if (rbKelvin.Checked) {
                txtCelsius.Enabled = false;
                txtFarenheit.Enabled = false;
                txtKelvin.Enabled = true;
                float kelvin = float.Parse(txtKelvin.Text);
                float celsius = kelvin - 273;
                txtCelsius.Text = celsius.ToString();
                float farenheit = (celsius * 9.0f / 5.0f) + 32;
                txtFarenheit.Text = farenheit.ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtCelsius.Enabled = true;
            txtFarenheit.Enabled = true;
            txtKelvin.Enabled = true;
            txtCelsius.Clear();
            txtFarenheit.Clear();
            txtKelvin.Clear();
        }
    }
}
