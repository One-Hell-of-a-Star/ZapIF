using ZapEssencial.Mensagens;
using ZapEssencial;
using ZapEssencial.Protocolo;

namespace Servidor
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            string ocorridos = "";
            List<Task> tasks = new List<Task>();
            List<string> usuariosOnline = new List<string>();
            AnalistaProtocolo analista = new AnalistaProtocolo();
            // Sobe a árvore de pastas até achar a pasta raiz do projeto

            string raizCanal = "\\.ZapIF\\Servidor\\mensageiro\\canal";
            string pastaDados = "\\.ZapIF\\Servidor\\";

            RepositorioEmArquivo repositorio = new RepositorioEmArquivo(pastaDados);

            if (!Directory.Exists(raizCanal))
                Directory.CreateDirectory(raizCanal);


            HashSet<CanalArquivo> canais = new HashSet<CanalArquivo>();
            repositorio.Guardar("\n\nSERVIDOR INICIADO as " + DateTime.Now);
            Console.WriteLine("Pressione ENTER para sair...");
            Task a = Task.Run(() => { Console.ReadKey(); });

            while (!a.IsCompleted)
            {
                CanalArquivo? removido = null;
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
                    catch (CanalOcupadoException) { continue; }
                    catch (IOException ex)
                    {
                        Console.WriteLine(ex.Message); continue;
                    }
                    catch (ProtocoloInvalidoException ex)
                    {
                        if (!ex.vazio)
                            Console.WriteLine(ex);
                        continue;
                    }

                    
                    switch (coisos[0])
                    {
                        case "LOGIN":
                            if (!usuariosOnline.Contains(coisos[1]))
                            {
                                usuariosOnline.Add(coisos[1]);
                                tasks.Add(EscreverComTimeout(c, "SUCESSO§"));
                                ocorridos += "\n" + DateTime.Now + ": Usuário " + coisos[1] + " logou.";
                            }
                            else
                            {
                                tasks.Add(EscreverComTimeout(c, "ERRO§JAEXISTE§"));
                                ocorridos += "\n" + DateTime.Now + ": Falha ao logar: Usuário " + coisos[1] + " já existe";
                            }
                            break;

                        case "ENVIAR":
                            Console.WriteLine($"{coisos[0]}  {coisos[1]}  {coisos[2]}  {coisos[3]} {coisos[4]}");
                            break;
                        case "LISTAR":
                            if (usuariosOnline.Count == 0)
                            {
                                tasks.Add(EscreverComTimeout(c, "NENHUM§"));
                                ocorridos += "\n"+("Usuario " + c.Apelido + " pediu lista de logados. Ninguém estava logado");
                            }
                            else
                            {
                                string lista = "";

                                foreach (string s in usuariosOnline)
                                {
                                    lista += s + "§";
                                }
                                tasks.Add(EscreverComTimeout(c, lista));
                                ocorridos += "\n" + ("Usuario " + c.Apelido + " pediu lista de logados.");
                            }
                            break;
                        case "FIGU":
                            Console.WriteLine(coisos[0], coisos[1], coisos[2], coisos[3], coisos[4].Substring(0, 10));
                            break;
                        case "SAIR":
                            if(usuariosOnline.Remove(c.Apelido))
                                removido = c;
                            ocorridos += "\n" + "Usuario " + c.Apelido + " saiu.";
                            break;
                    }
                }
                if (removido != null)
                {
                    canais.Remove(removido);
                }
                await Task.Delay(100);
            }
            
            repositorio.Guardar(ocorridos);
            foreach (string p in Directory.GetFiles(raizCanal))
                File.Delete(p);
            Directory.Delete(raizCanal);
            Console.WriteLine("\n\nFeito com sucesso!\n\n"+ ocorridos);

            try
            {
                await Task.WhenAll(tasks);
                await Task.Delay(5000);
            }
            catch (Exception ex)
            {
                Console.WriteLine("\n" + ex + "\n");
            }
        }

        static async Task EscreverComTimeout(CanalArquivo canal, string mensagem)
        {
            using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            while (true)
            {
                cts.Token.ThrowIfCancellationRequested();
                try
                {
                    canal.EscreverCanalCliente(mensagem);
                    return;
                }
                catch (CanalOcupadoException)
                {
                    await Task.Delay(10, cts.Token);
                }
            }
        }
    }
}
