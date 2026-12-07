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
using ZapEssencial.Mensagens;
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

        private async void btnLogar_ClickAsync(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtApelido.Text))
            {
                MessageBox.Show("Apelido é obrigatório");
                return;
            }
           
            servico = new Servico("\\.ZapIF\\Servidor\\mensageiro\\canal", Path.Combine(AppContext.BaseDirectory, "Contatos", txtApelido.Text));

            try
            {
                servico.Logar(txtApelido.Text);
            }
            catch (ServidorOfflineException ex)
            {
                MessageBox.Show("Servidor está offline...\n\n" + ex.Message);
                return;
            }
            catch(UsuarioEmUsoException)
            {
                MessageBox.Show("Apelido já foi usado...\n\n");
                return;
            }

            FormPrincipal a = new FormPrincipal(servico, new Usuario(txtApelido.Text));
            a.Show();
            a.FormClosed += (s, args) => this.Close();
            this.Hide();
        }
    }
}
