using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZapEssencial.Mensagens;
using ZapEssencial.Protocolo;

namespace ZapEssencial
{
    public class Servico
    {
        CanalArquivo canal;
        IRepositorioMensagens guardador;
        
        string raizCanal;

        public Servico(IRepositorioMensagens algo, string servidor)
        {
            guardador = algo;
            raizCanal = servidor;
        }

        public int Resumir()
        {
            return guardador.Listar().Count;
        }

        public void Logar(string apelido)
        {
            if (!Directory.Exists(raizCanal))
            {
                throw new ServidorOfflineException("Servidor Inativo");
            }

            canal = new CanalArquivo(raizCanal, apelido);
            canal.EscreverCanalServidor("LOGIN§" + apelido + "§");

            Task d = Task.Delay(1000);
            string linha = "";
            while (!d.IsCompleted)
            {
                try
                {
                    linha = canal.LerCanalCliente();
                    if (linha == "SUCESSO§")
                        return;

                }
                catch (CanalOcupadoException) { Console.WriteLine("Esperando canal liberar..."); }
            }
            if (linha == "ERRO§JAEXISTE§")
                throw new UsuarioEmUsoException();

            throw new ServidorOfflineException("Servidor não respondeu");
        }

        public void Enviar(string texto, Usuario autor, string destino)
        {
            if (string.IsNullOrWhiteSpace(texto))
                throw new Exception("A mensagem esta vazia.");
            if (texto.Length > 250)
                throw new Exception("A mensagem passa de 250 caracteres.");
            guardador.Guardar(new MensagemTexto(texto, autor, DateTime.Now));
            canal.EscreverCanalServidor("ENVIAR§" + new MensagemTexto(texto, autor, DateTime.Now).Protocolar(destino));
        }

        public List<Mensagem> ObterHistorico()
        {
            return guardador.Listar();
        }
    }
}
