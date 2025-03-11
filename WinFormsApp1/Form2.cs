namespace WinFormsApp1
{



    public partial class Form2 : Form
    {
        private Gerente gerente;
        private Promotor promotor;

        public Form2(Gerente gerente, Promotor promotor)
        {
            InitializeComponent();
            this.gerente = gerente;
            this.promotor = promotor;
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
            string usuarioDigitado = txtUsuario2.Text;
            string idDigitado = txtID.Text; // Mantém como string porque o ID do Promotor é string

            // Verifica se é o Gerente
            if (usuarioDigitado == gerente.Usuario && int.TryParse(idDigitado, out int idNum) && gerente.VerificarID(idNum))
            {
                string novaSenha = GerarSenha();
                gerente.RedefinirSenha(novaSenha);

                MessageBox.Show($"Sua nova senha é: {novaSenha}", "Redefinição de Senha", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Verifica se é o Promotor
            Promotor promotorEncontrado = Promotor.ListaPromotores.FirstOrDefault(p => p.Usuario == usuarioDigitado && p.ID == idDigitado);

            if (promotorEncontrado != null)
            {
                string novaSenha = GerarSenha();
                promotorEncontrado.RedefinirSenha(novaSenha);

                MessageBox.Show($"Sua nova senha é: {novaSenha}", "Redefinição de Senha", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Se nenhum usuário for encontrado
            MessageBox.Show("Usuário ou ID incorretos. Não foi possível gerar a nova senha.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }




}
