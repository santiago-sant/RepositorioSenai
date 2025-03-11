namespace WinFormsApp1
{
    partial class Form4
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
            Usuario = new TextBox();
            Senha = new TextBox();
            ConfirmarP = new Button();
            lblCadastro = new Label();
            button1 = new Button();
            ID = new TextBox();
            SuspendLayout();
            // 
            // Usuario
            // 
            Usuario.BackColor = Color.LightGray;
            Usuario.Location = new Point(244, 151);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(317, 27);
            Usuario.TabIndex = 0;
            Usuario.Text = "Usuário";
            // 
            // Senha
            // 
            Senha.BackColor = Color.LightGray;
            Senha.Location = new Point(241, 225);
            Senha.Name = "Senha";
            Senha.Size = new Size(320, 27);
            Senha.TabIndex = 1;
            Senha.Text = "Senha";
            // 
            // ConfirmarP
            // 
            ConfirmarP.BackColor = Color.Silver;
            ConfirmarP.FlatStyle = FlatStyle.Popup;
            ConfirmarP.Location = new Point(304, 300);
            ConfirmarP.Name = "ConfirmarP";
            ConfirmarP.Size = new Size(155, 29);
            ConfirmarP.TabIndex = 2;
            ConfirmarP.Text = "Confirmar";
            ConfirmarP.UseVisualStyleBackColor = false;
            // 
            // lblCadastro
            // 
            lblCadastro.AutoSize = true;
            lblCadastro.BackColor = Color.Transparent;
            lblCadastro.Font = new Font("Arial", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCadastro.ForeColor = Color.White;
            lblCadastro.Location = new Point(304, 86);
            lblCadastro.Name = "lblCadastro";
            lblCadastro.Size = new Size(181, 21);
            lblCadastro.TabIndex = 3;
            lblCadastro.Text = "Cadastrar Promotor";
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(24, 384);
            button1.Name = "button1";
            button1.Size = new Size(87, 44);
            button1.TabIndex = 4;
            button1.Text = "Sair ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // ID
            // 
            ID.Location = new Point(241, 225);
            ID.Name = "ID";
            ID.Size = new Size(320, 27);
            ID.TabIndex = 5;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_03_09_at_12_28_01_PM;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(lblCadastro);
            Controls.Add(ConfirmarP);
            Controls.Add(Senha);
            Controls.Add(Usuario);
            Controls.Add(ID);
            Name = "Form4";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form4";
            Load += Form4_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Usuario;
        private Button ConfirmarP;
        private Label lblCadastro;
        private Button button1;
        private TextBox ID;
        public TextBox Senha;
    }
}