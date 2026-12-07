using System.Diagnostics;

namespace ZapEssencial.Testes;

public abstract class ServicoTestBase
{
    private readonly List<ServidorFalso> _servidores = new();

    protected string PastaRaiz { get; private set; } = "";
    protected string PastaCanal { get; private set; } = "";
    protected string PastaHistorico { get; private set; } = "";

    [TestInitialize]
    public void Preparar()
    {
        PastaRaiz = Path.Combine(Path.GetTempPath(), "ZapIF_Testes", Guid.NewGuid().ToString("N"));
        PastaCanal = Path.Combine(PastaRaiz, "canal");
        PastaHistorico = Path.Combine(PastaRaiz, "Contatos");
        Directory.CreateDirectory(PastaCanal);
        Directory.CreateDirectory(PastaHistorico);
    }

    [TestCleanup]
    public void Limpar()
    {
        foreach (var s in _servidores)
            s.Dispose();
        _servidores.Clear();

        try { Directory.Delete(PastaRaiz, recursive: true); }
        catch (IOException) { /* lixo em %TEMP% não derruba o teste */ }
    }

    protected Servico CriarServico() => new(PastaCanal, PastaHistorico);

    protected ServidorFalso IniciarServidor(string apelido, Func<string, string?>? resposta = null)
    {
        var servidor = new ServidorFalso(PastaCanal, apelido, resposta);
        _servidores.Add(servidor);
        return servidor;
    }

    /// <summary>Cria o serviço e faz login com um servidor falso que aceita o apelido.</summary>
    public (Servico servico, ServidorFalso servidor) LogarComo(string apelido, Func<string, string?>? resposta = null)
    {
        var servidor = IniciarServidor(apelido, resposta);
        var servico = CriarServico();
        servico.Logar(apelido);
        return (servico, servidor);
    }

    protected static bool EsperarAte(Func<bool> condicao, int timeoutMs = 3000)
    {
        var relogio = Stopwatch.StartNew();
        while (relogio.ElapsedMilliseconds < timeoutMs)
        {
            if (condicao())
                return true;
            Thread.Sleep(20);
        }
        return condicao();
    }
}
