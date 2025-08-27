using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TemperatureConversionSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonConvert_Click(object sender, EventArgs e)
        {
            try
            {
                Temperature temp = new Temperature(double.Parse(textBoxTemperature.Text));

                labelCelsius.Text = "Celsius: " + temp.ToCelsius().ToString("F2") + "°C";
                labelFahrenheit.Text = "Fahrenheit: " + temp.ToFahrenheit().ToString("F2") + "°F";

            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }
    }
}
