using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace NumericIntegrationWinForms
{
    public class Form1 : Form
    {
        private TextBox txtFunction, txtA, txtB, txtEps;
        private TextBox txtRect, txtTrap, txtSimp;
        private CheckBox chkRect, chkTrap, chkSimp;
        private ListBox lstHistory;
        private Chart chart;
        private double a, b, eps;
        private MathExpression expr;

        public Form1()
        {
            this.Width = 1100;
            this.Height = 700;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Численное интегрирование";

            BuildUI();
        }

        private void BuildUI()
        {
            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem mActions = new ToolStripMenuItem("Действия");
            ToolStripMenuItem miCalc = new ToolStripMenuItem("Рассчитать");
            ToolStripMenuItem miClear = new ToolStripMenuItem("Очистить");
            miCalc.Click += OnCalc;
            miClear.Click += OnClear;
            mActions.DropDownItems.Add(miCalc);
            mActions.DropDownItems.Add(miClear);
            menu.Items.Add(mActions);
            this.MainMenuStrip = menu;
            this.Controls.Add(menu);

            int left = 20;
            int top = 40;

            Label lblF = new Label();
            lblF.Text = "f(x) =";
            lblF.Left = left;
            lblF.Top = top + 3;
            lblF.AutoSize = true;
            this.Controls.Add(lblF);

            txtFunction = new TextBox();
            txtFunction.Left = left + 50;
            txtFunction.Top = top;
            txtFunction.Width = 200;
            txtFunction.Text = "x^2";
            this.Controls.Add(txtFunction);

            top += 30;

            Label lblA = new Label();
            lblA.Text = "a =";
            lblA.Left = left;
            lblA.Top = top + 3;
            lblA.AutoSize = true;
            this.Controls.Add(lblA);

            txtA = new TextBox();
            txtA.Left = left + 50;
            txtA.Top = top;
            txtA.Width = 80;
            txtA.Text = "0";
            this.Controls.Add(txtA);

            Label lblB = new Label();
            lblB.Text = "b =";
            lblB.Left = left + 150;
            lblB.Top = top + 3;
            lblB.AutoSize = true;
            this.Controls.Add(lblB);

            txtB = new TextBox();
            txtB.Left = left + 180;
            txtB.Top = top;
            txtB.Width = 80;
            txtB.Text = "1";
            this.Controls.Add(txtB);

            top += 30;

            Label lblE = new Label();
            lblE.Text = "ε =";
            lblE.Left = left;
            lblE.Top = top + 3;
            lblE.AutoSize = true;
            this.Controls.Add(lblE);

            txtEps = new TextBox();
            txtEps.Left = left + 50;
            txtEps.Top = top;
            txtEps.Width = 80;
            txtEps.Text = "0.001";
            this.Controls.Add(txtEps);

            top += 35;

            chkRect = new CheckBox();
            chkRect.Left = left;
            chkRect.Top = top;
            chkRect.Text = "Метод прямоугольников";
            chkRect.AutoSize = true;
            chkRect.Checked = true;
            this.Controls.Add(chkRect);

            top += 25;

            chkTrap = new CheckBox();
            chkTrap.Left = left;
            chkTrap.Top = top;
            chkTrap.Text = "Метод трапеций";
            chkTrap.AutoSize = true;
            chkTrap.Checked = true;
            this.Controls.Add(chkTrap);

            top += 25;

            chkSimp = new CheckBox();
            chkSimp.Left = left;
            chkSimp.Top = top;
            chkSimp.Text = "Метод Симпсона";
            chkSimp.AutoSize = true;
            chkSimp.Checked = true;
            this.Controls.Add(chkSimp);

            top += 35;

            Label lblR = new Label();
            lblR.Text = "Прямоугольники:";
            lblR.Left = left;
            lblR.Top = top + 3;
            lblR.AutoSize = true;
            this.Controls.Add(lblR);

            txtRect = new TextBox();
            txtRect.Left = left + 130;
            txtRect.Top = top;
            txtRect.Width = 120;
            txtRect.ReadOnly = true;
            this.Controls.Add(txtRect);

            top += 25;

            Label lblT = new Label();
            lblT.Text = "Трапеции:";
            lblT.Left = left;
            lblT.Top = top + 3;
            lblT.AutoSize = true;
            this.Controls.Add(lblT);

            txtTrap = new TextBox();
            txtTrap.Left = left + 130;
            txtTrap.Top = top;
            txtTrap.Width = 120;
            txtTrap.ReadOnly = true;
            this.Controls.Add(txtTrap);

            top += 25;

            Label lblS = new Label();
            lblS.Text = "Симпсон:";
            lblS.Left = left;
            lblS.Top = top + 3;
            lblS.AutoSize = true;
            this.Controls.Add(lblS);

            txtSimp = new TextBox();
            txtSimp.Left = left + 130;
            txtSimp.Top = top;
            txtSimp.Width = 120;
            txtSimp.ReadOnly = true;
            this.Controls.Add(txtSimp);

            Label lblHist = new Label();
            lblHist.Text = "История разбиений (n):";
            lblHist.Left = left;
            lblHist.Top = top + 35;
            lblHist.AutoSize = true;
            this.Controls.Add(lblHist);

            lstHistory = new ListBox();
            lstHistory.Left = left;
            lstHistory.Top = lblHist.Top + 20;
            lstHistory.Width = 200;
            lstHistory.Height = 150;
            lstHistory.SelectedIndexChanged += OnHistorySelected;
            this.Controls.Add(lstHistory);

            chart = new Chart();
            chart.Left = 320;
            chart.Top = 40;
            chart.Width = 750;
            chart.Height = 550;
            ChartArea area = new ChartArea("ChartArea1");
            chart.ChartAreas.Add(area);
            this.Controls.Add(chart);
        }

        private bool ReadInput()
        {
            if (string.IsNullOrWhiteSpace(txtFunction.Text))
            {
                MessageBox.Show("Введите функцию f(x).", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            CultureInfo c = CultureInfo.InvariantCulture;

            if (!double.TryParse(txtA.Text.Replace(',', '.'), NumberStyles.Float, c, out a))
            {
                MessageBox.Show("Некорректное значение a.", "Ошибка ввода");
                return false;
            }
            if (!double.TryParse(txtB.Text.Replace(',', '.'), NumberStyles.Float, c, out b))
            {
                MessageBox.Show("Некорректное значение b.", "Ошибка ввода");
                return false;
            }
            if (!double.TryParse(txtEps.Text.Replace(',', '.'), NumberStyles.Float, c, out eps) || eps <= 0)
            {
                MessageBox.Show("Некорректная точность eps.", "Ошибка ввода");
                return false;
            }

            return true;
        }

        private void OnCalc(object sender, EventArgs e)
        {
            if (!chkRect.Checked && !chkTrap.Checked && !chkSimp.Checked)
            {
                MessageBox.Show("Выберите хотя бы один метод (CheckBox).", "Нет выбранных методов");
                return;
            }

            if (!ReadInput())
                return;

            try
            {
                expr = new MathExpression(txtFunction.Text);

                DrawFunction();
                lstHistory.Items.Clear();

                if (chkRect.Checked)
                {
                    double resultRect = ComputeAdaptive(RectIntegral, false);
                    txtRect.Text = resultRect.ToString("G6", CultureInfo.InvariantCulture);
                }
                else txtRect.Text = "";

                if (chkTrap.Checked)
                {
                    double resultTrap = ComputeAdaptive(TrapIntegral, false);
                    txtTrap.Text = resultTrap.ToString("G6", CultureInfo.InvariantCulture);
                }
                else txtTrap.Text = "";

                if (chkSimp.Checked)
                {
                    double resultSimp = ComputeAdaptive(SimpIntegral, true);
                    txtSimp.Text = resultSimp.ToString("G6", CultureInfo.InvariantCulture);
                }
                else txtSimp.Text = "";

                MessageBox.Show("Расчёт выполнен. Выберите n в истории, чтобы увидеть неоптимальные разбиения.", "Готово");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnClear(object sender, EventArgs e)
        {
            txtFunction.Text = "";
            txtA.Text = "";
            txtB.Text = "";
            txtEps.Text = "";

            txtRect.Text = "";
            txtTrap.Text = "";
            txtSimp.Text = "";

            lstHistory.Items.Clear();
            chart.Series.Clear();
        }

        private void DrawFunction()
        {
            chart.Series.Clear();

            Series s = new Series("f(x)");
            s.ChartType = SeriesChartType.Line;
            s.BorderWidth = 2;

            double minX = Math.Min(a, b);
            double maxX = Math.Max(a, b);
            int points = 200;
            double step = (maxX - minX) / points;

            for (int i = 0; i <= points; i++)
            {
                double x = minX + step * i;
                double y = expr.Evaluate(x);
                s.Points.AddXY(x, y);
            }

            chart.Series.Add(s);
        }

        private double RectIntegral(int n)
        {
            double minX = Math.Min(a, b);
            double maxX = Math.Max(a, b);
            double h = (maxX - minX) / n;
            double sum = 0.0;
            for (int i = 0; i < n; i++)
            {
                double xMid = minX + (i + 0.5) * h;
                sum += expr.Evaluate(xMid);
            }
            double res = sum * h;
            if (a > b) res = -res;
            return res;
        }

        private double TrapIntegral(int n)
        {
            double minX = Math.Min(a, b);
            double maxX = Math.Max(a, b);
            double h = (maxX - minX) / n;
            double sum = 0.5 * (expr.Evaluate(minX) + expr.Evaluate(maxX));
            for (int i = 1; i < n; i++)
            {
                double x = minX + i * h;
                sum += expr.Evaluate(x);
            }
            double res = sum * h;
            if (a > b) res = -res;
            return res;
        }

        private double SimpIntegral(int n)
        {
            if (n % 2 == 1) n++;
            double minX = Math.Min(a, b);
            double maxX = Math.Max(a, b);
            double h = (maxX - minX) / n;
            double sum = expr.Evaluate(minX) + expr.Evaluate(maxX);
            for (int i = 1; i < n; i++)
            {
                double x = minX + i * h;
                double fx = expr.Evaluate(x);
                if (i % 2 == 0) sum += 2 * fx;
                else sum += 4 * fx;
            }
            double res = sum * h / 3.0;
            if (a > b) res = -res;
            return res;
        }

        private double ComputeAdaptive(Func<int, double> method, bool even)
        {
            lstHistory.Items.Clear();
            int n = even ? 2 : 1;
            double prev = method(n);
            lstHistory.Items.Add(n);

            while (true)
            {
                int newN = n * 2;
                if (even && newN % 2 == 1) newN++;

                double current = method(newN);
                lstHistory.Items.Add(newN);

                if (Math.Abs(current - prev) < eps)
                    return current;

                if (newN > 2000000)
                    return current;

                n = newN;
                prev = current;
            }
        }

        private void OnHistorySelected(object sender, EventArgs e)
        {
            if (lstHistory.SelectedItem == null)
                return;

            int n;
            if (!int.TryParse(lstHistory.SelectedItem.ToString(), out n))
                return;

            DrawFunction();

            Series s = new Series("Узлы n=" + n.ToString());
            s.ChartType = SeriesChartType.Point;
            s.MarkerStyle = MarkerStyle.Circle;
            s.MarkerSize = 6;

            double minX = Math.Min(a, b);
            double maxX = Math.Max(a, b);
            double h = (maxX - minX) / n;
            for (int i = 0; i <= n; i++)
            {
                double x = minX + i * h;
                double y = expr.Evaluate(x);
                s.Points.AddXY(x, y);
            }

            chart.Series.Add(s);
        }
    }
}
