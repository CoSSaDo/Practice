using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using org.mariuszgromada.math.mxparser;

namespace Practice
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                textBox11.Clear();

                double a = Convert.ToDouble(textBox3.Text);
                double b = Convert.ToDouble(textBox4.Text);
                double eps = Convert.ToDouble(textBox5.Text);

                Function f = new Function("f(x) = " + textBox1.Text);

                Function df = new Function("df(x) = der(f(x), x)");
                df.addDefinitions(f);

                Function d2f = new Function("d2f(x) = der(df(x), x)");
                d2f.addDefinitions(df);

                double fa = f.calculate(a);
                double fb = f.calculate(b);

                // Проверка наличия корня
                if (fa * fb > 0)
                {
                    textBox11.Text = "Нет корня";
                    return;
                }

                double x = (fa * d2f.calculate(a) > 0) ? a : b;

                const int maxIter = 100;
                int k = 0;

                while (k < maxIter)
                {
                    double fx = f.calculate(x);
                    double dfx = df.calculate(x);

                    if (Math.Abs(dfx) < 1e-12)
                    {
                        textBox11.Text = "Ошибка";
                        return;
                    }

                    double xNew = x - fx / dfx;

                    if (Math.Abs(xNew - x) < eps && Math.Abs(f.calculate(xNew)) < eps)
                    {
                        x = xNew;
                        break;
                    }

                    x = xNew;
                    k++;
                }

                textBox11.Text = x.ToString("F6");
            }
            catch
            {
                textBox11.Text = "Ошибка";
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                Function f = new Function("f(x) = " + textBox1.Text);

                double xmin = double.Parse(textBox6.Text);
                double xmax = double.Parse(textBox7.Text);
                double ymin = double.Parse(textBox9.Text);
                double ymax = double.Parse(textBox8.Text);
                double step = double.Parse(textBox10.Text);

                chart1.Series[0].Points.Clear();

                for (double x = xmin; x <= xmax; x += step)
                {
                    double y = f.calculate(x);
                    chart1.Series[0].Points.AddXY(x, y);
                }

                chart1.ChartAreas[0].AxisX.Minimum = xmin;
                chart1.ChartAreas[0].AxisX.Maximum = xmax;
                chart1.ChartAreas[0].AxisY.Minimum = ymin;
                chart1.ChartAreas[0].AxisY.Maximum = ymax;

                chart1.Series[0].ChartType = SeriesChartType.Line;

                chart1.ChartAreas[0].AxisX.Crossing = 0;
                chart1.ChartAreas[0].AxisY.Crossing = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
