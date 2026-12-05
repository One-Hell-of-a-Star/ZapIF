using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial.Protocolo
{
    public class CanalArquivo : ICanal
    {
        public string Apelido { get; private set; }
        private string raiz;

        public CanalArquivo(string raiz, string arq)
        {
            this.raiz = raiz;
            Apelido = arq;
        }

        public override bool Equals(object obj)
        {
            return obj.GetHashCode() == this.GetHashCode();
        }
        public override int GetHashCode()
        {
            return Apelido.GetHashCode();
        }
        public string LerCanalCliente()
        {
            string a = "";
            Stream arquivo = null;
            StreamReader leitor = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".cli"), FileMode.Open);
                leitor = new StreamReader(arquivo);

                a = leitor.ReadToEnd();
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Canal não encontrado");
            }
            catch (IOException)
            {
                throw new Exception("Não foi possivel guardar no historico");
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
                File.WriteAllText(Path.Combine(raiz, Apelido + ".serv"), string.Empty);
            }
            return a;
        }

        public void EscreverCanalCliente(string text)
        {
            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".cli"), FileMode.Create);
                escriba = new StreamWriter(arquivo);

                escriba.Write(text);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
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

        public string LerCanalServidor()
        {
            string a = "";
            Stream arquivo = null;
            StreamReader leitor = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".serv"), FileMode.Open);
                leitor = new StreamReader(arquivo);

                a = leitor.ReadLine();
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Canal não encontrado\n" + raiz + "\n" + Apelido + "\n" + Path.Combine(raiz, Apelido + ".serv"));
            }
            catch (IOException)
            {
                throw new Exception("Não foi possivel guardar no historico  ");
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
                File.WriteAllText(Path.Combine(raiz, Apelido + ".serv"), string.Empty);
            }
            return a;
        }

        public void EscreverCanalServidor(string text)
        {
            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".serv"), FileMode.Create);
                escriba = new StreamWriter(arquivo);

                escriba.Write(text);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
            finally
            {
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
    }
}
