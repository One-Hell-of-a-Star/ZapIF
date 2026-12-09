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
            lblAtivos = new Label();
            lblSalvos = new Label();
            btnFigurinha = new Button();
            SuspendLayout();
            // 
            // lstContatos
            // 
            lstContatos.Font = new Font("Segoe UI", 11F);
            lstContatos.FormattingEnabled = true;
            lstContatos.ItemHeight = 20;
            lstContatos.Location = new Point(12, 37);
            lstContatos.Name = "lstContatos";
            lstContatos.Size = new Size(163, 164);
            lstContatos.TabIndex = 0;
            lstContatos.SelectedIndexChanged += lstContatos_SelectedIndexChanged;
            // 
            // pHistorico
            // 
            pHistorico.BackColor = Color.WhiteSmoke;
            pHistorico.Location = new Point(181, 12);
            pHistorico.Name = "pHistorico";
            pHistorico.Size = new Size(607, 394);
            pHistorico.TabIndex = 1;
            pHistorico.AutoScroll = true;
            // 
            // txtMensagem
            // 
            txtMensagem.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMensagem.Location = new Point(299, 415);
            txtMensagem.Name = "txtMensagem";
            txtMensagem.Size = new Size(408, 27);
            txtMensagem.TabIndex = 2;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.FromArgb(192, 255, 192);
            btnEnviar.FlatStyle = FlatStyle.Popup;
            btnEnviar.Font = new Font("Comic Sans MS", 10F, FontStyle.Bold);
            btnEnviar.Location = new Point(713, 412);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(75, 33);
            btnEnviar.TabIndex = 3;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // lstMemoria
            // 
            lstMemoria.Font = new Font("Segoe UI", 11F);
            lstMemoria.FormattingEnabled = true;
            lstMemoria.ItemHeight = 20;
            lstMemoria.Location = new Point(12, 251);
            lstMemoria.Name = "lstMemoria";
            lstMemoria.Size = new Size(163, 184);
            lstMemoria.TabIndex = 4;
            lstMemoria.SelectedIndexChanged += lstMemoria_SelectedIndexChanged;
            // 
            // lblAtivos
            // 
            lblAtivos.AutoSize = true;
            lblAtivos.Font = new Font("Segoe UI Semibold", 14F);
            lblAtivos.Location = new Point(12, 9);
            lblAtivos.Name = "lblAtivos";
            lblAtivos.Size = new Size(118, 25);
            lblAtivos.TabIndex = 5;
            lblAtivos.Text = "Seres Online";
            // 
            // lblSalvos
            // 
            lblSalvos.AutoSize = true;
            lblSalvos.Font = new Font("Segoe UI Semibold", 14F);
            lblSalvos.Location = new Point(14, 223);
            lblSalvos.Name = "lblSalvos";
            lblSalvos.Size = new Size(116, 25);
            lblSalvos.TabIndex = 6;
            lblSalvos.Text = "Seres Salvos";
            // 
            // btnFigurinha
            // 
            btnFigurinha.BackColor = Color.FromArgb(128, 128, 255);
            btnFigurinha.FlatStyle = FlatStyle.Popup;
            btnFigurinha.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFigurinha.Location = new Point(181, 413);
            btnFigurinha.Name = "btnFigurinha";
            btnFigurinha.Size = new Size(112, 32);
            btnFigurinha.TabIndex = 7;
            btnFigurinha.Text = "Figurinha";
            btnFigurinha.UseVisualStyleBackColor = false;
            btnFigurinha.Click += btnFigurinha_Click;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(255, 240, 232);
            ClientSize = new Size(800, 450);
            Controls.Add(btnFigurinha);
            Controls.Add(lblSalvos);
            Controls.Add(lblAtivos);
            Controls.Add(lstMemoria);
            Controls.Add(btnEnviar);
            Controls.Add(txtMensagem);
            Controls.Add(pHistorico);
            Controls.Add(lstContatos);
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            FormClosed += FormPrincipal_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstContatos;
        private FlowLayoutPanel pHistorico;
        private TextBox txtMensagem;
        private Button btnEnviar;
        private ListBox lstMemoria;
        private Label lblAtivos;
        private Label lblSalvos;
        private Button btnFigurinha;
    }
}
