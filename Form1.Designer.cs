using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraCientifica
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtDisplay;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.txtDisplay.Location = new System.Drawing.Point(12, 12);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.Size = new System.Drawing.Size(400, 39);
            this.txtDisplay.TabIndex = 0;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            string[] botones = {
                "7", "8", "9", "/", "sin",
                "4", "5", "6", "*", "cos",
                "1", "2", "3", "-", "tan",
                "0", ".", "±", "+", "=",
                "C", "√", "log", "x^y", "←"
            };

            int x = 12, y = 60, contador = 0;
            for (int i = 0; i < botones.Length; i++)
            {
                Button btn = new Button();
                btn.Text = botones[i];
                btn.Font = new Font("Segoe UI", 12F);
                btn.Size = new Size(75, 50);
                btn.Location = new Point(x, y);
                btn.Name = "btn" + botones[i].Replace("^", "").Replace("√", "Sqrt");
                btn.Click += new EventHandler(Boton_Click);
                this.Controls.Add(btn);

                contador++;
                x += 80;
                if (contador == 5)
                {
                    contador = 0;
                    x = 12;
                    y += 55;
                }
            }

            this.ClientSize = new System.Drawing.Size(430, 400);
            this.Controls.Add(this.txtDisplay);
            this.Name = "Form1";
            this.Text = "Calculadora Científica";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}