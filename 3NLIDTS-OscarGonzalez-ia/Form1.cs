using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_OscarGonzalez_ia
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
        private void btnCal_Click(object sender, EventArgs e)
        {
            int filledFields = 0;
            if (!string.IsNullOrWhiteSpace(tbCelsius.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(tbFarenheit.Text)) filledFields++;
            if (!string.IsNullOrWhiteSpace(tbKelvin.Text)) filledFields++;

            if (filledFields == 0)
            {
                MessageBox.Show("Por favor ingresa un valor en Celsius, Fahrenheit o Kelvin.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (filledFields > 1)
            {
                MessageBox.Show("Por favor ingresa solo un valor a la vez.",
                                "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (!string.IsNullOrWhiteSpace(tbCelsius.Text))
                {
                    if (double.TryParse(tbCelsius.Text, out double celsius))
                    {
                        tbFarenheit.Text = TemperatureConverter.CelsiusToFahrenheit(celsius).ToString("F2");
                        tbKelvin.Text = TemperatureConverter.CelsiusToKelvin(celsius).ToString("F2");
                    }
                    else
                    {
                        ShowFormatError("Celsius");
                    }
                }
                else if (!string.IsNullOrWhiteSpace(tbFarenheit.Text))
                {
                    if (double.TryParse(tbFarenheit.Text, out double fahrenheit))
                    {
                        double celsius = TemperatureConverter.FahrenheitToCelsius(fahrenheit);
                        tbCelsius.Text = celsius.ToString("F2");
                        tbKelvin.Text = TemperatureConverter.CelsiusToKelvin(celsius).ToString("F2");
                    }
                    else
                    {
                        ShowFormatError("Fahrenheit");
                    }
                }
                else if (!string.IsNullOrWhiteSpace(tbKelvin.Text))
                {
                    if (double.TryParse(tbKelvin.Text, out double kelvin))
                    {
                        double celsius = TemperatureConverter.KelvinToCelsius(kelvin);
                        tbCelsius.Text = celsius.ToString("F2");
                        tbFarenheit.Text = TemperatureConverter.CelsiusToFahrenheit(celsius).ToString("F2");
                    }
                    else
                    {
                        ShowFormatError("Kelvin");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowFormatError(string campo)
        {
            MessageBox.Show($"El valor ingresado en el campo {campo} no es válido.",
                            "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void lblTemp_Click(object sender, EventArgs e)
        {

        }

        private void btnLimpiar_Click_1(object sender, EventArgs e)
        {
            tbCelsius.Clear();
            tbFarenheit.Clear();
            tbKelvin.Clear();
            tbCelsius.Focus();
        }
    }

    public static class TemperatureConverter
    {
        public static double CelsiusToFahrenheit(double c) => (c * 9 / 5) + 32;
        public static double CelsiusToKelvin(double c) => c + 273.15;
        public static double FahrenheitToCelsius(double f) => (f - 32) * 5 / 9;
        public static double KelvinToCelsius(double k) => k - 273.15;
    }


}
