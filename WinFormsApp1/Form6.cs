using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using System;
using System.Windows.Forms;
using WinFormsApp1;

namespace WinFormsApp1
{
    public partial class Form6 : Form
    {
        private PontoService pontoService = new PontoService(); // Inicializa o pontoService

        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // Código opcional para carregar ao iniciar o Form6
        }

        // Registra o ponto de entrada
        private void btnEntrada_Click(object sender, EventArgs e)
        {
            pontoService.RegistrarPonto("Entrada");
            MessageBox.Show("Ponto de Entrada registrado!", "Confirmação");
            Form1 form1 = new Form1(pontoService); // Passe a instância para Form5
            form1.Show();
            this.Close();
        }

        // Registra o ponto de saída
        private void btnSaida_Click(object sender, EventArgs e)
        {
            pontoService.RegistrarPonto("Saída");
            MessageBox.Show("Ponto de Saída registrado!", "Confirmação");
           
            Form1 form1 = new Form1(pontoService); // Passe a instância para Form5
            form1.Show();
            this.Close();
        }

        // Abre o Form7 e passa o pontoService para exibir os registros
        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
