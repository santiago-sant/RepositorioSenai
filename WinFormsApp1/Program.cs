namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            PontoService pontoService = new PontoService(); // Crie a instância do PontoService
            Form1 form1 = new Form1(pontoService); // Passe a instância para Form1
            Application.Run(form1); // Inicie a aplicação com Form1
        }
    }
}