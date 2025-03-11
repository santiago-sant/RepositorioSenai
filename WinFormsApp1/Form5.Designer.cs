namespace WinFormsApp1
{
    partial class Form5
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
            listViewDados = new ListView();
            button1 = new Button();
            SuspendLayout();
            // 
            // listViewDados
            // 
            listViewDados.BackColor = Color.Silver;
            listViewDados.Location = new Point(261, 120);
            listViewDados.Name = "listViewDados";
            listViewDados.Size = new Size(283, 179);
            listViewDados.TabIndex = 0;
            listViewDados.UseCompatibleStateImageBehavior = false;
            // 
            // button1
            // 
            button1.BackColor = Color.LightGray;
            button1.FlatStyle = FlatStyle.Popup;
            button1.Location = new Point(19, 390);
            button1.Name = "button1";
            button1.Size = new Size(86, 41);
            button1.TabIndex = 1;
            button1.Text = "Voltar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form5
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_03_09_at_12_28_01_PM;
            ClientSize = new Size(800, 450);
            Controls.Add(button1);
            Controls.Add(listViewDados);
            Name = "Form5";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form5";
            Load += Form5_Load;
            ResumeLayout(false);
        }

        #endregion

        private ListView listViewDados;
        private Button button1;
    }
}