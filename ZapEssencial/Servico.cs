using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZapEssencial.Mensagens;
using ZapEssencial.Protocolo;
using static System.Net.Mime.MediaTypeNames;

namespace ZapEssencial
{
    public class Servico
    {
        CanalArquivo canal;
        IRepositorioMensagens guardador;
        private readonly object trava = new object();
        private readonly Queue<string> filaLista = new Queue<string>();
        private readonly Queue<string> filaMensagens = new Queue<string>();

        string raizCanal;
        string raizHistorico;

        public Servico(string servidor, string historico)
        {
            raizCanal = servidor;
            raizHistorico = historico;
            Directory.CreateDirectory(historico);
            guardador = new RepositorioEmArquivo(historico);
        }

        // Lê o .cli uma vez e devolve as linhas. Pode lançar CanalOcupadoException.
        private List<string> LerLinhas()
        {
            string conteudo = canal.LerCanalCliente();
            if (string.IsNullOrWhiteSpace(conteudo))
                return new List<string>();

            return conteudo.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        // Cada linha vai para a fila do seu dono
        private void Distribuir(IEnumerable<string> linhas)
        {
            lock (trava)
            {
                foreach (string linha in linhas)
                {
                    if (linha.StartsWith("LISTA§"))
                        filaLista.Enqueue(linha);
                    else
                        filaMensagens.Enqueue(linha);
                }
            }
        }

        public void Logar(string apelido)
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            canal = new CanalArquivo(raizCanal, apelido);
            canal.EscreverCanalServidor("LOGIN§" + apelido + "§");

            bool sucesso = false, jaExiste = false;
            Task limite = Task.Delay(1000);
            while (!limite.IsCompleted && !sucesso && !jaExiste)
            {
                try
                {
                    foreach (string linha in LerLinhas())
                    {
                        string l = linha.Trim();
                        if (l == "SUCESSO§")
                            sucesso = true;
                        else if (l == "ERRO§JAEXISTE§")
                            jaExiste = true;
                        else
                            Distribuir(new[] { linha }); // algo que chegou junto, fica para o Receber
                    }
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            if (sucesso)
                return;
            if (jaExiste)
                throw new UsuarioEmUsoException();

            throw new ServidorOfflineException("Servidor não respondeu");
        }

        public void Sair()
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(1000);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor("SAIR§");
                    return;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }
        }

        public string[] Listar()
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            // resposta de um pedido anterior que estourou o tempo não vale mais
            lock (trava)
            {
                filaLista.Clear();
            }

            bool enviado = false;
            Task limite = Task.Delay(300);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor("LISTAR§");
                    enviado = true;
                    break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }
            if (!enviado)
                return Array.Empty<string>();

            Task limite2 = Task.Delay(3000);
            while (!limite2.IsCompleted)
            {
                lock (trava)
                {
                    if (filaLista.Count > 0)
                    {
                        string resposta = filaLista.Dequeue().Trim();
                        return resposta.Substring("LISTA§".Length)
                                       .Split('§', StringSplitOptions.RemoveEmptyEntries);
                    }
                }

                try
                {
                    Distribuir(LerLinhas());
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            return Array.Empty<string>();
        }

        public void Enviar(string texto, Usuario autor, string destino)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new Exception("A mensagem esta vazia.");
            if (string.IsNullOrWhiteSpace(destino))
                throw new Exception("Contato não selecionado");
            if (texto.Length > 250)
                throw new Exception("A mensagem passa de 250 caracteres.");

            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(300);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor("ENVIAR§" + new MensagemTexto(texto, autor, DateTime.Now).Protocolar(destino));
                    break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            guardador.Guardar(new MensagemTexto(texto, autor, DateTime.Now), destino);
        }

        public void Figurinha(Figurinha figu, Usuario autor, string destino)
        {
            if (figu is null)
                throw new Exception("Figurinha inexistente");
            if (string.IsNullOrWhiteSpace(destino))
                throw new Exception("Contato não selecionado");
            if (figu.Dados.Length > 1024 * 1000)
                throw new Exception("Isso não é uma figurinha");

            if (!Directory.Exists(raizCanal))
                throw new ServidorOfflineException("Servidor Inativo");

            MensagemFigurinha msg = new MensagemFigurinha(autor, DateTime.Now, figu);
            string linha = "FIGU§" + msg.Protocolar(destino);

            bool enviado = false;
            Task limite = Task.Delay(4000);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor(linha);
                    enviado = true;
                    break;
                }
                catch (CanalOcupadoException)
                {
                    Thread.Sleep(50);
                }
            }

            if (!enviado)
                throw new Exception("Não foi possível enviar a figurinha. Tente novamente.");

            guardador.Guardar(msg, destino);
        }

        public List<Mensagem> Receber()
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(3000);
            while (!limite.IsCompleted)
            {
                lock (trava)
                {
                    if (filaMensagens.Count > 0)
                        break;
                }

                try
                {
                    Distribuir(LerLinhas());
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            List<string> linhas;
            lock (trava)
            {
                linhas = filaMensagens.ToList();
                filaMensagens.Clear();
            }

            List<Mensagem> recebidas = new List<Mensagem>();
            foreach (string linha in linhas)
            {
                Mensagem? m = ProcessarLinha(linha);
                if (m != null)
                    recebidas.Add(m);
            }

            return recebidas;
        }

        private Mensagem? ProcessarLinha(string linha)
        {
            string[] tokens = linha.Split('§');

            try
            {
                if (tokens[0] == "ENVIAR" && tokens.Length >= 5)
                {
                    guardador.Guardar(new MensagemTexto(tokens[4], new Usuario(tokens[1]), DateTime.Parse(tokens[3])), tokens[1]);
                    return new MensagemTexto(tokens[4], new Usuario(tokens[1]), DateTime.Now) { Destino = tokens[2] };
                }

                if (tokens[0] == "FIGU" && tokens.Length >= 6)
                {
                    var fig = new Mensagens.Figurinha
                    {
                        Extensao = tokens[4],
                        Dados = Convert.FromBase64String(tokens[5])
                    };
                    guardador.Guardar(new MensagemFigurinha(new Usuario(tokens[1]), DateTime.Parse(tokens[3]), fig), tokens[1]);
                    return new MensagemFigurinha(new Usuario(tokens[1]), DateTime.Now, fig) { Destino = tokens[2] };
                }

                if (tokens[0] == "SISTEMA" && tokens.Length >= 2)
                {
                    return new MensagemSistema
                    {
                        Remetente = "SISTEMA",
                        Corpo = tokens[1] + " saiu.",
                        Data = DateTime.Now,
                        Destino = tokens[1]   // amarra o aviso à conversa de quem saiu
                    };
                }
            }
            catch (Exception ex) when (ex is FormatException || ex is ArgumentException)
            {
                Console.WriteLine("Linha recebida inválida: " + ex.Message);
            }

            return null; // ERRO§..., SUCESSO§ etc. são ignorados aqui
        }

        public string[] ListarContatosComHistorico()
        {
            const string sufixo = "_hist.msgs";
            return Directory.GetFiles(raizHistorico, "*" + sufixo)
                            .Select(f => Path.GetFileName(f))
                            .Select(n => n.Substring(0, n.Length - sufixo.Length))
                            .ToArray();
        }

        public List<Mensagem> ObterHistorico(string conversa)
        {
            return guardador.Listar(conversa);
        }
    }
}
