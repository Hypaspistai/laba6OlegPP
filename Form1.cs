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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Book Book1 = new Book();
            Book1.title = "Война и мир";
            Book1.pages = 1200;
            Book Book2 = new Book();
            Book2.title = "1984";
            Book2.pages = 300;
            Book Book3 = new Book();
            Book3.pages = 500;

            textBox1.Text += Book1.GetInfo() + "\r\n";
            textBox1.Text += Book2.GetInfo() + "\r\n";
            textBox1.Text += Book3.GetInfo() + "\r\n";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
