namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Gerente gerente;
        private Promotor promotor;
        private PontoService pontoService;

        public Form1(PontoService pontoService)
        {
            InitializeComponent();
            this.pontoService = pontoService;
            gerente = new Gerente("admin", "1234", 1); // Gerente padrão para teste
        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            lblUsuario.Visible = string.IsNullOrEmpty(txtUsuario.Text);
        }

        private void txtSenha_TextChanged(object sender, EventArgs e)
        {
            lblSenha.Visible = string.IsNullOrEmpty(txtSenha.Text);
        }

        private void bttEntrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsuario.Text) || string.IsNullOrEmpty(txtSenha.Text))
            {
                MessageBox.Show("Por favor, preencha ambos os campos.");
                return;
            }

            // Verifica login do Gerente
            if (txtUsuario.Text == gerente.Usuario && gerente.VerificarSenha(txtSenha.Text))
            {
                Form3 form3 = new Form3(pontoService);
                form3.Show();
                this.Hide();
                return; // Sai do método para não verificar o promotor
            }

            promotor = Promotor.ListaPromotores.FirstOrDefault(p => p.Usuario == txtUsuario.Text);

            if (promotor != null && promotor.VerificarSenhaPromotor(txtSenha.Text))
            {
                Form6 formPonto = new Form6();
                formPonto.Show();
                this.Hide();
                return; // Sai do método após login bem-sucedido
            }

            // Se chegou até aqui, nenhum login foi aceito
            MessageBox.Show("Usuário ou senha incorretos. Tente novamente.");
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 form2 = new Form2(gerente,promotor);
            form2.Show();
        }
    }
}