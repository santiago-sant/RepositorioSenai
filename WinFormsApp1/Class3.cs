
namespace WinFormsApp1
{
    public class PontoService
    {
        private List<string> registros = new List<string>(); // Inicializa a lista de registros

        public void RegistrarPonto(string tipo)
        {
            string dataHora = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            registros.Add($"{tipo}: {dataHora}");
        }

        public List<string> ObterRegistros()
        {
            return registros; // Retorna a lista de registros
        }
    }
}