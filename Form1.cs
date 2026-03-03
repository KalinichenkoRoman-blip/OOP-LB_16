using System;
using System.Windows.Forms;

namespace PolynomialLab
{
    // Клас многочлена
    public class Polynomial
    {
        private double[] coef;
        private static int count = 0;
        public static int Count => count;

        // Три конструктори
        public Polynomial(double[] c) { coef = (double[])c.Clone(); count++; }
        public Polynomial(double c) : this(new double[] { c }) { }
        public Polynomial(Polynomial p) : this(p.coef) { }

        // Додавання
        public Polynomial Add(Polynomial p)
        {
            int len = Math.Max(coef.Length, p.coef.Length);
            double[] r = new double[len];
            for (int i = 0; i < coef.Length; i++) r[i] += coef[i];
            for (int i = 0; i < p.coef.Length; i++) r[i] += p.coef[i];
            return new Polynomial(r);
        }

        // Віднімання
        public Polynomial Sub(Polynomial p)
        {
            int len = Math.Max(coef.Length, p.coef.Length);
            double[] r = new double[len];
            for (int i = 0; i < coef.Length; i++) r[i] += coef[i];
            for (int i = 0; i < p.coef.Length; i++) r[i] -= p.coef[i];
            return new Polynomial(r);
        }

        // Множення
        public Polynomial Mul(Polynomial p)
        {
            double[] r = new double[coef.Length + p.coef.Length - 1];
            for (int i = 0; i < coef.Length; i++)
                for (int j = 0; j < p.coef.Length; j++)
                    r[i + j] += coef[i] * p.coef[j];
            return new Polynomial(r);
        }

        public override string ToString()
        {
            string s = "";
            for (int i = coef.Length - 1; i >= 0; i--)
            {
                if (coef[i] == 0) continue;
                if (s != "" && coef[i] > 0) s += "+";
                if (i == 0) s += coef[i];
                else if (i == 1) s += coef[i] + "x";
                else s += coef[i] + "x^" + i;
            }
            return s == "" ? "0" : s;
        }
    }

    // Головна форма
    public partial class Form1 : Form
    {
        private TextBox t1, t2;
        private ListBox res;
        private Button b1, b2, b3, b4;
        private Label l1, l2, lc;
        private Polynomial p1, p2;

        public Form1()
        {
            // Налаштування форми
            this.Text = "Многочлени (варіант 9)";
            this.Size = new System.Drawing.Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Поле введення для першого многочлена
            Label lbl1 = new Label { Text = "P(x) коеф:", Location = new System.Drawing.Point(20, 23) };
            t1 = new TextBox { Text = "2,0,3", Location = new System.Drawing.Point(150, 20), Width = 100 };

            // Поле введення для другого многочлена
            Label lbl2 = new Label { Text = "Q(x) коеф:", Location = new System.Drawing.Point(20, 53) };
            t2 = new TextBox { Text = "1,2", Location = new System.Drawing.Point(150, 50), Width = 100 };

            // Кнопка створення
            b1 = new Button { Text = "Створити", Location = new System.Drawing.Point(270, 35), Width = 80 };
            b1.Click += (s, e) =>
            {
                try
                {
                    double[] c1 = Array.ConvertAll(t1.Text.Split(','), double.Parse);
                    double[] c2 = Array.ConvertAll(t2.Text.Split(','), double.Parse);
                    p1 = new Polynomial(c1);
                    p2 = new Polynomial(c2);
                    l1.Text = "P(x) = " + p1;
                    l2.Text = "Q(x) = " + p2;
                    lc.Text = "Створено об'єктів: " + Polynomial.Count;
                    b2.Enabled = b3.Enabled = b4.Enabled = true;
                }
                catch
                {
                    MessageBox.Show("Помилка введення! Використовуйте числа через кому.");
                }
            };

            // Відображення многочленів
            l1 = new Label { Text = "P(x) = -", Location = new System.Drawing.Point(20, 90), Width = 300 };
            l2 = new Label { Text = "Q(x) = -", Location = new System.Drawing.Point(20, 115), Width = 300 };
            lc = new Label { Text = "Створено об'єктів: 0", Location = new System.Drawing.Point(20, 140), Width = 200 };

            // Кнопки операцій
            b2 = new Button { Text = "P+Q", Location = new System.Drawing.Point(20, 180), Width = 60, Enabled = false };
            b2.Click += (s, e) => res.Items.Insert(0, "P+Q = " + p1.Add(p2));

            b3 = new Button { Text = "P-Q", Location = new System.Drawing.Point(90, 180), Width = 60, Enabled = false };
            b3.Click += (s, e) => res.Items.Insert(0, "P-Q = " + p1.Sub(p2));

            b4 = new Button { Text = "P*Q", Location = new System.Drawing.Point(160, 180), Width = 60, Enabled = false };
            b4.Click += (s, e) => res.Items.Insert(0, "P*Q = " + p1.Mul(p2));

            // Список результатів
            res = new ListBox { Location = new System.Drawing.Point(20, 220), Width = 440, Height = 80 };

            // Додаємо всі елементи на форму
            this.Controls.Add(lbl1);
            this.Controls.Add(t1);
            this.Controls.Add(lbl2);
            this.Controls.Add(t2);
            this.Controls.Add(b1);
            this.Controls.Add(l1);
            this.Controls.Add(l2);
            this.Controls.Add(lc);
            this.Controls.Add(b2);
            this.Controls.Add(b3);
            this.Controls.Add(b4);
            this.Controls.Add(res);
        }
    }
}