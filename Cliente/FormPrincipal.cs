using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZapEssencial.Mensagens;
using ZapEssencial;
using ZapEssencial.Protocolo;


namespace Cliente
{
    public partial class FormPrincipal : Form
    {
        private readonly Servico servico;
        private readonly Usuario usuarioAtual;

        public FormPrincipal(Servico servico, Usuario usuarioAtual)
        {
            InitializeComponent();
            this.servico = servico;
            this.usuarioAtual = usuarioAtual;
        }



        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnEnviar;
            foreach (Mensagem m in servico.ObterHistorico())
                ExibirMens(m.Data, m.Remetente, m.Corpo);
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            try
            {
                servico.Enviar(txtMensagem.Text, usuarioAtual, "lstContatos.SelectedItem.ToString()");
                ExibirMens(DateTime.Now, usuarioAtual.Apelido, txtMensagem.Text);
                txtMensagem.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ExibirMens(DateTime dataHora, string remetente, string conteudo)
        {

            Panel linhaContainer = new Panel
            {
                Width = pHistorico.Size.Width - 20,
                Height = 80,
                //AutoSize = true,
                Padding = new Padding(5)
            };

            Panel balao = new Panel
            {
                BackColor = Color.FromArgb(230, 235, 240),
                AutoSize = true,
                Padding = new Padding(10),
                MaximumSize = new Size((int)(linhaContainer.Width * 0.7), 0),
                MinimumSize = new Size((int)(linhaContainer.Width * 0.1f), 10),
            };

            Label flpTexto = new Label
            {
                Text = conteudo,
                ForeColor = Color.Black,
                Font = new Font("Tahoma", 9.5f),
                Cursor = Cursors.Default,
                AutoSize = true,
                MaximumSize = new Size(balao.MaximumSize.Width - 20, 0)
            };

            Label flpHora = new Label
            {
                Text = $"{remetente} || {dataHora:HH:mm}",
                ForeColor = Color.BlueViolet,
                Font = new Font("Tahoma", 7.5f),
                AutoSize = true
            };

            balao.Controls.Add(flpTexto);
            linhaContainer.Controls.Add(balao);
            linhaContainer.Controls.Add(flpHora);

            pHistorico.Controls.Add(linhaContainer);
            linhaContainer.PerformLayout();

            balao.Left = 300;
            flpHora.Left = 300;
            flpHora.Top = balao.Bottom + 5;

            pHistorico.ScrollControlIntoView(linhaContainer);
        }
    }
}
