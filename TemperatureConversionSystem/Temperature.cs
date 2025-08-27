using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemperatureConversionSystem
{
    internal class Temperature
    {
        private double temp;

        public Temperature(double temp)
        {
            this.temp = temp;
        }

        public double ToCelsius()
        {
            return (temp - 32) * 5 / 9;
        }
        public double ToFahrenheit()
        {
            return (temp * 9 / 5) + 32;
        }
    }
}
