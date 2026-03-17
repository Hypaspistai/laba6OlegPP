using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace laba6OlegPP
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            Car car1 = new Car()
            {
                brand = "Toyota",
                model = "Camry",
                year = 2020
            };

            Car car2 = new Car()
            {
                brand = "BMW",
                model = "X5",
                year = 2022
            };

            Car car3 = new Car()
            {
                brand = "Lada",
                model = "Vesta"
            };

            textBox1.Text += "1. " + car1.GetInfo() + "\r\n";
            textBox1.Text += "2. " + car2.GetInfo() + "\r\n";
            textBox1.Text += "3. " + car3.GetInfo() + "\r\n";

            // Автомобиль без инициализатора
            Car defaultCar = new Car();
            textBox1.Text += defaultCar.GetInfo() + "\r\n";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
