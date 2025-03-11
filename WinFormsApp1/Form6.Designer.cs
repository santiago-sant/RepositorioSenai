namespace WinFormsApp1
{
    partial class Form6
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
            btnSaida = new Button();
            btnEntrada = new Button();
            buttonVoltar = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnSaida
            // 
            btnSaida.BackColor = Color.Silver;
            btnSaida.FlatStyle = FlatStyle.Popup;
            btnSaida.Location = new Point(479, 214);
            btnSaida.Name = "btnSaida";
            btnSaida.Size = new Size(84, 48);
            btnSaida.TabIndex = 0;
            btnSaida.Text = "Saida";
            btnSaida.UseVisualStyleBackColor = false;
            btnSaida.Click += btnSaida_Click;
            // 
            // btnEntrada
            // 
            btnEntrada.BackColor = Color.Silver;
            btnEntrada.FlatStyle = FlatStyle.Popup;
            btnEntrada.Location = new Point(225, 214);
            btnEntrada.Name = "btnEntrada";
            btnEntrada.Size = new Size(84, 48);
            btnEntrada.TabIndex = 1;
            btnEntrada.Text = "Entrada";
            btnEntrada.UseVisualStyleBackColor = false;
            btnEntrada.Click += btnEntrada_Click;
            // 
            // buttonVoltar
            // 
            buttonVoltar.BackColor = Color.Silver;
            buttonVoltar.FlatStyle = FlatStyle.Popup;
            buttonVoltar.Location = new Point(26, 395);
            buttonVoltar.Name = "buttonVoltar";
            buttonVoltar.Size = new Size(69, 34);
            buttonVoltar.TabIndex = 2;
            buttonVoltar.Text = "Sair";
            buttonVoltar.UseVisualStyleBackColor = false;
            buttonVoltar.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(310, 80);
            label1.Name = "label1";
            label1.Size = new Size(181, 24);
            label1.TabIndex = 3;
            label1.Text = "Registro de Ponto";
            label1.Click += label1_Click;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_03_09_at_12_28_01_PM;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(buttonVoltar);
            Controls.Add(btnEntrada);
            Controls.Add(btnSaida);
            Name = "Form6";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form6";
            Load += Form6_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSaida;
        private Button btnEntrada;
        private Button buttonVoltar;
        private Label label1;
    }
}