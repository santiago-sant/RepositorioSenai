using System;
using WinFormsApp1;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form5 : Form
    {
        private PontoService pontoService;
        public Form5(PontoService pontoService)
        {
            InitializeComponent();
            this.pontoService = pontoService;

            // Configuração das colunas do ListView
            listViewDados.View = View.Details;
            listViewDados.FullRowSelect = true;

            // Adiciona as colunas ao ListView
            listViewDados.Columns.Add("ID", 50);
            listViewDados.Columns.Add("Usuário", 150);
            listViewDados.Columns.Add("Senha", 150);

            CarregarDados();
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }


        private void CarregarDados()
        {
            // Limpa o ListView antes de adicionar novos dados
            listViewDados.Items.Clear();

            // Adiciona os dados de cada promotor cadastrado
            foreach (var promotor in Promotor.ListaPromotores)
            {
                ListViewItem item = new ListViewItem(promotor.ID.ToString());
                item.SubItems.Add(promotor.Usuario);
                item.SubItems.Add(promotor.Senha); // CUIDADO! Melhor não exibir senha diretamente


                listViewDados.Items.Add(item);
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(pontoService);
            form3.Show();
            this.Hide();
        }
    }
}