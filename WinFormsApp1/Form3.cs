using WinFormsApp1;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        private PontoService pontoService;
        public Form3(PontoService pontoService) 
        {
            InitializeComponent();
            this.pontoService = pontoService;
            ListaDePromotores.Visible = true; // Esconde os detalhes até selecionar um item
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            AtualizarListaPromotores();
        }

        private void AtualizarListaPromotores()
        {
            ListaDePromotores.Items.Clear(); // Limpa antes de atualizar

            foreach (var promotor in Promotor.ListaPromotores)
            {
                ListaDePromotores.Items.Add(promotor.Usuario); // Adiciona nomes à lista
            }
        }

        private void ListaDePromotores_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ListaDePromotores.SelectedIndex >= 0)
            {
                var promotor = Promotor.ListaPromotores[ListaDePromotores.SelectedIndex];

                lblID.Text = $"ID: {promotor.ID}";
                lblUsuario.Text = $"Usuário: {promotor.Usuario}";
                lblSenha.Text = $"Senha: {promotor.Senha}"; // Cuidado ao exibir senhas!

                ListaDePromotores.Visible = true; // Exibe o GroupBox com os detalhes
            }
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void cadastrarPromotorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PontoService pontoService = new PontoService(); // Crie a instância do PontoService
            Form4 form4 = new Form4(pontoService); // Passe a instância para Form5
            form4.Show();
            this.Hide();
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PontoService pontoService = new PontoService(); // Crie a instância do PontoService
            Form1 form1 = new Form1(pontoService); // Passe a instância para Form5
            form1.Show();
            this.Hide();
        }

        private void dadosPromotorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PontoService pontoService = new PontoService(); // Crie a instância do PontoService
            Form5 form5 = new Form5(pontoService); // Passe a instância para Form5
            form5.Show();
            this.Hide();
        }

        private void Form3_Load_1(object sender, EventArgs e)
        {

        }

        private void Form3_Load_2(object sender, EventArgs e)
        {

        }
       
        private void horárioDePromotoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form7 form7 = new Form7(pontoService);
            form7.Show();
            this.Hide();
        }
    }
}

