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
        
        string raizCanal;
        string raizHistorico;

        public Servico(string servidor, string historico)
        {
            raizCanal = servidor;

            raizHistorico = historico;
            guardador = new RepositorioEmArquivo(historico);
        }

        public void Logar(string apelido)
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            canal = new CanalArquivo(raizCanal, apelido);
            canal.EscreverCanalServidor("LOGIN§" + apelido + "§");

            Task limite = Task.Delay(1000);
            string linha = "";
            while (!limite.IsCompleted)
            {
                try
                {
                    linha = canal.LerCanalCliente();
                    if (linha == "SUCESSO§")
                        return;

                }
                catch (CanalOcupadoException) {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }
            if (linha == "ERRO§JAEXISTE§")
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
            string[] usuariosAtivos = { };
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(300);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor("LISTAR§");
                    break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            Task limite2 = Task.Delay(3000);
            string linha = "";
            while (!limite2.IsCompleted)
            {
                try
                {
                    linha = canal.LerCanalCliente();
                    if(!string.IsNullOrEmpty(linha))
                        break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }
            if(!string.IsNullOrEmpty(linha.Trim()))
            {
                usuariosAtivos = linha.Split('§');
                return usuariosAtivos;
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
            if (figu.Dados.Length > 1024 * 500)
                throw new Exception("Isso não é uma figurinha");

            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(300);
            while (!limite.IsCompleted)
            {
                try
                {
                    canal.EscreverCanalServidor("ENVIAR§" + new MensagemFigurinha(autor, DateTime.Now, figu).Protocolar(destino));
                    break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }

            guardador.Guardar(new MensagemFigurinha(autor, DateTime.Now, figu), destino);
        }

        public Mensagem? Receber()
        {
            string mensagem = string.Empty;

            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            Task limite = Task.Delay(3000);
            string linha = "";
            while (!limite.IsCompleted)
            {
                try
                {
                    linha = canal.LerCanalCliente();
                    if (!string.IsNullOrEmpty(linha))
                        break;
                }
                catch (CanalOcupadoException)
                {
                    Console.WriteLine("Esperando canal liberar...");
                    Thread.Sleep(50);
                }
            }
            if (!string.IsNullOrEmpty(linha.Trim()))
            {
                string[] tokens = linha.Split('§');
                
                if (tokens[0] == "ENVIAR")
                {
                    mensagem = tokens[4];
                    guardador.Guardar(new MensagemTexto(tokens[4], new Usuario(tokens[1]), DateTime.Parse(tokens[3])), tokens[1]);
                    return new MensagemTexto(tokens[4], new Usuario(tokens[1]), DateTime.Now);
                }
                if (tokens[0] == "FIGU")
                {
                    guardador.Guardar(new MensagemFigurinha(new Usuario(tokens[1]), DateTime.Parse(tokens[3]), new Mensagens.Figurinha { Dados = Convert.FromBase64String(tokens[5]), Extensao = tokens[4] }), tokens[1]);
                    return new MensagemTexto(tokens[4], new Usuario(tokens[1]), DateTime.Now);
                }
            }

            return null;
        }

        public List<Mensagem> ObterHistorico(string conversa)
        {
            return guardador.Listar(conversa);
        }
    }
}
