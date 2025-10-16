using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleLifeCalculator
{
    public partial class Form1 : Form
    {
        double price, rate, income, totalTax, band1Tax, band2Tax, band3Tax, band4Tax, number, multiplier, product;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            price = double.Parse(textBox1.Text);
            rate = double.Parse(textBox2.Text);
            price = Math.Round(price + (price * (rate / 100)), 2);//calculates VAT
            textBox3.Text = "£" + price.ToString();//outputs results
        }   

        private void button2_Click(object sender, EventArgs e)
        {
            income = double.Parse(textBox4.Text);
            if (income > 12570 & income <= 50270)//if £12570 < income < £50270
            {
                band2Tax = (income - 12570) * 0.2;//20% of income - personal allowance
                totalTax = band1Tax + band2Tax;//adds all tax bands together
            }
            else if (income > 50270 & income <= 125140)//if £50270 < income < £125140
            {
                band2Tax = 37700 * 0.2;//37700 = amount between basic rate and higher rate
                band3Tax = (income - 37700 - 12570) * 0.4;//40% of income - basic rate - personal allowance
                totalTax = band1Tax + band2Tax + band3Tax;//adds all tax bands together
            }
            else if (income > 125140)//if income > £125140
            {
                band2Tax = 37700 * 0.2;//37700 = amount between basic rate and higher rate
                band3Tax = 74869 * 0.4;//74869 = amount between higher rate and additional rate
                band4Tax = (income - 74869 - 37700) * 0.45;//45% of income - basic rate - personal allowance
                totalTax = band1Tax + band2Tax + band3Tax + band4Tax;//adds all tax bands together
            }
            textBox5.Text = "£" + totalTax.ToString();//outputs results
        }

        private void button3_Click(object sender, EventArgs e)
        {
            number = double.Parse(textBox6.Text);
            multiplier = double.Parse(textBox7.Text);
            product = number * multiplier;//calculates product
            textBox8.Text = product.ToString();//outputs results
        }
    }
}
