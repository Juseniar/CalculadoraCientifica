using System;
using System.Windows.Forms;

namespace CalculadoraCientifica
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtDisplay;

        // Botones numéricos y de operación
        private System.Windows.Forms.Button[] btnNumeros = new System.Windows.Forms.Button[10];
        private System.Windows.Forms.Button btnPunto, btnSigno, btnRetroceso, btnClear, btnIgual;
        private System.Windows.Forms.Button btnSuma, btnResta, btnMult, btnDiv, btnPotencia;
        private System.Windows.Forms.Button btnRaiz, btnLog, btnSin, btnCos, btnTan;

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
            this.components = new System.ComponentModel.Container();
            this.txtDisplay = new System.Windows.Forms.TextBox();
            this.SuspendLayout();

            // txtDisplay
            this.txtDisplay.Font = new System.Drawing.Font("Segoe UI", 20F);
            this.txtDisplay.Location = new System.Drawing.Point(20, 20);
            this.txtDisplay.Name = "txtDisplay";
            this.txtDisplay.ReadOnly = true;
            this.txtDisplay.Size = new System.Drawing.Size(350, 43);
            this.txtDisplay.TabIndex = 0;
            this.txtDisplay.Text = "0";
            this.txtDisplay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;

            // Crear botones del 0 al 9
            for (int i = 0; i <= 9; i++)
            {
                btnNumeros[i] = new System.Windows.Forms.Button();
                btnNumeros[i].Text = i.ToString();
                btnNumeros[i].Name = "btn" + i;
                btnNumeros[i].Size = new System.Drawing.Size(50, 50);
                btnNumeros[i].Click += new System.EventHandler(this.btnNumero_Click);
            }

            // Otros botones
            btnPunto = CrearBoton(".", "btnPunto", btnPunto_Click);
            btnSigno = CrearBoton("±", "btnSigno", btnSigno_Click);
            btnRetroceso = CrearBoton("←", "btnRetroceso", btnRetroceso_Click);
            btnClear = CrearBoton("C", "btnClear", btnClear_Click);
            btnIgual = CrearBoton("=", "btnIgual", btnIgual_Click);
            btnSuma = CrearBoton("+", "btnSuma", btnOperacion_Click);
            btnResta = CrearBoton("-", "btnResta", btnOperacion_Click);
            btnMult = CrearBoton("*", "btnMult", btnOperacion_Click);
            btnDiv = CrearBoton("/", "btnDiv", btnOperacion_Click);
            btnPotencia = CrearBoton("x^y", "btnPotencia", btnOperacion_Click);
            btnRaiz = CrearBoton("√", "btnRaiz", btnRaiz_Click);
            btnLog = CrearBoton("log", "btnLog", btnLog_Click);
            btnSin = CrearBoton("sin", "btnSin", btnSin_Click);
            btnCos = CrearBoton("cos", "btnCos", btnCos_Click);
            btnTan = CrearBoton("tan", "btnTan", btnTan_Click);

            // Posicionar los botones en una grilla simple (ejemplo manual)
            int startX = 20, startY = 80, espacio = 60;

            int[,] posicionNumeros = {
                {1, 3}, {2, 3}, {3, 3},
                {4, 2}, {5, 2}, {6, 2},
                {7, 1}, {8, 1}, {9, 1},
                {0, 4}
            };

            for (int i = 0; i < posicionNumeros.GetLength(0); i++)
            {
                int num = posicionNumeros[i, 0];
                int col = posicionNumeros[i, 1];
                btnNumeros[num].Location = new System.Drawing.Point(startX + (col * espacio), startY + (i / 3 * espacio));
                this.Controls.Add(btnNumeros[num]);
            }

            // Posicionar botones adicionales
            btnPunto.Location = new System.Drawing.Point(startX + (1 * espacio), startY + (4 * espacio));
            btnSigno.Location = new System.Drawing.Point(startX + (0 * espacio), startY + (4 * espacio));
            btnIgual.Location = new System.Drawing.Point(startX + (2 * espacio), startY + (4 * espacio));
            btnClear.Location = new System.Drawing.Point(startX + (3 * espacio), startY + (0 * espacio));
            btnRetroceso.Location = new System.Drawing.Point(startX + (2 * espacio), startY + (0 * espacio));
            btnSuma.Location = new System.Drawing.Point(startX + (3 * espacio), startY + (1 * espacio));
            btnResta.Location = new System.Drawing.Point(startX + (3 * espacio), startY + (2 * espacio));
            btnMult.Location = new System.Drawing.Point(startX + (3 * espacio), startY + (3 * espacio));
            btnDiv.Location = new System.Drawing.Point(startX + (3 * espacio), startY + (4 * espacio));
            btnPotencia.Location = new System.Drawing.Point(startX + (4 * espacio), startY + (0 * espacio));
            btnRaiz.Location = new System.Drawing.Point(startX + (4 * espacio), startY + (1 * espacio));
            btnLog.Location = new System.Drawing.Point(startX + (4 * espacio), startY + (2 * espacio));
            btnSin.Location = new System.Drawing.Point(startX + (4 * espacio), startY + (3 * espacio));
            btnCos.Location = new System.Drawing.Point(startX + (4 * espacio), startY + (4 * espacio));
            btnTan.Location = new System.Drawing.Point(startX + (5 * espacio), startY + (4 * espacio));

            // Agregar controles
            this.Controls.Add(txtDisplay);
            this.Controls.AddRange(new Control[] {
                btnPunto, btnSigno, btnRetroceso, btnClear, btnIgual,
                btnSuma, btnResta, btnMult, btnDiv, btnPotencia,
                btnRaiz, btnLog, btnSin, btnCos, btnTan
            });

            // Form
            this.ClientSize = new System.Drawing.Size(500, 400);
            this.Name = "Form1";
            this.Text = "Calculadora Científica";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnSin_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private Button CrearBoton(string texto, string nombre, EventHandler clickEvento)
        {
            Button b = new Button();
            b.Text = texto;
            b.Name = nombre;
            b.Size = new System.Drawing.Size(50, 50);
            b.Click += clickEvento;
            return b;
        }
    }
}