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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Первый треугольник (валидный); 3, 4, 5 - это прямоугольный треугольник
            Triangle triangle1 = new Triangle(3, 4, 5);

            // Второй треугольник (невалидный); 1, 2, 4 - такой треугольник не может существовать, потому что 1 + 2 = 3, а это меньше 4
            Triangle triangle2 = new Triangle(1, 2, 4);

            // Информация о первом треугольнике
            textBox1.Text += "Треугольник №1:\r\n";
            textBox1.Text += triangle1.PrintSides() + "\r\n";

            // Проверка и вывод результата
            if (triangle1.IsValid())
            {
                textBox1.Text += "Результат: Треугольник СУЩЕСТВУЕТ\r\n";
                textBox1.Text += "Объяснение: 3+4>5, 3+5>4, 4+5>3 - все условия выполняются\r\n";
            }
            else
            {
                textBox1.Text += "Результат: Треугольник НЕ существует\r\n";
            }

            textBox1.Text += "\r\n"; // Пустая строка для разделения

            // Информация о втором треугольнике
            textBox1.Text += "Треугольник №2:\r\n";
            textBox1.Text += triangle2.PrintSides() + "\r\n";

            // Проверка и вывод результата
            if (triangle2.IsValid())
            {
                textBox1.Text += "Результат: Треугольник СУЩЕСТВУЕТ\r\n";
            }
            else
            {
                textBox1.Text += "Результат: Треугольник НЕ существует\r\n";
                textBox1.Text += "Объяснение: 1+2 = 3, а это НЕ больше 4\r\n";
                textBox1.Text += "Условие 1+2>4 не выполняется\r\n";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
