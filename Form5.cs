using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace metodhord
{
    public partial class Form5 : Form
    {
        private readonly ExpressionParser _parser = new ExpressionParser();

        public Form5()
        {
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            InitChart();
            InitGrid();
        }

        // ===================== UI INIT =====================

        private void InitGrid()
        {
            if (dgv == null) return;
            dgv.AutoGenerateColumns = true;
            dgv.DataSource = null;
        }

        private void InitChart()
        {
            if (chart1 == null) return;

            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            var area = new ChartArea("main");
            area.AxisX.MajorGrid.LineColor = System.Drawing.Color.LightGray;
            area.AxisY.MajorGrid.LineColor = System.Drawing.Color.LightGray;

            // пересечение осей в нуле (если попадает в диапазон)
            area.AxisX.Crossing = 0;
            area.AxisY.Crossing = 0;

            chart1.ChartAreas.Add(area);
        }

        // ===================== FUNCTION f(x) =====================

        private double Fx(double x)
        {
            return _parser.Evaluate(txtFunc.Text, x);
        }

        // ===================== INPUT =====================

        private double ParseDouble(string s)
        {
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out double v))
                return v;

            s = s.Replace(',', '.');
            if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v))
                return v;

            throw new Exception($"Не удалось преобразовать число: {s}");
        }

        private void ReadInputs(out double a, out double b, out double eps, out int maxIter)
        {
            if (txtFunc == null || string.IsNullOrWhiteSpace(txtFunc.Text))
                throw new Exception("Введите функцию f(x).");

            a = ParseDouble(txtA.Text);
            b = ParseDouble(txtB.Text);
            eps = ParseDouble(txtEps.Text);

            if (!int.TryParse(txtMaxIter.Text, out maxIter))
                throw new Exception("maxIter должен быть целым числом.");

            if (a == b) throw new Exception("a и b не должны совпадать.");
            if (eps <= 0) throw new Exception("eps должен быть > 0.");
            if (maxIter <= 0) throw new Exception("maxIter должен быть > 0.");
        }

        // ===================== CHORD METHOD (REGULA FALSI) =====================

        private (double root, int iters, List<IterRow> table) SolveChord(double a, double b, double eps, int maxIter)
        {
            double fa = Fx(a);
            double fb = Fx(b);

            if (double.IsNaN(fa) || double.IsNaN(fb) || double.IsInfinity(fa) || double.IsInfinity(fb))
                throw new Exception("f(a) или f(b) не вычисляется на выбранном интервале.");

            if (fa * fb > 0)
                throw new Exception("На концах интервала f(a) и f(b) одного знака. Нужен отрезок, где f(a)*f(b) < 0.");

            var rows = new List<IterRow>();
            double x = double.NaN;
            double fx = double.NaN;

            for (int k = 1; k <= maxIter; k++)
            {
                fa = Fx(a);
                fb = Fx(b);

                double denom = fb - fa;
                if (Math.Abs(denom) < 1e-15)
                    throw new Exception("f(b) - f(a) слишком мало (почти 0) — метод нестабилен на этом шаге.");

                x = a - fa * (b - a) / denom;
                fx = Fx(x);

                rows.Add(new IterRow
                {
                    Iter = k,
                    A = a,
                    B = b,
                    X = x,
                    FA = fa,
                    FB = fb,
                    FX = fx,
                    Width = Math.Abs(b - a)
                });

                if (Math.Abs(fx) < eps || Math.Abs(b - a) < eps)
                    return (x, k, rows);

                // Сужаем интервал по знаку
                if (fa * fx < 0)
                    b = x;
                else
                    a = x;
            }

            return (x, maxIter, rows);
        }

        // ===================== PLOT =====================

        private void PlotFunction(double a, double b, double? root = null)
        {
            if (chart1 == null) return;

            chart1.Series.Clear();

            var sFunc = new Series("f(x)")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 2
            };

            int n = 600;
            double left = a, right = b;

            // если очень узкий интервал — расширим для красоты
            if (Math.Abs(right - left) < 1e-6)
            {
                left -= 1;
                right += 1;
            }

            for (int i = 0; i <= n; i++)
            {
                double x = left + (right - left) * i / n;

                try
                {
                    double y = Fx(x);
                    if (double.IsNaN(y) || double.IsInfinity(y)) continue;
                    sFunc.Points.AddXY(x, y);
                }
                catch
                {
                    // пропускаем точки, где функция не определена
                }
            }

            chart1.Series.Add(sFunc);

            if (root.HasValue)
            {
                var sRoot = new Series("root")
                {
                    ChartType = SeriesChartType.Point,
                    MarkerSize = 9,
                    MarkerStyle = MarkerStyle.Circle
                };
                sRoot.Points.AddXY(root.Value, 0);
                chart1.Series.Add(sRoot);
            }

            chart1.ChartAreas[0].RecalculateAxesScale();
        }

        // ===================== BUTTONS =====================

        private void btnSolve_Click(object sender, EventArgs e)
        {
            try
            {
                ReadInputs(out double a, out double b, out double eps, out int maxIter);

                var (root, iters, table) = SolveChord(a, b, eps, maxIter);

                if (lblResult != null)
                    lblResult.Text = $"x ≈ {root:G17}   итераций: {iters}   f(x)={Fx(root):G6}";

                if (dgv != null)
                    dgv.DataSource = table;

                PlotFunction(a, b, root);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPlot_Click(object sender, EventArgs e)
        {
            try
            {
                ReadInputs(out double a, out double b, out double eps, out int maxIter);
                PlotFunction(a, b);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtFunc_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }

    // Таблица итераций
    public class IterRow
    {
        public int Iter { get; set; }
        public double A { get; set; }
        public double B { get; set; }
        public double X { get; set; }
        public double FA { get; set; }
        public double FB { get; set; }
        public double FX { get; set; }
        public double Width { get; set; }
    }

    // ===================== PARSER (без NuGet) =====================
    // поддерживает: + - * / ^, скобки, x, числа, pi, e
    // функции: sin, cos, tan, exp, ln, log, sqrt, abs
    public class ExpressionParser
    {
        private string _s = "";
        private int _pos;
        private double _x;

        public double Evaluate(string expression, double x)
        {
            if (expression == null) throw new ArgumentNullException(nameof(expression));

            _s = expression.Replace(" ", "");
            _pos = 0;
            _x = x;

            double value = ParseExpression();
            SkipSpaces();

            if (_pos < _s.Length)
                throw new Exception($"Лишние символы в конце: '{_s.Substring(_pos)}'");

            if (double.IsNaN(value) || double.IsInfinity(value))
                throw new Exception("Значение функции не является конечным числом.");

            return value;
        }

        // expression := term {( '+' | '-' ) term}*
        private double ParseExpression()
        {
            double v = ParseTerm();
            while (true)
            {
                if (Match('+')) v += ParseTerm();
                else if (Match('-')) v -= ParseTerm();
                else break;
            }
            return v;
        }

        // term := power {( '*' | '/' ) power}*
        private double ParseTerm()
        {
            double v = ParsePower();
            while (true)
            {
                if (Match('*')) v *= ParsePower();
                else if (Match('/')) v /= ParsePower();
                else break;
            }
            return v;
        }

        // power := unary ['^' power] (правоассоциативно)
        private double ParsePower()
        {
            double v = ParseUnary();
            if (Match('^'))
            {
                double p = ParsePower();
                v = Math.Pow(v, p);
            }
            return v;
        }

        // unary := ('+'|'-') unary | primary
        private double ParseUnary()
        {
            if (Match('+')) return ParseUnary();
            if (Match('-')) return -ParseUnary();
            return ParsePrimary();
        }

        // primary := number | 'x' | '(' expression ')' | func '(' expression ')' | constant
        private double ParsePrimary()
        {
            SkipSpaces();

            if (Match('('))
            {
                double v = ParseExpression();
                if (!Match(')')) throw new Exception("Ожидалась ')'");
                return v;
            }

            if (IsLetter(Peek()))
            {
                string name = ParseName().ToLowerInvariant();

                if (name == "x") return _x;
                if (name == "pi") return Math.PI;
                if (name == "e") return Math.E;

                if (!Match('(')) throw new Exception($"Ожидалась '(' после {name}");
                double arg = ParseExpression();
                if (!Match(')')) throw new Exception("Ожидалась ')' после аргумента функции");

                return ApplyFunction(name, arg);
            }

            return ParseNumber();
        }

        private double ApplyFunction(string name, double a)
        {
            switch (name)
            {
                case "sin": return Math.Sin(a);
                case "cos": return Math.Cos(a);
                case "tan": return Math.Tan(a);
                case "sqrt": return Math.Sqrt(a);
                case "abs": return Math.Abs(a);
                case "exp": return Math.Exp(a);
                case "ln": return Math.Log(a);
                case "log": return Math.Log10(a);
                default:
                    throw new Exception("Неизвестная функция: " + name);
            }
        }

        private double ParseNumber()
        {
            SkipSpaces();
            int start = _pos;
            bool hasDot = false;

            while (_pos < _s.Length)
            {
                char c = _s[_pos];
                if (char.IsDigit(c))
                {
                    _pos++;
                }
                else if (c == '.' || c == ',')
                {
                    if (hasDot) break;
                    hasDot = true;
                    _pos++;
                }
                else break;
            }

            if (start == _pos)
                throw new Exception($"Ожидалось число/переменная/скобка в позиции {_pos}");

            string token = _s.Substring(start, _pos - start).Replace(',', '.');

            if (!double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                throw new Exception($"Некорректное число: {token}");

            return v;
        }

        private string ParseName()
        {
            SkipSpaces();
            int start = _pos;
            while (_pos < _s.Length && (IsLetter(_s[_pos]) || char.IsDigit(_s[_pos]) || _s[_pos] == '_'))
                _pos++;
            return _s.Substring(start, _pos - start);
        }

        private char Peek() => _pos < _s.Length ? _s[_pos] : '\0';

        private bool Match(char c)
        {
            SkipSpaces();
            if (Peek() == c)
            {
                _pos++;
                return true;
            }
            return false;
        }

        private void SkipSpaces()
        {
            while (_pos < _s.Length && char.IsWhiteSpace(_s[_pos])) _pos++;
        }

        private static bool IsLetter(char c) => char.IsLetter(c);
    }
}