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
        private System.Windows.Forms.Timer timerUsuarios;
        private System.Windows.Forms.Timer timerMensagens;
        private bool atualizando;
        string contato;
        private readonly Servico servico;
        private readonly Usuario usuarioAtual;

        public FormPrincipal(Servico servico, Usuario usuarioAtual)
        {
            InitializeComponent();
            this.servico = servico;
            this.usuarioAtual = usuarioAtual;

            timerUsuarios = new System.Windows.Forms.Timer { Interval = 5000 };
            timerUsuarios.Tick += async (s, ev) => await AtualizarUsuariosAsync();
            timerUsuarios.Start();
            _ = AtualizarUsuariosAsync(); // primeira carga imediata

            this.FormClosing += (s, ev) => timerUsuarios.Stop();

            timerMensagens = new System.Windows.Forms.Timer { Interval = 500 };
            timerMensagens.Tick += async (s, ev) => await AtualizarMensagensAsync();
            timerMensagens.Start();
            _ = AtualizarMensagensAsync(); // primeira carga imediata

            this.FormClosing += (s, ev) => timerMensagens.Stop();
        }



        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnEnviar;
            //foreach (Mensagem m in servico.ObterHistorico())
              //  ExibirMens(m.Data, m.Remetente, m.Corpo);
        }

        private void btnEnviar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(contato))
            {
                MessageBox.Show("Selecione um contato");
                return;
            }
            try
            {
                servico.Enviar(txtMensagem.Text, usuarioAtual, contato);
                ExibirMens(DateTime.Now, usuarioAtual.Apelido, txtMensagem.Text);
                txtMensagem.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.StackTrace);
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

        private void ExibirFigu(DateTime dataHora, string remetente, Figurinha fig)
        {
            if (fig.Dados == null || fig.Dados.Length == 0)
            {
                return;
            }

            using var ms = new MemoryStream(fig.Dados);
            using var tempImage = Image.FromStream(ms);

            var novaImagem = new Bitmap(tempImage);

            Panel linhaContainer = new Panel
            {
                Width = pHistorico.Size.Width - 20,
                Height = 100,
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

            PictureBox flpTexto = new PictureBox
            {
                Image = novaImagem,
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

        private async Task AtualizarUsuariosAsync()
        {
            if (atualizando) return;   // evita chamadas sobrepostas
            atualizando = true;
            try
            {
                // roda fora da thread da UI, porque Listar() bloqueia
                string[] ativos = await Task.Run(() => servico.Listar());

                lstContatos.BeginUpdate();
                lstContatos.Items.Clear();
                lstContatos.Items.AddRange(ativos);
                lstContatos.Items.Remove(usuarioAtual.Apelido);
                lstContatos.EndUpdate();

                lstMemoria.BeginUpdate();
                lstMemoria.Items.Clear();
                lstMemoria.Items.AddRange(ativos);
                lstMemoria.Items.Remove(usuarioAtual.Apelido);
                lstMemoria.EndUpdate();
            }
            catch (ServidorOfflineException)
            {
                lstContatos.Items.Clear(); // servidor caiu
            }
            finally
            {
                atualizando = false;
            }
        }

        private async Task AtualizarMensagensAsync()
        {
            if (atualizando) return;   // evita chamadas sobrepostas
            atualizando = true;
            try
            {
                // roda fora da thread da UI, porque Listar() bloqueia
                Mensagem ?mensagem = await Task<Mensagem>.Run(() => servico.Receber());

                if(mensagem != null && mensagem is MensagemTexto)
                    ExibirMens(mensagem.Data, mensagem.Remetente, mensagem.Corpo);
                if (mensagem != null && mensagem is MensagemFigurinha)
                    ExibirFigu(mensagem.Data, mensagem.Remetente, ((MensagemFigurinha)mensagem).Fig);
            }
            catch (ServidorOfflineException)
            {
                lstContatos.Items.Clear(); // servidor caiu
            }
            finally
            {
                atualizando = false;
            }
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            servico.Sair();
        }

        private void lstContatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            contato = (lstContatos.SelectedItem ?? string.Empty).ToString();
            lstMemoria.ClearSelected();
        }

        private void lstMemoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            contato = (lstMemoria.SelectedItem ?? string.Empty).ToString();
            lstContatos.ClearSelected();
        }
    }
}
