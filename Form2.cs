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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            // 1. Конструктор без параметров ("Иван", 18)
            Student student1 = new Student();

            // 2. Конструктор с одним параметром (только имя - "Мария", 18)
            Student student2 = new Student("Мария");

            // 3. Конструктор с двумя параметрами (имя и возраст - "Олег", 22)
            Student student3 = new Student("Олег", 22);

            textBox1.Text += "1. Конструктор без параметров:\r\n";
            textBox1.Text += student1.PrintInfo() + "\r\n\r\n";

            textBox1.Text += "2. Конструктор с одним параметром (только имя):\r\n";
            textBox1.Text += student2.PrintInfo() + "\r\n\r\n";

            textBox1.Text += "3. Конструктор с двумя параметрами:\r\n";
            textBox1.Text += student3.PrintInfo() + "\r\n\r\n";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
