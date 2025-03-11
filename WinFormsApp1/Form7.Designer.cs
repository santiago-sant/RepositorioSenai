namespace WinFormsApp1
{
    partial class Form7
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
            buttonFechar = new Button();
            listViewRegistros = new ListView();
            SuspendLayout();
            // 
            // buttonFechar
            // 
            buttonFechar.BackColor = Color.Silver;
            buttonFechar.FlatStyle = FlatStyle.Popup;
            buttonFechar.Location = new Point(25, 382);
            buttonFechar.Name = "buttonFechar";
            buttonFechar.Size = new Size(95, 45);
            buttonFechar.TabIndex = 2;
            buttonFechar.Text = "Voltar";
            buttonFechar.UseVisualStyleBackColor = false;
            buttonFechar.Click += buttonFechar_Click;
            // 
            // listViewRegistros
            // 
            listViewRegistros.BackColor = Color.Silver;
            listViewRegistros.Location = new Point(223, 117);
            listViewRegistros.Name = "listViewRegistros";
            listViewRegistros.Size = new Size(350, 229);
            listViewRegistros.TabIndex = 3;
            listViewRegistros.UseCompatibleStateImageBehavior = false;
            listViewRegistros.View = View.Details;
            listViewRegistros.SelectedIndexChanged += listView1_SelectedIndexChanged;
            // 
            // Form7
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.WhatsApp_Image_2025_03_09_at_12_28_01_PM;
            ClientSize = new Size(800, 450);
            Controls.Add(listViewRegistros);
            Controls.Add(buttonFechar);
            Name = "Form7";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form7";
            ResumeLayout(false);
        }

        #endregion
        private Button buttonFechar;
        private ListView listViewRegistros;
    }
}