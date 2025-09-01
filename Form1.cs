using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConversorTemperaturasCsharpIA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {
                // Celsius
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    if (float.TryParse(tbCelsius.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float celsius))
                    {
                        float fahrenheit = (celsius * 9f / 5f) + 32;
                        float kelvin = celsius + 273.15f;

                        tbFahrenheit.Text = fahrenheit.ToString("0.00");
                        tbKelvin.Text = kelvin.ToString("0.00");
                    }
                    else
                    {
                        MessageBox.Show("El valor ingresado en Celsius no es válido.");
                    }
                }
                // Fahrenheit
                else if (!string.IsNullOrWhiteSpace(tbFahrenheit.Text))
                {
                    if (float.TryParse(tbFahrenheit.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float fahrenheit))
                    {
                        float celsius = (fahrenheit - 32) * 5f / 9f;
                        float kelvin = celsius + 273.15f;

                        tbCelsius.Text = celsius.ToString("0.00");
                        tbKelvin.Text = kelvin.ToString("0.00");
                    }
                    else
                    {
                        MessageBox.Show("El valor ingresado en Fahrenheit no es válido.");
                    }
                }
                // Kelvin
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    if (float.TryParse(tbKelvin.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out float kelvin))
                    {
                        float celsius = kelvin - 273.15f;
                        float fahrenheit = (celsius * 9f / 5f) + 32;

                        tbCelsius.Text = celsius.ToString("0.00");
                        tbFahrenheit.Text = fahrenheit.ToString("0.00");
                    }
                    else
                    {
                        MessageBox.Show("El valor ingresado en Kelvin no es válido.");
                    }
                }
                else
                {
                    MessageBox.Show("Debe ingresar un valor en al menos un campo.", "Advertencia",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error inesperado: {ex.Message}");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Desea borrar los valores?", "Confirmación",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                tbCelsius.Clear();
                tbFahrenheit.Clear();
                tbKelvin.Clear();
            }
        }
    }
}
