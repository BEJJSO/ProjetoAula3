using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjetoAula3
{
    public partial class Form2 : Form
    {
        public delegate void ResultadoHandler(string texto);
        public event ResultadoHandler EnviarResultado;

        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            cmbOperacao.Items.Add("Somar");
            cmbOperacao.Items.Add("Subtrair");
            cmbOperacao.Items.Add("Multiplicar");
            cmbOperacao.Items.Add("Dividir");

            cmbOperacao.SelectedIndex = 0;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double a, b, resultado = 0;

            if (!double.TryParse(txtA.Text, out a) || !double.TryParse(txtB.Text, out b))
            {
                MessageBox.Show("Valores inválidos!");
                return;
            }

            string operacao = cmbOperacao.SelectedItem.ToString();

            switch (operacao)
            {
                case "Somar":
                    resultado = a + b;
                    break;

                case "Subtrair":
                    resultado = a - b;
                    break;

                case "Multiplicar":
                    resultado = a * b;
                    break;

                case "Dividir":
                    if (b == 0)
                    {
                        MessageBox.Show("Não pode dividir por zero!");
                        return;
                    }
                    resultado = a / b;
                    break;
            }

            string simbolo = "";

            switch (operacao)
            {
                case "Somar": simbolo = "+"; break;
                case "Subtrair": simbolo = "-"; break;
                case "Multiplicar": simbolo = "*"; break;
                case "Dividir": simbolo = "/"; break;
            }

            string texto = $"{a} {simbolo} {b} = {resultado}";

            MessageBox.Show("Resultado: " + resultado);

            // envia para o Form1
            EnviarResultado?.Invoke(texto);

            this.Close();
        
    }
    }
}
