using System;
using System.Collections.Generic;
using System.Globalization;

namespace NumericIntegrationWinForms
{
    public class MathExpression
    {
        private List<string> rpn;

        public MathExpression(string expression)
        {
            List<string> tokens = Tokenize(expression);
            rpn = ToRpn(tokens);
        }

        public double Evaluate(double x)
        {
            Stack<double> stack = new Stack<double>();

            foreach (string token in rpn)
            {
                double value;
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                {
                    stack.Push(value);
                }
                else if (token == "x")
                {
                    stack.Push(x);
                }
                else if (IsOperator(token))
                {
                    double b = stack.Pop();
                    double a = stack.Pop();
                    stack.Push(ApplyOperator(token, a, b));
                }
                else
                {
                    double arg = stack.Pop();
                    stack.Push(ApplyFunction(token, arg));
                }
            }

            if (stack.Count != 1)
                throw new Exception("Ошибка вычисления выражения.");

            return stack.Pop();
        }

        private static List<string> Tokenize(string expr)
        {
            List<string> tokens = new List<string>();
            expr = expr.Replace(" ", "").ToLowerInvariant();
            int i = 0;

            while (i < expr.Length)
            {
                char c = expr[i];
                if (char.IsDigit(c) || c == '.' || c == ',')
                {
                    int start = i;
                    while (i < expr.Length && (char.IsDigit(expr[i]) || expr[i] == '.' || expr[i] == ','))
                        i++;
                    string number = expr.Substring(start, i - start).Replace(',', '.');
                    tokens.Add(number);
                }
                else if (char.IsLetter(c))
                {
                    int start = i;
                    while (i < expr.Length && char.IsLetter(expr[i]))
                        i++;
                    string name = expr.Substring(start, i - start);
                    tokens.Add(name);
                }
                else if ("+-*/^()".IndexOf(c) >= 0)
                {
                    tokens.Add(c.ToString());
                    i++;
                }
                else
                {
                    throw new Exception("Недопустимый символ: " + c);
                }
            }
            return tokens;
        }

        private static List<string> ToRpn(List<string> tokens)
        {
            List<string> output = new List<string>();
            Stack<string> stack = new Stack<string>();

            foreach (string token in tokens)
            {
                double value;
                if (double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out value) || token == "x")
                {
                    output.Add(token);
                }
                else if (IsFunction(token))
                {
                    stack.Push(token);
                }
                else if (IsOperator(token))
                {
                    while (stack.Count > 0 && IsOperator(stack.Peek()) && Precedence(stack.Peek()) >= Precedence(token))
                    {
                        output.Add(stack.Pop());
                    }
                    stack.Push(token);
                }
                else if (token == "(")
                {
                    stack.Push(token);
                }
                else if (token == ")")
                {
                    while (stack.Count > 0 && stack.Peek() != "(")
                    {
                        output.Add(stack.Pop());
                    }
                    if (stack.Count == 0)
                        throw new Exception("Скобки не согласованы.");
                    stack.Pop();
                    if (stack.Count > 0 && IsFunction(stack.Peek()))
                        output.Add(stack.Pop());
                }
                else
                {
                    throw new Exception("Неизвестный токен: " + token);
                }
            }

            while (stack.Count > 0)
            {
                string top = stack.Pop();
                if (top == "(" || top == ")")
                    throw new Exception("Скобки не согласованы.");
                output.Add(top);
            }

            return output;
        }

        private static bool IsOperator(string token)
        {
            return token == "+" || token == "-" || token == "*" || token == "/" || token == "^";
        }

        private static int Precedence(string op)
        {
            if (op == "+" || op == "-") return 1;
            if (op == "*" || op == "/") return 2;
            if (op == "^") return 3;
            return 0;
        }

        private static bool IsFunction(string token)
        {
            return token == "sin" || token == "cos" || token == "tan" ||
                   token == "exp" || token == "ln" || token == "sqrt" || token == "abs";
        }

        private static double ApplyOperator(string op, double a, double b)
        {
            if (op == "+") return a + b;
            if (op == "-") return a - b;
            if (op == "*") return a * b;
            if (op == "/") return a / b;
            if (op == "^") return Math.Pow(a, b);
            throw new Exception("Неизвестный оператор: " + op);
        }

        private static double ApplyFunction(string func, double x)
        {
            if (func == "sin") return Math.Sin(x);
            if (func == "cos") return Math.Cos(x);
            if (func == "tan") return Math.Tan(x);
            if (func == "exp") return Math.Exp(x);
            if (func == "ln") return Math.Log(x);
            if (func == "sqrt") return Math.Sqrt(x);
            if (func == "abs") return Math.Abs(x);
            throw new Exception("Неизвестная функция: " + func);
        }
    }
}
