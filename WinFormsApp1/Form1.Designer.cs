namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel2 = new Panel();
            label1 = new Label();
            txtUsuario = new TextBox();
            txtSenha = new TextBox();
            lblUsuario = new Label();
            lblSenha = new Label();
            lkSenha = new LinkLabel();
            bttEntrar = new Button();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDarkDark;
            panel1.Location = new Point(-3, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(804, 17);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(label1);
            panel2.Location = new Point(-3, 15);
            panel2.Name = "panel2";
            panel2.Size = new Size(804, 32);
            panel2.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, -7);
            label1.Name = "label1";
            label1.Size = new Size(85, 38);
            label1.TabIndex = 2;
            label1.Text = "Login";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(241, 174);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(301, 27);
            txtUsuario.TabIndex = 2;
            txtUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(241, 288);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(301, 27);
            txtSenha.TabIndex = 3;
            txtSenha.UseSystemPasswordChar = true;
            txtSenha.TextChanged += txtSenha_TextChanged;
            // 
            // lblUsuario
            // 
            lblUsuario.BackColor = SystemColors.ControlLightLight;
            lblUsuario.Enabled = false;
            lblUsuario.Location = new Point(254, 177);
            lblUsuario.Name = "lblUsuario";
            lblUsuario.Size = new Size(59, 20);
            lblUsuario.TabIndex = 4;
            lblUsuario.Text = "Usuário";
            lblUsuario.TextChanged += txtUsuario_TextChanged;
            // 
            // lblSenha
            // 
            lblSenha.BackColor = SystemColors.ControlLightLight;
            lblSenha.Enabled = false;
            lblSenha.Location = new Point(254, 291);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(49, 20);
            lblSenha.TabIndex = 5;
            lblSenha.Text = "Senha";
            lblSenha.TextChanged += txtSenha_TextChanged;
            lblSenha.Click += txtSenha_TextChanged;
            // 
            // lkSenha
            // 
            lkSenha.AutoSize = true;
            lkSenha.Location = new Point(254, 326);
            lkSenha.Name = "lkSenha";
            lkSenha.Size = new Size(117, 20);
            lkSenha.TabIndex = 6;
            lkSenha.TabStop = true;
            lkSenha.Text = "Esqueci a senha ";
            lkSenha.LinkClicked += linkLabel1_LinkClicked;
            // 
            // bttEntrar
            // 
            bttEntrar.BackColor = SystemColors.ControlDark;
            bttEntrar.Location = new Point(689, 384);
            bttEntrar.Name = "bttEntrar";
            bttEntrar.Size = new Size(87, 48);
            bttEntrar.TabIndex = 7;
            bttEntrar.Text = "Entrar";
            bttEntrar.UseVisualStyleBackColor = false;
            bttEntrar.Click += bttEntrar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bttEntrar);
            Controls.Add(lkSenha);
            Controls.Add(lblSenha);
            Controls.Add(lblUsuario);
            Controls.Add(txtSenha);
            Controls.Add(txtUsuario);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private TextBox txtUsuario;
        private TextBox txtSenha;
        private Label lblUsuario;
        private Label lblSenha;
        private LinkLabel lkSenha;
        private Button bttEntrar;
    }
}
