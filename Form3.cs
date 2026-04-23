using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace praktika
{
    public partial class Form3 : Form
    {
        // коэффициенты: f(x) = a*x^3 + b*x^2 + c*x + d
        private double a, b, c, d;

        public Form3()
        {
            InitializeComponent();

            // Как в примере: уравнение обновляется при вводе коэффициентов
            textBox3.TextChanged += UpdateEquationLabel;
            textBox4.TextChanged += UpdateEquationLabel;
            textBox5.TextChanged += UpdateEquationLabel;
            textBox6.TextChanged += UpdateEquationLabel;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Настройка ползунка: value = кол-во знаков после запятой
            // eps = 10^(-value), например value=3 => 0.001
            trackBar1.Minimum = 1;
            trackBar1.Maximum = 6;
            if (trackBar1.Value < trackBar1.Minimum || trackBar1.Value > trackBar1.Maximum)
                trackBar1.Value = 3;

            UpdateEpsLabel();

            // Ползунок точности
            trackBar1.Scroll += trackBar1_Scroll;

            InitChart();

            // Чтобы сразу показалось уравнение при запуске
            UpdateEquationLabel(null, EventArgs.Empty);
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }

        // Кнопка "Вычислить"
        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryReadInputs(out double x1, out double x2))
                return;

            double eps = GetEps();

            // Уравнение в label9 (на всякий случай обновим)
            label9.Text = BuildEquationText();

            // Ищем корни на отрезке
            var roots = FindRootsOnSegment(x1, x2, eps);

            // Вывод корней в label10
            if (roots.Count == 0)
            {
                label10.Text = "Корни на отрезке не найдены (нет смены знака/касание).";
            }
            else
            {
                int digits = trackBar1.Value;
                string fmt = "0." + new string('#', digits);
                label10.Text = "Корни:\n" + string.Join("\n",
                    roots.Select(r => Math.Round(r, digits).ToString(fmt, CultureInfo.CurrentCulture)));
            }

            Plot(x1, x2, roots);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        // === точность ===
        private void trackBar1_Scroll(object sender, EventArgs e)
        {
            UpdateEpsLabel();
        }

        // если в Designer у тебя привязан этот обработчик — оставляем, чтобы не ломать
        private void trackBar1_Scroll_1(object sender, EventArgs e)
        {
            UpdateEpsLabel();
        }

        private double GetEps()
        {
            return Math.Pow(10, -trackBar1.Value);
        }

        private void UpdateEpsLabel()
        {
            double eps = GetEps();
            string fmt = "0." + new string('0', trackBar1.Value);
            label8.Text = eps.ToString(fmt, CultureInfo.CurrentCulture);
        }

        // === автообновление уравнения ===
        private void UpdateEquationLabel(object sender, EventArgs e)
        {
            var ci = CultureInfo.CurrentCulture;

            // если не парсится (пусто и т.п.) — считаем 0, без ошибок
            a = double.TryParse(textBox3.Text, NumberStyles.Float, ci, out double A) ? A : 0;
            b = double.TryParse(textBox4.Text, NumberStyles.Float, ci, out double B) ? B : 0;
            c = double.TryParse(textBox5.Text, NumberStyles.Float, ci, out double C) ? C : 0;
            d = double.TryParse(textBox6.Text, NumberStyles.Float, ci, out double D) ? D : 0;

            label9.Text = BuildEquationText();
        }

        // === чтение данных (для вычисления) ===
        private bool TryReadInputs(out double x1, out double x2)
        {
            x1 = x2 = 0;
            var ci = CultureInfo.CurrentCulture;

            bool ok =
                double.TryParse(textBox1.Text, NumberStyles.Float, ci, out x1) &&   // начало
                double.TryParse(textBox2.Text, NumberStyles.Float, ci, out x2) &&   // конец
                double.TryParse(textBox3.Text, NumberStyles.Float, ci, out a) &&    // a
                double.TryParse(textBox4.Text, NumberStyles.Float, ci, out b) &&    // b
                double.TryParse(textBox5.Text, NumberStyles.Float, ci, out c) &&    // c
                double.TryParse(textBox6.Text, NumberStyles.Float, ci, out d);      // d

            if (!ok)
            {
                MessageBox.Show("Проверь ввод чисел (отрезок и коэффициенты).");
                return false;
            }

            if (x1 > x2) (x1, x2) = (x2, x1);

            if (Math.Abs(a) < 1e-15 && Math.Abs(b) < 1e-15 && Math.Abs(c) < 1e-15)
            {
                MessageBox.Show("Неверное уравнение: a=b=c=0.");
                return false;
            }

            return true;
        }

        // === функция ===
        private double F(double x)
        {
            return a * x * x * x + b * x * x + c * x + d;
        }

        // === текст уравнения ===
        private string BuildEquationText()
        {
            var sb = new StringBuilder();

            AppendTerm(sb, a, "x³", isFirst: true, isVariableTerm: true);
            AppendTerm(sb, b, "x²", isFirst: sb.Length == 0, isVariableTerm: true);
            AppendTerm(sb, c, "x", isFirst: sb.Length == 0, isVariableTerm: true);
            AppendTerm(sb, d, "", isFirst: sb.Length == 0, isVariableTerm: false);

            if (sb.Length == 0)
                sb.Append("0");

            sb.Append(" = 0");
            return sb.ToString();
        }

        private void AppendTerm(StringBuilder sb, double coef, string varPart, bool isFirst, bool isVariableTerm)
        {
            if (Math.Abs(coef) < 1e-15) return;

            // знак
            if (isFirst)
            {
                if (coef < 0) sb.Append("-");
            }
            else
            {
                sb.Append(coef >= 0 ? " + " : " - ");
            }

            double abs = Math.Abs(coef);

            // коэффициент
            if (isVariableTerm)
            {
                // 1x -> x, -1x -> -x (минус уже поставили выше)
                if (Math.Abs(abs - 1.0) > 1e-15)
                    sb.Append(FormatNumber(abs));
            }
            else
            {
                // свободный член всегда с числом
                sb.Append(FormatNumber(abs));
            }

            // переменная часть
            sb.Append(varPart);
        }

        private string FormatNumber(double x)
        {
            return x.ToString("0.########", CultureInfo.CurrentCulture);
        }

        // === метод бисекции ===
        private double Bisection(double l, double r, double eps, int maxIter = 200)
        {
            double fl = F(l);
            double fr = F(r);

            if (Math.Abs(fl) <= eps) return l;
            if (Math.Abs(fr) <= eps) return r;

            for (int i = 0; i < maxIter; i++)
            {
                double m = (l + r) / 2.0;
                double fm = F(m);

                if (Math.Abs(fm) <= eps || (r - l) / 2.0 <= eps)
                    return m;

                if (fl * fm <= 0)
                {
                    r = m;
                    fr = fm;
                }
                else
                {
                    l = m;
                    fl = fm;
                }
            }

            return (l + r) / 2.0;
        }

        // === поиск всех корней на отрезке ===
        private List<double> FindRootsOnSegment(double x1, double x2, double eps)
        {
            var roots = new List<double>();

            double step = (x2 - x1) / 500.0;
            if (step <= 0) step = 0.01;
            step = Math.Max(step, eps * 20);

            double left = x1;
            double fLeft = F(left);

            for (double right = left + step; right <= x2 + step / 2; right += step)
            {
                if (right > x2) right = x2;

                double fRight = F(right);

                if (Math.Abs(fRight) <= eps)
                    AddRootUnique(roots, right, eps);

                if (fLeft * fRight < 0)
                {
                    double root = Bisection(left, right, eps);
                    AddRootUnique(roots, root, eps);
                }

                left = right;
                fLeft = fRight;
            }

            roots.Sort();
            return roots;
        }

        private void AddRootUnique(List<double> roots, double x, double eps)
        {
            if (!roots.Any(r => Math.Abs(r - x) <= eps * 10))
                roots.Add(x);
        }

        private void chart1_Click(object sender, EventArgs e) { }

        // === ГРАФИК: добавлено то, что ты просил (оси через 0 + нормальные подписи) ===
        private void InitChart()
        {
            chart1.Series.Clear();

            var area = chart1.ChartAreas[0];
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;

            // Оси пересекаются в нуле
            area.AxisX.Crossing = 0; // X-ось на уровне y=0
            area.AxisY.Crossing = 0; // Y-ось на уровне x=0

            // Чтобы chart не добавлял "поля" и не появлялись -5.0143...
            area.AxisX.IsMarginVisible = false;

            // Нормальный формат подписей (без огромных дробей)
            area.AxisX.LabelStyle.Format = "0.##";
            area.AxisY.LabelStyle.Format = "0.##";

            // Не давать автоматом поворачивать подписи в столбик
            area.AxisX.IsLabelAutoFit = false;
            area.AxisX.LabelStyle.Angle = 0;

            var s1 = new Series("f(x)")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2
            };

            var s2 = new Series("Корни")
            {
                ChartType = SeriesChartType.Point,
                MarkerSize = 9
            };

            chart1.Series.Add(s1);
            chart1.Series.Add(s2);
        }

        private void Plot(double x1, double x2, List<double> roots)
        {
            var fx = chart1.Series["f(x)"];
            var rt = chart1.Series["Корни"];

            fx.Points.Clear();
            rt.Points.Clear();

            int n = 700;
            double dx = (x2 - x1) / (n - 1);
            if (dx <= 0) dx = 0.01;

            for (int i = 0; i < n; i++)
            {
                double x = x1 + i * dx;
                double y = F(x);
                fx.Points.AddXY(x, y);
            }

            foreach (var r in roots)
                rt.Points.AddXY(r, 0);

            var area = chart1.ChartAreas[0];

            // Жёстко задаём границы X (чтобы не было -5.0143... и т.п.)
            area.AxisX.Minimum = x1;
            area.AxisX.Maximum = x2;

            // "Красивый" шаг подписей по X
            double want = (x2 - x1) / 10.0;
            double interval = NiceStep(want);
            area.AxisX.Interval = interval;

            // На всякий случай (чтобы формат точно применился)
            area.AxisX.LabelStyle.Format = "0.##";
            area.AxisY.LabelStyle.Format = "0.##";

            // Оси через 0 (если вдруг сбросилось)
            area.AxisX.Crossing = 0;
            area.AxisY.Crossing = 0;

            // Без полей
            area.AxisX.IsMarginVisible = false;

            chart1.ChartAreas[0].RecalculateAxesScale();
        }

        // "Красивый" шаг: 1, 2, 5 * 10^k
        private double NiceStep(double x)
        {
            if (double.IsNaN(x) || double.IsInfinity(x) || x <= 0) return 1;

            double p = Math.Pow(10, Math.Floor(Math.Log10(x)));
            double m = x / p;

            if (m < 1.5) return 1 * p;
            if (m < 3.5) return 2 * p;
            if (m < 7.5) return 5 * p;
            return 10 * p;
        }
    }
}
