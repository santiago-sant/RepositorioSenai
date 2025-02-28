namespace WinFormsApp1
{



    public partial class Form2 : Form
    {
        private Gerente gerente;

        public Form2(Gerente gerente)
        {
            InitializeComponent();
            this.gerente = gerente;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
        }

        private string GerarSenha()
        {
            Random rand = new Random();
            return rand.Next(1000, 9999).ToString(); // Gera um número aleatório de 4 dígitos e converte para string
        }

        private void btnGerarSenha_Click(object sender, EventArgs e)
        {


        }

        private void txtUsuario2_TextChanged(object sender, EventArgs e)
        {

            lblUsuario2.Visible = string.IsNullOrEmpty(txtUsuario2.Text);
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {
            lblID.Visible = string.IsNullOrEmpty(txtID.Text);
        }

        private void bntSenha1_Click(object sender, EventArgs e)
        {
           
        }

        private void bttSenha_Click(object sender, EventArgs e)
        {
            if (txtUsuario2.Text == gerente.Usuario && int.TryParse(txtID.Text, out int idDigitado) && gerente.VerificarID(idDigitado))
            {
                string novaSenha = GerarSenha();
                gerente.RedefinirSenha(novaSenha);

                MessageBox.Show($"Sua nova senha é: {novaSenha}", "Redefinição de Senha", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Usuário ou ID incorretos. Não foi possível gerar a nova senha.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }




}
