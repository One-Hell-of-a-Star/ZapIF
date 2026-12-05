using ZapEssencial.Mensagens;
using ZapEssencial;
using ZapEssencial.Protocolo;

namespace Servidor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> usuariosOnline = new List<string>();
            DirectoryInfo currentDir = new DirectoryInfo(AppContext.BaseDirectory);
            AnalistaProtocolo analista = new AnalistaProtocolo();
            // Sobe a árvore de pastas até achar a pasta raiz do projeto
            while (currentDir != null && currentDir.GetFiles("ZapIF.slnx").Length == 0)
            {
                currentDir = currentDir.Parent;
            }

            string raizCanal = Path.Combine(currentDir.FullName.ToString(), "Servidor\\mensageiro\\canal");
            string pastaDados = Path.Combine(currentDir.FullName.ToString(), "ocorrido");

            RepositorioEmArquivo repositorio = new RepositorioEmArquivo("SISTEMA", pastaDados);

            if (!Directory.Exists(raizCanal))
                Directory.CreateDirectory(raizCanal);


            HashSet<CanalArquivo> canais = new HashSet<CanalArquivo>();
            Console.WriteLine("Pressione ENTER para sair...");
            Task a = Task.Run(() => { Console.ReadKey(); });

            while (!a.IsCompleted)
            {
                string[] preCanal = Directory.GetFiles(raizCanal);
                foreach (string file in preCanal)
                {
                    if (file.Contains(".serv"))
                    {
                        canais.Add(new CanalArquivo(raizCanal, file.Substring(raizCanal.Length + 1).Split(".")[0]));
                    }
                }

                foreach (CanalArquivo c in canais)
                {
                    string[] coisos = { "ERRO" };
                    try
                    {
                        coisos = analista.AnalisarLinha(c.LerCanalServidor());
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                    catch (ProtocoloInvalidoException ex)
                    {
                        if (!ex.vazio)
                            Console.WriteLine(ex);
                    }

                    switch (coisos[0])
                    {
                        case "LOGIN":
                            if (!usuariosOnline.Contains(coisos[1]))
                            {
                                usuariosOnline.Add(coisos[1]);
                                c.EscreverCanalCliente("SUCESSO§");
                                repositorio.Guardar("Usuario " + coisos[1] + "logou.");
                            }
                            else
                            {
                                c.EscreverCanalCliente("ERRO§JAEXISTE");
                                repositorio.Guardar("Erro ao logar " + coisos[1] + ". Existe um com mesmo nome.");
                            }

                            break;
                        case "ENVIAR":
                            Console.WriteLine("Mensagem recebida com sucesso!");
                            break;
                        case "LISTAR":
                            if (usuariosOnline.Count == 0)
                            {
                                c.EscreverCanalCliente("NENHUM§");
                                repositorio.Guardar("Usuario " + c.Apelido + "pediu lista de logados. Ninguém estava logado");
                            }
                            else
                            {
                                string lista = "";
                                foreach (string s in usuariosOnline)
                                {
                                    lista += s + "§";
                                }
                                c.EscreverCanalCliente(lista);
                                repositorio.Guardar("Usuario " + c.Apelido + "pediu lista de logados.");
                            }
                            break;
                        case "FIGU":
                            break;
                        case "SAIR":
                            usuariosOnline.Remove(c.Apelido);
                            c.EscreverCanalCliente("SUCESSO§");
                            canais.Remove(c);
                            break;
                    }
                }
            }
            foreach (string p in Directory.GetFiles(raizCanal))
                File.Delete(p);
            Directory.Delete(raizCanal);
            Console.WriteLine("Feito com sucesso!");
        }
    }
}
