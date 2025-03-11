namespace WinFormsApp1
{
    partial class Form2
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
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            txtUsuario2 = new TextBox();
            txtID = new TextBox();
            lblUsuario2 = new Label();
            lblID = new Label();
            bttSenha = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(label1);
            panel1.Location = new Point(-1, 15);
            panel1.Name = "panel1";
            panel1.Size = new Size(804, 32);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlDark;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(0, -6);
            label1.Name = "label1";
            label1.Size = new Size(231, 38);
            label1.TabIndex = 2;
            label1.Text = "Recuperar senha ";
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDarkDark;
            panel2.Location = new Point(0, -1);
            panel2.Name = "panel2";
            panel2.Size = new Size(804, 17);
            panel2.TabIndex = 1;
            // 
            // txtUsuario2
            // 
            txtUsuario2.Location = new Point(242, 145);
            txtUsuario2.Name = "txtUsuario2";
            txtUsuario2.Size = new Size(301, 27);
            txtUsuario2.TabIndex = 2;
            txtUsuario2.TextChanged += txtUsuario2_TextChanged;
            // 
            // txtID
            // 
            txtID.Location = new Point(242, 267);
            txtID.Name = "txtID";
            txtID.Size = new Size(301, 27);
            txtID.TabIndex = 3;
            txtID.TextChanged += txtID_TextChanged;
            // 
            // lblUsuario2
            // 
            lblUsuario2.AutoSize = true;
            lblUsuario2.BackColor = Color.White;
            lblUsuario2.Enabled = false;
            lblUsuario2.Location = new Point(258, 148);
            lblUsuario2.Name = "lblUsuario2";
            lblUsuario2.Size = new Size(59, 20);
            lblUsuario2.TabIndex = 4;
            lblUsuario2.Text = "Usuário";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.BackColor = Color.White;
            lblID.Enabled = false;
            lblID.Location = new Point(258, 271);
            lblID.Name = "lblID";
            lblID.Size = new Size(24, 20);
            lblID.TabIndex = 5;
            lblID.Text = "ID";
            // 
            // bttSenha
            // 
            bttSenha.BackColor = SystemColors.ControlDark;
            bttSenha.Location = new Point(355, 357);
            bttSenha.Name = "bttSenha";
            bttSenha.Size = new Size(87, 48);
            bttSenha.TabIndex = 6;
            bttSenha.Text = "Gerar";
            bttSenha.UseVisualStyleBackColor = false;
            bttSenha.Click += bttSenha_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bttSenha);
            Controls.Add(lblID);
            Controls.Add(lblUsuario2);
            Controls.Add(txtID);
            Controls.Add(txtUsuario2);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += Form2_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label1;
        private TextBox txtUsuario2;
        private TextBox txtID;
        private Label lblUsuario2;
        private Label lblID;
        private Button bttSenha;
    }
}