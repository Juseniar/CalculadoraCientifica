using System;
using System.Windows.Forms;

namespace CalculadoraCientifica
{
    public partial class Form1 : Form
    {
        double valor1 = 0;
        string operacion = "";
        bool nuevaOperacion = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void AgregarNumero(string numero)
        {
            if (txtDisplay.Text == "0" || nuevaOperacion)
            {
                txtDisplay.Text = numero;
                nuevaOperacion = false;
            }
            else
            {
                txtDisplay.Text += numero;
            }
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            AgregarNumero(b.Text);
        }

        private void btnOperacion_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            valor1 = double.Parse(txtDisplay.Text);
            operacion = b.Text;
            nuevaOperacion = true;
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            double valor2;
            if (!double.TryParse(txtDisplay.Text, out valor2)) return;

            double resultado = 0;

            switch (operacion)
            {
                case "+": resultado = valor1 + valor2; break;
                case "-": resultado = valor1 - valor2; break;
                case "x": resultado = valor1 * valor2; break;
                case "÷": resultado = valor2 != 0 ? valor1 / valor2 : 0; break;
                case "x^y": resultado = Math.Pow(valor1, valor2); break;
                default: return;
            }

            txtDisplay.Text = resultado.ToString();
            nuevaOperacion = true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDisplay.Text = "0";
            valor1 = 0;
            operacion = "";
        }

        private void btnPunto_Click (object sender, EventArgs e)
        {
            if (!txtDisplay.Text.Contains("."))
                txtDisplay.Text += ".";
        }

        private void btnSigno_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
            {
                txtDisplay.Text = (-valor).ToString();
            }
        }

        private void btnRetroceso_Click (object sender, EventArgs e)
        {
                       if (txtDisplay.Text.Length > 1)
            {
                txtDisplay.Text = txtDisplay.Text.Substring(0, txtDisplay.Text.Length - 1);
            }
                       else
            {
                txtDisplay.Text = "0";

            }
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
                txtDisplay.Text = Math.Sqrt(valor).ToString();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
               txtDisplay.Text = Math.Log10(valor).ToString();
        }

        private void btnSin_click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
                txtDisplay.Text = Math.Sin(valor * Math.PI / 180).ToString();
        }

        private void btnCos_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
                txtDisplay.Text = Math.Cos(valor * Math.PI / 180).ToString();
        }

        private void btnTan_Click(object sender, EventArgs e)
        {
            double valor;
            if (double.TryParse(txtDisplay.Text, out valor))
                txtDisplay.Text = Math.Tan(valor * Math.PI / 180).ToString();
        }

    }
}
