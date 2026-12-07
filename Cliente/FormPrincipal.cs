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
        private bool atualizandoU,atualizandoM;
        string contato;
        private readonly Servico servico;
        private readonly Usuario usuarioAtual;
        private readonly List<Mensagem> historicoMensagens = new();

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
                string texto = txtMensagem.Text;
                servico.Enviar(texto, usuarioAtual, contato);

                var msg = new MensagemTexto(texto, usuarioAtual, DateTime.Now) { Destino = contato };
                historicoMensagens.Add(msg);

                ExibirMens(msg.Data, msg.Remetente, msg.Corpo);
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

            balao.Left = remetente == usuarioAtual.Apelido ? 270 : 30;
            flpHora.Left = remetente == usuarioAtual.Apelido ? 270 : 30;
            flpHora.Top = balao.Bottom + 5;

            pHistorico.ScrollControlIntoView(linhaContainer);
        }

        private void ExibirFigu(DateTime dataHora, string remetente, Figurinha fig)
        {
            if (fig.Dados == null || fig.Dados.Length == 0)
                return;

            Image imagem;
            try
            {
                // o stream precisa ficar aberto enquanto a imagem estiver em uso (GIF animado)
                var ms = new MemoryStream(fig.Dados);
                imagem = Image.FromStream(ms);
            }
            catch (ArgumentException)
            {
                return; // dados que não são imagem
            }

            const int lado = 160;
            double escala = Math.Min(1.0, Math.Min((double)lado / imagem.Width, (double)lado / imagem.Height));
            Size tamanho = new Size(Math.Max(1, (int)(imagem.Width * escala)),
                                    Math.Max(1, (int)(imagem.Height * escala)));

            Panel linhaContainer = new Panel
            {
                Width = pHistorico.Size.Width - 20,
                Height = tamanho.Height + 60,
                Padding = new Padding(5)
            };

            Panel balao = new Panel
            {
                BackColor = Color.FromArgb(230, 235, 240),
                Size = new Size(tamanho.Width + 20, tamanho.Height + 20)
            };

            PictureBox figura = new PictureBox
            {
                Image = imagem,
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = tamanho,
                Location = new Point(10, 10)
            };

            Label flpHora = new Label
            {
                Text = $"{remetente} || {dataHora:HH:mm}",
                ForeColor = Color.BlueViolet,
                Font = new Font("Tahoma", 7.5f),
                AutoSize = true
            };

            balao.Controls.Add(figura);
            linhaContainer.Controls.Add(balao);
            linhaContainer.Controls.Add(flpHora);
            pHistorico.Controls.Add(linhaContainer);

            balao.Left = remetente == usuarioAtual.Apelido ? 270 : 30;
            flpHora.Left = remetente == usuarioAtual.Apelido ? 270 : 30;
            flpHora.Top = balao.Bottom + 5;

            pHistorico.ScrollControlIntoView(linhaContainer);
        }

        private async Task AtualizarUsuariosAsync()
        {
            if (atualizandoU) return;   // evita chamadas sobrepostas
            atualizandoU = true;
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
                atualizandoU = false;
            }
        }

        private async Task AtualizarMensagensAsync()
        {
            if (atualizandoM) return;   // evita chamadas sobrepostas
            atualizandoM = true;
            try
            {
                // roda fora da thread da UI, porque Listar() bloqueia
                List<Mensagem> mensagens = await Task<Mensagem>.Run(() => servico.Receber());

                foreach (var mensagem in mensagens)
                {
                    if (mensagem == null) continue;

                    historicoMensagens.Add(mensagem);

                    if (!PertenceAConversaAtual(mensagem))
                        continue;

                    if (mensagem is MensagemTexto txt)
                        ExibirMens(txt.Data, txt.Remetente, txt.Corpo);
                    else if (mensagem is MensagemFigurinha fig)
                        ExibirFigu(fig.Data, fig.Remetente, fig.Fig);
                }
            }
            catch (ServidorOfflineException)
            {
                lstContatos.Items.Clear(); // servidor caiu
            }
            finally
            {
                atualizandoM = false;
            }
        }

        private bool PertenceAConversaAtual(Mensagem m)
        {
            if (m == null || string.IsNullOrEmpty(contato))
                return false;

            bool enviadaPorMimParaContato =
                m.Remetente == usuarioAtual.Apelido && m.Destino == contato;

            bool recebidaDoContatoParaMim =
                m.Remetente == contato && m.Destino == usuarioAtual.Apelido;

            return enviadaPorMimParaContato || recebidaDoContatoParaMim;
        }

        private void RenderizarConversaAtual()
        {
            pHistorico.SuspendLayout();
            pHistorico.Controls.Clear();

            foreach (var mensagem in historicoMensagens)
            {
                if (!PertenceAConversaAtual(mensagem))
                    continue;

                if (mensagem is MensagemTexto txt)
                    ExibirMens(txt.Data, txt.Remetente, txt.Corpo);
                else if (mensagem is MensagemFigurinha fig)
                    ExibirFigu(fig.Data, fig.Remetente, fig.Fig);
            }

            pHistorico.ResumeLayout();
        }

        private void FormPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            servico.Sair();
        }

        

        private void lstContatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstContatos.SelectedItem == null) return;

            contato = lstContatos.SelectedItem.ToString();
            lstMemoria.ClearSelected();
            RenderizarConversaAtual();
        }

        private void lstMemoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMemoria.SelectedItem == null) return;

            contato = lstMemoria.SelectedItem.ToString();
            lstContatos.ClearSelected();
            RenderizarConversaAtual();
        }

        private void btnFigurinha_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(contato))
            {
                MessageBox.Show("Selecione um contato");
                return;
            }

            using var dialogo = new OpenFileDialog
            {
                Title = "Escolha uma figurinha",
                Filter = "Imagens (*.gif;*.jpg;*.png)|*.gif;*.jpg;*.png"
            };
            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                byte[] dados = File.ReadAllBytes(dialogo.FileName);

                // confirma que o arquivo é mesmo uma imagem
                try
                {
                    using var ms = new MemoryStream(dados);
                    using var teste = Image.FromStream(ms);
                }
                catch (ArgumentException)
                {
                    MessageBox.Show("O arquivo selecionado não é uma imagem válida.");
                    return;
                }

                var figu = new Figurinha
                {
                    Extensao = Path.GetExtension(dialogo.FileName),
                    Dados = dados
                };

                var msgFigu = new MensagemFigurinha(usuarioAtual, DateTime.Now, figu) { Destino = contato };
                historicoMensagens.Add(msgFigu);
                servico.Figurinha(figu, usuarioAtual, contato);
                ExibirFigu(DateTime.Now, usuarioAtual.Apelido, figu);
            }
            catch (ArgumentException ex) // extensão não permitida / 500 KB estourado
            {
                MessageBox.Show(ex.Message);
            }
            catch (ServidorOfflineException ex)
            {
                MessageBox.Show("Servidor está offline...\n\n" + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
