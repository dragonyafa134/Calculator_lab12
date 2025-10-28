using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Form1 : Form
    {
        float num1 , num2 ;
        int count;
        bool oper = true;
        public Form1()
        {
            InitializeComponent();
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 1;
            label1.Text = num1.ToString() + "+";
            oper = true;
        }

        private void buttonSub_Click(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 2;
            label1.Text = num1.ToString() + "-";
            oper = true;
        }

        private void buttonMul_Click(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 3;
            label1.Text = num1.ToString() + "*";
            oper = true;
        }

        private void buttonDiv_Click(object sender, EventArgs e)
        {
            num1 = float.Parse(textBox1.Text);
            textBox1.Clear();
            count = 4;
            label1.Text = num1.ToString() + "/";
            oper = true;
        }

        private void buttonEqual_Click(object sender, EventArgs e)
        {
            Calcilate();
            label1.Text = "";
        }

        private void Calcilate()
        {
            switch (count)
            {
                case 1:
                    num2 = num1 + float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString();
                    break;
                case 2:
                    num2 = num1 - float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString();
                    break;
                case 3:
                    num2 = num1 - float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString();
                    break;
                case 4:
                    num2 = num1 / float.Parse(textBox1.Text);
                    textBox1.Text = num2.ToString();
                    break;
            }
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            label1.Text = "";
        }

        private void buttonBackspace_Click(object sender, EventArgs e)
        {
            int len = textBox1.Text.Length - 1;
            string text = textBox1.Text;
            textBox1.Clear();
            for (int i = 0; i < len; i++)
            {
                textBox1.Text = textBox1.Text + text[i];
            }
        }

        private void buttonSign_Click(object sender, EventArgs e)
        {
            if (oper == true)
            {
                textBox1.Text = "--" + textBox1.Text;
                oper = false;
            }
            else
            {
                textBox1.Text = textBox1.Text.Replace("-", "");
                oper = true;
            }
        }

        private void buttonDot_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ",";
        }

    }
}
