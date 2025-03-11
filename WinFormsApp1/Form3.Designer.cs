namespace WinFormsApp1
{
    partial class Form3
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            sairToolStripMenuItem = new ToolStripMenuItem();
            opçõesDeAdminToolStripMenuItem = new ToolStripMenuItem();
            cadastrarPromotorToolStripMenuItem = new ToolStripMenuItem();
            dadosPromotorToolStripMenuItem = new ToolStripMenuItem();
            horárioDePromotoresToolStripMenuItem = new ToolStripMenuItem();
            ListaDePromotores = new ListBox();
            lblID = new Label();
            lblSenha = new Label();
            lblUsuario = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.Silver;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem, opçõesDeAdminToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sairToolStripMenuItem });
            menuToolStripMenuItem.Font = new Font("Arial Narrow", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            menuToolStripMenuItem.Image = Properties.Resources.icone_menu_aberto;
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(83, 26);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // sairToolStripMenuItem
            // 
            sairToolStripMenuItem.BackColor = Color.Silver;
            sairToolStripMenuItem.Image = Properties.Resources.Icone_casa;
            sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            sairToolStripMenuItem.Size = new Size(122, 26);
            sairToolStripMenuItem.Text = "Sair";
            sairToolStripMenuItem.Click += sairToolStripMenuItem_Click;
            // 
            // opçõesDeAdminToolStripMenuItem
            // 
            opçõesDeAdminToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cadastrarPromotorToolStripMenuItem, dadosPromotorToolStripMenuItem, horárioDePromotoresToolStripMenuItem });
            opçõesDeAdminToolStripMenuItem.Font = new Font("Arial Narrow", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            opçõesDeAdminToolStripMenuItem.Image = Properties.Resources.icone_engrenagem;
            opçõesDeAdminToolStripMenuItem.Name = "opçõesDeAdminToolStripMenuItem";
            opçõesDeAdminToolStripMenuItem.Size = new Size(157, 26);
            opçõesDeAdminToolStripMenuItem.Text = "Opções Gerente";
            // 
            // cadastrarPromotorToolStripMenuItem
            // 
            cadastrarPromotorToolStripMenuItem.BackColor = Color.Silver;
            cadastrarPromotorToolStripMenuItem.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            cadastrarPromotorToolStripMenuItem.Image = Properties.Resources.icone_novo_usuario;
            cadastrarPromotorToolStripMenuItem.Name = "cadastrarPromotorToolStripMenuItem";
            cadastrarPromotorToolStripMenuItem.Size = new Size(254, 26);
            cadastrarPromotorToolStripMenuItem.Text = "Cadastrar Promotor ";
            cadastrarPromotorToolStripMenuItem.Click += cadastrarPromotorToolStripMenuItem_Click;
            // 
            // dadosPromotorToolStripMenuItem
            // 
            dadosPromotorToolStripMenuItem.BackColor = Color.Silver;
            dadosPromotorToolStripMenuItem.Font = new Font("Arial", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dadosPromotorToolStripMenuItem.Image = Properties.Resources.icones_dados_do_usuario;
            dadosPromotorToolStripMenuItem.Name = "dadosPromotorToolStripMenuItem";
            dadosPromotorToolStripMenuItem.Size = new Size(254, 26);
            dadosPromotorToolStripMenuItem.Text = "Dados Promotor";
            dadosPromotorToolStripMenuItem.Click += dadosPromotorToolStripMenuItem_Click;
            // 
            // horárioDePromotoresToolStripMenuItem
            // 
            horárioDePromotoresToolStripMenuItem.BackColor = Color.Silver;
            horárioDePromotoresToolStripMenuItem.Image = Properties.Resources.relogio;
            horárioDePromotoresToolStripMenuItem.Name = "horárioDePromotoresToolStripMenuItem";
            horárioDePromotoresToolStripMenuItem.Size = new Size(254, 26);
            horárioDePromotoresToolStripMenuItem.Text = "Horário de Promotores";
            horárioDePromotoresToolStripMenuItem.Click += horárioDePromotoresToolStripMenuItem_Click;
            // 
            // ListaDePromotores
            // 
            ListaDePromotores.BackColor = Color.Silver;
            ListaDePromotores.FormattingEnabled = true;
            ListaDePromotores.Items.AddRange(new object[] { "Promotor" });
            ListaDePromotores.Location = new Point(273, 111);
            ListaDePromotores.Name = "ListaDePromotores";
            ListaDePromotores.Size = new Size(252, 224);
            ListaDePromotores.TabIndex = 1;
            ListaDePromotores.SelectedIndexChanged += ListaDePromotores_SelectedIndexChanged;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(290, 153);
            lblID.Name = "lblID";
            lblID.Size = new Size(23, 20);
            lblID.TabIndex = 2;
            lblID.Text = "as";
            lblID.TextChanged += ListaDePromotores_SelectedIndexChanged;
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(290, 190);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(26, 20);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "da";
            lblSenha.TextChanged += ListaDePromotores_SelectedIndexChanged;
            // 
            // lblUsuario
            // 
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(287, 153);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(0, 20);
            lblUsuario.TabIndex = 4;
            lblUsuario.TextChanged += ListaDePromotores_SelectedIndexChanged;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_03_09_at_12_28_01_PM;
            ClientSize = new Size(800, 450);
            Controls.Add(lblUsuario);
            Controls.Add(ListaDePromotores);
            Controls.Add(menuStrip1);
            Controls.Add(lblSenha);
            Controls.Add(lblID);
            MainMenuStrip = menuStrip1;
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form3";
            Load += Form3_Load_2;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem telaInicialToolStripMenuItem;
        private ToolStripMenuItem opçõesDeAdminToolStripMenuItem;
        private ToolStripMenuItem cadastrarPromotorToolStripMenuItem;
        private ToolStripMenuItem dadosPromotorToolStripMenuItem;
        private ToolStripMenuItem sairToolStripMenuItem;
        private ListBox ListaDePromotores;
        private Label lblID;
        private Label lblSenha;
        private Label lblUsuario;
        private GroupBox groupBox1;
        private ToolStripMenuItem horárioDePromotoresToolStripMenuItem;
    }
}