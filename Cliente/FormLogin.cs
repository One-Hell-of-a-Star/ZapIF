using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZapEssencial;
using ZapEssencial.Protocolo;

namespace Cliente
{
    public partial class FormLogin : Form
    {
        private Servico servico;
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtApelido.Text))
            {
                MessageBox.Show("Apelido é obrigatório");
                return;
            }

            servico = new Servico(new RepositorioEmArquivo(txtApelido.Text, Path.Combine(AppContext.BaseDirectory, "Contatos")), Path.Combine("C:\\Users\\", Environment.UserName, "\\.ZapIF\\Servidor\\mensageiro\\canal")
                
                );
            try
            {
                servico.Logar(txtApelido.Text);
            }
            catch (ServidorOfflineException)
            {
                MessageBox.Show("Servidor está offline...");
                return;
            }

            FormPrincipal a = new FormPrincipal(servico, new Usuario(txtApelido.Text));
            a.Show();
            a.FormClosed += (s, args) => this.Close();
            this.Hide();
        }
    }
}
