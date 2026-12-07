using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZapEssencial.Mensagens;
using ZapEssencial.Protocolo;

namespace ZapEssencial
{
    public class RepositorioEmArquivo : IRepositorioMensagens
    {
        AnalistaProtocolo Analista = new AnalistaProtocolo();
        private readonly string CAMINHO;
        List<Mensagem> bala = new List<Mensagem>();
        public RepositorioEmArquivo(string c)
        {
            CAMINHO = c;
        }

        int MsgAdicionadas = 0;
        public void Guardar(Mensagem m, string destino)
        {
            Stream arquivo = null;
            StreamWriter escriba = null;
            
            try
            {
                arquivo = File.Open(Path.Combine(CAMINHO, destino + "_hist.msgs"), FileMode.Append);
                escriba = new StreamWriter(arquivo);

                string prefixo = m is MensagemFigurinha ? "FIGU§" : "ENVIAR§";
                escriba.WriteLine(prefixo + m.Protocolar(destino));
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possivel guardar no historico", ex);
            }
            finally
            {
                // fecha o arquivo e o leitor 
                // antes de fecharmos, precisamos verificar que o arquivo e o leitor foram 
                // realmente criados com sucesso 
                if (escriba != null)
                {
                    escriba.Close();
                }
                if (arquivo != null)
                {
                    arquivo.Close();
                }
            }
        }

        public void Guardar(string m)
        {
            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(CAMINHO, "SYSHISTORY"), FileMode.Append);
                escriba = new StreamWriter(arquivo);

                escriba.WriteLine(m);
            }
            catch (Exception ex)
            {
                throw new Exception("Não foi possivel guardar no historico");
            }
            finally
            {
                // fecha o arquivo e o leitor 
                // antes de fecharmos, precisamos verificar que o arquivo e o leitor foram 
                // realmente criados com sucesso 
                if (escriba != null)
                {
                    escriba.Close();
                }
                if (arquivo != null)
                {
                    arquivo.Close();
                }
            }
        }

        public List<Mensagem> Listar(string quem)
        {
            List<Mensagem> a = new List<Mensagem>();
            Stream arquivo = null;
            StreamReader leitor = null;
            try
            {
                arquivo = File.Open(Path.Combine(CAMINHO, quem + "_hist.msgs"), FileMode.Open);
                leitor = new StreamReader(arquivo);

                while (!leitor.EndOfStream)
                {
                    string linha = leitor.ReadLine();
                    try
                    {
                        if (linha.StartsWith("FIGU§"))
                            a.Add(Analista.AnalisarFigurinha(linha));
                        else
                            a.Add(Analista.Analisar(linha));
                    }
                    catch (ProtocoloInvalidoException)
                    {
                        // linha inválida: ignora e segue para a próxima
                    }
                }
            }
            catch (FileNotFoundException)
            {

            }
            catch (IOException)
            {
                throw new Exception("Não foi possivel ler o historico");
            }
            finally
            {
                // fecha o arquivo e o leitor 
                // antes de fecharmos, precisamos verificar que o arquivo e o leitor foram 
                // realmente criados com sucesso 
                if (leitor != null)
                {
                    leitor.Close();
                }
                if (arquivo != null)
                {
                    arquivo.Close();
                }
            }
            return a;
        }

        public void GuardarPendencia(string destino, string linha)
        {
            File.AppendAllText(Path.Combine(CAMINHO, destino + "_pend.msgs"),
                               linha + Environment.NewLine);
        }

        public List<string> ObterPendencias(string destino)
        {
            string caminho = Path.Combine(CAMINHO, destino + "_pend.msgs");
            if (!File.Exists(caminho))
                return new List<string>();

            return File.ReadAllLines(caminho)
                       .Where(l => !string.IsNullOrWhiteSpace(l))
                       .ToList();
        }

        public void LimparPendencias(string destino)
        {
            string caminho = Path.Combine(CAMINHO, destino + "_pend.msgs");
            if (File.Exists(caminho))
                File.Delete(caminho);
        }
    }
}
