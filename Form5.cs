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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();

            // 1. Создание первой точки с координатами (10, 20)
            Point point1 = new Point(10, 20);

            textBox1.Text += "ЗАДАНИЕ: Деконструкция точки\r\n";
            textBox1.Text += "================================\r\n\r\n";

            textBox1.Text += "Создана точка 1:\r\n";
            textBox1.Text += point1.GetInfo() + "\r\n\r\n";

            // Деконструктор для получения координат. Синтаксис: (тип переменная1, тип переменная2) = объект;
            (int x1, int y1) = point1;

            textBox1.Text += "После деконструкции:\r\n";
            textBox1.Text += $"Полученные переменные: x = {x1}, y = {y1}\r\n\r\n";

            textBox1.Text += "----------------------------\r\n\r\n";

            // 2. Создание второй точки с координатами (5, 7)
            Point point2 = new Point(5, 7);

            textBox1.Text += "Создана точка 2:\r\n";
            textBox1.Text += point2.GetInfo() + "\r\n\r\n";

            // Деконструктор, игнор X с помощью _
            (_, int y2) = point2;  // _ означает "это значение не нужно"

            textBox1.Text += "После деконструкции (игнорируем X):\r\n";
            textBox1.Text += $"Полученная переменная Y = {y2}\r\n";
            textBox1.Text += $"X был проигнорирован с помощью символа _\r\n";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
