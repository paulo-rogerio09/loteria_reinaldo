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
    public partial class FormQuina : Form
    {
        public List<int> NumerosDaSorte = new List<int>();
        public FormQuina()
        {
            InitializeComponent();
        }

        public void Comparacao(int par, int impar)
        {
            lbPar.Text = "PARES: " + par;
            lbImpar.Text = "ÍMPARES: " + impar;

            if (par == 2 && impar == 3) 
            { 
                lbClass.Text = "MUITO ALTO!"; lbClass.ForeColor = Color.Green; 
            }
            if (par == 3 && impar == 2) 
            { 
                lbClass.Text = "ALTO!"; lbClass.ForeColor = Color.Green; 
            }
            if (par == 4 && impar == 1) 
            { lbClass.Text = "MÉDIO!"; lbClass.ForeColor = Color.Orange; 
            }
            if (par == 1 && impar == 4)
            { 
                lbClass.Text = "BAIXO!"; lbClass.ForeColor = Color.OrangeRed;
            }
            if (par == 0 || impar == 0) 
            { 
                lbClass.Text = "MUITO BAIXO!"; lbClass.ForeColor = Color.Red; 
            }
        }

        public void GerarNumeros()
        {
            int numero = 0, cont = 0, qtdPar = 0, qtdImpar = 0;
            Random radNum = new Random();
            NumerosDaSorte.Clear();

            while (cont < 5)
            {
                numero = radNum.Next(1, 81);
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
