using System.Text.RegularExpressions;
using ZapEssencial.Mensagens;
using ZapEssencial.Protocolo;

namespace ZapEssencial.Testes;

[TestClass]
public class ServicoTests : ServicoTestBase
{
    private static readonly Usuario Ana = new("ana");

    // Respostas prontas do servidor falso
    private static string? RespostaComLista(string linha) =>
        linha.StartsWith("LOGIN§") ? "SUCESSO§"
        : linha.StartsWith("LISTAR§") ? "LISTA§ana§bob§"
        : null;

    private static Figurinha NovaFigurinha() =>
        new() { Extensao = ".png", Dados = new byte[] { 1, 2, 3 } };

    // ───────────────────────── Logar ─────────────────────────

    [TestMethod]
    public void Logar_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal); // pasta do canal inexistente = servidor inativo
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Logar("ana"));
    }

    [TestMethod]
    public void Logar_ServidorResponderSucesso_NaoLancaEEnviaLogin()
    {
        var (_, servidor) = LogarComo("ana");

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Contains("LOGIN§ana§")));
    }

    [TestMethod]
    public void Logar_ApelidoJaExiste_LancaUsuarioEmUsoException()
    {
        IniciarServidor("ana", _ => "ERRO§JAEXISTE§");
        var servico = CriarServico();

        Assert.ThrowsExactly<UsuarioEmUsoException>(() => servico.Logar("ana"));
    }

    [TestMethod]
    public void Logar_SemRespostaDoServidor_LancaServidorOfflineException()
    {
        var servico = CriarServico(); // pasta existe, mas ninguém responde

        var ex = Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Logar("ana"));
        StringAssert.Contains(ex.Message, "não respondeu");
    }

    // ───────────────────────── Sair ─────────────────────────

    [TestMethod]
    public void Sair_EscreveSairNoCanalDoServidor()
    {
        var (servico, servidor) = LogarComo("ana");

        servico.Sair();

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Contains("SAIR§")));
    }

    [TestMethod]
    public void Sair_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal);
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Sair());
    }

    // ───────────────────────── Listar ─────────────────────────

    [TestMethod]
    public void Listar_ServidorResponde_RetornaUsuariosOnline()
    {
        var (servico, _) = LogarComo("ana", RespostaComLista);

        string[] usuarios = servico.Listar();

        CollectionAssert.AreEqual(new[] { "ana", "bob" }, usuarios);
    }

    [TestMethod]
    public void Listar_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal);
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Listar());
    }

    [TestMethod]
    public void Listar_SemResposta_RetornaVazioAposTimeout() // leva ~3 s
    {
        var (servico, _) = LogarComo("ana"); // servidor só responde ao login

        string[] usuarios = servico.Listar();

        Assert.AreEqual(0, usuarios.Length);
    }

    // ───────────────────────── Enviar ─────────────────────────

    [TestMethod]
    public void Enviar_TextoVazio_LancaExcecao()
    {
        var servico = CriarServico();

        var ex = Assert.ThrowsExactly<Exception>(() => servico.Enviar("   ", Ana, "bob"));
        StringAssert.Contains(ex.Message, "vazia");
    }

    [TestMethod]
    public void Enviar_DestinoVazio_LancaExcecao()
    {
        var servico = CriarServico();

        var ex = Assert.ThrowsExactly<Exception>(() => servico.Enviar("oi", Ana, ""));
        StringAssert.Contains(ex.Message, "Contato");
    }

    [TestMethod]
    public void Enviar_TextoComMaisDe250Caracteres_LancaExcecao()
    {
        var servico = CriarServico();

        var ex = Assert.ThrowsExactly<Exception>(() => servico.Enviar(new string('a', 251), Ana, "bob"));
        StringAssert.Contains(ex.Message, "250");
    }

    [TestMethod]
    public void Enviar_TextoComExatos250Caracteres_EhAceito()
    {
        var (servico, servidor) = LogarComo("ana");

        servico.Enviar(new string('a', 250), Ana, "bob");

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Any(l => l.StartsWith("ENVIAR§"))));
    }

    [TestMethod]
    public void Enviar_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal);
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Enviar("oi", Ana, "bob"));
    }

    [TestMethod]
    public void Enviar_Valido_EscreveProtocoloNoCanal()
    {
        var (servico, servidor) = LogarComo("ana");

        servico.Enviar("oi", Ana, "bob");

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Any(l => l.StartsWith("ENVIAR§"))));
        string linha = servidor.Recebidas.First(l => l.StartsWith("ENVIAR§"));
        StringAssert.StartsWith(linha, "ENVIAR§ana§bob§");
        StringAssert.EndsWith(linha, "§oi");
        Assert.IsTrue(Regex.IsMatch(linha, AnalistaProtocolo.PADROES.ENVIAR), "A linha não respeita o protocolo ENVIAR");
    }

    [TestMethod]
    public void Enviar_Valido_GravaNoHistoricoDoDestino()
    {
        var (servico, _) = LogarComo("ana");

        servico.Enviar("oi", Ana, "bob");

        string arquivo = Path.Combine(PastaHistorico, "bob_hist.msgs");
        Assert.IsTrue(File.Exists(arquivo));
        string conteudo = File.ReadAllText(arquivo);
        StringAssert.Contains(conteudo, "ENVIAR§ana§bob§");
        StringAssert.Contains(conteudo, "§oi");
    }

    [TestMethod]
    public void Enviar_TextoComQuebraDeLinha_ConverteParaBarraVertical()
    {
        var (servico, servidor) = LogarComo("ana");

        servico.Enviar("a\r\nb", Ana, "bob");

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Any(l => l.StartsWith("ENVIAR§"))));
        StringAssert.EndsWith(servidor.Recebidas.First(l => l.StartsWith("ENVIAR§")), "§a|b");
    }

    // ───────────────────────── Figurinha ─────────────────────────

    [TestMethod]
    public void Figurinha_Nula_LancaExcecao()
    {
        var servico = CriarServico();

        var ex = Assert.ThrowsExactly<Exception>(() => servico.Figurinha(null!, Ana, "bob"));
        StringAssert.Contains(ex.Message, "inexistente");
    }

    [TestMethod]
    public void Figurinha_DestinoVazio_LancaExcecao()
    {
        var servico = CriarServico();

        var ex = Assert.ThrowsExactly<Exception>(() => servico.Figurinha(NovaFigurinha(), Ana, " "));
        StringAssert.Contains(ex.Message, "Contato");
    }

    [TestMethod]
    public void Figurinha_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal);
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Figurinha(NovaFigurinha(), Ana, "bob"));
    }

    [TestMethod]
    public void Figurinha_Valida_EscreveProtocoloFiguNoCanal()
    {
        var (servico, servidor) = LogarComo("ana");

        servico.Figurinha(NovaFigurinha(), Ana, "bob");

        Assert.IsTrue(EsperarAte(() => servidor.Recebidas.Any(l => l.StartsWith("FIGU§"))));
        string linha = servidor.Recebidas.First(l => l.StartsWith("FIGU§"));
        StringAssert.StartsWith(linha, "FIGU§ana§bob§");
        StringAssert.EndsWith(linha, "§.png§" + Convert.ToBase64String(new byte[] { 1, 2, 3 }));
        Assert.IsTrue(Regex.IsMatch(linha, AnalistaProtocolo.PADROES.FIGU), "A linha não respeita o protocolo FIGU");
    }

    [TestMethod]
    public void Figurinha_Valida_GravaNoHistoricoDoDestino()
    {
        var (servico, _) = LogarComo("ana");

        servico.Figurinha(NovaFigurinha(), Ana, "bob");

        string arquivo = Path.Combine(PastaHistorico, "bob_hist.msgs");
        Assert.IsTrue(File.Exists(arquivo));
        StringAssert.Contains(File.ReadAllText(arquivo), "FIGU§ana§bob§");
    }

    // ───────────────────────── Receber ─────────────────────────

    [TestMethod]
    public void Receber_ServidorOffline_LancaServidorOfflineException()
    {
        Directory.Delete(PastaCanal);
        var servico = CriarServico();

        Assert.ThrowsExactly<ServidorOfflineException>(() => servico.Receber());
    }

    [TestMethod]
    public void Receber_MensagemTexto_RetornaMensagemEGravaHistoricoDoRemetente()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("ENVIAR§bob§ana§2026-12-07T10:00§olá§");

        List<Mensagem> recebidas = servico.Receber();

        Assert.AreEqual(1, recebidas.Count);
        Assert.IsInstanceOfType(recebidas[0], typeof(MensagemTexto));
        Assert.AreEqual("bob", recebidas[0].Remetente);
        Assert.AreEqual("ana", recebidas[0].Destino);
        Assert.AreEqual("olá", recebidas[0].Corpo);
        Assert.IsTrue(File.Exists(Path.Combine(PastaHistorico, "bob_hist.msgs")));
    }

    [TestMethod]
    public void Receber_Figurinha_RetornaMensagemFigurinhaComDados()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("FIGU§bob§ana§2026-12-07T10:00§.png§AQID§");

        List<Mensagem> recebidas = servico.Receber();

        Assert.AreEqual(1, recebidas.Count);
        Assert.IsInstanceOfType(recebidas[0], typeof(MensagemFigurinha));
        var fig = ((MensagemFigurinha)recebidas[0]).Fig;
        Assert.AreEqual(".png", fig.Extensao);
        CollectionAssert.AreEqual(new byte[] { 1, 2, 3 }, fig.Dados);
        Assert.AreEqual("bob", recebidas[0].Remetente);
        Assert.AreEqual("ana", recebidas[0].Destino);
    }

    [TestMethod]
    public void Receber_VariasLinhas_RetornaTodasEmOrdem()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente(
            "ENVIAR§bob§ana§2026-12-07T10:00§primeira§" + Environment.NewLine +
            "ENVIAR§bob§ana§2026-12-07T10:01§segunda§" + Environment.NewLine);

        List<Mensagem> recebidas = servico.Receber();

        CollectionAssert.AreEqual(new[] { "primeira", "segunda" }, recebidas.Select(m => m.Corpo).ToArray());
    }

    [TestMethod]
    public void Receber_LinhaDeErroDoServidor_EhIgnorada()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("ERRO§PROTOCOLO§");

        Assert.AreEqual(0, servico.Receber().Count);
    }

    [TestMethod]
    public void Receber_Base64Invalido_EhIgnorada()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("FIGU§bob§ana§2026-12-07T10:00§.png§@@@@§");

        Assert.AreEqual(0, servico.Receber().Count);
    }

    [TestMethod]
    public void Receber_ExtensaoNaoPermitida_EhIgnorada()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("FIGU§bob§ana§2026-12-07T10:00§.exe§AQID§");

        Assert.AreEqual(0, servico.Receber().Count);
    }

    [TestMethod]
    public void Receber_DataInvalida_EhIgnorada()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("ENVIAR§bob§ana§naoehdata§oi§");

        Assert.AreEqual(0, servico.Receber().Count);
    }

    /// <summary>
    /// Bug conhecido: CanalArquivo.EscreverCanalCliente usa Write (sem quebra de linha).
    /// Duas mensagens entregues antes de o cliente ler viram uma linha só e a segunda se perde.
    /// Correção sugerida: escriba.WriteLine(text). Remova o [Ignore] depois de corrigir.
    /// </summary>
    [TestMethod]
    [Ignore("Bug conhecido: mensagens coladas sem quebra de linha no .cli")]
    public void Receber_DuasMensagensColadasSemQuebraDeLinha_RetornaAsDuas()
    {
        var (servico, servidor) = LogarComo("ana");
        servidor.EnviarParaCliente("ENVIAR§bob§ana§2026-12-07T10:00§primeira§");
        servidor.EnviarParaCliente("ENVIAR§bob§ana§2026-12-07T10:01§segunda§");

        List<Mensagem> recebidas = servico.Receber();

        Assert.AreEqual(2, recebidas.Count);
    }

    // ───────────────────────── ObterHistorico ─────────────────────────

    [TestMethod]
    public void ObterHistorico_SemArquivo_RetornaListaVazia()
    {
        var servico = CriarServico();

        Assert.AreEqual(0, servico.ObterHistorico("bob").Count);
    }

    [TestMethod]
    public void ObterHistorico_ComArquivo_RetornaTextoEFigurinhaEIgnoraLinhaInvalida()
    {
        File.WriteAllLines(Path.Combine(PastaHistorico, "bob_hist.msgs"), new[]
        {
            "ENVIAR§ana§bob§2026-12-07T10:00§oi",
            "linha-sem-protocolo",
            "FIGU§ana§bob§2026-12-07T10:01§.png§AQID",
        });
        var servico = CriarServico();

        List<Mensagem> historico = servico.ObterHistorico("bob");

        Assert.AreEqual(2, historico.Count);
        Assert.IsInstanceOfType(historico[0], typeof(MensagemTexto));
        Assert.AreEqual("oi", historico[0].Corpo);
        Assert.IsInstanceOfType(historico[1], typeof(MensagemFigurinha));
    }

    [TestMethod]
    public void ObterHistorico_AposEnviar_ContemAMensagemEnviada()
    {
        var (servico, _) = LogarComo("ana");
        servico.Enviar("olá bob", Ana, "bob");

        List<Mensagem> historico = servico.ObterHistorico("bob");

        Assert.AreEqual(1, historico.Count);
        Assert.AreEqual("olá bob", historico[0].Corpo);
        Assert.AreEqual("ana", historico[0].Remetente);
    }
}
