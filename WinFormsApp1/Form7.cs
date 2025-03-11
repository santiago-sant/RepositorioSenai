using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form7 : Form
    {
        private PontoService pontoService;

        // Construtor corrigido para inicializar corretamente o pontoService
        public Form7(PontoService pontoService)
        {
            InitializeComponent(); // Inicializa os componentes de UI (ex: ListView)

            this.pontoService = pontoService; // Armazena a instância de pontoService
            listViewRegistros.View = View.Details; // Define a exibição do ListView
            listViewRegistros.Columns.Add("Tipo de Ponto", 150);
            listViewRegistros.Columns.Add("Data/Hora", 150);
            AtualizarLista(); // Atualiza
        }

        // Método para atualizar o ListView com os registros de ponto
        private void AtualizarLista()
        {
            listViewRegistros.Items.Clear(); // Limpa o ListView
            foreach (var registro in pontoService.ObterRegistros())
            {
                var item = new ListViewItem(registro.Split(':')[0]); // Tipo de ponto
                item.SubItems.Add(registro.Split(':')[1].Trim()); // Data/Hora
                listViewRegistros.Items.Add(item); // Adiciona o item ao ListView
            }
        }

        // Evento de seleção do ListView (caso queira utilizar)
        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Código para manipulação de evento de seleção, se necessário
        }

        private void buttonFechar_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3(pontoService);
            form3.Show();
            this.Hide();
        }
    }
}
