namespace Cliente
{
    partial class FormPrincipal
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
            lstContatos = new ListBox();
            pHistorico = new FlowLayoutPanel();
            txtMensagem = new TextBox();
            btnEnviar = new Button();
            lstMemoria = new ListBox();
            SuspendLayout();
            // 
            // lstContatos
            // 
            lstContatos.FormattingEnabled = true;
            lstContatos.ItemHeight = 15;
            lstContatos.Location = new Point(12, 12);
            lstContatos.Name = "lstContatos";
            lstContatos.Size = new Size(163, 199);
            lstContatos.TabIndex = 0;
            // 
            // pHistorico
            // 
            pHistorico.AutoScroll = true;
            pHistorico.Location = new Point(181, 12);
            pHistorico.Name = "pHistorico";
            pHistorico.Size = new Size(607, 394);
            pHistorico.TabIndex = 1;
            // 
            // txtMensagem
            // 
            txtMensagem.Location = new Point(181, 413);
            txtMensagem.Name = "txtMensagem";
            txtMensagem.Size = new Size(526, 23);
            txtMensagem.TabIndex = 2;
            // 
            // btnEnviar
            // 
            btnEnviar.Location = new Point(713, 412);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(75, 23);
            btnEnviar.TabIndex = 3;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = true;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // lstMemoria
            // 
            lstMemoria.FormattingEnabled = true;
            lstMemoria.ItemHeight = 15;
            lstMemoria.Location = new Point(12, 236);
            lstMemoria.Name = "lstMemoria";
            lstMemoria.Size = new Size(163, 199);
            lstMemoria.TabIndex = 4;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstMemoria);
            Controls.Add(btnEnviar);
            Controls.Add(txtMensagem);
            Controls.Add(pHistorico);
            Controls.Add(lstContatos);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstContatos;
        private FlowLayoutPanel pHistorico;
        private TextBox txtMensagem;
        private Button btnEnviar;
        private ListBox lstMemoria;
    }
}