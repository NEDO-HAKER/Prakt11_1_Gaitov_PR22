using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Student_Work_Gaitov_PR22
{
    public partial class Form1 : Form
    {
        public class Student
        {
            public string name;
            public int rost;
            private double ves;

            public double GetEat(double vs)
            {
                ves = vs;
                return ves;
            }

            public int SetEat_rost(int eda, int rost)
            {
                Student stud = new Student();
                if (eda > 5 && eda < 10)
                {
                    rost -= 1;
                }
                else if (eda >=10) rost -= 2;
                return rost;
            }
            public double SetEat_ves(int eda, double ves)
            {
                Student stud = new Student();
                if (eda <= 5) MessageBox.Show("Вы поддерживаете форму, показатели не изменились");
                else if (eda > 5 && eda < 10)
                {
                    ves += ((eda*1000-1600) * 0.7)/1000;
                }
                else ves += ((eda*1000-1800) * 0.5)/1000;
                Math.Ceiling(ves);
                return ves;
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        public void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox3.Text != "" && textBox1.Text != "" && numericUpDown2.Value > 0 && Convert.ToInt32(textBox3.Text) < 250)
                {
                    Student stud = new Student();
                    stud.name = textBox1.Text;
                    stud.rost = (int)numericUpDown2.Value;
                    double vs = Convert.ToDouble(textBox3.Text); //Math.Ceiling(Math.Pow(stud.rost/100.0, 2) * 23);
                    label1.Text = $"{vs} кг";
                    MessageBox.Show(string.Format($"Студент: {stud.name} \nРост: {stud.rost} \nВес: {stud.GetEat(vs)}"));
                    button2.Visible = true;
                    textBox2.Visible = true;
                    labe4.Visible = true;
                }
                else MessageBox.Show("Некорректный ввод", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Некорректный ввод", "Ошибка");
            }
        }

        public void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            
        }

        public void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (textBox2.Text != "" && Convert.ToInt32(textBox2.Text) >= 0)
                {
                    Student stud = new Student();
                    stud.name = textBox1.Text;
                    stud.rost = (int)numericUpDown2.Value;
                    double vs = Convert.ToDouble(textBox3.Text);
                    vs = stud.SetEat_ves(Convert.ToInt32(textBox2.Text), vs);
                    stud.rost = stud.SetEat_rost(Convert.ToInt32(textBox2.Text), stud.rost);
                    label1.Text = $"{vs} кг";
                    MessageBox.Show(string.Format($"Студент: {stud.name} \nРост: {stud.rost} \nВес: {stud.GetEat(vs)}"));
                    textBox1.Text = stud.name;
                    numericUpDown2.Value = stud.rost;
                    textBox3.Text = Convert.ToString(vs);
                }
            }
            catch
            {
                MessageBox.Show("Некорректный ввод", "Ошибка");
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void labe4_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
