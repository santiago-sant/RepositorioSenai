using System;

namespace WinFormsApp1
{

    public class Promotor
    {
        private string UsuarioPromotor { get; set; }
        private string SenhaPromotor { get; set; }
        private int IDPromotor { get; set; }



        public Promotor(string UsuarioP, string SenhaP, int IDP)
        {
            UsuarioPromotor = UsuarioP;
            SenhaPromotor = SenhaP;
            IDPromotor = IDP;
        }
    }

}
