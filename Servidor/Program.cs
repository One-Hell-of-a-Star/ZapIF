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
                                tasks.Add(EntregarPendencias(c, repositorio));
                                ocorridos += "\n" + DateTime.Now + ": Usuário " + coisos[1] + " logou.";
                            }
                            else
                            {
                                tasks.Add(EscreverComTimeout(c, "ERRO§JAEXISTE§"));
                                ocorridos += "\n" + DateTime.Now + ": Falha ao logar: Usuário " + coisos[1] + " já existe";
                            }
                            break;

                        case "ENVIAR":
                        case "FIGU":
                            // ENVIAR§rem§dest§data§texto   |   FIGU§rem§dest§data§.ext§base64
                            if (coisos.Length < 5 || (coisos[0] == "FIGU" && !coisos[4].Contains('§')))
                            {
                                tasks.Add(EscreverComTimeout(c, "ERRO§PROTOCOLO§"));
                                break;
                            }

                            string tipo = coisos[0] == "FIGU" ? "Figurinha" : "Mensagem";
                            string destino = coisos[2];

                            // Destino vira nome de arquivo, então não pode ter caracteres de caminho
                            if (destino.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
                            {
                                tasks.Add(EscreverComTimeout(c, "ERRO§DESTINOINVALIDO§"));
                                break;
                            }

                            coisos[1] = c.Apelido; // o autor é sempre o dono do canal
                            string linhaEncaminhada = string.Join("§", coisos).TrimEnd('§') + "§";

                            CanalArquivo? canalDestino = canais.FirstOrDefault(x => x.Apelido == destino);

                            if (usuariosOnline.Contains(destino) && canalDestino != null)
                            {
                                tasks.Add(EscreverComTimeout(canalDestino, linhaEncaminhada));
                                ocorridos += "\n" + DateTime.Now + ": " + tipo + " de " + c.Apelido + " para " + destino;
                            }
                            else
                            {
                                repositorio.GuardarPendencia(destino, linhaEncaminhada);
                                ocorridos += "\n" + DateTime.Now + ": Destino " + destino + " offline, " + tipo.ToLower() + " de " + c.Apelido + " guardada como pendência";
                            }
                            break;
                        case "LISTAR":
                            string lista = "LISTA§";
                            foreach (string s in usuariosOnline)
                            {
                                lista += s + "§";
                            }
                            tasks.Add(EscreverComTimeout(c, lista));
                            ocorridos += "\n" + DateTime.Now + ": Usuario " + c.Apelido + " pediu lista de logados.";
                            break;
                        case "SAIR":
                            if(usuariosOnline.Remove(c.Apelido))
                            {
                                removido = c;

                                // o \n separa essa linha de outras que ainda não foram lidas pelo cliente
                                string aviso = "SISTEMA§" + c.Apelido + "§\n";

                                foreach (string online in usuariosOnline)
                                {
                                    CanalArquivo? canalOnline = canais.FirstOrDefault(x => x.Apelido == online);
                                    if (canalOnline != null)
                                        tasks.Add(EscreverComTimeout(canalOnline, aviso));
                                }
                            }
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

        static async Task EntregarPendencias(CanalArquivo canal, RepositorioEmArquivo repo)
        {
            List<string> pendentes = repo.ObterPendencias(canal.Apelido);
            if (pendentes.Count == 0)
                return;

            // Dá tempo para o cliente ler o "SUCESSO§" antes da primeira entrega
            await Task.Delay(500);

            foreach (string linha in pendentes)
            {
                await EscreverComTimeout(canal, linha);
                await Task.Delay(300); // espaço para o cliente ler antes de sobrescrever
            }

            // Só apaga depois de entregar tudo, para não perder nada se o servidor cair no meio
            repo.LimparPendencias(canal.Apelido);
        }
    }
}
