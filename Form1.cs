using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Result.Font=new Font("Impact",20,FontStyle.Bold);
        }

        private void btnNumber_Click(object sender, EventArgs e)
        {

            Button btn = (Button)sender;


            if (Screen.Text == "0")
            {
                Screen.Text = btn.Tag.ToString();
            }
            else {
            Screen.Text += btn.Tag.ToString();
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (Screen.Text.Length > 1)
            {
                Screen.Text = Screen.Text.Substring(0, Screen.Text.Length - 1);
            }

            else
            {
                Screen.Text = "0";
                Result.Text = "0";

            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Screen.Text = "0";
            Result.Text="0";
        }

        private void btnCalculator_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;

            if (!string.IsNullOrEmpty(Screen.Text)) {

                if (!Screen.Text.EndsWith("*") && !Screen.Text.EndsWith("/") && !Screen.Text.EndsWith("+") && !Screen.Text.EndsWith("-"))
                {
                    Screen.Text += btn.Tag.ToString();
                }

                else
                {
                    Screen.Text=Screen.Text.Substring(0,Screen.Text.Length-1)+btn.Tag.ToString();
                }

            }

            else
            {
                MessageBox.Show("Enter The Number First", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }


        private string Calculate(char op, float s1, float s2)
        {
            switch (op)
            {
                case '*':
                    return (s1 * s2).ToString();

                case '/':
                    if (s2 == 0)
                    {
                        MessageBox.Show("لا يمكن القسمة على صفر", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "Error";
                    }
                    return (s1 / s2).ToString();

                case '+':
                    return (s1 + s2).ToString();

                case '-':
                    return (s1 - s2).ToString();

                default:
                    return "";
            }
        }


        private void button6_Click(object sender, EventArgs e)
        {


            DataTable table = new DataTable();

            if (!string.IsNullOrEmpty(Screen.Text) && Screen.Text != "0")
            {
                try
                {
                    double result = Convert.ToDouble(table.Compute(Screen.Text, ""));

                    Result.Text = result.ToString();
                }
                catch (Exception)
                {
                    Result.Text = "Error";

                }

            }


    }

        private void button20_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Screen.Text) && Screen.Text != "0")
            {
                Screen.Text = Regex.Replace( Screen.Text,@"(\d+(\.\d+)?|[\+\-\*/])\s*$", "");

                if (string.IsNullOrEmpty(Screen.Text))
                    Screen.Text = "0";
            }
            else
            {
                Screen.Text = "0";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {

            Screen.Text += ".";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            if (Screen.Text == "0" || string.IsNullOrEmpty(Screen.Text)) {
                Screen.Text = "-";
            }
            else {
                Screen.Text += "-";
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }


    }
}
