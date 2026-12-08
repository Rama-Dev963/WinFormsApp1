using static System.Net.Mime.MediaTypeNames;
using System.Collections.Generic;

namespace WinFormsApp1
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            B1.Text = "0";

            num1 = 0;
            num2 = 0;

            sum = false;
            sub = false;
            mul = false;
            div = false;
            newNumber = false;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "1";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "1";
            }
            else
            {
                B1.Text += "1";
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "2";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "2";
            }
            else
            {
                B1.Text += "2";
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "3";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "3";
            }
            else
            {
                B1.Text += "3";
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "4";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "4";
            }
            else
            {
                B1.Text += "4";
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "5";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "5";
            }
            else
            {
                B1.Text += "5";
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "6";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "6";
            }
            else
            {
                B1.Text += "6";
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "7";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "7";
            }
            else
            {
                B1.Text += "7";
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "8";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "8";
            }
            else
            {
                B1.Text += "8";
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "9";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "9";
            }
            else
            {
                B1.Text += "9";
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "0";
                newNumber = false;
            }
            else if (B1.Text != "0")
            {
                B1.Text += "0";
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            if (newNumber)
            {
                B1.Text = "0.";
                newNumber = false;
            }
            else if (B1.Text == "0")
            {
                B1.Text = "0.";
            }
            else
            {
                int position = B1.Text.LastIndexOf("+");

                if (B1.Text.LastIndexOf("-") > position)
                    position = B1.Text.LastIndexOf("-");

                if (B1.Text.LastIndexOf("*") > position)
                    position = B1.Text.LastIndexOf("*");

                if (B1.Text.LastIndexOf("/") > position)
                    position = B1.Text.LastIndexOf("/");

                string currentNumber = B1.Text.Substring(position + 1);

                if (currentNumber == "")
                    B1.Text += "0.";
                else if (!currentNumber.Contains("."))
                    B1.Text += ".";
            }
        }
        double num1 = 0;
        double num2 = 0;
        bool sum = false;
        bool sub = false;
        bool mul = false;
        bool div = false;
        bool newNumber = false;

        private bool CalculatePending()
        {
            string text = B1.Text;
            int position = -1;

            if (sum)
                position = text.IndexOf("+");
            else if (sub)
                position = text.LastIndexOf("-");
            else if (mul)
                position = text.IndexOf("*");
            else if (div)
                position = text.IndexOf("/");

            if (position == -1 || position == text.Length - 1)
                return false;

            string secondNum = text.Substring(position + 1);
            num2 = Convert.ToDouble(secondNum);

            double result = 0;

            if (sum)
                result = num1 + num2;
            else if (sub)
                result = num1 - num2;
            else if (mul)
                result = num1 * num2;
            else if (div)
            {
                if (num2 == 0)
                {
                    MessageBox.Show("ERROR!");
                    B1.Text = "0";
                    num1 = 0;
                    sum = sub = mul = div = false;
                    return false;
                }

                result = num1 / num2;
            }

            B1.Text = result.ToString();
            num1 = result;

            sum = false;
            sub = false;
            mul = false;
            div = false;

            return true;
        }
        private bool CalculateExpression()
        {
            string expression = B1.Text;

            List<double> numbers = new List<double>();
            List<char> operations = new List<char>();

            int start = 0;
            int i = 0;

            while (i <= expression.Length)
            {
                bool isOperator = false;

                if (i < expression.Length)
                {
                    if (expression[i] == '+' || expression[i] == '-' ||
                        expression[i] == '*' || expression[i] == '/')
                    {
                        isOperator = true;
                    }
                }

                bool negativeSign = false;

                if (i < expression.Length && expression[i] == '-')
                {
                    if (i == 0 || expression[i - 1] == '+' ||
                        expression[i - 1] == '-' ||
                        expression[i - 1] == '*' ||
                        expression[i - 1] == '/')
                    {
                        negativeSign = true;
                    }
                }

                if (i == expression.Length || (isOperator && !negativeSign))
                {
                    if (i == start)
                        return false;

                    string current = expression.Substring(start, i - start);
                    numbers.Add(Convert.ToDouble(current));

                    if (i < expression.Length)
                        operations.Add(expression[i]);

                    start = i + 1;
                }

                i++;
            }

            int j = 0;

            while (j < operations.Count)
            {
                if (operations[j] == '*' || operations[j] == '/')
                {
                    double result;

                    if (operations[j] == '*')
                        result = numbers[j] * numbers[j + 1];
                    else
                    {
                        if (numbers[j + 1] == 0)
                        {
                            MessageBox.Show("ERROR!");
                            B1.Text = "0";
                            num1 = 0;
                            num2 = 0;
                            newNumber = false;
                            sum = sub = mul = div = false;
                            return false;
                        }

                        result = numbers[j] / numbers[j + 1];
                    }

                    numbers[j] = result;
                    numbers.RemoveAt(j + 1);
                    operations.RemoveAt(j);
                }
                else
                {
                    j++;
                }
            }

            double finalResult = numbers[0];

            j = 0;

            while (j < operations.Count)
            {
                if (operations[j] == '+')
                    finalResult += numbers[j + 1];
                else
                    finalResult -= numbers[j + 1];

                j++;
            }

            B1.Text = finalResult.ToString();
            num1 = finalResult;
            num2 = 0;

            sum = sub = mul = div = false;

            return true;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (B1.Text.EndsWith("+") || B1.Text.EndsWith("-") ||
                B1.Text.EndsWith("*") || B1.Text.EndsWith("/"))
                return;

            B1.Text += "+";
            newNumber = false;
        }
        private void button12_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0")
            {
                B1.Text = "-";
                newNumber = false;
                return;
            }

            if (B1.Text.EndsWith("-"))
                return;

            if (B1.Text.EndsWith("+") ||
                B1.Text.EndsWith("*") ||
                B1.Text.EndsWith("/"))
            {
                B1.Text += "-";
                newNumber = false;
                return;
            }

            B1.Text += "-";
            newNumber = false;
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0" || B1.Text == "-")
                return;

            if (B1.Text.EndsWith("+") || B1.Text.EndsWith("-") ||
                B1.Text.EndsWith("*") || B1.Text.EndsWith("/"))
                return;

            B1.Text += "*";
            newNumber = false;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (B1.Text == "0" || B1.Text == "-")
                return;

            if (B1.Text.EndsWith("+") || B1.Text.EndsWith("-") ||
                B1.Text.EndsWith("*") || B1.Text.EndsWith("/"))
                return;

            B1.Text += "/";
            newNumber = false;
        }


        private void button19_Click(object sender, EventArgs e)
        {
            if (B1.Text.Contains("+") ||
                B1.Text.Contains("*") ||
                B1.Text.Contains("/") ||
                B1.Text.IndexOf("-", 1) != -1)
            {
                if (CalculateExpression())
                {
                    newNumber = true;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {

            if (B1.Text.Length > 1 && !(B1.Text.Length == 2 && B1.Text.StartsWith("-")))
            {
                // نأخذ النص كاملاً ما عدا آخر حرف
                B1.Text = B1.Text.Substring(0, B1.Text.Length - 1);
            }
            else
            {
                // إذا تبقى حرف واحد فقط  ومسحناه  
                B1.Text = "0";
            }
            if (!B1.Text.Contains("+")) sum = false;
            if (!B1.Text.Contains("*")) mul = false;
            if (!B1.Text.Contains("/")) div = false;
            if (B1.Text.IndexOf("-", 1) == -1) sub = false;
            newNumber = false;
        }
        private void button3_Click(object sender, EventArgs e)
        {
            int position = B1.Text.LastIndexOf("+");

            if (B1.Text.LastIndexOf("-") > position)
                position = B1.Text.LastIndexOf("-");

            if (B1.Text.LastIndexOf("*") > position)
                position = B1.Text.LastIndexOf("*");

            if (B1.Text.LastIndexOf("/") > position)
                position = B1.Text.LastIndexOf("/");

            if (position == -1)
            {
                double num = Convert.ToDouble(B1.Text);
                B1.Text = (num / 100).ToString();
            }
            else
            {
                double first = Convert.ToDouble(B1.Text.Substring(0, position));
                double second = Convert.ToDouble(B1.Text.Substring(position + 1));

                char operation = B1.Text[position];

                if (operation == '+' || operation == '-')
                    second = first * second / 100;
                else
                    second = second / 100;

                B1.Text = B1.Text.Substring(0, position + 1) + second.ToString();
            }

            newNumber = false;
        }

        private void B1_Click(object sender, EventArgs e)
        {

        }
    }
}
