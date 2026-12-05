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
        DirectoryInfo currentDir = new DirectoryInfo(AppContext.BaseDirectory);
        string raizCanal;

        public Servico(IRepositorioMensagens algo)
        {
            guardador = algo;
            // Sobe a árvore de pastas até achar a pasta raiz do projeto
            while (currentDir != null && currentDir.GetFiles("IFBigMens.slnx").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            raizCanal = Path.Combine(currentDir.FullName.ToString(), "Servidor\\mensageiro\\canal");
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
