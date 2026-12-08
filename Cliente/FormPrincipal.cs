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
        private readonly Dictionary<string, bool> historicoAntigo = new();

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

            this.Text = usuarioAtual.Apelido;
        }



        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnEnviar;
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
                Text = $"{remetente} || {(dataHora.Date == DateTime.Today ? dataHora.ToString("HH:mm") : dataHora.ToString("dd/MM HH:mm"))}",
                ForeColor = Color.BlueViolet,
                Font = new Font("Tahoma", 7.5f),
                AutoSize = true
            };

            balao.Controls.Add(flpTexto);
            linhaContainer.Controls.Add(balao);
            linhaContainer.Controls.Add(flpHora);

            pHistorico.Controls.Add(linhaContainer);
            linhaContainer.PerformLayout();

            balao.Left = remetente == usuarioAtual.Apelido ? linhaContainer.Width - (30 + balao.Width) : 30;
            flpHora.Left = remetente == usuarioAtual.Apelido ? linhaContainer.Width - (30 + balao.Width) : 30;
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
                Text = $"{remetente} || {(dataHora.Date == DateTime.Today ? dataHora.ToString("HH:mm") : dataHora.ToString("dd/MM HH:mm"))}",
                ForeColor = Color.BlueViolet,
                Font = new Font("Tahoma", 7.5f),
                AutoSize = true
            };

            balao.Controls.Add(figura);
            linhaContainer.Controls.Add(balao);
            linhaContainer.Controls.Add(flpHora);
            pHistorico.Controls.Add(linhaContainer);

            balao.Left = remetente == usuarioAtual.Apelido ? linhaContainer.Width - (30 + balao.Width) : 30;
            flpHora.Left = remetente == usuarioAtual.Apelido ? linhaContainer.Width - (30 + balao.Width) : 30;
            flpHora.Top = balao.Bottom + 5;

            pHistorico.ScrollControlIntoView(linhaContainer);
        }

        private void ExibirSistema(DateTime dataHora, string texto)
        {
            Panel linhaContainer = new Panel
            {
                Width = pHistorico.Size.Width - 20,
                Height = 60,
                //AutoSize = true,
                Padding = new Padding(5)
            };
            
            Label aviso = new Label
            {
                Text = $"{texto} ({dataHora:HH:mm})",
                ForeColor = Color.Gray,
                Font = new Font("Tahoma", 8f, FontStyle.Italic),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Width = pHistorico.Size.Width - 20,
                Height = 30
            };
            linhaContainer.Controls.Add(aviso);
            pHistorico.Controls.Add(linhaContainer);
            pHistorico.ScrollControlIntoView(linhaContainer);
        }

        private void CarregarMemoria()
        {
            string[] salvos = servico.ListarContatosComHistorico()
                .Where(n => n != usuarioAtual.Apelido)
                .OrderBy(n => n)
                .ToArray();

            // só refaz a lstMemorias se mudou, para não perder a seleção
            if (lstMemoria.Items.Cast<string>().SequenceEqual(salvos)) return;

            lstMemoria.BeginUpdate();
            lstMemoria.Items.Clear();
            lstMemoria.Items.AddRange(salvos);
            lstMemoria.EndUpdate();
        }
        private async Task AtualizarUsuariosAsync()
        {
            if (atualizandoU) return;
            atualizandoU = true;
            try
            {
                // roda fora da thread da UI, porque Listar() demora
                string[] ativos = await Task.Run(() => servico.Listar());

                foreach(string ativo in ativos)
                {
                    historicoAntigo.TryAdd(ativo, false);
                }

                string[] novos = ativos
                .Where(n => n != usuarioAtual.Apelido)
                .ToArray();

                if (lstContatos.Items.Cast<string>().SequenceEqual(novos))
                    return;

                string? selecionado = lstContatos.SelectedItem?.ToString();

                lstContatos.BeginUpdate();
                lstContatos.Items.Clear();
                lstContatos.Items.AddRange(novos);

                if (selecionado != null)
                {
                    int indice = lstContatos.Items.IndexOf(selecionado);
                    if (indice >= 0)
                        lstContatos.SelectedIndex = indice;
                }
                lstContatos.EndUpdate();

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
            if (atualizandoM) return;
            atualizandoM = true;
            try
            {
                // roda fora da thread da UI, porque Receber também demora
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
                    else if (mensagem is MensagemSistema sis)
                        ExibirSistema(sis.Data, sis.Corpo);
                }

                CarregarMemoria();
            }
            catch (ServidorOfflineException)
            {
                lstContatos.Items.Clear();
            }
            finally
            {
                atualizandoM = false;
            }
        }

        private void AbrirConversa(string nome)
        {
            if (nome == contato && historicoAntigo.TryGetValue(nome, out bool jaCarregado) && jaCarregado)
                return;

            contato = nome;

            if (!historicoAntigo.TryGetValue(nome, out bool carregado) || !carregado)
            {
                // o arquivo é a fonte definitiva: descarta o que já estava em memória
                // dessa conversa para não duplicar
                historicoMensagens.RemoveAll(m => m is not MensagemSistema && PertenceAConversaAtual(m));

                foreach (var m in servico.ObterHistorico(nome))
                {
                    m.Destino = m.Remetente == nome ? usuarioAtual.Apelido : nome;
                    historicoMensagens.Add(m);
                }
                historicoAntigo[nome] = true;
            }

            RenderizarConversaAtual();
        }

        private bool PertenceAConversaAtual(Mensagem m)
        {
            if (m == null || string.IsNullOrEmpty(contato))
                return false;

            if (m is MensagemSistema)
                return m.Destino == contato;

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
                else if (mensagem is MensagemSistema sis)
                    ExibirSistema(sis.Data, sis.Corpo);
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
            lstMemoria.ClearSelected();
            AbrirConversa(lstContatos.SelectedItem.ToString());
        }

        private void lstMemoria_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstMemoria.SelectedItem == null) return;
            lstContatos.ClearSelected();
            AbrirConversa(lstMemoria.SelectedItem.ToString());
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
