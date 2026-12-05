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
        private string name;
        private readonly string CAMINHO;
        List<Mensagem> bala = new List<Mensagem>();
        public RepositorioEmArquivo(string name, string c)
        {
            this.name = name;
            CAMINHO = c;
        }

        int MsgAdicionadas = 0;
        public void Guardar(Mensagem m)
        {
            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(CAMINHO, name + "_hist.msgs"), FileMode.Append);
                escriba = new StreamWriter(arquivo);

                escriba.WriteLine("ENVIAR§" + m.Protocolar(name));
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

        public List<Mensagem> Listar()
        {
            List<Mensagem> a = new List<Mensagem>();
            Stream arquivo = null;
            StreamReader leitor = null;
            try
            {
                arquivo = File.Open(Path.Combine(CAMINHO, name + "_hist.msgs"), FileMode.Open);
                leitor = new StreamReader(arquivo);

                while (!leitor.EndOfStream)
                {
                    try
                    {
                        a.Add(Analista.Analisar(leitor.ReadLine()));
                    }
                    catch (ProtocoloInvalidoException p)
                    {
                        arquivo.Seek(1, SeekOrigin.Current);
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
    }
}
