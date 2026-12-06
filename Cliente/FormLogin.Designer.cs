namespace Cliente
{
    partial class FormLogin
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
            lblApelido = new Label();
            txtApelido = new TextBox();
            btnLogar = new Button();
            SuspendLayout();
            // 
            // lblApelido
            // 
            lblApelido.AutoSize = true;
            lblApelido.Location = new Point(12, 9);
            lblApelido.Name = "lblApelido";
            lblApelido.Size = new Size(48, 15);
            lblApelido.TabIndex = 0;
            lblApelido.Text = "Apelido";
            // 
            // txtApelido
            // 
            txtApelido.Location = new Point(66, 9);
            txtApelido.Name = "txtApelido";
            txtApelido.Size = new Size(192, 23);
            txtApelido.TabIndex = 1;
            // 
            // btnLogar
            // 
            btnLogar.Location = new Point(12, 38);
            btnLogar.Name = "btnLogar";
            btnLogar.Size = new Size(246, 23);
            btnLogar.TabIndex = 2;
            btnLogar.Text = "Logar";
            btnLogar.UseVisualStyleBackColor = true;
            btnLogar.Click += btnLogar_ClickAsync;
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(270, 73);
            Controls.Add(btnLogar);
            Controls.Add(txtApelido);
            Controls.Add(lblApelido);
            Name = "FormLogin";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblApelido;
        private TextBox txtApelido;
        private Button btnLogar;
    }
}