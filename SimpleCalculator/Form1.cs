using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private readonly TextBox txtFirst = new TextBox();
        private readonly TextBox txtSecond = new TextBox();
        private readonly TextBox txtResult = new TextBox();

        public Form1()
        {
            InitializeComponent();

            Text = "Simple Calculator";
            ClientSize = new Size(400, 230);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.White;

            AddRow("First Number:", txtFirst, 25);
            AddRow("Second Number:", txtSecond, 70);

            AddOperatorButton("+", 20);
            AddOperatorButton("−", 112);
            AddOperatorButton("×", 204);
            AddOperatorButton("÷", 296);

            AddRow("Result:", txtResult, 180);
            txtResult.ReadOnly = true;
        }

        private void AddRow(string text, TextBox box, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.SetBounds(20, y + 3, 120, 25);

            box.SetBounds(145, y, 235, 27);

            Controls.Add(label);
            Controls.Add(box);
        }

        private void AddOperatorButton(string op, int x)
        {
            Button button = new Button();
            button.Text = op;
            button.SetBounds(x, 118, 84, 40);
            button.BackColor = Color.FromArgb(125, 30, 60);
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            button.Click += (s, e) => Calculate(op);   // dört buton, tek metot
            Controls.Add(button);
        }

        private void Calculate(string op)
        {
            txtResult.Clear();

            double first, second;
            if (!TryReadNumber(txtFirst, "First Number", out first)) return;
            if (!TryReadNumber(txtSecond, "Second Number", out second)) return;

            if (op == "÷" && second == 0)
            {
                ShowError("Cannot divide by zero.", txtSecond);
                return;
            }

            double result = 0;
            switch (op)
            {
                case "+": result = first + second; break;
                case "−": result = first - second; break;
                case "×": result = first * second; break;
                case "÷": result = first / second; break;
            }

            txtResult.Text = result.ToString("G10", CultureInfo.InvariantCulture);
        }

        private bool TryReadNumber(TextBox box, string name, out double number)
        {
            // Hem 3.5 hem 3,5 kabul edilir
            string input = box.Text.Trim().Replace(',', '.');

            if (double.TryParse(input, NumberStyles.Float,
                                CultureInfo.InvariantCulture, out number))
                return true;

            ShowError(name + " must be a valid number.", box);
            return false;
        }

        private void ShowError(string message, TextBox box)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Focus();
            box.SelectAll();
        }
    }
}
