using System;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace opam_lab9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double area = 0;

            double a = 0;
            double b = 0;

            if (checkBoxFile.Checked)
            {
                try
                {
                    string[] lines = File.ReadAllLines("input.txt");

                    a = Convert.ToDouble(lines[0]);

                    if (lines.Length > 1)
                        b = Convert.ToDouble(lines[1]);
                }
                catch
                {
                    MessageBox.Show("Помилка читання файлу!");
                    return;
                }
            }
            else
            {
                try
                {
                    a = Convert.ToDouble(textBox1.Text);

                    if (textBox2.Visible)
                        b = Convert.ToDouble(textBox2.Text);
                }
                catch
                {
                    MessageBox.Show("Неправильне введення!");
                    return;
                }
            }

            if (radioButtonSquare.Checked)
            {
                area = a * a;
            }
            else if (radioButtonRectangle.Checked)
            {
                area = a * b;
            }
            else if (radioButtonCircle.Checked)
            {
                area = 3.14 * a * a;
            }
            else
            {
                MessageBox.Show("Оберіть фігуру!");
                return;
            }

            MessageBox.Show("Площа = " + area);

            File.WriteAllText("result.txt", "Площа = " + area);
        }

        private void radioButtonSquare_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "Сторона";

            label2.Visible = false;
            textBox2.Visible = false;
        }

        private void radioButtonRectangle_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "Ширина";
            label2.Text = "Висота";

            label2.Visible = true;
            textBox2.Visible = true;
        }

        private void radioButtonCircle_CheckedChanged(object sender, EventArgs e)
        {
            label1.Text = "Радіус";

            label2.Visible = false;
            textBox2.Visible = false;
        }
    }
}
