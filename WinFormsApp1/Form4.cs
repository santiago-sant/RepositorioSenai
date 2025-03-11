using System;
using WinFormsApp1;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form4 : Form
    {
        PontoService pontoService;
        public Form4(PontoService pontoService)
        {
            InitializeComponent();
            this.pontoService = pontoService;
            ConfirmarP.Click += ConfirmarCadastro;
            Usuario.Enter += TextBox_Enter;
            Senha.Enter += TextBox_Enter;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // Código a ser executado quando o formulário carregar (se necessário)
        }

        private void ConfirmarCadastro(object sender, EventArgs e)
        {
            string usuario = Usuario.Text;
            string senha = Senha.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Promotor novoPromotor = new Promotor(usuario, senha);
            Promotor.ListaPromotores.Add(novoPromotor);

            MessageBox.Show($"Cadastro realizado com sucesso!\nID Gerado: {novoPromotor.ID}",
                "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            Usuario.Clear();
            Senha.Clear();
            ID.Clear();
            Usuario.Focus();
        }

        private void TextBox_Enter(object sender, EventArgs e)
        {
            if (sender is TextBox textBox && textBox != ID && !string.IsNullOrEmpty(textBox.Text))
            {
                textBox.Clear();
            }
        }

        private void ConfirmarP_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Form3 MenuGerente = new Form3(pontoService);
            MenuGerente.Show();
            this.Hide();
        }
    }
}