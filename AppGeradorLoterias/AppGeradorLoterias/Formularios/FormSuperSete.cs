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
    public partial class FormSuperSete : Form
    {
        public List<int> NumerosDaSorte = new List<int>();

        public FormSuperSete()
        {
            InitializeComponent();
        }

        private void Comparacao(int par, int impar)
        {
            lbPar.Text = "PARES: " + par;
            lbImpar.Text = "ÍMPARES: " + impar;

            if (impar == 4 && par == 3)
            {
                lbClass.Text = "MUITO ALTO!";
                lbClass.ForeColor = Color.Green;
            }
            if (impar == 3 && par == 4)
            {
                lbClass.Text = "ALTO!";
                lbClass.ForeColor = Color.Green;
            }
            if (impar == 5 && par == 2)
            {
                lbClass.Text = "MÉDIO!";
                lbClass.ForeColor = Color.Orange;
            }
            if (impar == 2 && par == 5)
            {
                lbClass.Text = "BAIXO!";
                lbClass.ForeColor = Color.OrangeRed;
            }
            if (impar <= 1 && par >= 6)
            {
                lbClass.Text = "MUITO BAIXO!";
                lbClass.ForeColor = Color.Red;
            }
            if (impar >= 6 && par <= 1)
            {
                lbClass.Text = "MUITO BAIXO!";
                lbClass.ForeColor = Color.Red;
            }
        }

        public void GerarNumeros()
        {
            int numero = 0;
            int cont = 0;
            int qtdPar = 0;
            int qtdImpar = 0;
            Random radNum = new Random();
            NumerosDaSorte.Clear();

            while (cont < 7)
            {
                numero = radNum.Next(0, 10);
                if (!NumerosDaSorte.Contains(numero))
                {
                    NumerosDaSorte.Add(numero);
                    if (numero % 2 == 0) qtdPar++;
                    if (numero % 2 == 1) qtdImpar++;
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
