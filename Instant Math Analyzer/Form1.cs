using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Instant_Math_Analyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            lblResult.Text = "Result";
            textBox1.Focus();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double n1 = double.Parse(textBox1.Text);
            double n2 = double.Parse(textBox2.Text);
            double n3 = double.Parse(textBox3.Text);
            double n4 = double.Parse(textBox4.Text);
            double n5 = double.Parse(textBox5.Text);

            double a1 = Math.Abs(n1), a2 = Math.Abs(n2), a3 = Math.Abs(n3), a4 = Math.Abs(n4), a5 = Math.Abs(n5);

            string s1 = Math.Sqrt(a1).ToString("0.00");
            string s2 = Math.Sqrt(a2).ToString("0.00");
            string s3 = Math.Sqrt(a3).ToString("0.00");
            string s4 = Math.Sqrt(a4).ToString("0.00");
            string s5 = Math.Sqrt(a5).ToString("0.00");

            double f1 = Math.Floor(n1), f2 = Math.Floor(n2), f3 = Math.Floor(n3), f4 = Math.Floor(n4), f5 = Math.Floor(n5);

            double maxVal = Math.Max(n1, Math.Max(n2, Math.Max(n3, Math.Max(n4, n5))));
            double minVal = Math.Min(n1, Math.Min(n2, Math.Min(n3, Math.Min(n4, n5))));

            lblResult.Text = "Result\n" +
                $"Absolute Values: {a1}, {a2}, {a3}, {a4}, {a5}\n" +
                $"Square Roots: {s1}, {s2}, {s3}, {s4}, {s5}\n" +
                $"Floor Values: {f1}, {f2}, {f3}, {f4}, {f5}\n" +
                $"Maximum Value: {maxVal}\n" +
                $"Minimum Value: {minVal}";
        }
    }
}

