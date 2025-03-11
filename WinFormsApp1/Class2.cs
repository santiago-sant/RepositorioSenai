using System;

public class Promotor
{
    private static int contador = 1;
    public string Usuario { get; private set; }
    public string Senha { get; private set; }
    public string ID { get; private set; }


    public static List<Promotor> ListaPromotores { get; private set; } = new List<Promotor>();

    public Promotor(string usuario, string senha)
    {
        Usuario = usuario;
        Senha = senha;
        ID = "P" + contador.ToString("D4"); // Exemplo de ID: P0001, P0002...
        contador++;

        ListaPromotores.Add(this); // Adiciona o promotor na lista
    }

    public void RedefinirSenha(string novaSenhaPromotor)
    {
        if (string.IsNullOrWhiteSpace(novaSenhaPromotor))
            throw new ArgumentException("A nova senha não pode ser vazia.");

        Senha = novaSenhaPromotor;
    }
   
    public bool VerificarSenhaPromotor(string senhaDigitada)
    {
        return Senha == senhaDigitada;
    }

    public bool VerificarID(string idPromotor)
    {
        return ID == idPromotor;
    }
}