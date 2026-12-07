using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZapEssencial.Protocolo
{
    public class CanalArquivo : ICanal
    {
        private const int cooldown = 100;
        public string Apelido { get; private set; }
        private string raiz;
        private Task timerLerCliente = Task.Delay(0),
            timerEscreverCliente = Task.Delay(0),
            timerLerServidor = Task.Delay(0),
            timerEscreverServidor = Task.Delay(0);
        private bool clienteOcupado = false, servidorOcupado = false;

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
            if (clienteOcupado)
            {
                throw new CanalOcupadoException(".");
            }
            if(!timerLerCliente.IsCompleted)
            {
                throw new CanalOcupadoException("");
            }

            timerLerCliente = Task.Delay(cooldown);
            clienteOcupado = true;

            string? a = null;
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
                throw new CanalOcupadoException("Arquivo em uso");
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
                if(!string.IsNullOrEmpty(a))
                    File.WriteAllText(Path.Combine(raiz, Apelido + ".cli"), string.Empty);

                clienteOcupado = false;
            }
            return a;
        }

        public void EscreverCanalCliente(string text)
        {
            if (clienteOcupado)
            {
                throw new CanalOcupadoException(".");
            }
            if (!timerEscreverCliente.IsCompleted)
            {
                throw new CanalOcupadoException("");
            }

            timerEscreverCliente = Task.Delay(2*cooldown);
            clienteOcupado = true;

            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".cli"), FileMode.Append);
                escriba = new StreamWriter(arquivo);

                escriba.Write(text);
            }
            catch (IOException)
            {
                throw new CanalOcupadoException("Arquivo em uso");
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
                clienteOcupado = false;
            }
        }

        public string LerCanalServidor()
        {
            if (servidorOcupado)
            {
                throw new CanalOcupadoException(".");
            }
            if (!timerLerServidor.IsCompleted)
            {
                throw new CanalOcupadoException("");
            }

            timerLerServidor = Task.Delay(cooldown);
            servidorOcupado = true;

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
                throw new CanalOcupadoException("Arquivo em uso");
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
                if (!string.IsNullOrEmpty(a))
                    File.WriteAllText(Path.Combine(raiz, Apelido + ".serv"), string.Empty);
                servidorOcupado = false;
            }
            return a;
        }

        public void EscreverCanalServidor(string text)
        {
            if (servidorOcupado)
            {
                throw new CanalOcupadoException(".");
            }
            if (!timerEscreverServidor.IsCompleted)
            {
                throw new CanalOcupadoException("");
            }

            timerEscreverServidor = Task.Delay(2*cooldown);
            servidorOcupado = true;
            Stream arquivo = null;
            StreamWriter escriba = null;
            try
            {
                arquivo = File.Open(Path.Combine(raiz, Apelido + ".serv"), FileMode.Create);
                escriba = new StreamWriter(arquivo);

                escriba.Write(text);
            }
            catch (IOException)
            {
                throw new CanalOcupadoException("Arquivo em uso");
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
                servidorOcupado = false;
            }
        }
    }
}
