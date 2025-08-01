using System;
using System.Windows.Forms;

namespace CalculadoraCientifica
{
    public partial class Form1 : Form
    {
        double valor1 = 0, valor2 = 0;
        string operador = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void Boton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string texto = btn.Text;

            switch (texto)
            {
                case "C":
                    txtDisplay.Text = "0";
                    valor1 = valor2 = 0;
                    operador = "";
                    break;

                case "±":
                    if (double.TryParse(txtDisplay.Text, out double negativo))
                        txtDisplay.Text = (-negativo).ToString();
                    break;

                case ".":
                    if (!txtDisplay.Text.Contains("."))
                        txtDisplay.Text += ".";
                    break;

                case "+":
                case "-":
                case "*":
                case "/":
                case "x^y":
                    valor1 = Convert.ToDouble(txtDisplay.Text);
                    operador = texto;
                    txtDisplay.Text = "0";
                    break;

                case "=":
                    valor2 = Convert.ToDouble(txtDisplay.Text);
                    double resultado = 0;
                    switch (operador)
                    {
                        case "+": resultado = valor1 + valor2; break;
                        case "-": resultado = valor1 - valor2; break;
                        case "*": resultado = valor1 * valor2; break;
                        case "/": resultado = valor2 != 0 ? valor1 / valor2 : 0; break;
                        case "x^y": resultado = Math.Pow(valor1, valor2); break;
                    }
                    txtDisplay.Text = resultado.ToString("G6");
                    break;

                case "√":
                    if (double.TryParse(txtDisplay.Text, out double raiz))
                        txtDisplay.Text = Math.Sqrt(raiz).ToString("G6");
                    break;

                case "log":
                    if (double.TryParse(txtDisplay.Text, out double log))
                        txtDisplay.Text = Math.Log10(log).ToString("G6");
                    break;

                case "sin":
                    if (double.TryParse(txtDisplay.Text, out double sinVal))
                        txtDisplay.Text = Math.Sin(sinVal * Math.PI / 180).ToString("G6");
                    break;

                case "cos":
                    if (double.TryParse(txtDisplay.Text, out double cosVal))
                        txtDisplay.Text = Math.Cos(cosVal * Math.PI / 180).ToString("G6");
                    break;

                case "tan":
                    if (double.TryParse(txtDisplay.Text, out double tanVal))
                        txtDisplay.Text = Math.Tan(tanVal * Math.PI / 180).ToString("G6");
                    break;

                case "←":
                    if (txtDisplay.Text.Length > 1)
                        txtDisplay.Text = txtDisplay.Text[..^1];
                    else
                        txtDisplay.Text = "0";
                    break;

                default:
                    if (txtDisplay.Text == "0" || txtDisplay.Text == "Error")
                        txtDisplay.Text = texto;
                    else
                        txtDisplay.Text += texto;
                    break;
            }
        }
    }
}