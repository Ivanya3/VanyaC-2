using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace VanyaC_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += new System.EventHandler(this.Form1_Load);
            button1.Click += button1_Click;
            button3.Click += button3_Click;
        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private double Function(double t)
        {
            if (Math.Abs(t)<1e-15)
                return 0;
            return (1-Math.Cos(t*t))/t;
        }
        private double CalculateIntegralWithN(double x, int n)
        {
            if (Math.Abs(x) < 1e-15) return 0;

            double h = x / n;
            double sum = Function(0) + Function(x);

            for (int i = 1; i < n; i += 2)
                sum += 4 * Function(i * h);

            for (int i = 2; i < n - 1; i += 2)
                sum += 2 * Function(i * h);

            return sum * h / 3;
        }

        private double TFunction(double x)
        {
            if (Math.Abs(x) < 1e-15) return 0;

            // Адаптивный метод с двойным пересчетом
            double result1 = CalculateIntegralWithN(x, 100000);
            double result2 = CalculateIntegralWithN(x, 200000);

            if (Math.Abs(result1 - result2) < 1e-10)
                return result2;

            return result2;






            /*            if(x==0) return 0;
                        int n = 100000;
                        double h = x/n;
                        double sum = Function(0) + Function(x);
                        for (int i = 0; i < n; i += 2)
                        {
                            sum += 4 * Function(i * h);
                        }
                        for (int i = 2;i < n-1; i += 2)
                        {
                            sum += 2 * Function(i * h);
                        }
                        return sum*h/3;//метод симпсона */
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            if (chart.ChartAreas.Count == 0)
                chart.ChartAreas.Add(new ChartArea());

            chart.Series[0].ChartArea = chart.ChartAreas[0].Name;
            chart.ChartAreas[0].RecalculateAxesScale();
            chart.ChartAreas[0].AxisY.Maximum = 2; // Фиксируем ось Y
            chart.ChartAreas[0].AxisY.Minimum = 0;
            chart.ChartAreas[0].AxisX.Maximum = 4;
            // Настройка осей
/*            chart.ChartAreas[0].AxisX.Minimum = 0;
            chart.ChartAreas[0].AxisX.Maximum = 4;
            chart.ChartAreas[0].AxisY.Minimum = 0;
            chart.ChartAreas[0].AxisY.Maximum = 2;*/

            Series series1 = chart.Series[0];
            series1.ChartType = SeriesChartType.Spline;
            Series series2 = chart.Series[1];
            series2.ChartType = SeriesChartType.Spline;
            int pointsCount = 100;
            for (int i = 0; i <= pointsCount; i++)
            {
                double x = 4.0 * i / pointsCount;
                double y = TFunction(x);
                series1.Points.AddXY(x, y);
            }
            for (int i = 0; i <= pointsCount; i++)
            {
                double x = 4.0 * i / pointsCount;
                double y = TaylorApproximation(x, 16);
                series2.Points.AddXY(x, y);
            }
        }


        private double TaylorApproximation(double x, int terms)
        {



            if (Math.Abs(x) < 1e-15) return 0;

            double sum = 0;
            double term = Math.Pow(x, 4) / 8; // Первый член (n=1): x^4/(4*2!) = x^4/8

            for (int n = 1; n <= terms; n++)
            {
                sum += term;

                // Рекуррентное соотношение для следующего члена
                if (n < terms)
                {
                    term = -term * Math.Pow(x, 4) * (4 * n) / ((4 * n + 4) * (2 * n + 1) * (2 * n + 2));
                }
            }
            return sum;

            /*            double sum = 0; логарифмический мотод
                        if (Math.Abs(x) < 1e-15) return 0;
                        for (int n = 1; n <= terms; n++)
                        {
                            double numerator = Math.Log(Math.Abs(x)) * 4 * n;
                            double den = Math.Log(4 * n) + LogFactorial(2 * n);

                            double logTerm = numerator - den;
                            double term = Math.Exp(logTerm);

                            if ((n + 1) % 2 == 0) 
                                sum += term;
                            else
                                sum -= term;
                        }
                        return sum;*/



            /*            double sum = 0;   стандартный метод
                        for (int n = 1; n <= terms; n++)
                        {
                            double term = Math.Pow(-1, n+1) * Math.Pow(x, 4 * n )
                                         / (Factorial(2 * n) * 4 * n);
                            sum += term;
                        }
                        return sum;*/

        }
        private double LogFactorial(int n)
        {
            double result = 0;
            for (int i = 2; i <= n; i++)
                result += Math.Log(i);
            return result;
        }
        private long Factorial(int n)
        {
            if (n == 0) return 1;
            long result = 1;
            for (int i = 2; i <= n; i++)
                result *= i;
            return result;
        }
        private int FindRequiredTerms()
                {
                    int maxTerms = 200; // Максимальное количество членов для поиска
                    double tolerance = 1e-15;

                    // Проверяем в нескольких точках на [0,4]
                    double[] testPoints = { 0.1, 1.0, 2.0, 3.0, 4.0 };

                    for (int n = 1; n <= maxTerms; n++)
                    {
                        bool meetsTolerance = true;

                        foreach (double x in testPoints)
                        {
                            double reference = TFunction(x);
                            double taylor = TaylorApproximation(x, n);
                            double error = Math.Abs(reference - taylor);

                            if (error > tolerance)
                            {
                                meetsTolerance = false;
                                break;
                            }
                        }

                        if (meetsTolerance)
                            return n;
                    }

                    return -1; // Не удалось достичь точности
                }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int currentN = int.Parse(label1.Text);
            currentN++;
            label1.Text = currentN.ToString();

            chart.Series[1].Points.Clear();

            int pointsCount = 100;
            for (int i = 0; i <= pointsCount; i++)
            {
                double x = 4.0 * i / pointsCount;
                double y = TaylorApproximation(x, currentN);
                chart.Series[1].Points.AddXY(x, y);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int currentN = int.Parse(label1.Text);
            if (currentN == 0)
            {
                label1.Text = currentN.ToString();
            } else
            {
                currentN--;
                label1.Text = currentN.ToString();
            }
            chart.Series[1].Points.Clear();
            int pointsCount = 100;
            for (int i = 0; i <= pointsCount; i++)
            {
                double x = 4.0 * i / pointsCount;
                double y = TaylorApproximation(x, currentN);
                chart.Series[1].Points.AddXY(x, y);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int exponent = int.Parse(textBox1.Text);
            double tolerance = Math.Pow(10, exponent);

            for (int n = 1; n <= 200; n++)
            {
                double maxError = 0;
                double problemX = 0;

                for (double x = 0.1; x <= 4.0; x += 0.1)
                {
                    double exact = TFunction(x);
                    double approx = TaylorApproximation(x, n);
                    double error = Math.Abs(exact - approx);

                    if (error > maxError)
                    {
                        maxError = error;
                        problemX = x;
                    }
                }
                if (maxError < tolerance)
                {
                    label5.Text = n.ToString();
                    return;
                }
                

            }

            label5.Text = ">200";

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            label11.Text = TFunction(double.Parse(label10.Text)).ToString();
            label15.Text = TFunction(double.Parse(label14.Text)).ToString();
            label19.Text = TFunction(double.Parse(label18.Text)).ToString();
            label23.Text = TFunction(double.Parse(label22.Text)).ToString();
            label27.Text = TFunction(double.Parse(label26.Text)).ToString();
            //ggTaylorApproximation
            label12.Text = TaylorApproximation(double.Parse(label10.Text), int.Parse(label1.Text)).ToString();
            label16.Text = TaylorApproximation(double.Parse(label14.Text), int.Parse(label1.Text)).ToString();
            label20.Text = TaylorApproximation(double.Parse(label18.Text), int.Parse(label1.Text)).ToString();
            label24.Text = TaylorApproximation(double.Parse(label22.Text), int.Parse(label1.Text)).ToString();
            label28.Text = TaylorApproximation(double.Parse(label26.Text), int.Parse(label1.Text)).ToString();
            //gg
            label13.Text = Math.Abs(TFunction(double.Parse(label10.Text)) - TaylorApproximation(double.Parse(label10.Text), int.Parse(label1.Text))).ToString();
            label17.Text = Math.Abs(TFunction(double.Parse(label14.Text)) - TaylorApproximation(double.Parse(label14.Text), int.Parse(label1.Text))).ToString();
            label21.Text = Math.Abs(TFunction(double.Parse(label18.Text)) - TaylorApproximation(double.Parse(label18.Text), int.Parse(label1.Text))).ToString();
            label25.Text = Math.Abs(TFunction(double.Parse(label22.Text)) - TaylorApproximation(double.Parse(label22.Text), int.Parse(label1.Text))).ToString();
            label29.Text = Math.Abs(TFunction(double.Parse(label24.Text)) - TaylorApproximation(double.Parse(label26.Text), int.Parse(label1.Text))).ToString();


        }
    }
}
