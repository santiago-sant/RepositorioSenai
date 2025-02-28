namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private Gerente gerente;

        public Form1()
        {
            InitializeComponent();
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

            if (txtUsuario.Text == gerente.Usuario && gerente.VerificarSenha(txtSenha.Text))
            {
                MessageBox.Show("Senha correta! Bem-vindo!");
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos. Tente novamente.");
                
               
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form2 form2 = new Form2(gerente);
            form2.Show();
        }
    }
}
