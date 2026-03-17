using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba6OlegPP
{
    internal class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car()
        {

        }

        public string GetInfo()
        {
            return $"Автомобиль: {brand} {model}, {year} год";
        }
    }
}
