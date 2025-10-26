using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGeradorLoterias.Formularios
{
    public partial class FormLotoMania : Form
    {
        public List<int> NumerosDaSorte = new List<int>();

        public FormLotoMania()
        {
            InitializeComponent();
        }

        public void Comparacao(int par, int impar)
        {
            lbPar.Text = "PARES: " + par;
            lbImpar.Text = "ÍMPARES: " + impar;

            if (par == impar)
            {
                lbClass.Text = "MUITO ALTO!";
                lbClass.ForeColor = Color.Green;
            }
            else if (par - impar == 2 || impar - par == 2)
            {
                lbClass.Text = "ALTO!";
                lbClass.ForeColor = Color.Green;
            }
            else if (par - impar == 4 || impar - par == 4)
            {
                lbClass.Text = "MÉDIO!";
                lbClass.ForeColor = Color.Orange;
            }
            else if (par - impar == 6 || impar - par == 6)
            {
                lbClass.Text = "BAIXO!";
                lbClass.ForeColor = Color.OrangeRed;
            }
            else
            {
                lbClass.Text = "MUITO BAIXO!";
                lbClass.ForeColor = Color.Red;
            }
        }

        public void GerarNumeros()
        {
            int numero = 0, cont = 0, qtdPar = 0, qtdImpar = 0;
            Random radNum = new Random();
            NumerosDaSorte.Clear();

            while (cont < 50)
            {
                numero = radNum.Next(0, 100);
                if (!NumerosDaSorte.Contains(numero))
                {
                    NumerosDaSorte.Add(numero);
                    if (numero % 2 == 0) qtdPar++; else qtdImpar++;
                    cont++;
                }
            }

            NumerosDaSorte = NumerosDaSorte.OrderBy(n => n).ToList();
            Comparacao(qtdPar, qtdImpar);
            dgvNumeros.DataSource = NumerosDaSorte.Select(n => new { Numero = n }).ToList();
        }

        public void LimparTabela()
        {
            NumerosDaSorte.Clear();
            dgvNumeros.DataSource = NumerosDaSorte.Select(n => new { Numero = n }).ToList();
        }

        private void btGerar_Click(object sender, EventArgs e)
        {
            GerarNumeros();
        }

        private void btLimpar_Click(object sender, EventArgs e)
        {
            LimparTabela();
            lbClass.Text = "CLASSIFICAÇÃO";
            lbPar.Text = "PARES";
            lbImpar.Text = "ÍMPARES";
        }
    }
}
