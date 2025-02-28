namespace WinFormsApp1
{
    using System;

    public class Gerente
    {
        public string Usuario { get; private set; } // Permite apenas leitura externa
        public string Senha { get; set; }
        public int ID { get; private set; }

        public Gerente(string usuario, string senha, int id)
        {
            Usuario = usuario;
            Senha = senha;
            ID = id;
        }

        // Método para verificar se a senha informada está correta
        public bool VerificarSenha(string senhaDigitada)
        {
            return Senha == senhaDigitada;
        }

        // Método para redefinir a senha
        public void RedefinirSenha(string novaSenha)
        {
            if (string.IsNullOrWhiteSpace(novaSenha))
                throw new ArgumentException("A nova senha não pode ser vazia.");

            Senha = novaSenha;
        }

        // Método para verificar se o ID está correto
        public bool VerificarID(int idDigitado)
        {
            return ID == idDigitado;
        }
    }
}


